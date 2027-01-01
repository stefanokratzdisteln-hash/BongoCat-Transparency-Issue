# Partner Center review notes · 2.4.0.0

[English](#notes-for-certification) · [简体中文](#审核说明)

## Notes for certification

Hover Transparency Helper 2.4.0.0 for Windows x64 outside S mode. No helper login, payment or telemetry. Process.Start opens Steam, verified BongoCat.exe, packaged BongoCatTray.exe, backups or Startup settings. No executable downloads.

1. Without the game, try the paw preview, Help and language selector in Overview. Viewing status makes no changes.
2. Install Steam and Bongo Cat (App ID 3419430) in a writable local library. Run the game once, close it and refresh Overview. Known build 27626659.
3. Confirm Enable and play or Check and play. If needed, the helper backs up the scene in Documents\BongoCatHover\Backups and sets two flags in BongoCat_Data\level0. Hover over the cat, then move away. Press F4 with the game focused if needed.
4. The helper waits up to 60 seconds for an Overview launch. Optionally hide the taskbar icon in the game's Settings → System. Toggling hover in-game may bring it back. Right-click the Bongo Cat tray icon and select Exit Bongo Cat. The tray app requests a normal close and exits with the game. No new startup entry. Direct game launches may skip the tray.
5. Close Steam and the game. Turn on Steam setup → Automatic checks. Use Copy launch option for manual setup. Preserve other launch options. Launch from Steam and repeat the tray test. Unknown layouts are skipped. Use this route after long updates.
6. Optional Windows sign-in is off by default. Disable older shortcuts, enable Steam in Startup apps and turn on Windows sign-in → Automatic launch. Sign out and back in. HoverLogin.exe waits for Steam to run for 15 seconds and for updates (120 seconds total), then launches if ready. Repeat the tray test. See Documents\BongoCatHover\store-status.txt and Troubleshoot for error 740. Keep UAC on.
7. Turn off Automatic launch. Close Steam and the game, turn off Automatic checks per account and choose Restore original with a verified backup. Uninstall in Windows Settings. Backups remain in Documents.

## Restricted capability justification

### runFullTrust

This WinForms utility needs runFullTrust to access the local Steam library and launch the verified game. With consent it backs up the scene and changes two hover flags. Steam setup edits only app 3419430’s launch option with Steam closed. Sign-in launch is off by default. Enabling it checks only BongoCat.exe compatibility flags via read-only local registry and WMI queries. The packaged tray process checks for the local game and sends a normal close request only when the user selects Exit Bongo Cat. No elevation, service, driver or telemetry.

## Windows App Certification Kit compatibility note

The optional Blocked executables check may flag System.Diagnostics.Process.Start. The helper opens Steam with a fixed game URI, runs the packaged BongoCatTray.exe, starts the verified installed BongoCat.exe from Steam or at sign-in, and can open the backups folder in Explorer or the Windows Startup apps settings page. These actions require desktop Windows outside S mode. The app does not download or install executables. All helper code is in the package.

---

## 审核说明

Hover Transparency Helper 2.4.0.0 适用于非 S 模式的 Windows x64。工具无需登录或付费，不收集遥测数据，不索取 Steam 凭据，不含游戏代码或素材，也不下载可执行文件。工具通过 Process.Start 打开 Steam、经验证的 BongoCat.exe、包内的 BongoCatTray.exe、备份目录或 Windows 启动应用设置。

1. 未安装游戏时可在“概览”试用猫爪预览、帮助和语言切换。查看状态不会修改文件。
2. 安装 Steam 和 Bongo Cat（应用编号 3419430），游戏库需在本机且可写。先运行游戏一次，关闭游戏并刷新“概览”。已知兼容的游戏构建号为 27626659。
3. 选择“开启并启动”或“检查并启动”并确认。需要修改时，工具会先将原场景备份到“文档”下的 BongoCatHover\Backups，再更改 BongoCat_Data\level0 中的两个标记。将鼠标移到猫咪上，再移开。需要时选中游戏窗口并按 F4。
4. 从“概览”启动时，工具最多等待游戏启动 60 秒。可在游戏的“设置 → 系统”中取消勾选“任务栏图标”。重新勾选“鼠标悬停时半透明”可能使任务栏按钮再次出现。右键单击系统托盘中的 Bongo Cat 图标，选择“退出 Bongo Cat”。工具请求游戏正常关闭，游戏退出后托盘程序自动结束。此功能不增加启动项。直接运行游戏 EXE 时可能没有托盘图标。
5. 退出 Steam 和游戏，打开“Steam 设置 → 自动检查”。需要手动设置时可选择“复制启动选项”，保留原有参数。从 Steam 启动游戏并重复托盘测试。无法识别的游戏文件保持原样。若单次启动时更新耗时过长，更新完成后可用此方式重新启动。
6. 登录启动默认关闭。请停用旧的游戏启动快捷方式，在 Windows 启动应用中启用 Steam，再打开“登录启动 → 自动启动”。注销并重新登录 Windows。HoverLogin.exe 等待 Steam 运行满 15 秒并确认更新完成，总计最多等待 120 秒。就绪后启动游戏，再次测试托盘。遇到错误 740 请查看“文档”下的 BongoCatHover\store-status.txt 和“排查问题”。请保留 Windows 用户账户控制。
7. 关闭“自动启动”。退出 Steam 和游戏，为每个关联账户关闭“自动检查”，选择“还原原版”并使用已验证的备份还原。最后从 Windows 设置卸载工具。备份保留在“文档”中。

## 受限功能说明

### runFullTrust 的用途

此应用使用 .NET Framework 和 WinForms。它需要 runFullTrust 才能定位本机 Steam、读取游戏元数据并以当前用户身份启动游戏。经用户确认后，应用将原场景备份至“文档”，再修改两个已验证的悬停标记。可选的 Steam 设置仅在 Steam 已关闭时修改应用 3419430 的启动选项。独立的 Windows 登录启动任务默认关闭。用户在应用内启用时，工具通过本机注册表和 WMI 只读检查 BongoCat.exe 的管理员权限要求。包内的托盘程序检查本机游戏的运行状态，仅在用户选择“退出 Bongo Cat”时请求游戏正常关闭。应用不会修改兼容性设置、申请提权、安装服务或驱动，也不会发送遥测数据。

## Windows 应用认证工具包兼容性说明

可选的“被阻止的可执行文件”检查可能标记 System.Diagnostics.Process.Start。工具使用固定的游戏 URI 打开 Steam，运行包内的 BongoCatTray.exe，可在从 Steam 启动或登录 Windows 时运行已验证路径的 BongoCat.exe，也可在资源管理器中打开备份目录或显示 Windows 启动应用设置。需要非 S 模式的 Windows 桌面环境。工具不下载或安装可执行文件，全部工具代码都在程序包内。

## Listing links

- [Privacy policy](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/blob/msix-store/msix/PRIVACY.md)
- [Support](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/issues)
- [Source and license](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/msix-store)
