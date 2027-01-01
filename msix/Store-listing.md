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

The helper exits after launch and collects no telemetry. Focus the game and press F4 if you cannot click the cat. Before uninstalling, turn off Automatic launch, close Steam and the game, turn off Automatic checks for each linked account, then choose Restore original.

Independent utility. Not affiliated with or endorsed by Valve or the game developer. Compatibility with future game versions is not guaranteed.

### Features

- Preview hover transparency on the paw without changing game files.
- Hover over a heading or use Tab to focus its action and read a tip.
- Check once and play through Steam, or turn on Automatic checks for every Steam launch.
- Optionally launch Bongo Cat when you sign in to Windows.
- Restore the original only when a matching backup can be verified.
- Switch between English and Simplified Chinese.

### Screenshot captions

1. Preview the fade, launch through Steam or restore a verified backup.
2. Turn Automatic checks on or off, or copy the launch option for manual setup.
3. Set up Automatic launch at Windows sign-in and troubleshoot startup.

### Release notes

2.3.0.0 introduces a dark sidebar and a paw you can hover over to preview the fade. Hover over a heading or use Tab for tips. Separate switches control Automatic checks in Steam setup and Automatic launch at Windows sign-in.

## 简体中文（中国）

### 简短描述

让鼠标悬停时猫咪自动变淡，还可选择登录 Windows 后启动游戏。需已安装 Steam 和 Bongo Cat。

### 应用描述

需要 Steam 桌面客户端及单独安装的 Windows 版 Bongo Cat。请在本机 Steam 游戏库中安装游戏，并至少运行一次。不支持处于 S 模式的 Windows。

在“概览”中把鼠标移到猫爪上即可预览半透明效果，移开后恢复。要在游戏中使用此效果，请选择“开启并启动”。若已开启，按钮显示“检查并启动”。工具会在修改前备份原始场景，然后通过 Steam 启动游戏。

如果希望每次从 Steam 启动前都检查，请先退出 Steam 和游戏，再打开“Steam 设置”中的“自动检查”。游戏更新后，工具只在确认文件结构兼容时重新应用设置。

想让猫咪在登录 Windows 后自动出现？请先自行设置 Steam 随 Windows 启动，停用旧版 Bongo Cat 启动快捷方式，再打开“登录启动”中的“自动启动”。此功能默认关闭，与 Steam 启动检查相互独立。Steam 运行满 15 秒后，工具会检查游戏是否安装完整、更新是否完成。总计最多等待 120 秒，仍未就绪则跳过本次启动。

工具需要写入本机 BongoCat_Data\level0 中的两项设置。“Steam 设置”仅修改所选账户中 Bongo Cat 的启动选项。登录启动功能只读检查游戏的兼容性设置，不申请管理员权限。遇到错误 740，请在 BongoCat.exe → 属性 → 兼容性中取消勾选“以管理员身份运行此程序”。

工具在启动游戏后退出，不收集遥测数据。若无法点击猫咪，请选中游戏窗口并按 F4。卸载前，请关闭“自动启动”，退出 Steam 和游戏，为每个关联的 Steam 账户关闭“自动检查”，再选择“还原原版”。

本工具由第三方独立开发，与 Valve 和游戏开发者无关联，也未获得其背书。后续游戏版本可能需要重新适配。

### 主要功能

- 将鼠标移到猫爪上预览半透明效果，无需修改游戏文件。
- 鼠标悬停在标题上，或按 Tab 聚焦对应按钮，即可查看说明。
- 按需检查并通过 Steam 启动，或选择每次从 Steam 启动前检查。
- 可选择登录 Windows 后自动启动 Bongo Cat。
- 仅在备份与待还原内容匹配时恢复原版。
- 支持简体中文和英文切换。

### 截图说明

1. 预览半透明效果，通过 Steam 启动游戏，或使用已验证的备份还原原版。
2. 开启或关闭“自动检查”，也可复制启动选项进行手动设置。
3. 设置登录 Windows 时自动启动游戏，或排查启动问题。

### 版本说明

2.3.0.0 采用深色侧栏。将鼠标移到猫爪上可预览半透明效果，悬停在标题上或按 Tab 可查看说明。“Steam 设置”中的“自动检查”和“登录启动”中的“自动启动”可分别开关。
