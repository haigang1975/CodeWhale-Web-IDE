# CodeWhale Web IDE

<p align="center">
  <img src="logo.png" alt="CodeWhale Web IDE Logo" >
</p>

<p align="center">
  <a href="https://github.com/codewhale/codewhale"><img src="https://img.shields.io/badge/基于-CodeWhale%200.8.47-blue?style=flat-square" alt="Based on CodeWhale 0.8.47"></a>
  <a href="https://code.visualstudio.com/"><img src="https://img.shields.io/badge/IDE-VS%20Code-5C2D91?style=flat-square&logo=visualstudiocode" alt="VS Code"></a>
  <img src="https://img.shields.io/badge/Platform-Windows%2010%2B-0078D4?style=flat-square&logo=windows" alt="Platform">
  <img src="https://img.shields.io/badge/License-MIT-green?style=flat-square" alt="License">
</p>

---

## 📖 项目简介

** CodeWhale Web IDE** 是一个基于 [CodeWhale](https://github.com/codewhale/codewhale) 封装的 Windows 桌面 AI 助手应用。它提供：

- 🖥️ **WinForms 启动器**：图形化管理和监控 CodeWhale 服务
- 🌐 **Web 聊天界面**：基于浏览器的现代化对话 UI
- 🔌 **Bridge 代理服务**：Node.js Express 服务器，实现 Web UI 与 CodeWhale HTTP API 的通信
- 📦 **便携版打包**：开箱即用的 Windows x64 便携版本

本项目将 CodeWhale（Rust 编写的终端 UI AI 助手）封装为完整的 Windows 桌面应用，使用 DeepSeek 作为 LLM 提供商。

---

## 🏗️ 系统架构

```
┌─────────────────────────────────────────────────────────────┐
│                      Windows 桌面环境                        │
│                                                           │
│  ┌─────────────────┐     ┌─────────────────────────────┐  │
│  │  DeepSeek TUI   │     │       Web 浏览器              │  │
│  │  Launcher        │────▶│   (index.html)              │  │
│  │  (WinForms)     │     │   - Markdown 渲染           │  │
│  │                  │     │   - SSE 流式输出             │  │
│  │  [托盘图标]      │     │   - 多模式切换              │  │
│  │  [服务管理]      │     │   - 工具调用可视化           │  │
│  └────────┬─────────┘     └──────────┬──────────────────┘  │
│           │                           │                      │
│           │ 启动/停止                 │ HTTP :3000          │
│           ▼                           │                      │
│  ┌─────────────────┐     ┌──────────▼──────────────────┐  │
│  │   CodeWhale      │     │       Bridge                  │  │
│  │   (Rust)        │◀────│   (Node.js/Express)        │  │
│  │                  │     │                              │  │
│  │  HTTP API        │     │   - SSE 流式转发            │  │
│  │  :8080           │     │   - 认证 Token 注入         │  │
│  └─────────────────┘     └─────────────────────────────┘  │
│                                                           │
└─────────────────────────────────────────────────────────────┘
```

### 核心组件

| 组件 | 技术栈 | 说明 |
|------|--------|------|
| **Launcher** | C# / WinForms | Windows 桌面启动器，管理服务生命周期 |
| **CodeWhale** | Rust / TUI | 上游 AI 助手核心，提供 HTTP API |
| **Bridge** | Node.js / Express | HTTP 代理，转发 Web 请求到 CodeWhale |
| **Web UI** | HTML / CSS / JS | 浏览器聊天界面，支持 SSE 流式输出 |

---

## 📁 目录结构

```
 CodeWhale Web IDE /
├── README.md                          # 项目说明文档
├── .gitignore                         # Git 忽略规则
│
├── docs/                              # 文档目录
│   ├── CodeWhale_Web_IDE_开发技术文档.pdf  # 上游技术文档
│   └── assets/                       # 文档资源（图片、Logo 等）
│
├── src/                               # 源代码
│   ├── CodeWhale-0.8.47/            # CodeWhale 上游源码（v0.8.47）
│   │   ├── crates/                   # Rust 模块（agent, tui, core 等）
│   │   ├── web/                      # 上游 Web 前端（Next.js）
│   │   ├── integrations/             # 第三方集成（飞书等）
│   │   ├── docs/                     # 上游文档
│   │   ├── Cargo.toml               # Rust 项目配置
│   │   └── README.md                # 上游 README
│   │
│   └── Launcher/                     # C# WinForms 启动器
│       ├── DeepSeekTUI_Launcher.sln  # Visual Studio 解决方案
│       ├── DeepSeekTUI_Launcher.csproj
│       ├── Program.cs                # 应用程序入口
│       ├── MainForm.cs               # 主窗体逻辑
│       ├── MainForm.Designer.cs      # 窗体设计器代码
│       ├── app.ico                   # 应用程序图标
│       ├── app.config                # 应用配置
│       ├── gen_icon.py               # 图标生成脚本
│       └── BUILD.md                 # 构建说明
│
├── web/                               # 前端页面
│   ├── index.html                    # 主聊天界面
│   └── assets/                      # 前端资源
│
├── scripts/                           # 工具脚本
│   ├── _build_report_base.py         # 报告生成基础脚本
│   ├── _gen_pdf_styles.py           # PDF 样式生成
│   ├── start-codewhale.bat          # 启动 CodeWhale 批处理
│   └── start-bridge.bat             # 启动 Bridge 批处理
│
├── codewhale-windows-x64-portable/    # CodeWhale 便携版
│   ├── codewhale.exe                 # CodeWhale 主程序
│   └── codewhale-tui.exe            # TUI 模式启动器
│
├── bridge.js                          # Node.js Bridge 服务（支持 SSE 流式转发）
├── output/                            # 生成报告输出（PDF/PPTX）
├── screenshots/                       # 项目截图
└── Launcher.exe                       # 构建后的启动器可执行文件
```

---

## 🚀 快速开始

###  prerequisites

| 依赖 | 版本要求 | 说明 |
|------|----------|------|
| **Windows** | 10 或更高版本 | 操作系统 |
| **.NET Framework** | 4.7.2+ | Launcher 运行环境 |
| **Node.js** | 16.x+ | Bridge 服务运行环境 |
| **CodeWhale** | 0.8.47 | 上游 AI 助手（已包含在 `src/` 中） |

### 安装步骤

1. **克隆仓库**
   ```bash
   git clone https://github.com/yourusername/DeepSeek-TUI.git
   cd "DeepSeek TUI"
   ```

2. **安装 Node.js 依赖**（如需运行 Bridge）
   ```bash
   npm install express
   ```

3. **构建 Launcher**（可选，已有 `Launcher.exe` 可跳过）
   - 使用 Visual Studio 打开 `src/Launcher/DeepSeekTUI_Launcher.sln`
   - 选择 `Release` 配置，构建项目
   - 输出位于 `src/Launcher/bin/Release/`

### 运行应用

#### 方式一：使用 Launcher（推荐）

1. 双击 `Launcher.exe`
2. 在 Launcher 界面中：
   - 点击 **"启动 CW"** 启动 CodeWhale 服务
   - 点击 **"启动 BR"** 启动 Bridge 服务
   - 点击 **"打开浏览器"** 打开 Web 聊天界面

#### 方式二：手动启动

```bash
# 1. 启动 CodeWhale（新终端）
cd "codewhale-windows-x64-portable"
./codewhale.exe serve --http --auth-token <YOUR_TOKEN>

# 2. 启动 Bridge（新终端）
node bridge.js

# 3. 打开浏览器
start http://localhost:3000
```

---

## ⚙️ 配置说明

### Launcher 配置

Launcher 的配置位于 `src/Launcher/MainForm.cs` 的常量定义中：

```csharp
private const string BASE_DIR        = @"C:\Users\haigang\Desktop\DeepSeek TUI";
private const string CODEWHALE_EXE  = @"...\codewhale-windows-x64-portable\codewhale.exe";
private const string CODEWHALE_ARGS = @"serve --http --auth-token <TOKEN>";
private const string NODE_SCRIPT     = @"bridge.js";
private const string INDEX_HTML_URL  = "http://localhost:3000";
private const string HEALTH_URL      = "http://localhost:8080/api/health";
```

> ⚠️ **注意**：当前配置包含硬编码路径和 Token，生产部署前需改为从配置文件读取。

### Bridge 配置

Bridge 的配置位于 `bridge.js` 顶部：

```javascript
const CODEWHALE_HOST = '127.0.0.1';
const CODEWHALE_PORT = 7878;
const BEARER_TOKEN   = 'dst_039184bf74b840abb725cba2f249e4dcec21e834e68348ce833b7858e8154ab0';
const WEB_PORT       = 3000;
```

### CodeWhale 配置

CodeWhale 使用 TOML 配置文件，参考 `src/CodeWhale-0.8.47/config.example.toml`。

---

## 🛠️ 开发指南

### Launcher 开发

```bash
# 打开解决方案
cd "src/Launcher"
start DeepSeekTUI_Launcher.sln
```

**主要文件说明**：

| 文件 | 说明 |
|------|------|
| `Program.cs` | 应用程序入口，全局异常处理 |
| `MainForm.cs` | 主窗体业务逻辑（服务管理、健康检查、日志） |
| `MainForm.Designer.cs` | Windows Forms 设计器生成的 UI 代码 |

### Bridge 开发

```bash
# 安装依赖
npm install express

# 开发模式运行
node bridge.js

# 调试：查看请求日志
# bridge.js 包含详细的 console.log 输出
```

### Web UI 开发

直接在浏览器中打开 `index.html`，或通过 Bridge 访问 `http://localhost:3000`。

**主要功能模块**：

| 模块 | 说明 |
|------|------|
| 消息渲染 | Markdown 解析（marked.js），代码高亮 |
| SSE 流式输出 | 使用 `EventSource` API 接收流式响应 |
| 多模式切换 | Plan / Agent / YOLO 三种工作模式 |
| 工具调用展示 | 可视化工具调用过程和结果 |
| 审批工作流 | 危险操作的用户确认机制 |

---

## 📦 构建与打包

### 构建 Launcher

参见 `src/Launcher/BUILD.md`，简要步骤：

1. 打开 Visual Studio
2. 选择 `Release` | `x64` 配置
3. 生成解决方案
4. 输出：`bin/Release/DeepSeekTUI_Launcher.exe`

### 打包便携版

```bash
# 1. 复制 Launcher.exe 到根目录
cp "src/Launcher/bin/Release/DeepSeekTUI_Launcher.exe" "./Launcher.exe"

# 2. 确保 codewhale-windows-x64-portable/ 目录存在
# 3. 确保 bridge.js 和 index.html 存在
# 4. 创建启动脚本（可选）
```

---

## 🐛 故障排查

### CodeWhale 无法启动

1. 检查 `codewhale-windows-x64-portable/codewhale.exe` 是否存在
2. 检查端口 8080 是否被占用：`netstat -ano | findstr :8080`
3. 检查 Token 是否正确配置

### Bridge 无法连接 CodeWhale

1. 确认 CodeWhale 已启动且健康：`curl http://localhost:8080/api/health`
2. 检查 `bridge.js` 中的 `CODEWHALE_PORT` 和 `BEARER_TOKEN` 配置
3. 查看 Launcher 日志（CodeWhale 标签页）

### Web UI 无法加载

1. 确认 Bridge 已启动（端口 3000）
2. 打开浏览器开发者工具（F12）查看控制台错误
3. 检查 SSE 连接状态（Network 标签）

---

## 📊 功能特性

### Launcher 功能

- ✅ 启动/停止 CodeWhale 和 Bridge 服务
- ✅ 系统托盘集成（最小化到托盘）
- ✅ 服务健康检查（5 秒间隔）
- ✅ 多标签页日志显示
- ✅ 进程意外退出自动检测
- ✅ 退出前确认停止服务

### Web UI 功能

- ✅ Markdown 渲染（代码高亮、表格、引用等）
- ✅ SSE 流式输出（打字机效果）
- ✅ 三种工作模式：Plan / Agent / YOLO
- ✅ 工具调用可视化
- ✅ 操作审批工作流
- ✅ 多会话支持
- ✅ 模型选择

---

## 📝 技术栈

| 层级 | 技术 |
|------|------|
| **桌面应用** | C# / .NET Framework / WinForms |
| **AI 核心** | Rust / CodeWhale |
| **Web 前端** | HTML5 / CSS3 / JavaScript（原生） |
| **代理服务** | Node.js / Express |
| **LLM 提供商** | DeepSeek API |
| **通信协议** | HTTP REST / SSE（Server-Sent Events） |

---

## 📄 许可证

本项目遵循 MIT 许可证。详见 [LICENSE](LICENSE) 文件。

CodeWhale 上游项目遵循其自身的许可证（位于 `src/CodeWhale-0.8.47/LICENSE`）。

---

## 🙏 致谢

- [CodeWhale](https://github.com/codewhale/codewhale) — 优秀的终端 UI AI 助手
- [DeepSeek](https://www.deepseek.com/) — 提供 LLM API
- [marked.js](https://marked.js.org/) — Markdown 解析器
- [Express](https://expressjs.com/) — Node.js Web 框架

---

## 📮 联系方式

- **Issue 追踪**：[GitHub Issues](https://github.com/yourusername/DeepSeek-TUI/issues)
- **讨论区**：[GitHub Discussions](https://github.com/yourusername/DeepSeek-TUI/discussions)

---

<details>
<summary>📋 更新日志</summary>

### [Unreleased]

#### 新增
- 初始化项目结构
- 集成 CodeWhale 0.8.47
- 实现 Launcher 服务管理功能
- 实现 Bridge SSE 流式转发
- 实现 Web UI 聊天界面

#### 修复
- 无

#### 变更
- 无

</details>
