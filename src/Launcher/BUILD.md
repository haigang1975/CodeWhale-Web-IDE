# DeepSeek TUI 服务启动器 · 构建说明

## 项目结构

```
DeepSeekTUI_Launcher/
├── DeepSeekTUI_Launcher.sln      # Visual Studio 解决方案
├── DeepSeekTUI_Launcher.csproj   # 项目文件（.NET 8 WinForms）
├── Program.cs                    # 程序入口
├── MainForm.cs                   # 主窗体逻辑（服务控制、日志、托盘）
├── MainForm.Designer.cs          # 窗体布局（自动生成风格，手写）
├── app.ico                       # 应用图标
├── gen_icon.py                   # 图标生成脚本（已执行，可忽略）
└── BUILD.md                      # 本文件
```

---

## 方式一：用 Visual Studio 打开（推荐）

1. 打开 **Visual Studio 2022**（Community 版免费）
2. 菜单 → **文件 → 打开 → 项目/解决方案**
3. 选择 `DeepSeekTUI_Launcher.sln`
4. 按 `F5` 运行，或 `Ctrl+Shift+B` 生成

> 若提示目标框架未安装：菜单 → 工具 → 获取工具和功能 → .NET 桌面开发 → 勾选".NET 8.0 运行时"

---

## 方式二：命令行构建（需 .NET 8 SDK）

1. 安装 .NET 8 SDK：https://dotnet.microsoft.com/download/dotnet/8.0
2. 在本目录打开命令提示符：

```bash
# 调试版（含 .pdb）
dotnet build -c Debug

# 发布版（单文件，约 30MB）
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish/
```

生成文件在 `publish/DeepSeekTUI_Launcher.exe`

---

## 功能说明

| 功能 | 说明 |
|------|------|
| 启动/停止 CodeWhale | 调用 `codewhale.exe serve --http --auth-token ...`，无控制台窗口 |
| 启动/停止 Bridge | 调用 `node bridge.js`，无控制台窗口 |
| 实时日志 | 分 3 个 Tab：系统总日志、CodeWhale 日志、Bridge 日志 |
| 健康检查 | 每 5 秒轮询 `http://localhost:8080/api/health`，自动检测进程退出 |
| 最小化到托盘 | 点 × 或最小化 → 收到系统托盘，双击恢复 |
| 托盘右键菜单 | 显示主界面 / 启动全部 / 停止全部 / 退出 |
| 打开浏览器 | 点击"🌐 打开界面"打开 `http://localhost:3000`（Bridge/index.html） |
| 双击清空日志 | 在日志区域双击，清空当前 Tab 的日志 |
| 退出确认 | 若服务运行中，退出前询问是否停止服务 |

---

## 路径配置

所有路径在 `MainForm.cs` 顶部常量区，按需修改：

```csharp
private const string BASE_DIR      = @"C:\Users\haigang\Desktop\DeepSeek TUI";
private const string CODEWHALE_EXE = @"C:\Users\haigang\Desktop\DeepSeek TUI\codewhale-windows-x64-portable\codewhale.exe";
private const string CODEWHALE_ARGS = @"serve --http --auth-token dst_...";
private const string NODE_SCRIPT   = @"bridge.js";
private const string INDEX_HTML_URL = "http://localhost:3000";
private const string HEALTH_URL    = "http://localhost:8080/api/health";
```

---

## 注意事项

- 进程以"无窗口"模式启动（`CreateNoWindow = true`），bat 文件中的命令直接执行，不显示黑窗口
- 停止服务时使用 `taskkill /F /T /PID xxx` 杀死整个进程树，确保子进程一并退出
- `index.html` 的 WebSocket/SSE 监控逻辑完全不变，Bridge 仍在后台提供 HTTP 服务
