# Privacy policy for Hover Transparency Helper

[English](#privacy-policy-for-hover-transparency-helper) · [简体中文](#隐私政策)

This is an independent Windows desktop utility for the Steam edition of Bongo Cat. It works locally without a helper account, advertising, analytics, cloud storage or a background service. It does not upload your files, account information or usage data to the developer.

## What the app accesses

- Steam installation and library paths, the active local account number if available, and Bongo Cat’s launch options are read to locate the game and show whether automatic checks are configured. The app can examine local Steam account folders to identify a unique configuration. It does not request your password or Steam Guard code.
- The app reads the game manifest, scene and related Unity metadata. It checks whether Steam or the game is running to avoid changes at the wrong time.
- Version 2.2.0.0 adds an optional Windows sign-in task. The app reads its status from Windows. If you choose **Windows sign-in → Enable at sign-in**, the app checks the local compatibility flags for the installed `BongoCat.exe`. It reads the user and system registry settings and can use a read-only Windows Management Instrumentation (WMI) query on this PC to confirm the current user's setting for that file. It leaves compatibility settings and User Account Control unchanged.
- Sign-in launch is off by default. If you turn it on, Windows runs the packaged helper at sign-in. It checks the Steam process path, Windows session and process start time. After Steam has run for at least 15 seconds, the helper checks whether installation and updates are complete. It waits up to 120 seconds in total, skips the launch if still waiting, and exits. This feature leaves Steam’s startup setting and launch options unchanged.
- Only after you choose an action can it change the two local hover flags in the game scene or add or remove the helper’s launch option for Steam app `3419430`. Enabling the launch option authorizes checks on later launches until you remove it. Manual setup copies the launch option, including the Windows user path, to your clipboard.

## What stays on the device

The helper uses the Windows user’s Documents folder under `BongoCatHover`. It keeps verified original scenes in `Backups` and writes the latest Steam or sign-in launch result to `store-status.txt`. Diagnostic messages can contain local paths. Backups can be shared with an earlier installation of this helper. These files use the folder’s existing Windows access permissions. Windows folder or clipboard synchronization can copy data if you have enabled those services.

No game file is included in the app. Steam, Bongo Cat and the Microsoft Store work independently and can use a network under their own policies. See [Valve’s privacy policy](https://store.steampowered.com/privacy_agreement/) and [Microsoft’s privacy statement](https://privacy.microsoft.com/privacystatement).

## Your controls

Turn off automatic launch with **Windows sign-in → Disable at sign-in** or disable **Hover Transparency Helper** in **Windows Settings → Apps → Startup**. You control whether Steam starts with Windows. If the game requires administrator privileges, the helper stops. Only you or your administrator can change the game’s compatibility settings.

For each configured Steam account, remove the helper’s launch option using **Steam setup → Disable checks** with Steam and Bongo Cat closed. Alternatively, remove the helper’s line in Bongo Cat’s Steam properties. Choose **Overview → Restore original** before uninstalling. After verifying restoration, you can delete the helper’s status file and any backups you no longer need. Uninstalling the MSIX removes the app, its startup task and its alias. Independent Steam settings, game files and your Documents folder remain in place.

For privacy questions, use the [project support page](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/issues). Reports there are public. Do not post account IDs, usernames, full paths, game files, backups or unredacted logs. [GitHub’s privacy statement](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement) applies to that website.

---

# 隐私政策

Hover Transparency Helper 是适用于 Steam 版 Bongo Cat 的独立 Windows 桌面工具。工具在本机运行，无需注册工具账户，不含广告、统计分析、云存储或后台服务。工具不会向开发者上传文件、账户信息或使用数据。

## 应用访问的内容

- 工具读取 Steam 安装路径、游戏库路径、可用时的当前本地账户编号和 Bongo Cat 启动选项，用于定位游戏并显示启动检查的关联状态。为识别唯一配置，工具可能检查本机 Steam 账户目录。无需提供密码或 Steam 令牌验证码。
- 工具读取游戏清单、场景和相关 Unity 元数据，检查 Steam 和游戏的运行状态，以便在合适的时间执行操作。
- 2.2.0.0 版本新增可选的 Windows 登录启动任务。工具从 Windows 读取该任务的状态。如果你选择**登录启动 → 启用登录启动**，工具会检查本机已安装的 `BongoCat.exe` 的兼容性标记。它读取当前用户和系统的相关注册表设置，也可能通过本机 Windows 管理规范（WMI）只读查询当前用户对此游戏文件的设置。工具不会修改兼容性设置或用户账户控制。
- 登录启动默认关闭。启用后，Windows 会在你登录时运行包内的启动程序。程序检查 Steam 进程的路径、Windows 会话和启动时间，等 Steam 运行满 15 秒后再检查游戏是否安装完整、更新是否完成。总计最多等待 120 秒，超时会跳过本次启动并退出。此功能不会修改 Steam 自启动设置和游戏启动选项。
- 只有在你选择相应操作后，工具才会修改本地游戏场景中的两个悬停标记，或为 Steam 应用 `3419430` 添加或移除本工具的启动选项。启用启动选项后，工具会在后续启动时持续执行检查，直至你移除该选项。手动设置会将包含 Windows 用户路径的启动参数复制到剪贴板。

## 本机保留的内容

工具使用 Windows 用户“文档”目录下的 `BongoCatHover` 文件夹。已验证的原始场景保存在 `Backups` 中，最近一次 Steam 启动或 Windows 登录启动的结果写入 `store-status.txt`。诊断信息中可能包含本机路径。备份可与旧版工具共用。文件沿用所在目录的 Windows 访问权限。如果你启用了 Windows 文件夹或剪贴板同步，相应服务可能会复制这些内容。

本应用不附带游戏文件。Steam、Bongo Cat 和微软商店独立运行，可能根据各自政策使用网络。参见 [Valve 隐私政策](https://store.steampowered.com/privacy_agreement/)和[微软隐私声明](https://privacy.microsoft.com/privacystatement)。

## 如何管理数据

选择**登录启动 → 停用登录启动**，或在 **Windows 设置 → 应用 → 启动**中停用 **Hover Transparency Helper**。Steam 是否随 Windows 启动由你决定。若游戏要求管理员权限，工具会停止。游戏的兼容性设置由你或管理员自行管理。

请为每个已关联的 Steam 账户分别移除本工具的启动选项。关闭 Steam 和 Bongo Cat 后，选择**Steam 设置 → 停用启动检查**，也可以手动在 Bongo Cat 的 Steam 属性中移除本工具对应的启动参数。卸载前，请在**概览 → 还原原版**中恢复原始文件。确认还原后，可删除本工具的状态文件和不再需要的备份。卸载 MSIX 会移除应用、登录启动任务和执行别名，独立的 Steam 配置、游戏文件及文档目录中的资料仍会保留。

隐私问题请通过[项目支持页](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/issues)联系维护者。该页面公开可见，请勿发布账户编号、用户名、完整路径、游戏文件、备份或未经脱敏的日志。该网站适用 [GitHub 隐私声明](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement)。
