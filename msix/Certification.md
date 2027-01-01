# Partner Center review notes · 2.3.0.0

[English](#notes-for-certification) · [简体中文](#审核说明)

## Notes for certification

Hover Transparency Helper 2.3.0.0 updates the Windows x64 desktop interface. It requires no helper account, payment or service, never requests Steam credentials and includes no game code or assets.

1. Without the game, open Overview and try the paw preview, Help and language selector. Hover over a heading or Tab to its action for details. Viewing status makes no changes.
2. Install Steam and Bongo Cat (App ID 3419430) in a writable local library. Run the game once, close it and refresh Overview. Build 27626659 is known to work.
3. The main button replaces the green badge. Choose Enable and play if off or Check and play if on. Confirm. If needed, the helper backs up the scene in Documents\BongoCatHover\Backups and sets two hover flags in BongoCat_Data\level0. Steam opens the game. Hover over the cat, then move away. Press F4 with the game focused if needed.
4. Optional Steam setup. Close Steam and the game. Turn on Automatic checks. For ambiguous accounts use Copy launch option in Bongo Cat's Steam properties. Preserve other options. On Steam launch the helper checks once, skips unknown layouts and exits.
5. Windows sign-in is separate and off by default. Disable older Bongo Cat startup shortcuts and enable Steam in Windows Startup apps. Under Windows sign-in, turn on Automatic launch. Windows settings and policy apply.
6. Sign out and back in. HoverLogin.exe waits for Steam to run for 15 seconds and checks installation and updates. It checks hover, opens the game once and exits. It stops waiting after 120 seconds. See Documents\BongoCatHover\store-status.txt.
7. For error 740 see Troubleshoot. If allowed, clear Run this program as an administrator in BongoCat.exe → Properties → Compatibility. Keep UAC on.
8. Turn off Automatic launch. Close Steam and the game, turn off Automatic checks per account and choose Restore original with a verified backup. Uninstall in Windows Settings. Backups remain in Documents.

## Restricted capability justification

### runFullTrust

This WinForms utility needs runFullTrust to access the local Steam library and launch the verified game. With consent it backs up the scene and changes two hover flags. Steam setup edits only app 3419430’s launch option with Steam closed. Sign-in launch is off by default. Enabling it checks only BongoCat.exe compatibility flags via read-only local registry and WMI queries. No elevation, service, driver or telemetry.

## Windows App Certification Kit compatibility note

The optional Blocked executables check may flag System.Diagnostics.Process.Start. The helper opens Steam with a fixed game URI, starts the verified installed BongoCat.exe from Steam or at sign-in, and can open the backups folder in Explorer or the Windows Startup apps settings page. These actions require desktop Windows outside S mode. The app does not download or install executables. All helper code is in the package.

---

## 审核说明

Hover Transparency Helper 2.3.0.0 是独立的 Windows x64 桌面工具。本次更新调整了界面。无需工具账户、付费、订阅或后台服务。工具不索取 Steam 登录凭据，不附带游戏代码或素材。

1. 未安装游戏时打开“概览”。可将鼠标移到猫爪上预览效果，选择“查看详情”“帮助”或切换语言。鼠标悬停在标题上或按 Tab 聚焦对应按钮可查看说明。查看状态不会修改文件。
2. 在本机可写的游戏库中安装 Steam 桌面客户端和 Bongo Cat（应用编号 3419430）。先运行游戏一次，再关闭游戏并刷新“概览”。已知兼容的游戏构建号为 27626659。将鼠标移到“帮助”上可查看已识别的构建号。
3. “概览”已移除绿色状态标记。根据当前状态选择“开启并启动”（关闭时）或“检查并启动”（开启时），然后确认。工具验证 Unity 场景布局。若需修改，会先将原文件备份到“文档”下的 BongoCatHover\Backups，再更改 BongoCat_Data\level0 中的两个悬停标记。游戏通过 Steam 启动后，将鼠标移到猫咪上，再移开。需要时选中游戏窗口并按 F4。
4. 可选的 Steam 启动检查需要先退出游戏和 Steam。在“Steam 设置”中打开“自动检查”并确认。若无法确定 Steam 账户，可选择“复制启动选项”并手动粘贴到 Bongo Cat 的 Steam 属性中，保留其他已有参数。从 Steam 启动游戏，工具会验证路径，检查一次后退出。无法识别的文件保持原样。工具不自行更新。
5. “登录启动”默认关闭，与 Steam 启动检查相互独立。先停用旧版 Bongo Cat 启动快捷方式。选择“登录启动 → Windows 设置”，自行在“启动应用”中启用 Steam 并确认能登录 Steam。返回“登录启动”，打开“自动启动”并确认。若曾在 Windows 中禁用，请在“启动应用”中重新启用 Hover Transparency Helper，再回到应用选择“刷新”。工具遵循用户设置及组织策略。
6. 在测试设备上注销并重新登录 Windows。Windows 启动 HoverLogin.exe。当前会话的 Steam 运行满 15 秒后，工具检查游戏是否安装完整、更新是否完成。总计最多等待 120 秒，仍未就绪则跳过本次启动。就绪后，工具检查悬停设置，按需应用兼容的修改，启动游戏后退出。游戏已运行时会跳过。最近一次结果保存在“文档”下的 BongoCatHover\store-status.txt。
7. “登录启动 → 排查问题”提供错误 740 的处理指引。若 BongoCat.exe 要求提升权限，工具不会申请管理员权限。用户可自行在游戏文件的“属性 → 兼容性”中取消勾选“以管理员身份运行此程序”，也可保持登录启动关闭。请保留 Windows 用户账户控制。
8. 在“登录启动”中关闭“自动启动”。退出 Steam 和游戏后，对每个已关联的账户关闭“Steam 设置”中的“自动检查”，或手动仅删除本工具的启动选项。关闭游戏后选择“还原原版”，还原需要完全匹配的已验证备份。最后通过 Windows 设置卸载工具。备份保留在“文档”中。

## 受限功能说明

### runFullTrust 的用途

此应用使用 .NET Framework 和 WinForms。它需要 runFullTrust 才能定位本机 Steam、读取游戏元数据并以当前用户身份启动游戏。经用户确认后，应用将原场景备份至“文档”，再修改两个已验证的悬停标记。可选的 Steam 设置仅在 Steam 已关闭时修改应用 3419430 的启动选项。独立的 Windows 登录启动任务默认关闭。用户在应用内启用时，工具通过本机注册表和 WMI 只读检查 BongoCat.exe 的管理员权限要求。应用不会修改兼容性设置、申请提权、安装服务或驱动，也不会发送遥测数据。

## Windows 应用认证工具包兼容性说明

可选的“被阻止的可执行文件”检查可能标记 System.Diagnostics.Process.Start。工具使用固定的游戏 URI 打开 Steam，可在从 Steam 启动或登录 Windows 时运行已验证路径的 BongoCat.exe，也可在资源管理器中打开备份目录或显示 Windows 启动应用设置。需要非 S 模式的 Windows 桌面环境。工具不下载或安装可执行文件，全部工具代码都在程序包内。

## Listing links

- [Privacy policy](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/blob/msix-store/msix/PRIVACY.md)
- [Support](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/issues)
- [Source and license](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/msix-store)
