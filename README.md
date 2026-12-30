# FufuLauncher Offline（1.7.3.1）

[![Build](https://github.com/yuanshenmm314159/FufuLauncher-Offline/actions/workflows/build-offline-release.yml/badge.svg)](https://github.com/yuanshenmm314159/FufuLauncher-Offline/actions/workflows/build-offline-release.yml)
[![Release](https://img.shields.io/github/v/release/yuanshenmm314159/FufuLauncher-Offline?include_prereleases&sort=semver)](https://github.com/yuanshenmm314159/FufuLauncher-Offline/releases/latest)

> 基于 **FufuLauncher 1.7.3.1 官方最终版源码**制作的离线可用修改版：注释并短路所有连接芙芙启动器官方服务器（`fufu.skin` / `*.fufu.skin`、`fu1.fun` / `*.fu1.fun`）的请求，保留界面入口与其他联网功能。

原运营方已停止服务、关闭官方服务器并删除仓库，原版启动器因强依赖官方接口而无法正常使用。本仓库在尽量贴近原版、最小改动的前提下完成离线化，并在 GitHub Actions 上使用 `windows-latest` 云端编译、自动发布便携版。

## 下载与运行

前往 **[Releases](https://github.com/yuanshenmm314159/FufuLauncher-Offline/releases/latest)** 下载最新构建：

| 文件 | 说明 |
|---|---|
| `FufuLauncher-Offline-1.7.3.1-win-x64-portable.zip` | 便携版整合包（主程序、`UpdateFufuLauncher.exe`、`Launcher.dll`、`Launcher_2.exe`、`Plugins/FuFuPlugin/FufuLauncher.UnlockerIsland.dll` 等，约 170 MB） |
| `FufuLauncher-1.7.3.1-offline-sha256.txt` | 便携包 SHA-256 校验值 |
| `OFFLINE_MODIFICATION_NOTES.md` | 详细修改说明 |

运行要求：

- Windows 10 19041+ 或 Windows 11，x64
- **.NET 8 Desktop Runtime（x64）**
- Microsoft Edge WebView2 Runtime（Windows 11 通常已内置）
- 解压后运行 `FufuLauncher.exe` 即可；Windows App SDK 已随包自带（`WindowsAppSDKSelfContained=true`）
- 本包未使用原官方签名证书签名（未签名 / 无 SignPath 签名），Windows SmartScreen 可能提示未知发布者，请自行确认来源；官方更新通知与签名信任同步功能已停运
- 未包含 `CaptureApp.exe`（原截图/抽卡录屏组件源码无开源许可证，未纳入构建）；除依赖该组件的录屏抽卡功能外，其余功能不受影响；启动时也不会因此误报组件校验警告

## 离线化改动概览

所有官方请求按“**注释保留原始代码 + 提前返回 / 短路**”处理，不向官方服务器发出任何请求；界面入口保留，点击时提示 **“官方服务已停运”**（统一由 `FufuLauncher/Helpers/OfficialServiceStopped.cs` 提供中英文文案与 InfoBar 通知）。

- **启动前检查**：`BanCheckService`（官方封禁检查）直接按不可达放行、不再等待最多 10 秒；`ConstraintService`（强制限制）强制关闭并清理本地残留标记。
- **公告与更新**：`AnnouncementService`、`UpdateService` 直接短路；更新公告/检查更新入口提示停运；`UpdateNotificationWindow` 不再加载官方公告页。
- **独立更新器**：`UpdateFufuLauncher.exe` 启动即弹窗“官方服务已停运”并退出；内部 Update.json / CDN / 节点 / GitHub 请求行全部注释保留。
- **协议 / 官网 / 帮助 / 状态页**：用户协议使用内置本地中英文说明；设置页官网链接、服务状态页（`status.fu1.fun`）、插件上传入口（`fu1.fun/dev-add`）不再跳转；在线帮助直接显示停运文案。
- **插件商店与插件下载**：`PluginStoreService` 的列表/详情/分类/统计/排行榜/下载令牌/私密访问/文件与 Lua 下载全部短路（抛“官方服务已停运”或返回空数据）；主插件、轻量版（`YuanShen-UnlockerLite`）、预设重置后的主插件重装、FPS 插件修复均不再从官方 CDN/已删除的官方 GitHub 仓库下载；手动“自定义 URL”下载仍保留，但会拦截指向 `fufu.skin` / `fu1.fun` 的地址。
- **其他官方服务**：开发者认证与申请（`developer-application.fufu.skin`）、云同步（`cloud.fufu.skin`）、信任包同步（`certificate.fu1.fun`）、插件遥测上报（`data.fufu.skin`）、随机背景（`image.fu1.fun`）、彩蛋媒体、配置基线（`config.ini`）全部停用官方请求；开发者授权仍不自动授权，需手动开关（内存态、重启失效）。
- **注入模块（C++）**：`FufuLauncher.UnlockerIsland/Core/dllmain.cpp` 不再轮询 `fufu.skin/dialog.json`、不再请求 `fufu.skin/Unlock.json`，远程状态检查直接按 `NET_ERROR` 放行；注入与解锁帧率等本地功能不受影响。
- **便携包适配**：`HashValidationService` 在未附带 `CaptureApp.exe` 且 `hash.txt` 第二行为空时跳过该项校验，避免启动误报“组件被修改”。

完整的逐文件修改清单见 [`OFFLINE_MODIFICATION_NOTES.md`](OFFLINE_MODIFICATION_NOTES.md)，原始官方版与修改版的差异见 [`FufuLauncher_1.7.3.1_offline_changes.diff`](FufuLauncher_1.7.3.1_offline_changes.diff)。

## 保留的联网功能与界面

- 米哈游 / 米游社 / HoYoLAB / hoyoverse 账号登录、签到、战绩、抽卡记录、养成计算、云游戏、游戏公告、地图、米游社商店与帖子等全部接口
- lelaer（角色/深渊数据）、yshelper（卡池/排行）、seelie.me（成就）、paimon.moe（时间线）、Bing 壁纸、MyMemory 翻译、UptimeRobot 状态统计
- GitHub / gh-proxy 自定义插件下载与镜像测速
- 社区论坛 `bbs.xcnahida.cn` 与作者外链等普通外部链接
- 本地虚拟字体域 `fufu.fonts`（仅本地 WebView 虚拟主机，不联网）
- 插件商店、公告、更新、云同步、开发者授权、官网、服务状态、轻量模式等界面入口均保留，点击时按上文提示停运

## 仓库结构

```text
.
├─ FufuLauncher/                              # 主程序（WinUI 3 / .NET 8）
├─ UpdateFufuLauncher/                        # 独立自更新器（WPF）
├─ FufuLauncher.Installer/                    # 原版 Inno Setup 安装脚本（本仓库 CI 未构建安装包）
├─ FufuLauncher.Tests/                        # 原版测试工程
├─ FufuLauncher.UnlockerIsland_Repo/          # 注入模块（C++ / MSVC）
│  ├─ FufuLauncher.UnlockerIsland/            # 注入 DLL（Core）
│  ├─ Launcher/                               # Launcher.dll
│  └─ Launcher_2/                             # Launcher_2.exe
├─ .github/workflows/build-offline-release.yml  # GitHub Actions 构建与发布工作流
├─ OFFLINE_MODIFICATION_NOTES.md              # 离线化逐项修改说明
├─ FufuLauncher_1.7.3.1_offline_changes.diff  # 与原版源码的完整差异补丁
├─ Version.props                              # 版本号（1.7.3.1）
└─ README.md
```

## 构建

### 方式一：GitHub Actions（推荐）

推送到 `main` / `master` 分支，或在仓库 Actions 页面手动触发 `Build Offline Windows Release` 工作流：

1. `dotnet build` 主程序（Release / x64）
2. `dotnet publish` `UpdateFufuLauncher`（单文件、win-x64、框架依赖）
3. 使用 MSBuild 编译注入模块 `Core`（优先默认工具集，失败回退 `v143`）、`Launcher.dll`、`Launcher_2.exe`（`v143`）
4. 组装便携目录（复制更新器与插件、重算 `Assets/Launcher/hash.txt`），压缩为 zip 并生成 SHA-256 校验文件
5. 自动创建 GitHub Release，标签格式 `offline-v1.7.3.1-build.<运行编号>`，同时上传 Artifact

### 方式二：本地 Windows 构建

需要：Visual Studio 2022（含 .NET 桌面开发、使用 C++ 的桌面开发、Windows App SDK / WinUI 模板与对应 Windows SDK）、.NET 8 SDK、.NET 10 SDK（`global.json` 要求 `10.0.100` + `rollForward: latestFeature`）、MSBuild。

```powershell
# 1) 主程序
dotnet build FufuLauncher\FufuLauncher.csproj -c Release /p:Platform=x64

# 2) 自更新器
dotnet publish UpdateFufuLauncher\UpdateFufuLauncher.csproj -c Release /p:Platform=x64 -f net8.0-windows -r win-x64 --self-contained false -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:IncludeAllContentForSelfExtract=true -p:DeleteExistingFiles=true -o PublishOutput

# 3) 注入模块
msbuild FufuLauncher.UnlockerIsland_Repo\FufuLauncher.UnlockerIsland\FufuLauncher.UnlockerIsland.vcxproj /p:Configuration=Release /p:Platform=x64 /m
msbuild FufuLauncher.UnlockerIsland_Repo\Launcher\Launcher.vcxproj /p:Configuration=Release /p:Platform=x64 /p:PlatformToolset=v143 /m
msbuild FufuLauncher.UnlockerIsland_Repo\Launcher_2\Launcher_2.vcxproj /p:Configuration=Release /p:Platform=x64 /p:PlatformToolset=v143 /m
```

随后参照 `.github/workflows/build-offline-release.yml` 的 `Assemble Portable Folder` 步骤，将 `PublishOutput\*`、`Launcher.dll`、`Launcher_2.exe` 复制到主程序输出目录，把 `FufuLauncher.UnlockerIsland.dll` 放入 `Plugins\FuFuPlugin\`，重算 `Assets\Launcher\hash.txt` 后压缩整个输出目录。

> 说明：离线化修改中有大量“提前 return 后保留原逻辑”的写法，编译时会出现 CS0162（不可达代码）、未使用变量等警告，属于预期现象，不影响构建（项目未开启 `TreatWarningsAsErrors`）。

## 许可与声明

- 原 `FufuLauncher` 主程序代码基于 **MIT License**，修改与分发保留原版权与许可声明（见 `LICENSE`）。
- 注入模块 `FufuLauncher.UnlockerIsland` 基于 **GNU AGPL-3.0**，本仓库按相同许可保留其源码与声明。
- 本项目仅为停运后的本地可用性维护与个人学习用途，与芙芙启动器原开发团队无关；不包含任何官方服务器地址可达性的保证。
- `CaptureApp` 原始源码无开源许可，未纳入本仓库与构建产物。