using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeepSeekTUI_Launcher
{
    public enum ServiceStatus { Stopped, Starting, Running }
    public enum ServiceType   { CodeWhale, Bridge }

    public partial class MainForm : Form
    {
        private const string BASE_DIR        = @"C:\Users\haigang\Desktop\DeepSeek TUI";
        private const string CODEWHALE_EXE  = @"C:\Users\haigang\Desktop\DeepSeek TUI\codewhale-windows-x64-portable\codewhale.exe";
        private const string CODEWHALE_ARGS = @"serve --http --auth-token dst_039184bf74b840abb725cba2f249e4dcec21e834e68348ce833b7858e8154ab0";
        private const string NODE_SCRIPT     = @"bridge.js";
        private const string INDEX_HTML_URL  = "http://localhost:3000";
        private const string HEALTH_URL      = "http://localhost:8080/api/health";
        private const int    LOG_MAX_LINES   = 50;   // 每个日志框最多保留 50 行
        private const int    HEALTH_INTERVAL = 5000;

        private Process _codewhaleProcess = null;
        private Process _bridgeProcess    = null;

        private ServiceStatus _codewhaleStatus = ServiceStatus.Stopped;
        private ServiceStatus _bridgeStatus    = ServiceStatus.Stopped;
        private readonly System.Windows.Forms.Timer _healthTimer = new System.Windows.Forms.Timer();

        private NotifyIcon       _trayIcon = null;
        private ContextMenuStrip _trayMenu = null;

        public MainForm()
        {
            InitializeComponent();

            // 运行时增强：设计器可能不序列化这些属性，在此确保设置
            logBoxSystem.ScrollBars    = RichTextBoxScrollBars.Both;
            logBoxCodeWhale.ScrollBars = RichTextBoxScrollBars.Both;
            logBoxBridge.ScrollBars    = RichTextBoxScrollBars.Both;

            // 日志刷新定时器：每 200ms 批量将缓冲日志刷到 UI，避免跨线程 Invoke 冲垮 UI 线程
            _logFlushTimer.Interval = 200;
            _logFlushTimer.Tick += (s, e) => FlushLogs();
            _logFlushTimer.Start();

            if (!IsDesignMode())
            {
                AttachAllEvents();
                InitializeTray();
                InitializeHealthTimer();
                WireEvents();
                UpdateAllUI();
                AppendLog("服务管理已就绪，点击启动/停止控制", LogLevel.Info);
            }
        }

        // 供设计器自动绑定的事件处理方法
        private async void BtnStartAll_Click(object sender, EventArgs e)
        {
            await StartAllAsync();
        }

        private static bool IsDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime;
        }

        // =========================================================
        // 自定义绘制（全部使用命名方法）
        // =========================================================
        private void Header_Paint(object sender, PaintEventArgs e)
        {
            var p = sender as Panel;
            if (p == null) return;
            using (var pen = new Pen(Color.FromArgb(230, 236, 243), 1))
                e.Graphics.DrawLine(pen, 0, p.Height - 1, p.Width, p.Height - 1);
        }

        private void Footer_Paint(object sender, PaintEventArgs e)
        {
            var p = sender as Panel;
            if (p == null) return;
            using (var pen = new Pen(Color.FromArgb(230, 236, 243), 1))
                e.Graphics.DrawLine(pen, 0, 0, p.Width, 0);
        }

        private void AttachAllEvents()
        {
            panelHeader.Paint += Header_Paint;
            panelFooter.Paint += Footer_Paint;
        }

        // =========================================================
        // 托盘
        // =========================================================
        private void InitializeTray()
        {
            _trayMenu = new ContextMenuStrip();
            var itemShow = new ToolStripMenuItem("显示主界面");
            itemShow.Click += (s, e) => ShowMainWindow();
            _trayMenu.Items.Add(itemShow);
            _trayMenu.Items.Add(new ToolStripSeparator());

            var itemStart = new ToolStripMenuItem("启动全部服务");
            itemStart.Click += async (s, e) => await StartAllAsync();
            _trayMenu.Items.Add(itemStart);

            var itemStop = new ToolStripMenuItem("停止全部服务");
            itemStop.Click += async (s, e) => await StopAllAsync();
            _trayMenu.Items.Add(itemStop);

            _trayMenu.Items.Add(new ToolStripSeparator());
            var itemExit = new ToolStripMenuItem("退出");
            itemExit.Click += (s, e) => ExitApp();
            _trayMenu.Items.Add(itemExit);

            _trayIcon = new NotifyIcon();
            _trayIcon.Text    = "DeepSeek TUI 服务管理";
            _trayIcon.Icon    = CreateTrayIcon();
            _trayIcon.ContextMenuStrip = _trayMenu;
            _trayIcon.Visible = true;

            // 双击显示主界面；单击右键 WinForms 自动弹菜单
            _trayIcon.DoubleClick     += (s, e) => ShowMainWindow();
            // 兼容：左键单击也显示菜单（某些系统右键不灵）
            _trayIcon.MouseClick      += TrayIcon_MouseClick;
        }

        private void TrayIcon_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                ShowMainWindow();
        }

        private static Icon CreateTrayIcon()
        {
            var bmp = new Bitmap(16, 16);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                g.FillEllipse(new SolidBrush(Color.FromArgb(26, 43, 74)), 1, 1, 14, 14);
                g.DrawEllipse(new Pen(Color.FromArgb(88, 166, 255), 1.5f), 1, 1, 13, 13);
            }
            return Icon.FromHandle(bmp.GetHicon());
        }

        // =========================================================
        // 健康检查
        // =========================================================
        private void InitializeHealthTimer()
        {
            _healthTimer.Interval = HEALTH_INTERVAL;
            // 使用普通方法避免 async void lambda 在 UI 线程吃掉异常
            _healthTimer.Tick += HealthTimer_Tick;
            _healthTimer.Start();
        }

        private void HealthTimer_Tick(object sender, EventArgs e)
        {
            // 在后台线程执行 IO，结果通过 BeginInvoke 回到 UI 线程
            var cwProcess = _codewhaleProcess;
            var brProcess = _bridgeProcess;
            var cwStatus  = _codewhaleStatus;
            var brStatus  = _bridgeStatus;

            System.Threading.ThreadPool.QueueUserWorkItem(_ =>
            {
                // --- CodeWhale 检查 ---
                if (cwProcess != null && !cwProcess.HasExited)
                {
                    bool healthy = false;
                    try
                    {
                        // 同步 HTTP 请求，在后台线程里没问题
                        var req = System.Net.WebRequest.Create(HEALTH_URL);
                        req.Timeout = 2000;
                        using (var resp = req.GetResponse() as System.Net.HttpWebResponse)
                            healthy = resp != null && (int)resp.StatusCode < 400;
                    }
                    catch { }

                    if (healthy && cwStatus != ServiceStatus.Running)
                        SafeInvoke(() => SetStatus(ServiceType.CodeWhale, ServiceStatus.Running));
                }
                else if (cwStatus == ServiceStatus.Running)
                {
                    SafeInvoke(() =>
                    {
                        SetStatus(ServiceType.CodeWhale, ServiceStatus.Stopped);
                        AppendLog("[Warning] CodeWhale 进程意外退出", LogLevel.Warning);
                    });
                }

                // --- Bridge 检查（只检测进程是否存活）---
                if (brProcess != null && !brProcess.HasExited)
                {
                    if (brStatus != ServiceStatus.Running)
                        SafeInvoke(() => SetStatus(ServiceType.Bridge, ServiceStatus.Running));
                }
                else if (brStatus == ServiceStatus.Running)
                {
                    SafeInvoke(() =>
                    {
                        SetStatus(ServiceType.Bridge, ServiceStatus.Stopped);
                        AppendLog("[Warning] Bridge 进程意外退出", LogLevel.Warning);
                    });
                }
            });
        }

        // 线程安全地在 UI 线程执行操作
        private void SafeInvoke(Action action)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try { BeginInvoke(action); }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        // =========================================================
        // 事件绑定
        // =========================================================
        private void WireEvents()
        {
            // 各服务独立的切换按钮
            btnCodeWhale.Click += async (s, e) => await ToggleServiceAsync(ServiceType.CodeWhale);
            btnBridge.Click    += async (s, e) => await ToggleServiceAsync(ServiceType.Bridge);

            // 底部全部控制
            btnStopAll.Click  += async (s, e) => await StopAllAsync();
            btnStartAll.Click += BtnStartAll_Click;
            btnOpenBrowser.Click += (s, e) => OpenBrowser();
            btnClearLog.Click    += (s, e) => ClearLog();

            tabLogs.SelectedIndexChanged += (s, e) => OnTabChanged();
            this.FormClosing += (s, e) => HandleFormClosing(e);

            logBoxCodeWhale.DoubleClick += (s, e) => { logBoxCodeWhale.Clear(); AppendLog("CodeWhale 日志已清空", LogLevel.Info, ServiceType.CodeWhale); };
            logBoxBridge.DoubleClick    += (s, e) => { logBoxBridge.Clear();    AppendLog("Bridge 日志已清空",    LogLevel.Info, ServiceType.Bridge); };
            logBoxSystem.DoubleClick    += (s, e) => { logBoxSystem.Clear();    AppendLog("系统日志已清空",       LogLevel.Info); };
        }

        // =========================================================
        // 服务控制
        // =========================================================
        private async Task StartServiceAsync(ServiceType svc)
        {
            SetStatus(svc, ServiceStatus.Starting);
            AppendLog("正在启动 " + SvcName(svc) + "...", LogLevel.Info, svc);
            try
            {
                if (svc == ServiceType.CodeWhale)
                    _codewhaleProcess = StartProcess(CODEWHALE_EXE, CODEWHALE_ARGS, BASE_DIR, svc);
                else
                    _bridgeProcess = StartNodeProcess(NODE_SCRIPT, BASE_DIR, svc);

                await Task.Delay(500);
                var proc = svc == ServiceType.CodeWhale ? _codewhaleProcess : _bridgeProcess;
                if (proc == null || proc.HasExited)
                {
                    SetStatus(svc, ServiceStatus.Stopped);
                    AppendLog("[Error] " + SvcName(svc) + " 启动失败（进程立即退出）", LogLevel.Error, svc);
                }
                else
                {
                    SetStatus(svc, ServiceStatus.Running);
                    AppendLog("[OK] " + SvcName(svc) + " 已启动 (PID: " + proc.Id + ")", LogLevel.Info, svc);
                }
            }
            catch (Exception ex)
            {
                SetStatus(svc, ServiceStatus.Stopped);
                AppendLog("[Error] " + SvcName(svc) + " 启动异常：" + ex.Message, LogLevel.Error, svc);
            }
        }

        private async Task StopServiceAsync(ServiceType svc)
        {
            AppendLog("正在停止 " + SvcName(svc) + "...", LogLevel.Info, svc);
            var proc = svc == ServiceType.CodeWhale ? _codewhaleProcess : _bridgeProcess;
            try
            {
                if (proc != null && !proc.HasExited)
                {
                    await KillProcessTree(proc.Id);
                }
            }
            catch (Exception ex)
            {
                AppendLog("[Warning] 停止 " + SvcName(svc) + " 时出错：" + ex.Message, LogLevel.Warning, svc);
            }
            finally
            {
                if (svc == ServiceType.CodeWhale) { if (_codewhaleProcess != null) _codewhaleProcess.Dispose(); _codewhaleProcess = null; }
                else                                    { if (_bridgeProcess != null) _bridgeProcess.Dispose();    _bridgeProcess    = null; }
                SetStatus(svc, ServiceStatus.Stopped);
                AppendLog("[Stop] " + SvcName(svc) + " 已停止", LogLevel.Info, svc);
            }
        }

        private async Task StartAllAsync()
        {
            if (_codewhaleStatus == ServiceStatus.Stopped) await StartServiceAsync(ServiceType.CodeWhale);
            if (_bridgeStatus    == ServiceStatus.Stopped) await StartServiceAsync(ServiceType.Bridge);
        }

        private async Task StopAllAsync()
        {
            AppendLog("正在停止全部服务...", LogLevel.Info);
            if (_codewhaleStatus != ServiceStatus.Stopped) await StopServiceAsync(ServiceType.CodeWhale);
            if (_bridgeStatus    != ServiceStatus.Stopped) await StopServiceAsync(ServiceType.Bridge);
            AppendLog("全部服务已停止", LogLevel.Info);
        }

        private async Task ToggleServiceAsync(ServiceType svc)
        {
            var status = svc == ServiceType.CodeWhale ? _codewhaleStatus : _bridgeStatus;
            if (status == ServiceStatus.Running || status == ServiceStatus.Starting)
                await StopServiceAsync(svc);
            else
                await StartServiceAsync(svc);
        }

        // =========================================================
        // 进程辅助
        // =========================================================
        private Process StartProcess(string exe, string args, string workDir, ServiceType svc)
        {
            var psi = new ProcessStartInfo();
            psi.FileName               = exe;
            psi.Arguments              = args;
            psi.WorkingDirectory       = workDir;
            psi.UseShellExecute        = false;
            psi.CreateNoWindow         = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError  = true;
            psi.StandardOutputEncoding = Encoding.UTF8;
            psi.StandardErrorEncoding  = Encoding.UTF8;

            var proc = new Process();
            proc.StartInfo = psi;
            proc.EnableRaisingEvents = true;
            proc.OutputDataReceived += (s, e) => { if (e.Data != null) AppendLog(e.Data, LogLevel.Info,  svc); };
            proc.ErrorDataReceived  += (s, e) => { if (e.Data != null) AppendLog(e.Data, LogLevel.Error, svc); };
            proc.Exited             += (s, e) => AppendLog("[进程退出] " + SvcName(svc), LogLevel.Warning, svc);
            proc.Start();
            proc.BeginOutputReadLine();
            proc.BeginErrorReadLine();
            return proc;
        }

        private Process StartNodeProcess(string script, string workDir, ServiceType svc)
        {
            return StartProcess(FindNodeExe(), script, workDir, svc);
        }

        private static string FindNodeExe()
        {
            string[] candidates = new string[]
            {
                @"D:\nodejs\node.exe",
                @"C:\Program Files\nodejs\node.exe",
                @"C:\Program Files (x86)\nodejs\node.exe",
            };
            foreach (var c in candidates)
                if (System.IO.File.Exists(c)) return c;
            return "node";
        }

        // 停止进程树 —— 后台线程执行，不阻塞 UI
        private static async Task KillProcessTree(int pid)
        {
            await Task.Run(() =>
            {
                try
                {
                    var psi = new ProcessStartInfo();
                    psi.FileName        = "taskkill";
                    psi.Arguments       = "/F /T /PID " + pid;
                    psi.UseShellExecute = false;
                    psi.CreateNoWindow  = true;
                    var p = Process.Start(psi);
                    p.WaitForExit(5000);
                    p.Dispose();
                }
                catch { }
            });
        }

        // 同步版：供 Dispose 时调用，最多等 5 秒
        private static void KillIfRunning(Process proc)
        {
            try
            {
                if (proc != null && !proc.HasExited)
                {
                    var psi = new ProcessStartInfo();
                    psi.FileName        = "taskkill";
                    psi.Arguments       = "/F /T /PID " + proc.Id;
                    psi.UseShellExecute = false;
                    psi.CreateNoWindow  = true;
                    var p = Process.Start(psi);
                    p.WaitForExit(5000);
                    p.Dispose();
                }
            }
            catch { }
        }

        // =========================================================
        // UI 更新
        // =========================================================
        private void SetStatus(ServiceType svc, ServiceStatus status)
        {
            if (svc == ServiceType.CodeWhale) _codewhaleStatus = status;
            else                                  _bridgeStatus    = status;
            if (InvokeRequired) { BeginInvoke(new Action(UpdateAllUI)); return; }
            UpdateAllUI();
        }

        private void UpdateAllUI()
        {
            UpdateServiceRow(ServiceType.CodeWhale, _codewhaleStatus,
                dotCodeWhale, lblCodeWhaleStatus, lblCWIcon, btnCodeWhale);
            UpdateServiceRow(ServiceType.Bridge, _bridgeStatus,
                dotBridge, lblBridgeStatus, lblBRIcon, btnBridge);
            UpdateGlobalStatus();
            UpdateTrayTooltip();
        }

        private static void UpdateServiceRow(ServiceType svc, ServiceStatus status,
            Panel dot, Label lbl, Label icon, Button btn)
        {
            Color dotColor;
            string statusText, btnText;
            Color btnBack, btnFore;

            switch (status)
            {
                case ServiceStatus.Running:
                    dotColor   = Color.FromArgb(76, 175, 80);   // 绿色
                    statusText = "运行中";
                    btnText    = "停止 " + (svc == ServiceType.CodeWhale ? "CW" : "BR");
                    btnBack    = Color.FromArgb(254, 233, 231);
                    btnFore    = Color.FromArgb(177, 62, 50);
                    break;
                case ServiceStatus.Starting:
                    dotColor   = Color.FromArgb(255, 193, 7);   // 黄色
                    statusText = "启动中...";
                    btnText    = "...";
                    btnBack    = SystemColors.Control;
                    btnFore    = SystemColors.ControlText;
                    break;
                default:
                    dotColor   = Color.FromArgb(244, 67, 54);    // 红色
                    statusText = "停止";
                    btnText    = "启动 " + (svc == ServiceType.CodeWhale ? "CW" : "BR");
                    btnBack    = Color.FromArgb(26, 43, 74);
                    btnFore    = Color.White;
                    break;
            }

            dot.BackColor  = dotColor;
            icon.BackColor = dotColor;
            icon.ForeColor = Color.White;
            lbl.Text       = statusText;
            btn.Text       = btnText;
            btn.Enabled    = status != ServiceStatus.Starting;
            btn.BackColor  = btnBack;
            btn.ForeColor  = btnFore;
        }

        private void UpdateGlobalStatus()
        {
            bool allRunning = _codewhaleStatus == ServiceStatus.Running
                           && _bridgeStatus    == ServiceStatus.Running;
            bool anyRunning = _codewhaleStatus == ServiceStatus.Running
                           || _bridgeStatus    == ServiceStatus.Running;

            if (allRunning)
            {
                dotGlobal.BackColor = Color.FromArgb(76, 175, 80);
                lblGlobalStatus.Text = "所有服务运行中";
            }
            else if (anyRunning)
            {
                dotGlobal.BackColor = Color.FromArgb(255, 193, 7);
                lblGlobalStatus.Text = "部分服务运行中";
            }
            else
            {
                dotGlobal.BackColor = Color.FromArgb(244, 67, 54);
                lblGlobalStatus.Text = "全部停止";
            }
        }

        private void UpdateTrayTooltip()
        {
            string cw = _codewhaleStatus == ServiceStatus.Running ? "运行" : "停止";
            string br = _bridgeStatus    == ServiceStatus.Running ? "运行" : "停止";
            // NotifyIcon.Text 最大 63 个字符，超出会抛异常
            string tip = "DeepSeek TUI  CW:" + cw + " BR:" + br;
            if (tip.Length > 63) tip = tip.Substring(0, 63);
            _trayIcon.Text = tip;
        }

        private void OnTabChanged()
        {
            RichTextBox box;
            switch (tabLogs.SelectedIndex)
            {
                case 1:  box = logBoxCodeWhale; break;
                case 2:  box = logBoxBridge;    break;
                default: box = logBoxSystem;    break;
            }
            box.SelectionStart = box.Text.Length;
            box.ScrollToCaret();
        }

        // =========================================================
        // 日志
        // =========================================================
        private enum LogLevel { Info, Warning, Error }

        // 日志缓冲：后台线程写入，定时器批量刷新到 UI
        private readonly System.Collections.Concurrent.ConcurrentQueue<string> _logQueue = new System.Collections.Concurrent.ConcurrentQueue<string>();
        private readonly System.Windows.Forms.Timer _logFlushTimer = new System.Windows.Forms.Timer();
        private int _logSeq = 0; // 用于丢弃过时的日志，防止 UI 被冲垮

        // 暂停/恢复 RichTextBox 重绘，避免批量写入时频繁刷新
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        private const int WM_SETREDRAW = 0x000B;

        private static void SuspendDrawing(Control ctrl)
        {
            SendMessage(ctrl.Handle, WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);
        }
        private static void ResumeDrawing(Control ctrl)
        {
            SendMessage(ctrl.Handle, WM_SETREDRAW, new IntPtr(1), IntPtr.Zero);
            ctrl.Invalidate(true);
        }

        // 日志条目：供批量写入时传递
        private struct LogEntry
        {
            public string Line;
            public Color  Col;
            public LogEntry(string line, Color col) { Line = line; Col = col; }
        }

        private void AppendLog(string message, LogLevel level = LogLevel.Info, ServiceType? svc = null)
        {
            if (IsDisposed) return;

            string time  = DateTime.Now.ToString("HH:mm:ss");
            string line  = "[" + time + "] " + message;
            string entry = (++_logSeq).ToString("D6") + "|" + line + "|" + level.ToString() + "|" + (svc?.ToString() ?? "");

            _logQueue.Enqueue(entry);

            // 后台线程只入队，不碰 UI；UI 线程直接触发一次刷新
            if (!InvokeRequired) FlushLogs();
        }

        // 由 _logFlushTimer 定时调用，确保在 UI 线程执行
        private void FlushLogs()
        {
            if (IsDisposed) return;
            string entry;
            // 一次最多处理 50 条，防止 UI 被冲垮
            int drained = 0;
            // 收集本批次要写入的条目，按目标 box 分组批量写
            var sysLines = new System.Collections.Generic.List<LogEntry>();
            var cwLines  = new System.Collections.Generic.List<LogEntry>();
            var brLines  = new System.Collections.Generic.List<LogEntry>();

            while (drained < 50 && _logQueue.TryDequeue(out entry))
            {
                drained++;
                // 格式：seq|line|level|svc
                // line 本身可能含 '|'，因此不能用 Split 固定分段
                // 改用：seq 在第一段，level 在倒数第二段，svc 在最后一段
                string[] parts = entry.Split('|');
                if (parts.Length < 4) continue;

                string line;
                string levelStr;
                string svcStr;

                // 最后两段固定是 level|svc
                levelStr = parts[parts.Length - 2];
                svcStr   = parts[parts.Length - 1];
                // 中间所有段拼接起来才是完整 line
                line = string.Join("|", parts, 1, parts.Length - 3) + Environment.NewLine;

                LogLevel level = (LogLevel)Enum.Parse(typeof(LogLevel), levelStr);
                ServiceType? svc = string.IsNullOrEmpty(svcStr) ? (ServiceType?)null : (ServiceType)Enum.Parse(typeof(ServiceType), svcStr);
                Color color;
                switch (level)
                {
                    case LogLevel.Error:   color = Color.FromArgb(248, 81, 73);  break;
                    case LogLevel.Warning: color = Color.FromArgb(200, 120, 20); break;
                    default:               color = Color.FromArgb(30, 47, 74);   break;
                }
                sysLines.Add(new LogEntry(line, color));
                if      (svc == ServiceType.CodeWhale) cwLines.Add(new LogEntry(line, color));
                else if (svc == ServiceType.Bridge)    brLines.Add(new LogEntry(line, color));
            }

            if (drained == 0) return;

            // 批量写入，暂停重绘以减少 UI 抖动
            BatchAppendToRichBox(logBoxSystem,    sysLines);
            BatchAppendToRichBox(logBoxCodeWhale, cwLines);
            BatchAppendToRichBox(logBoxBridge,    brLines);
        }

        // 批量将多行写入 RichTextBox，暂停重绘后再统一滚动到末尾
        private static void BatchAppendToRichBox(RichTextBox box,
            System.Collections.Generic.List<LogEntry> items)
        {
            if (items.Count == 0) return;

            SuspendDrawing(box);
            try
            {
                foreach (var e in items)
                {
                    box.SelectionStart  = box.Text.Length;
                    box.SelectionLength = 0;
                    box.SelectionColor  = e.Col;
                    box.AppendText(e.Line);
                }

                // 超出 LOG_MAX_LINES 时，一次性删除头部多余行
                TrimOldLines(box);

                // 滚动到最新行
                box.SelectionStart = box.Text.Length;
                box.ScrollToCaret();
            }
            finally
            {
                ResumeDrawing(box);
            }
        }

        // 若行数超出上限，一次性删除开头多余行（减少 DOM 操作次数）
        private static void TrimOldLines(RichTextBox box)
        {
            var lines = box.Lines;
            if (lines.Length <= LOG_MAX_LINES) return;

            int removeCount = lines.Length - LOG_MAX_LINES;
            // 计算要删除的字符数：前 removeCount 行的字符 + 换行符
            int charCount = 0;
            for (int i = 0; i < removeCount; i++)
                charCount += lines[i].Length + 1; // +1 for '\n'

            box.Select(0, charCount);
            box.SelectedText = "";
        }

        private void ClearLog()
        {
            logBoxSystem.Clear();
            logBoxCodeWhale.Clear();
            logBoxBridge.Clear();
            AppendLog("所有日志已清空", LogLevel.Info);
        }

        // =========================================================
        // 浏览器
        // =========================================================
        private void OpenBrowser()
        {
            try
            {
                Process.Start(new ProcessStartInfo()
                {
                    FileName        = INDEX_HTML_URL,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                AppendLog("[Warning] 无法打开浏览器：" + ex.Message, LogLevel.Warning);
            }
        }

        // =========================================================
        // 最小化到托盘
        // =========================================================
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (WindowState == FormWindowState.Minimized)
                HideToTray();
        }

        private void HandleFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                HideToTray();
            }
            else
            {
                _healthTimer.Stop();
                _logFlushTimer.Stop();
                KillIfRunning(_codewhaleProcess);
                KillIfRunning(_bridgeProcess);
            }
        }

        private void HideToTray()
        {
            Hide();
            _trayIcon.ShowBalloonTip(2000, "DeepSeek TUI 服务管理",
                "程序已最小化到托盘，双击图标可重新打开。", ToolTipIcon.Info);
        }

        private void ShowMainWindow()
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        }

        private async void ExitApp()
        {
            _healthTimer.Stop();
            _logFlushTimer.Stop();
            _trayIcon.Visible = false;

            bool anyRunning = _codewhaleStatus == ServiceStatus.Running
                               || _bridgeStatus    == ServiceStatus.Running;
            if (anyRunning)
            {
                var result = MessageBox.Show(
                    "当前有服务正在运行，退出前是否停止所有服务？",
                    "退出确认", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (result == DialogResult.Cancel) { _trayIcon.Visible = true; _healthTimer.Start(); _logFlushTimer.Start(); return; }
                if (result == DialogResult.Yes)
                {
                    // 后台线程执行 Kill，不阻塞 UI
                    await Task.Run(() =>
                    {
                        if (_codewhaleProcess != null && !_codewhaleProcess.HasExited)
                            KillIfRunning(_codewhaleProcess);
                        if (_bridgeProcess != null && !_bridgeProcess.HasExited)
                            KillIfRunning(_bridgeProcess);
                    });
                }
            }
            Application.Exit();
        }

        private static string SvcName(ServiceType t)
        {
            return t == ServiceType.CodeWhale ? "CodeWhale" : "Bridge";
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_logFlushTimer != null) { _logFlushTimer.Stop(); _logFlushTimer.Dispose(); }
                if (_healthTimer != null)    _healthTimer.Dispose();
                if (_trayIcon != null)    _trayIcon.Dispose();
                if (_trayMenu != null)   _trayMenu.Dispose();
                KillIfRunning(_codewhaleProcess);
                KillIfRunning(_bridgeProcess);
                if (_codewhaleProcess != null) _codewhaleProcess.Dispose();
                if (_bridgeProcess != null)    _bridgeProcess.Dispose();
                if (components != null) components.Dispose();
            }
            base.Dispose(disposing);
        }

    }
}
