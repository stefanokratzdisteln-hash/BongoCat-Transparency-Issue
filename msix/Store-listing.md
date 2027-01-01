# Hover Transparency Helper

## English (United States)

### Short description

Keep Bongo Cat translucent on hover and optionally start it at Windows sign-in. Requires Steam and Bongo Cat.

### Description

Requires the Steam desktop client and a separately installed Windows copy of Bongo Cat. Install the game in a local Steam library and run it once. Windows in S mode is not supported.

In Overview, move your pointer over the paw to preview the effect. Move away to see it return to full opacity. To use it in the game, choose Enable and play if the setting is off or Check and play if it is already on. The helper backs up the original scene before making changes and starts the game through Steam.

For checks on every Steam launch, close Steam and the game, then turn on Automatic checks in Steam setup. After updates, the helper reapplies the setting only when it recognizes the game files.

Want the cat to appear when you sign in? Set Steam to start with Windows, disable older Bongo Cat startup shortcuts, then turn on Automatic launch under Windows sign-in. This option is off by default and works independently of Steam checks. After Steam has run for 15 seconds, the helper checks that the game is fully installed and updates have finished. It waits up to 120 seconds in total and skips this sign-in if the game is still unavailable.

The helper needs write access to two local settings in BongoCat_Data\level0. Steam setup changes only Bongo Cat’s launch option for the selected account. The sign-in check reads local compatibility settings and never requests administrator access. For error 740, open BongoCat.exe → Properties → Compatibility and clear “Run this program as an administrator”.

To keep the cat on your desktop while hiding its taskbar button, open Settings → System in Bongo Cat and turn off the taskbar icon option. Checking Translucent On Hover again in the game may bring the button back.

Launch from Overview, Steam with Automatic checks, or Windows sign-in with Automatic launch. Right-click the Bongo Cat icon in the Windows system tray and select Exit Bongo Cat to request a normal close. BongoCatTray.exe exits with the game and adds no startup entry. Running BongoCat.exe directly may skip the tray icon. For a single launch from Overview, the helper waits up to 60 seconds for the game. If a longer update delays startup, let it finish and relaunch through Steam with Automatic checks on.

The helper collects no telemetry. Focus the game and press F4 if you cannot click the cat. Before uninstalling, turn off Automatic launch, close Steam and the game, turn off Automatic checks for each linked account, then choose Restore original.

Independent utility. Not affiliated with or endorsed by Valve or the game developer. Compatibility with future game versions is not guaranteed.

### Features

- Preview the fade on the paw. Hover over a heading or use Tab to read a tip.
- Request a normal game exit from the Windows system tray, even with the taskbar button hidden.
- Check once and play through Steam, or turn on Automatic checks for every Steam launch.
- Optionally launch Bongo Cat when you sign in to Windows.
- Restore the original only when a matching backup can be verified.
- Switch between English and Simplified Chinese.

### Screenshot captions

1. Preview the fade, launch through Steam or restore a verified backup.
2. Turn Automatic checks on or off, or copy the launch option for manual setup.
3. Set up Automatic launch at Windows sign-in and troubleshoot startup.

### Release notes

2.4.0.0 adds a Windows system tray icon for launches from Overview, Steam with Automatic checks, and Windows sign-in with Automatic launch. Right-click the icon and choose Exit Bongo Cat to request a normal close. The icon disappears when the game exits. No new startup entry is added.

## 简体中文（中国）

### 简短描述

让鼠标悬停时猫咪自动变淡，还可选择登录 Windows 后启动游戏。需已安装 Steam 和 Bongo Cat。

### 应用描述

需要 Steam 桌面客户端及单独安装的 Windows 版 Bongo Cat。请在本机 Steam 游戏库中安装游戏，并至少运行一次。不支持处于 S 模式的 Windows。

在“概览”中把鼠标移到猫爪上即可预览半透明效果，移开后恢复。要在游戏中使用此效果，请选择“开启并启动”。若已开启，按钮显示“检查并启动”。工具会在修改前备份原始场景，然后通过 Steam 启动游戏。

如果希望每次从 Steam 启动前都检查，请先退出 Steam 和游戏，再打开“Steam 设置”中的“自动检查”。游戏更新后，工具只在确认文件结构兼容时重新应用设置。

想让猫咪在登录 Windows 后自动出现？请先自行设置 Steam 随 Windows 启动，停用旧版 Bongo Cat 启动快捷方式，再打开“登录启动”中的“自动启动”。此功能默认关闭，与 Steam 启动检查相互独立。Steam 运行满 15 秒后，工具会检查游戏是否安装完整、更新是否完成。总计最多等待 120 秒，仍未就绪则跳过本次启动。

工具需要写入本机 BongoCat_Data\level0 中的两项设置。“Steam 设置”仅修改所选账户中 Bongo Cat 的启动选项。登录启动功能只读检查游戏的兼容性设置，不申请管理员权限。遇到错误 740，请在 BongoCat.exe → 属性 → 兼容性中取消勾选“以管理员身份运行此程序”。

想让猫咪留在桌面上，同时隐藏任务栏按钮？请打开游戏内的“设置 → 系统”，取消勾选“任务栏图标”。在游戏内重新勾选“鼠标悬停时半透明”后，任务栏按钮可能再次出现。

从“概览”启动游戏、通过已启用“自动检查”的 Steam 启动游戏，或登录 Windows 时自动启动游戏，均可使用托盘功能。右键单击 Windows 系统托盘中的 Bongo Cat 图标，选择“退出 Bongo Cat”，即可请求正常关闭游戏。BongoCatTray.exe 随游戏退出，不添加新的启动项。直接运行 BongoCat.exe 时可能没有托盘图标。从“概览”单次启动时，工具最多等待游戏启动 60 秒。若更新耗时更久，请等更新完成，再通过已启用“自动检查”的 Steam 重新启动游戏。

工具不收集遥测数据。若无法点击猫咪，请选中游戏窗口并按 F4。卸载前，请关闭“自动启动”，退出 Steam 和游戏，为每个关联的 Steam 账户关闭“自动检查”，再选择“还原原版”。

本工具由第三方独立开发，与 Valve 和游戏开发者无关联，也未获得其背书。后续游戏版本可能需要重新适配。

### 主要功能

- 将鼠标移到猫爪上预览半透明效果。指向标题或按 Tab 可查看说明。
- 即使隐藏了任务栏按钮，也能通过 Windows 系统托盘请求正常关闭游戏。
- 按需检查并通过 Steam 启动，或选择每次从 Steam 启动前检查。
- 可选择登录 Windows 后自动启动 Bongo Cat。
- 仅在备份与待还原内容匹配时恢复原版。
- 支持简体中文和英文切换。

### 截图说明

1. 预览半透明效果，通过 Steam 启动游戏，或使用已验证的备份还原原版。
2. 开启或关闭“自动检查”，也可复制启动选项进行手动设置。
3. 设置登录 Windows 时自动启动游戏，或排查启动问题。

### 版本说明

2.4.0.0 新增 Windows 系统托盘图标。通过“概览”、已启用“自动检查”的 Steam 或已启用“自动启动”的 Windows 登录方式启动游戏后，右键单击托盘图标，选择“退出 Bongo Cat”即可请求正常关闭游戏。游戏退出后图标自动消失，无需新增启动项。
