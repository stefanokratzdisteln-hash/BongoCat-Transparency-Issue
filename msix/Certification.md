# Partner Center review notes · 2.2.0.0

[English](#notes-for-certification) · [简体中文](#审核说明)

## Notes for certification

Hover Transparency Helper is an independent, offline Win32 desktop utility. It requires no helper account, payment, subscription, or background service. Its game-specific functionality requires the Windows Steam client and a separate local installation of Bongo Cat (Steam App ID 3419430). No Steam account credentials are requested or bundled. No game code or game assets are distributed.

1. Launch the app without Steam. The Overview page explains that the game is unavailable. Select Check details, Help or the language button. Reading status makes no changes.
2. With Steam and a compatible local copy of Bongo Cat installed, run the game once, then close it. The app needs write access to that game data folder. Refresh Overview. The UI displays the Steam build number and current state. A known compatible game build is 27626659.
3. Choose Check and play and review the confirmation. This checks the Unity scene layout and, if needed, saves the original under Documents\BongoCatHover\Backups before changing the two hover values in BongoCat_Data\level0. Steam starts Bongo Cat. Hover the pointer over the cat and move it away. Press F4 while focused if needed.
4. To test the optional launch integration, exit the game and Steam. Select Steam setup, Enable checks and confirm. If there are multiple ambiguous accounts, use Copy launch option and paste it into Bongo Cat's Steam properties instead. Do not overwrite unrelated launch options. Start the game through Steam. The packaged helper validates the game path, checks once and exits. A layout it cannot identify is left unchanged. The helper does not update itself.
5. Windows sign-in is independent of Steam setup and off by default. Disable any older Bongo Cat startup shortcut. Use Windows sign-in → Windows settings to enable Steam in Startup apps yourself. Ensure Steam can sign in. Return to the helper, select Enable at sign-in and confirm. If Windows has disabled the task, change Hover Transparency Helper in Startup apps and select Refresh. The app respects user and policy restrictions.
6. Sign out of Windows and sign back in on the test device. Windows starts HoverLogin.exe. After Steam has run for at least 15 seconds in this session, the helper checks for a complete game installation and finished updates. It waits up to 120 seconds total. If still waiting, it skips this sign-in. Otherwise it checks the hover setting, applies compatible changes if needed, starts the game and exits. It skips duplicates. Check Documents\BongoCatHover\store-status.txt for the latest result.
7. Windows sign-in → Troubleshoot explains error 740. If BongoCat.exe requires elevation, the helper does not request it. The user can clear “Run this program as an administrator” in the file's Properties → Compatibility, or leave sign-in disabled. Keep User Account Control on.
8. Select Disable at sign-in. Close Steam and the game, then use Disable checks on each linked account. Alternatively clear only this helper's launch option manually. Use Restore original with the game closed. Restoration requires an exact verified backup. Uninstall the app in Windows Settings. The user's backups remain in Documents.

## Restricted capability justification

### runFullTrust

This packaged .NET Framework WinForms app requires runFullTrust to locate a local Steam installation, read the game's metadata and start the game as the current user. With consent it backs up the local scene in Documents and changes two validated hover flags. Optional Steam setup changes only the launch option for App ID 3419430 while Steam is closed. The separate Windows startup task is disabled by default. When the user enables it in the app, a read-only local registry and WMI check looks for administrator requirements on BongoCat.exe. The app does not modify compatibility flags, elevate privileges, install services or drivers, or send telemetry.

## Windows App Certification Kit compatibility note

The optional Blocked executables check may flag System.Diagnostics.Process.Start. The helper opens Steam with a fixed game URI, starts the verified installed BongoCat.exe from Steam or at sign-in, and can open the backups folder in Explorer or the Windows Startup apps settings page. These actions require desktop Windows outside S mode. The app does not download or install executables. All helper code is in the package.

---

## 审核说明

Hover Transparency Helper 是独立的 Windows 桌面工具，无需工具账户、付费、订阅或后台服务。游戏相关功能需要安装 Steam 桌面客户端及独立的 Bongo Cat 游戏（Steam 应用编号 3419430）。工具不索取 Steam 登录凭据，不附带游戏代码或素材。

1. 未安装 Steam 时打开工具。“概览”会提示游戏不可用。可选择“查看详情”“帮助”或切换语言。查看状态不会修改文件。
2. 安装兼容的游戏版本后先运行一次，再关闭游戏。当前用户需有游戏数据目录写入权限。刷新“概览”可查看 Steam 构建号和当前状态。已知兼容的游戏构建号为 27626659。
3. 选择“检查并启动”并确认。工具验证 Unity 场景布局，若需修改，会先将原文件备份到“文档”下的 BongoCatHover\Backups，再更改 BongoCat_Data\level0 中的两个悬停标记。游戏通过 Steam 启动后，将鼠标移到猫咪上，再移开。需要时选中游戏窗口并按 F4。
4. 可选的 Steam 启动检查需要先退出游戏和 Steam。选择“Steam 设置 → 启用启动检查”并确认。若无法确定 Steam 账户，可选择“复制启动选项”并手动粘贴到 Bongo Cat 的 Steam 属性中，保留其他已有参数。从 Steam 启动游戏，工具会验证路径，检查一次后退出。无法识别的文件保持原样。工具不自行更新。
5. “登录启动”默认关闭，与 Steam 启动检查相互独立。先停用旧版 Bongo Cat 启动快捷方式。选择“登录启动 → Windows 设置”，自行在“启动应用”中启用 Steam 并确认能登录 Steam。返回应用选择“启用登录启动”并确认。若曾在 Windows 中禁用，请在“启动应用”中重新启用 Hover Transparency Helper，再回到应用选择“刷新”。工具遵循用户设置及组织策略。
6. 在测试设备上注销并重新登录 Windows。Windows 启动 HoverLogin.exe。当前会话的 Steam 运行满 15 秒后，工具检查游戏是否安装完整、更新是否完成。总计最多等待 120 秒，仍未就绪则跳过本次启动。就绪后，工具检查悬停设置，按需应用兼容的修改，启动游戏后退出。游戏已运行时会跳过。最近一次结果保存在“文档”下的 BongoCatHover\store-status.txt。
7. “登录启动 → 排查问题”提供错误 740 的处理指引。若 BongoCat.exe 要求提升权限，工具不会申请管理员权限。用户可自行在游戏文件的“属性 → 兼容性”中取消勾选“以管理员身份运行此程序”，也可保持登录启动关闭。请保留 Windows 用户账户控制。
8. 选择“停用登录启动”。退出 Steam 和游戏后，对每个已关联的账户选择“停用启动检查”，或手动仅删除本工具的启动选项。关闭游戏后选择“还原原版”，还原需要完全匹配的已验证备份。最后通过 Windows 设置卸载工具。备份保留在“文档”中。

## 受限功能说明

### runFullTrust 的用途

此应用使用 .NET Framework 和 WinForms。它需要 runFullTrust 才能定位本机 Steam、读取游戏元数据并以当前用户身份启动游戏。经用户确认后，应用将原场景备份至“文档”，再修改两个已验证的悬停标记。可选的 Steam 设置仅在 Steam 已关闭时修改应用 3419430 的启动选项。独立的 Windows 登录启动任务默认关闭。用户在应用内启用时，工具通过本机注册表和 WMI 只读检查 BongoCat.exe 的管理员权限要求。应用不会修改兼容性设置、申请提权、安装服务或驱动，也不会发送遥测数据。

## Windows 应用认证工具包兼容性说明

可选的“被阻止的可执行文件”检查可能标记 System.Diagnostics.Process.Start。工具使用固定的游戏 URI 打开 Steam，可在从 Steam 启动或登录 Windows 时运行已验证路径的 BongoCat.exe，也可在资源管理器中打开备份目录或显示 Windows 启动应用设置。需要非 S 模式的 Windows 桌面环境。工具不下载或安装可执行文件，全部工具代码都在程序包内。

## Listing links

- [Privacy policy](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/blob/msix-store/msix/PRIVACY.md)
- [Support](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/issues)
- [Source and license](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/msix-store)
