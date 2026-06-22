using System;
using System.Drawing;
using System.Windows.Forms;

namespace DeepSeekTUI_Launcher
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        // Header
        private Panel  panelHeader      = null;
        private Label  lblTitle         = null;
        private Label  lblSubtitle      = null;
        private Panel  dotGlobal        = null;
        private Label  lblGlobalStatus  = null;

        // CodeWhale service row
        private Panel  panelCodeWhale        = null;
        private Panel  dotCodeWhale          = null;
        private Label  lblCodeWhaleStatus    = null;
        private Button btnCodeWhale          = null;

        // Bridge service row
        private Panel  panelBridge       = null;
        private Panel  dotBridge         = null;
        private Label  lblBridgeStatus   = null;
        private Button btnBridge         = null;

        // Log tabs
        private TabControl tabLogs          = null;
        private TabPage    tabSystem        = null;
        private TabPage    tabCodeWhale     = null;
        private TabPage    tabBridgeLogs    = null;
        private RichTextBox logBoxSystem    = null;
        private RichTextBox logBoxCodeWhale = null;
        private RichTextBox logBoxBridge    = null;

        // Footer
        private Panel  panelFooter       = null;
        private Button btnStartAll       = null;
        private Button btnStopAll        = null;
        private Button btnOpenBrowser    = null;
        private Button btnClearLog       = null;
        private Label  lblHint           = null;

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.dotGlobal = new System.Windows.Forms.Panel();
            this.lblGlobalStatus = new System.Windows.Forms.Label();
            this.panelServices = new System.Windows.Forms.Panel();
            this.panelCodeWhale = new System.Windows.Forms.Panel();
            this.lblCWIcon = new System.Windows.Forms.Label();
            this.lblCWName = new System.Windows.Forms.Label();
            this.lblCWPath = new System.Windows.Forms.Label();
            this.dotCodeWhale = new System.Windows.Forms.Panel();
            this.lblCodeWhaleStatus = new System.Windows.Forms.Label();
            this.btnCodeWhale = new System.Windows.Forms.Button();
            this.panelBridge = new System.Windows.Forms.Panel();
            this.lblBRIcon = new System.Windows.Forms.Label();
            this.lblBRName = new System.Windows.Forms.Label();
            this.lblBRPath = new System.Windows.Forms.Label();
            this.dotBridge = new System.Windows.Forms.Panel();
            this.lblBridgeStatus = new System.Windows.Forms.Label();
            this.btnBridge = new System.Windows.Forms.Button();
            this.tabLogs = new System.Windows.Forms.TabControl();
            this.tabSystem = new System.Windows.Forms.TabPage();
            this.logBoxSystem = new System.Windows.Forms.RichTextBox();
            this.tabCodeWhale = new System.Windows.Forms.TabPage();
            this.logBoxCodeWhale = new System.Windows.Forms.RichTextBox();
            this.tabBridgeLogs = new System.Windows.Forms.TabPage();
            this.logBoxBridge = new System.Windows.Forms.RichTextBox();
            this.panelLogContainer = new System.Windows.Forms.Panel();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.btnStartAll = new System.Windows.Forms.Button();
            this.btnStopAll = new System.Windows.Forms.Button();
            this.btnOpenBrowser = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelServices.SuspendLayout();
            this.panelCodeWhale.SuspendLayout();
            this.panelBridge.SuspendLayout();
            this.tabLogs.SuspendLayout();
            this.tabSystem.SuspendLayout();
            this.tabCodeWhale.SuspendLayout();
            this.tabBridgeLogs.SuspendLayout();
            this.panelLogContainer.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.lblSubtitle);
            this.panelHeader.Controls.Add(this.dotGlobal);
            this.panelHeader.Controls.Add(this.lblGlobalStatus);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.panelHeader.Size = new System.Drawing.Size(960, 64);
            this.panelHeader.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(26)))), ((int)(((byte)(51)))));
            this.lblTitle.Location = new System.Drawing.Point(18, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(109, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "服务控制";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            this.lblSubtitle.Location = new System.Drawing.Point(145, 22);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(112, 15);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "codewhale + bridge";
            // 
            // dotGlobal
            // 
            this.dotGlobal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dotGlobal.BackColor = System.Drawing.Color.LightGray;
            this.dotGlobal.Location = new System.Drawing.Point(730, 27);
            this.dotGlobal.Name = "dotGlobal";
            this.dotGlobal.Size = new System.Drawing.Size(12, 12);
            this.dotGlobal.TabIndex = 2;
            // 
            // lblGlobalStatus
            // 
            this.lblGlobalStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblGlobalStatus.AutoSize = true;
            this.lblGlobalStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGlobalStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(42)))), ((int)(((byte)(68)))));
            this.lblGlobalStatus.Location = new System.Drawing.Point(752, 23);
            this.lblGlobalStatus.Name = "lblGlobalStatus";
            this.lblGlobalStatus.Size = new System.Drawing.Size(59, 17);
            this.lblGlobalStatus.TabIndex = 3;
            this.lblGlobalStatus.Text = "待启动";
            // 
            // panelServices
            // 
            this.panelServices.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelServices.Controls.Add(this.panelCodeWhale);
            this.panelServices.Controls.Add(this.panelBridge);
            this.panelServices.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelServices.Location = new System.Drawing.Point(0, 64);
            this.panelServices.Name = "panelServices";
            this.panelServices.Padding = new System.Windows.Forms.Padding(16, 12, 16, 0);
            this.panelServices.Size = new System.Drawing.Size(960, 180);
            this.panelServices.TabIndex = 1;
            // 
            // panelCodeWhale
            // 
            this.panelCodeWhale.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelCodeWhale.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.panelCodeWhale.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCodeWhale.Controls.Add(this.lblCWIcon);
            this.panelCodeWhale.Controls.Add(this.lblCWName);
            this.panelCodeWhale.Controls.Add(this.lblCWPath);
            this.panelCodeWhale.Controls.Add(this.dotCodeWhale);
            this.panelCodeWhale.Controls.Add(this.lblCodeWhaleStatus);
            this.panelCodeWhale.Controls.Add(this.btnCodeWhale);
            this.panelCodeWhale.Location = new System.Drawing.Point(16, 10);
            this.panelCodeWhale.Name = "panelCodeWhale";
            this.panelCodeWhale.Size = new System.Drawing.Size(928, 68);
            this.panelCodeWhale.TabIndex = 0;
            // 
            // lblCWIcon
            // 
            this.lblCWIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(234)))), ((int)(((byte)(242)))));
            this.lblCWIcon.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblCWIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(43)))), ((int)(((byte)(74)))));
            this.lblCWIcon.Location = new System.Drawing.Point(10, 10);
            this.lblCWIcon.Name = "lblCWIcon";
            this.lblCWIcon.Size = new System.Drawing.Size(46, 46);
            this.lblCWIcon.TabIndex = 0;
            this.lblCWIcon.Text = "CW";
            this.lblCWIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCWName
            // 
            this.lblCWName.AutoSize = true;
            this.lblCWName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCWName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblCWName.Location = new System.Drawing.Point(66, 10);
            this.lblCWName.Name = "lblCWName";
            this.lblCWName.Size = new System.Drawing.Size(88, 20);
            this.lblCWName.TabIndex = 1;
            this.lblCWName.Text = "CodeWhale";
            // 
            // lblCWPath
            // 
            this.lblCWPath.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(248)))));
            this.lblCWPath.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.lblCWPath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(111)))), ((int)(((byte)(139)))));
            this.lblCWPath.Location = new System.Drawing.Point(66, 34);
            this.lblCWPath.Name = "lblCWPath";
            this.lblCWPath.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.lblCWPath.Size = new System.Drawing.Size(240, 18);
            this.lblCWPath.TabIndex = 2;
            this.lblCWPath.Text = "codewhale.exe serve --http";
            this.lblCWPath.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dotCodeWhale
            // 
            this.dotCodeWhale.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dotCodeWhale.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.dotCodeWhale.Location = new System.Drawing.Point(700, 22);
            this.dotCodeWhale.Name = "dotCodeWhale";
            this.dotCodeWhale.Size = new System.Drawing.Size(12, 12);
            this.dotCodeWhale.TabIndex = 3;
            // 
            // lblCodeWhaleStatus
            // 
            this.lblCodeWhaleStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCodeWhaleStatus.AutoSize = true;
            this.lblCodeWhaleStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCodeWhaleStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(42)))), ((int)(((byte)(68)))));
            this.lblCodeWhaleStatus.Location = new System.Drawing.Point(720, 18);
            this.lblCodeWhaleStatus.Name = "lblCodeWhaleStatus";
            this.lblCodeWhaleStatus.Size = new System.Drawing.Size(42, 17);
            this.lblCodeWhaleStatus.TabIndex = 4;
            this.lblCodeWhaleStatus.Text = "停止";
            // 
            // btnCodeWhale
            // 
            this.btnCodeWhale.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCodeWhale.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(43)))), ((int)(((byte)(74)))));
            this.btnCodeWhale.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCodeWhale.FlatAppearance.BorderSize = 0;
            this.btnCodeWhale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCodeWhale.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCodeWhale.ForeColor = System.Drawing.Color.White;
            this.btnCodeWhale.Location = new System.Drawing.Point(789, 12);
            this.btnCodeWhale.Name = "btnCodeWhale";
            this.btnCodeWhale.Size = new System.Drawing.Size(100, 30);
            this.btnCodeWhale.TabIndex = 6;
            this.btnCodeWhale.Text = "启动 CW";
            this.btnCodeWhale.UseVisualStyleBackColor = false;
            // 
            // panelBridge
            // 
            this.panelBridge.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelBridge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.panelBridge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelBridge.Controls.Add(this.lblBRIcon);
            this.panelBridge.Controls.Add(this.lblBRName);
            this.panelBridge.Controls.Add(this.lblBRPath);
            this.panelBridge.Controls.Add(this.dotBridge);
            this.panelBridge.Controls.Add(this.lblBridgeStatus);
            this.panelBridge.Controls.Add(this.btnBridge);
            this.panelBridge.Location = new System.Drawing.Point(16, 88);
            this.panelBridge.Name = "panelBridge";
            this.panelBridge.Size = new System.Drawing.Size(928, 68);
            this.panelBridge.TabIndex = 1;
            // 
            // lblBRIcon
            // 
            this.lblBRIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(234)))), ((int)(((byte)(242)))));
            this.lblBRIcon.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBRIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(43)))), ((int)(((byte)(74)))));
            this.lblBRIcon.Location = new System.Drawing.Point(10, 10);
            this.lblBRIcon.Name = "lblBRIcon";
            this.lblBRIcon.Size = new System.Drawing.Size(46, 46);
            this.lblBRIcon.TabIndex = 0;
            this.lblBRIcon.Text = "BR";
            this.lblBRIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBRName
            // 
            this.lblBRName.AutoSize = true;
            this.lblBRName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBRName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblBRName.Location = new System.Drawing.Point(66, 10);
            this.lblBRName.Name = "lblBRName";
            this.lblBRName.Size = new System.Drawing.Size(55, 20);
            this.lblBRName.TabIndex = 1;
            this.lblBRName.Text = "Bridge";
            // 
            // lblBRPath
            // 
            this.lblBRPath.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(248)))));
            this.lblBRPath.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.lblBRPath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(111)))), ((int)(((byte)(139)))));
            this.lblBRPath.Location = new System.Drawing.Point(66, 34);
            this.lblBRPath.Name = "lblBRPath";
            this.lblBRPath.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.lblBRPath.Size = new System.Drawing.Size(240, 18);
            this.lblBRPath.TabIndex = 2;
            this.lblBRPath.Text = "node bridge.js";
            this.lblBRPath.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dotBridge
            // 
            this.dotBridge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dotBridge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.dotBridge.Location = new System.Drawing.Point(700, 22);
            this.dotBridge.Name = "dotBridge";
            this.dotBridge.Size = new System.Drawing.Size(12, 12);
            this.dotBridge.TabIndex = 3;
            // 
            // lblBridgeStatus
            // 
            this.lblBridgeStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBridgeStatus.AutoSize = true;
            this.lblBridgeStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBridgeStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(42)))), ((int)(((byte)(68)))));
            this.lblBridgeStatus.Location = new System.Drawing.Point(720, 18);
            this.lblBridgeStatus.Name = "lblBridgeStatus";
            this.lblBridgeStatus.Size = new System.Drawing.Size(42, 17);
            this.lblBridgeStatus.TabIndex = 4;
            this.lblBridgeStatus.Text = "停止";
            // 
            // btnBridge
            // 
            this.btnBridge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBridge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(43)))), ((int)(((byte)(74)))));
            this.btnBridge.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBridge.FlatAppearance.BorderSize = 0;
            this.btnBridge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBridge.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBridge.ForeColor = System.Drawing.Color.White;
            this.btnBridge.Location = new System.Drawing.Point(789, 12);
            this.btnBridge.Name = "btnBridge";
            this.btnBridge.Size = new System.Drawing.Size(100, 30);
            this.btnBridge.TabIndex = 6;
            this.btnBridge.Text = "启动 BR";
            this.btnBridge.UseVisualStyleBackColor = false;
            // 
            // tabLogs
            // 
            this.tabLogs.Controls.Add(this.tabSystem);
            this.tabLogs.Controls.Add(this.tabCodeWhale);
            this.tabLogs.Controls.Add(this.tabBridgeLogs);
            this.tabLogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabLogs.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabLogs.Location = new System.Drawing.Point(16, 8);
            this.tabLogs.Name = "tabLogs";
            this.tabLogs.SelectedIndex = 0;
            this.tabLogs.Size = new System.Drawing.Size(928, 309);
            this.tabLogs.TabIndex = 0;
            // 
            // tabSystem
            // 
            this.tabSystem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.tabSystem.Controls.Add(this.logBoxSystem);
            this.tabSystem.Location = new System.Drawing.Point(4, 24);
            this.tabSystem.Name = "tabSystem";
            this.tabSystem.Size = new System.Drawing.Size(920, 281);
            this.tabSystem.TabIndex = 0;
            this.tabSystem.Text = "系统日志";
            // 
            // logBoxSystem
            // 
            this.logBoxSystem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.logBoxSystem.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.logBoxSystem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logBoxSystem.Font = new System.Drawing.Font("Consolas", 9F);
            this.logBoxSystem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(47)))), ((int)(((byte)(74)))));
            this.logBoxSystem.Location = new System.Drawing.Point(0, 0);
            this.logBoxSystem.Name = "logBoxSystem";
            this.logBoxSystem.ReadOnly = true;
            this.logBoxSystem.Size = new System.Drawing.Size(920, 281);
            this.logBoxSystem.TabIndex = 0;
            this.logBoxSystem.Text = "";
            this.logBoxSystem.WordWrap = false;
            // 
            // tabCodeWhale
            // 
            this.tabCodeWhale.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.tabCodeWhale.Controls.Add(this.logBoxCodeWhale);
            this.tabCodeWhale.Location = new System.Drawing.Point(4, 24);
            this.tabCodeWhale.Name = "tabCodeWhale";
            this.tabCodeWhale.Size = new System.Drawing.Size(920, 281);
            this.tabCodeWhale.TabIndex = 1;
            this.tabCodeWhale.Text = "CodeWhale";
            // 
            // logBoxCodeWhale
            // 
            this.logBoxCodeWhale.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.logBoxCodeWhale.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.logBoxCodeWhale.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logBoxCodeWhale.Font = new System.Drawing.Font("Consolas", 9F);
            this.logBoxCodeWhale.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(47)))), ((int)(((byte)(74)))));
            this.logBoxCodeWhale.Location = new System.Drawing.Point(0, 0);
            this.logBoxCodeWhale.Name = "logBoxCodeWhale";
            this.logBoxCodeWhale.ReadOnly = true;
            this.logBoxCodeWhale.Size = new System.Drawing.Size(920, 281);
            this.logBoxCodeWhale.TabIndex = 0;
            this.logBoxCodeWhale.Text = "";
            this.logBoxCodeWhale.WordWrap = false;
            // 
            // tabBridgeLogs
            // 
            this.tabBridgeLogs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.tabBridgeLogs.Controls.Add(this.logBoxBridge);
            this.tabBridgeLogs.Location = new System.Drawing.Point(4, 24);
            this.tabBridgeLogs.Name = "tabBridgeLogs";
            this.tabBridgeLogs.Size = new System.Drawing.Size(920, 281);
            this.tabBridgeLogs.TabIndex = 2;
            this.tabBridgeLogs.Text = "Bridge";
            // 
            // logBoxBridge
            // 
            this.logBoxBridge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.logBoxBridge.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.logBoxBridge.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logBoxBridge.Font = new System.Drawing.Font("Consolas", 9F);
            this.logBoxBridge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(47)))), ((int)(((byte)(74)))));
            this.logBoxBridge.Location = new System.Drawing.Point(0, 0);
            this.logBoxBridge.Name = "logBoxBridge";
            this.logBoxBridge.ReadOnly = true;
            this.logBoxBridge.Size = new System.Drawing.Size(920, 281);
            this.logBoxBridge.TabIndex = 0;
            this.logBoxBridge.Text = "";
            this.logBoxBridge.WordWrap = false;
            // 
            // panelLogContainer
            // 
            this.panelLogContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelLogContainer.Controls.Add(this.tabLogs);
            this.panelLogContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLogContainer.Location = new System.Drawing.Point(0, 244);
            this.panelLogContainer.Name = "panelLogContainer";
            this.panelLogContainer.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
            this.panelLogContainer.Size = new System.Drawing.Size(960, 325);
            this.panelLogContainer.TabIndex = 0;
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.White;
            this.panelFooter.Controls.Add(this.btnStartAll);
            this.panelFooter.Controls.Add(this.btnStopAll);
            this.panelFooter.Controls.Add(this.btnOpenBrowser);
            this.panelFooter.Controls.Add(this.lblHint);
            this.panelFooter.Controls.Add(this.btnClearLog);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 569);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            this.panelFooter.Size = new System.Drawing.Size(960, 52);
            this.panelFooter.TabIndex = 3;
            // 
            // btnStartAll
            // 
            this.btnStartAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(43)))), ((int)(((byte)(74)))));
            this.btnStartAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStartAll.FlatAppearance.BorderSize = 0;
            this.btnStartAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartAll.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnStartAll.ForeColor = System.Drawing.Color.White;
            this.btnStartAll.Location = new System.Drawing.Point(14, 12);
            this.btnStartAll.Name = "btnStartAll";
            this.btnStartAll.Size = new System.Drawing.Size(104, 28);
            this.btnStartAll.TabIndex = 0;
            this.btnStartAll.Text = "全部启动";
            this.btnStartAll.UseVisualStyleBackColor = false;
            // 
            // btnStopAll
            // 
            this.btnStopAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.btnStopAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStopAll.FlatAppearance.BorderSize = 0;
            this.btnStopAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStopAll.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnStopAll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(42)))), ((int)(((byte)(68)))));
            this.btnStopAll.Location = new System.Drawing.Point(126, 12);
            this.btnStopAll.Name = "btnStopAll";
            this.btnStopAll.Size = new System.Drawing.Size(104, 28);
            this.btnStopAll.TabIndex = 1;
            this.btnStopAll.Text = "全部停止";
            this.btnStopAll.UseVisualStyleBackColor = false;
            // 
            // btnOpenBrowser
            // 
            this.btnOpenBrowser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(243)))), ((int)(((byte)(233)))));
            this.btnOpenBrowser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOpenBrowser.FlatAppearance.BorderSize = 0;
            this.btnOpenBrowser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenBrowser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnOpenBrowser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(110)))), ((int)(((byte)(63)))));
            this.btnOpenBrowser.Location = new System.Drawing.Point(238, 12);
            this.btnOpenBrowser.Name = "btnOpenBrowser";
            this.btnOpenBrowser.Size = new System.Drawing.Size(110, 28);
            this.btnOpenBrowser.TabIndex = 2;
            this.btnOpenBrowser.Text = "打开界面";
            this.btnOpenBrowser.UseVisualStyleBackColor = false;
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(116)))), ((int)(((byte)(136)))), ((int)(((byte)(168)))));
            this.lblHint.Location = new System.Drawing.Point(368, 19);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(270, 15);
            this.lblHint.TabIndex = 3;
            this.lblHint.Text = "绿=运行中  红=停止  黄=未知  双击日志可清空";
            // 
            // btnClearLog
            // 
            this.btnClearLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.btnClearLog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearLog.FlatAppearance.BorderSize = 0;
            this.btnClearLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearLog.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClearLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(108)))), ((int)(((byte)(136)))));
            this.btnClearLog.Location = new System.Drawing.Point(840, 12);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(104, 28);
            this.btnClearLog.TabIndex = 4;
            this.btnClearLog.Text = "清空日志";
            this.btnClearLog.UseVisualStyleBackColor = false;
            // 
            // MainForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(960, 621);
            this.Controls.Add(this.panelLogContainer);
            this.Controls.Add(this.panelServices);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(640, 540);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "服务控制 - codewhale + bridge";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelServices.ResumeLayout(false);
            this.panelCodeWhale.ResumeLayout(false);
            this.panelCodeWhale.PerformLayout();
            this.panelBridge.ResumeLayout(false);
            this.panelBridge.PerformLayout();
            this.tabLogs.ResumeLayout(false);
            this.tabSystem.ResumeLayout(false);
            this.tabCodeWhale.ResumeLayout(false);
            this.tabBridgeLogs.ResumeLayout(false);
            this.panelLogContainer.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.ResumeLayout(false);

        }

        private Panel panelServices;
        private Label lblCWIcon;
        private Label lblCWName;
        private Label lblCWPath;
        private Label lblBRIcon;
        private Label lblBRName;
        private Label lblBRPath;
        private Panel panelLogContainer;
    }
}
