# Hover Transparency Helper · MSIX

[English](#hover-transparency-helper--msix) · [简体中文](#微软商店版本)

**[Install or update Hover Transparency Helper from the Microsoft Store](https://apps.microsoft.com/detail/9N4TP2MHV8LW) (recommended)**

The Store link opens the latest published package. **v2.3 (`2.3.0.0`)** introduced the dark interface. This guide also covers the system tray in **v2.4 (`2.4.0.0`)**, available through the Store after Microsoft certification and publication. Check the installed version before using the tray. The original [v1 source](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/v1) and [v2 installer](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2) remain available on GitHub.

## Using the packaged app

The app requires desktop Windows x64 outside S mode, .NET Framework 4.8, Steam and a locally installed copy of Bongo Cat. Run the game once. The helper uses only current-user access. It needs permission to write to the game data folder. Close the game before making changes.

In the dark sidebar, choose **Overview** and hover over the paw to preview the fade without changing any files. Hover over a heading or press **Tab** to focus its action for more detail. Hover over **Help** to see the game build when available. Use the circular arrow to refresh the status.

- **Overview** shows **Enable and play** when the setting is off and **Check and play** when it is on. These labels replace the green status badge. If the game is unavailable, select **Check details**. When you confirm a launch, the helper verifies the scene and its Unity metadata. If the two hover flags in `BongoCat_Data\level0` need to change, it backs up the original first. The helper then launches the game through Steam. Steam launch options stay unchanged.
- Turn on **Steam setup → Automatic checks** to check once before each Steam launch. Close Steam and the game first. Before switching from any GitHub edition, disable its checker and sign-in shortcut. Keep the verified backups in `Documents\BongoCatHover\Backups`. Automatic setup refuses to replace other launch options.
- **Copy launch option** gives the same command for manual setup with Steam open. Keep any existing options and resolve conflicts first. Check the Windows app execution alias if the link is unavailable. No copy of the launcher is installed in Documents.
- The Steam command uses the package's registered `HoverTransparencyHelper.exe` alias with `--steam %command%`. It checks only app `3419430`. A changed or unknown layout is skipped. See `Documents\BongoCatHover\store-status.txt` for the latest launch result. Press **F4** with the game focused to turn off the effect for the session.

## Close Bongo Cat from the system tray

**Requires version 2.4.0.0 or later.** Launch Bongo Cat from **Overview**, through Steam with **Automatic checks** enabled, or at Windows sign-in with **Automatic launch** enabled.

1. To keep the cat on your desktop and hide its taskbar button, open **Settings → System** in the game and clear **Taskbar Icon**. Checking **Translucent On Hover** again in the game may bring the button back.
2. To quit, right-click **Bongo Cat** in the Windows system tray near the clock and choose **Exit Bongo Cat**. Check the hidden icons if necessary. The command asks the game to close normally. If the game stays open, use its own exit control.

The packaged `BongoCatTray.exe` runs only while the game is open and adds no startup entry. Running `BongoCat.exe` directly may skip the tray. For a single launch from Overview, the helper waits up to 60 seconds for the game to start. If an update takes longer, let it finish and relaunch through Steam with **Automatic checks** enabled.

## Start Bongo Cat when you sign in

**Off by default.** This feature works independently of **Steam setup**. Enabling it leaves Steam launch options unchanged. On both pages, a blue-gray switch with the thumb on the right means on. A dark gray switch with the thumb on the left means off.

1. Disable any previous Bongo Cat startup shortcut, including one installed by the GitHub edition. Keep just one way to launch the game at sign-in.
2. Open **Windows sign-in → Windows settings**. In **Settings → Apps → Startup**, enable Steam and make sure you can sign in to Steam. The helper leaves Steam’s own startup setting to you.
3. Return to **Windows sign-in**, turn on **Automatic launch** and confirm. If the helper shows **Refresh** in place of the switch, check **Hover Transparency Helper** in Windows Startup apps. If you disabled it there, enable it again and select **Refresh** in the helper. If your organization controls this setting, contact your administrator.

At sign-in, Windows starts the packaged `HoverLogin.exe`. It waits until Steam has run for at least 15 seconds in your session, then checks that the game is fully installed and any update has finished. It waits up to 120 seconds in total. If the game is still unavailable, it skips this sign-in. Otherwise it checks hover transparency, backs up and applies any needed change on a compatible build, and opens the installed game. The sign-in launcher skips duplicate launches and exits. In v2.4 the separate tray icon remains until the game closes.

**Game missing after sign-in?** Select **Windows sign-in → Troubleshoot** and check `Documents\BongoCatHover\store-status.txt`. When you enable the feature in the app, it checks the compatibility settings for `BongoCat.exe`, including a read-only local WMI lookup. If Windows requires elevation (error 740), the sign-in helper stops without requesting administrator access. In Steam, browse the game files. Right-click **BongoCat.exe → Properties → Compatibility**, clear **Run this program as an administrator** and apply the change. Keep Windows User Account Control enabled. If elevation is mandatory, leave sign-in launch off.

## Restore and uninstall

1. Turn off **Windows sign-in → Automatic launch** if enabled. Exit Steam and Bongo Cat. Turn off **Steam setup → Automatic checks** for every linked Steam account. Alternatively, remove only this app’s command from Bongo Cat’s Steam launch options.
2. Choose **Overview → Restore original**. The app requires an exact, verified backup. If restoration is unavailable, keep the backups and use Steam’s game file verification.
3. Check that Bongo Cat starts from Steam without the helper. Uninstall the helper in Windows Settings. Backups and the latest log in Documents remain under your control.
4. If you uninstalled first, remove the stale launch option in Steam before starting the game. Windows removes the packaged startup task and registered alias during uninstall.

## Build and verification

Use Windows PowerShell 5.1 and the x64 Windows SDK tools. The [deployment workflow](../.github/workflows/msix-test.yml) uses version `10.0.26100.9457` of [Microsoft.Windows.SDK.BuildTools](https://www.nuget.org/packages/Microsoft.Windows.SDK.BuildTools/10.0.26100.9457). Its [disposable VM test](./Test-Deployment.ps1) downloads the pinned package, checks the digest and verifies the Microsoft tool signatures. No test certificate is installed on an end user's computer.

From the repository root, point `$sdk` at the folder containing `makeappx.exe` and `makepri.exe`. Building [the tray app](../tray) also requires x64 MinGW-w64 with `gcc`, `windres` and `objdump`. If needed, set `BONGOCAT_MINGW_BIN` to its `bin` folder. Use a fresh output directory.

```powershell
$sdk = 'C:\SDK\bin\10.0.26100.0\x64'
.\msix\Build.ps1 -ToolsDir $sdk -OutputDir .\dist\preview -Version 2.4.0.0
.\msix\Test-Window.ps1 -BuildFolder .\dist\preview
.\msix\Capture.ps1 -BuildFolder .\dist\preview -Destination .\dist\images
.\msix\Integration.ps1 -Original 'D:\copy\level0' -Globals 'D:\copy\globalgamemanagers.assets'
```

The default unsigned preview has a placeholder identity. Do not distribute, submit or install it as a production app. Run [the offline window test](./Test-Window.ps1) in 64-bit Windows PowerShell with `-STA` to check both languages at 100%, 125%, 150% and 200% scaling. Capture uses the unpacked app with a compatible local installation to produce Overview, Steam and sign-in screenshots in both languages. The package contains no game files. The isolated [synthetic launch tests](./Test-SteamLaunch.ps1) use [purpose-built sample data](./SyntheticScene.cs).

## Store submission

Before building the submission package, reserve the exact product name and obtain the three public manifest fields in [Partner Center](https://partner.microsoft.com/dashboard/apps-and-games/overview). Use an external JSON file with the keys `Name`, `Publisher`, `PublisherDisplayName` and `DisplayName`. The first three values must match Product identity. The fourth is the exact reserved product name. No secrets are needed.

```powershell
.\msix\Build.ps1 -ToolsDir $sdk -OutputDir .\dist\store -Version 2.4.0.0 -IdentityFile D:\private\identity.json
```

Retest the final identity and version on a clean Windows device. Check the Windows App Certification Kit report independently of the deployment job. The owner reviews [listing copy](./Store-listing.md), [privacy](./PRIVACY.md), [certification notes](./Certification.md), screenshots, rights, age ratings, markets and availability, then confirms submission in Partner Center. The Store handles distribution signing after certification. Store signing does not cover standalone GitHub downloads.

---

# 微软商店版本

**[从微软商店安装或更新 Hover Transparency Helper](https://apps.microsoft.com/detail/9N4TP2MHV8LW)（推荐）**

商店链接指向最新已发布版本。**v2.3（`2.3.0.0`）** 已在商店推出深色界面。本指南也介绍 **v2.4（`2.4.0.0`）** 的系统托盘功能，该版本通过微软认证并发布后可从商店获取。使用托盘前，请核对已安装的版本。GitHub 上仍提供原版 [v1 源码](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/v1)和 [v2 安装包](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2)。

## 使用

需使用非 S 模式的 Windows x64 桌面系统，已安装 .NET Framework 4.8、Steam 及本地 Windows 版 Bongo Cat。先运行一次游戏。修改前关闭游戏，并确认当前用户有游戏数据目录的写入权限。

在深色侧栏选择**概览**，将鼠标移到猫爪上即可预览半透明效果，预览不会修改文件。把鼠标移到标题上，或按 **Tab** 将焦点移到对应按钮，即可查看说明。鼠标悬停在**帮助**上可查看已识别的游戏构建号。点圆形箭头可刷新状态。

- **概览**已移除绿色状态标记。悬停半透明关闭时，主按钮显示**开启并启动**，开启时显示**检查并启动**。游戏不可用时可选择**查看详情**。确认启动后，工具会验证场景和 Unity 元数据。需要修改时先备份原文件，再改动 `BongoCat_Data\level0` 中的两个悬停标记。工具随后通过 Steam 启动游戏，保留原有的 Steam 启动选项。
- 打开 **Steam 设置 → 自动检查** 可在每次通过 Steam 库或原有桌面快捷方式启动前检查一次。请先退出 Steam 和游戏。从任何 GitHub 版本切换前，请先停用旧版检查器和登录快捷方式，保留 `Documents\BongoCatHover\Backups` 中的备份。自动设置遇到已有的其他启动参数会停止。
- 通过**复制启动选项**可在 Steam 运行时手动设置。先保存已有选项并处理冲突。若关联不可用，请检查 Windows 应用执行别名。MSIX 不会向“文档”目录另装可执行文件。
- Steam 使用 `HoverTransparencyHelper.exe` 注册别名和 `--steam %command%` 启动程序，仅针对应用 `3419430`。遇到无法识别的游戏结构时跳过修改。最近一次结果保存在 `Documents\BongoCatHover\store-status.txt`。选中游戏窗口并按 **F4** 可临时关闭效果。

## 通过系统托盘退出 Bongo Cat

**需要 2.4.0.0 或更高版本。** 可从**概览**启动游戏，通过已启用**自动检查**的 Steam 启动，或在登录 Windows 时使用**自动启动**。

1. 要将猫咪留在桌面上，同时隐藏任务栏按钮，请打开游戏内的**设置 → 系统**，取消勾选**任务栏图标**。在游戏内重新勾选**鼠标悬停时半透明**后，任务栏按钮可能再次出现。
2. 要退出游戏，请右键单击 Windows 时钟旁系统托盘中的 **Bongo Cat** 图标，选择**退出 Bongo Cat**。若没有看到图标，请展开隐藏的图标。此命令会请求游戏正常关闭。若游戏仍在运行，请使用游戏内的退出功能。

包内的 `BongoCatTray.exe` 仅在游戏运行期间保留，不添加新的启动项。直接运行 `BongoCat.exe` 时可能没有托盘图标。从“概览”单次启动时，工具最多等待游戏启动 60 秒。若更新耗时更久，请等更新完成，再通过已启用**自动检查**的 Steam 重新启动游戏。

## 登录 Windows 时启动 Bongo Cat

**默认关闭。** 登录启动与“Steam 设置”中的启动检查相互独立。开启登录启动不会改动 Steam 启动选项。两个页面的开关均以蓝灰色、滑块居右表示开启，深灰色、滑块居左表示关闭。

1. 停用旧版 Bongo Cat 登录启动项，包括 GitHub 版创建的启动快捷方式。只保留一种登录时启动游戏的方式。
2. 打开**登录启动 → Windows 设置**，在**设置 → 应用 → 启动**中自行启用 Steam，并确认能登录 Steam。工具不会替你更改 Steam 自启动设置。
3. 回到**登录启动**，打开**自动启动**并确认。若开关位置显示**刷新**，请在 Windows 的“启动应用”中检查 **Hover Transparency Helper**。若曾在这里禁用此项，请重新启用，再回到工具选择**刷新**。若设置由组织管理，请联系管理员。

登录时，Windows 会启动包内的 `HoverLogin.exe`。它等当前会话中的 Steam 运行满 15 秒，再检查游戏是否安装完整、更新是否完成。总计最多等待 120 秒。若仍未就绪，则跳过本次登录启动。就绪后，工具会检查悬停半透明，在兼容的游戏版本上按需备份并应用设置，然后打开本机游戏。登录启动程序会跳过重复启动，处理完成后退出。在 v2.4 中，独立的托盘图标会保留至游戏退出。

**登录后没有看到猫咪？** 选择**登录启动 → 排查问题**，查看“文档”下的 `BongoCatHover\store-status.txt`。在应用内启用时，工具会检查 `BongoCat.exe` 的兼容性设置，包括通过本机 WMI 只读查询该游戏的设置。若 Windows 要求提升权限（错误 740），登录程序会停止，不会申请管理员权限。请在 Steam 中浏览游戏文件，右键打开 **BongoCat.exe → 属性 → 兼容性**，取消勾选**以管理员身份运行此程序**并应用。请保持 Windows 用户账户控制开启。若组织要求以管理员身份运行游戏，请保持登录启动关闭。

## 还原和卸载

1. 在**登录启动**中确认**自动启动**已关闭。退出 Steam 和游戏，为每个已关联的 Steam 账户分别关闭 **Steam 设置 → 自动检查**。也可在 Steam 的 Bongo Cat 启动选项里仅移除本工具对应的命令。
2. 选择**概览 → 还原原版**。工具只接受完全匹配的已验证备份。若无法还原，请保留备份并通过 Steam 验证游戏文件。
3. 确认不依赖本工具也能正常启动游戏，再通过 Windows 设置卸载应用。“文档”目录下的备份和最近一次启动记录由用户自行保留或删除。
4. 若先卸载了本工具，Windows 已删除包内登录启动任务和执行别名。请先在 Steam 中移除失效的启动选项再启动游戏。

## 构建和验证

请使用 64 位 Windows PowerShell 5.1（`-STA`）、x64 Windows SDK 工具和上方英文部分的命令。构建[托盘程序](../tray)还需包含 `gcc`、`windres` 和 `objdump` 的 x64 MinGW-w64。必要时，将 `BONGOCAT_MINGW_BIN` 设为工具链的 `bin` 文件夹。默认构建使用预览标识，不能作为正式应用安装、发布或上传。[离屏窗口测试](./Test-Window.ps1)覆盖中英文和 100%、125%、150%、200% 四档缩放。截图脚本需要本机已安装兼容的游戏，会为概览、Steam 设置和登录启动分别生成中英文截图。隔离启动测试使用合成数据，不需要将游戏文件上传到仓库。

## 上架

请在 [Partner Center](https://partner.microsoft.com/dashboard/apps-and-games/overview) 预留应用名称，将产品标识中的三项公开字段及预留名称写入仓库外的 JSON 文件，分别对应 `Name`、`Publisher`、`PublisherDisplayName` 和 `DisplayName`。使用上方带 `-IdentityFile` 的命令生成正式候选包，重新测试并核对 Windows 应用认证工具包的独立报告。所有者须核对[商店文案](./Store-listing.md)、[隐私政策](./PRIVACY.md)、[审核说明](./Certification.md)、截图、权利、年龄分级、市场和可用性，最后在微软页面亲自确认提交。商店审核后的签名仅适用于商店分发的包。
