# FufuLauncher 1.7.3.1 离线化修改说明

基准源码：官方最终版 1.7.3.1（主程序 `FufuLauncher_1.7.3.1_official_1f9e009`，MIT；注入模块 `FufuLauncher.UnlockerIsland_official_83aa338`，AGPL-3.0）。
修改原则：所有连接芙芙官方服务器（fufu.skin / *.fufu.skin、fu1.fun / *.fu1.fun）的请求代码改为“注释保留 + 提前短路/返回”，不发任何请求；界面入口保留，点击时提示“官方服务已停运”；本地功能、米哈游系接口及其他第三方联网功能保持原样。

## 一、通用停运提示

- 新增 `FufuLauncher/Helpers/OfficialServiceStopped.cs`
  - 统一文案：中文“官方服务已停运” / 英文 “The official FufuLauncher service has been shut down.”
  - `Notify()`：在主窗口 InfoBar 弹出停运提示。
  - `CreateException()`：统一抛出的停运异常。
  - `IsOfficialUrl()`：判断 fufu.skin / fu1.fun 及其子域，用于拦截手动输入的官方 URL。

## 二、已停用的芙芙官方请求（主程序）

| 功能 / 文件 | 处理方式 |
|---|---|
| `Program.cs` Sentry 遥测 | 整段注释 `SentrySdk.Init(...)`，不再初始化官方 Sentry 项目 |
| `Services/UID/BanCheckService.cs` 启动封禁检查（fu1.fun/Unlock.json） | `FetchAsync` 直接返回 null；`CheckAsync` 按“服务器不可达”直接放行（不再等待最多 10 秒） |
| `Services/Game/ConstraintService.cs` 强制限制（fu1.fun/constraint.json、dialog.json） | `InitializeAsync` 强制 `active=false` 并清理本地残留标记；`FetchJsonAsync` 直接返回空字符串 |
| `Services/App/AnnouncementService.cs` 公告（announcement.json） | `GetAnnouncementJsonAsync` 直接返回空字符串（原请求整段注释） |
| `Services/App/UpdateService.cs` 版本检查 / 更新公告 | `IsServerReachableAsync` 直接返回 false；`GetWithRetryAsync` 直接抛出“官方服务已停运”；后台检查静默跳过，不再重试 |
| `Views/Pages/SettingsPage.UpdateAnnouncement.cs` 更新公告入口 | 无公告地址时弹窗内容改为“官方服务已停运” |
| `Views/Pages/SettingsPage.xaml` 设置页官网链接（fu1.fun） | 移除 `NavigateUri`，改为 Click 提示停运；新增 `OnOfficialWebsiteLinkClick` |
| `ViewModels/Common/AgreementViewModel.cs` 用户协议（CN/EN-UserAgreement.txt） | 返回内置本地说明文本（中文/英文），保留首次启动确认流程；原下载代码注释 |
| `Services/App/DeveloperAuthorizationService.cs` 开发者认证/申请（developer-application.fufu.skin） | `SendWithTransientRetryAsync` 直接返回网络错误“官方服务已停运”；不自动授权，设置页开关保持内存态、重启失效 |
| `Views/Pages/SettingsPage.SecurityAuth.cs` 开发者认证入口 | 点击直接弹窗“官方服务已停运” |
| `Services/CloudSync/CloudSyncService.cs` 云同步（cloud.fufu.skin） | `SendWithTransientRetryAsync` 直接返回网络错误“官方服务已停运” |
| `Views/Windows/CloudSyncWindow.xaml.cs` 云同步窗口 | `ShowOrActivate` 直接提示停运并返回（原窗口逻辑保留不可达） |
| `Services/EasterEgg/EasterEggMediaCache.cs` 彩蛋媒体（cdn.fufu.skin/BgVideo.mp4、BgMusic.wav） | 有本地缓存用缓存，无缓存直接返回 null，不发请求 |
| `Services/Background/RandomBackgroundService.cs` 随机背景（image.fu1.fun） | `RequestAsync` 直接返回 (null, null)，走本地缓存/静态壁纸回退 |
| `Services/Plugins/PluginAuditReporter.cs` 插件遥测上报（data.fufu.skin） | 上报与挑战请求直接短路返回，原请求注释 |
| `Services/Plugins/PluginStoreService.cs` 插件商店 API / 文件下载（fu1.fun、/plugins/files） | 列表/详情/下载令牌/私密访问/Lua 下载/文件下载均直接抛出“官方服务已停运”；分类返回空、统计/排行榜返回空模型；原请求行全部保留注释 |
| `ViewModels/Plugins/PluginStoreViewModel.Browsing.cs` 插件商店页 | 出现“官方服务已停运”时状态栏同步显示该提示 |
| `Services/Plugins/PluginUpdateService.cs` 主插件在线更新（cdn.fufu.skin / GitHub） | `InstallOrUpdateMainPluginCoreAsync` 直接记录日志并返回 false，沿用本地已有主插件；原下载段整段注释 |
| `Services/Plugins/PluginConfigGuardService.cs` 配置基线（config.ini） | `RefreshBaselineAsync` 直接返回 false，不再拉取官方基线；无本地基线时守卫不修改 config.ini |
| `Views/Pages/PluginPage.Download.cs` 获取插件 | “最新版”直接提示停运；仅保留“自定义 URL”，并在下载前用 `IsOfficialUrl` 拦截 fufu.skin/fu1.fun 地址 |
| `Views/Pages/PluginSettingsPage.MainPlugin.cs` 主插件下载/更新 | 点击直接弹窗“官方服务已停运”；下载方法内拦截官方 URL，原 CDN/GitHub 请求行注释 |
| `Views/Pages/PluginSettingsPage.Presets.cs` 重置预设后重装主插件 | 不再调用官方 CDN 下载，改为提示“官方服务已停运” |
| `Services/Plugins/LightweightPluginService.cs` 轻量版插件（cdn.fufu.skin / 官方 GitHub 仓库） | `InstallOrUpdateLitePluginAsync` 直接抛出“官方服务已停运”；静态下载源列表注释掉官方 CDN；原两处请求行注释；已安装的本地轻量插件仍可正常使用 |
| `Views/Pages/PluginSettingsPage.FpsPlugin.cs` 关闭 FPS 插件时的处理 | `EnforceFpsPluginDisableAsync` 直接跳过“删除 FPS.dll 并从商店重下”，保留本地 FPS.dll（保持禁用状态）；商店修复流程会经商店服务返回停运提示 |
| `Services/Plugins/PluginAuditReporter.cs` 中的 2 处请求 | 合成 410 响应替代，不联网 |
| `ViewModels/Common/HelpViewModel.cs` 在线帮助（fu1.fun/api/docs-config、/api/docs） | 直接显示“官方服务已停运”，文档请求改为合成 410 响应；原请求注释 |
| `Views/Pages/PluginStorePage.xaml.cs` 插件上传入口（fu1.fun/dev-add） | 不跳转官方页面，改为 InfoBar 提示停运 |
| `Views/Windows/ServiceOverviewWebWindow.xaml.cs` 服务状态页（status.fu1.fun） | `ShowOrActivate` 直接提示停运；构造函数中 `StatusWebView.Source` 注释 |
| `Services/CodeSigning/CodeSigningTrustService.cs` 信任包同步（certificate.fu1.fun） | `SyncFromEndpointAsync` 直接返回 `Ok=false, Message=官方服务已停运`；两处 HTTP 请求注释 |
| `Views/Windows/UpdateNotificationWindow.xaml.cs` 更新公告窗口 / 启动更新器 | 公告加载直接显示停运、不发请求；`LaunchUpdaterAsync` 直接提示并返回 false |
| `ViewModels/Settings/SettingsViewModel.Updates.cs` 检查更新/预览/回滚 | `LaunchUpdater` 不启动 UpdateFufuLauncher.exe，直接 InfoBar 提示停运 |
| `Services/App/HashValidationService.cs` 启动哈希校验 | 未附带 `CaptureApp.exe` 且 `hash.txt` 第二行为空时跳过 CaptureApp 校验，避免便携包启动时误报“组件被修改” |

## 三、独立自更新器 `UpdateFufuLauncher`

- `UpdateFufuLauncher/MainWindow.Update.cs`
  - `Window_Loaded` 最前直接弹窗“官方服务已停运，无法在线检查或下载更新。”并退出，不再发起任何更新检查。
  - 原 Update.json / R2 CDN / 节点接口 / GitHub Tags & Release 请求行均注释改为本地合成响应（保留不可达代码）。
  - `ApiEndpoints.cs` 中常量原样保留（与主程序一致，仅作保留）。

## 四、注入模块 `FufuLauncher.UnlockerIsland`

- `FufuLauncher.UnlockerIsland/Core/dllmain.cpp`
  - `DialogWorker()`：开头直接 `return`，不再每 5 分钟轮询 `https://fufu.skin/dialog.json`；两处 Internet 请求行注释、句柄置 NULL。
  - `CheckRemoteStatus()`：开头直接返回 `AuthResult::NET_ERROR`（原逻辑对 NET_ERROR 放行、不终止游戏进程），不再请求 `https://fufu.skin/Unlock.json`；两处 Internet 请求行注释、句柄置 NULL。
  - `const char* AUTH_URL = "https://fufu.skin/Unlock.json";` 已注释保留。
  - 注入、解锁帧率等本地功能不受影响。

## 五、明确保留（未改）的联网功能与界面

- 米哈游 / 米游社 / HoYoLAB / hoyoverse：登录、账号、签到、战绩、抽卡记录、养成计算、云游戏、游戏公告、地图、米游社商店与帖子等全部接口。
- 第三方公开接口：lelaer（角色/深渊数据）、yshelper（卡池/排行）、seelie.me（成就）、paimon.moe（时间线）、Bing 壁纸、MyMemory 翻译、UptimeRobot 统计（stats.uptimerobot.com）、GitHub / gh-proxy（自定义插件下载与镜像测速）、社区论坛 `bbs.xcnahida.cn`、作者外链等。
- 本地虚拟字体域 `fufu.fonts`（仅本地 WebView 虚拟主机，不联网）。
- 界面保留原样：插件商店、公告、更新、云同步、开发者授权、官网、服务状态、轻量模式等入口均未删除；开发者功能仍不自动授权；插件商店/公告/更新等入口点击时按上文提示“官方服务已停运”。
- 所有被停用的原始请求代码均以注释形式保留（或整段 `/* */` 注释），便于对照与回退。
- 未修改 `CaptureApp`（原始附件中无 LICENSE，不属于本次主程序/注入模块离线化范围）。

## 六、验证与构建提示

- 修改文件：主程序/解决方案共 32 个文件（1 个新增 helper + 31 个修改），自更新器 1 个文件，注入模块 1 个文件。
- 当前执行环境为 Linux，没有 Windows / WinUI 3 构建链，**尚未编译验证**；代码中大量“提前 return 后保留原逻辑”的写法会产生 CS0162（不可达代码）等**警告**，不影响编译（项目未开启 TreatWarningsAsErrors）。
- 建议在 Windows + Visual Studio 2022（含 Windows App SDK / WinUI 模板与 C++ 工具集）中：
  1. 打开 `FufuLauncher_1.7.3.1_offline/FufuLauncher.sln`，还原 NuGet 后先 `Build` 检查是否有残留编译错误；
  2. 单独构建 `UpdateFufuLauncher`；
  3. 用 Visual Studio 打开 `FufuLauncher.UnlockerIsland_offline/FufuLauncher.UnlockerIsland.sln` 构建注入 DLL；
  4. 发布单文件主程序后，将生成的 `UpdateFufuLauncher.exe` 与主程序放同目录，将注入 DLL 放入 `Plugins/FuFuPlugin/`（或按原发布结构打包）。
- 编译通过后建议实测：启动流程（协议本地文本 → 主界面）、点击插件商店/公告/更新/云同步/开发者认证/官网页确定提示“官方服务已停运”，并确认米游社/签到/战绩/壁纸等仍正常联网。