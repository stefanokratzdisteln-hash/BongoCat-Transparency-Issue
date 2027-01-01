# Hover Transparency Helper

## English (United States)

### Short description

Keep Bongo Cat translucent on hover and optionally start it at Windows sign-in. Requires Steam and Bongo Cat.

### Description

Requires the Steam desktop client and a separately installed Windows copy of Bongo Cat. Install the game in a local Steam library and run it once. Windows in S mode is not supported.

Choose Check and play to make the cat fade when your pointer moves over it. The helper backs up the original scene before making changes and starts the game through Steam.

For checks on every Steam launch, turn on Enable checks in Steam setup. After updates, the helper reapplies the setting only when it recognizes the game files.

Want the cat to appear when you sign in? Set Steam to start with Windows, disable older Bongo Cat startup shortcuts, then choose Windows sign-in → Enable at sign-in. This option is off by default. After Steam has run for 15 seconds, the helper checks that the game is fully installed and up to date. It waits up to 120 seconds in total and skips this sign-in if the game is still unavailable.

The helper needs write access to two local settings in BongoCat_Data\level0. Steam setup changes only Bongo Cat’s launch option for the selected account. The sign-in check reads local compatibility settings and never requests administrator access. For error 740, open BongoCat.exe → Properties → Compatibility and clear “Run this program as an administrator”.

The helper exits after launch and collects no telemetry. Focus the game and press F4 if you cannot click the cat. Before uninstalling, disable sign-in launch and Steam checks for each linked account, then choose Restore original.

Independent utility. Not affiliated with or endorsed by Valve or the game developer. Compatibility with future game versions is not guaranteed.

### Features

- See whether the local hover setting is enabled.
- Check once and play through Steam, or enable checks on every Steam launch.
- Optionally launch Bongo Cat when you sign in to Windows.
- Restore the original only when a matching backup can be verified.
- Switch between English and Simplified Chinese.

### Screenshot captions

1. Check the current hover setting and restore a verified original.
2. Link the helper to Steam, copy the launch option or disable checks.

### Release notes

2.2.0.0 adds optional launch at Windows sign-in, waits for Steam and game updates, and explains how to resolve error 740. The new option is off by default.

## 简体中文（中国）

### 简短描述

让鼠标悬停时猫咪自动变淡，还可选择登录 Windows 后启动游戏。需已安装 Steam 和 Bongo Cat。

### 应用描述

需要 Steam 桌面客户端及单独安装的 Windows 版 Bongo Cat。请在本机 Steam 游戏库中安装游戏，并至少运行一次。不支持处于 S 模式的 Windows。

选择“检查并启动”，让鼠标移到猫咪上时猫咪自动变淡。工具会在修改前备份原始场景，然后通过 Steam 启动游戏。

如果希望每次从 Steam 启动前都检查，请选择“Steam 设置 → 启用启动检查”。游戏更新后，工具只在确认文件结构兼容时重新应用设置。

想让猫咪在登录 Windows 后自动出现？请先自行设置 Steam 随 Windows 启动，停用旧版 Bongo Cat 启动快捷方式，再选择“登录启动 → 启用登录启动”。此功能默认关闭。Steam 运行满 15 秒后，工具会检查游戏是否安装完整、更新是否完成。总计最多等待 120 秒，仍未就绪则跳过本次启动。

工具需要写入本机 BongoCat_Data\level0 中的两项设置。“Steam 设置”仅修改所选账户中 Bongo Cat 的启动选项。登录启动功能只读检查游戏的兼容性设置，不申请管理员权限。遇到错误 740，请在 BongoCat.exe → 属性 → 兼容性中取消勾选“以管理员身份运行此程序”。

工具在启动游戏后退出，不收集遥测数据。若无法点击猫咪，请选中游戏窗口并按 F4。卸载前，请停用登录启动，并为每个关联的 Steam 账户停用启动检查，再选择“还原原版”。

本工具由第三方独立开发，与 Valve 和游戏开发者无关联，也未获得其背书。后续游戏版本可能需要重新适配。

### 主要功能

- 查看本地悬停半透明的开启状态。
- 按需检查并通过 Steam 启动，或选择每次从 Steam 启动前检查。
- 可选择登录 Windows 后自动启动 Bongo Cat。
- 仅在备份与待还原内容匹配时恢复原版。
- 支持简体中文和英文切换。

### 截图说明

1. 查看悬停设置，并通过已验证的备份还原原版。
2. 关联 Steam、复制启动选项或停用启动检查。

### 版本说明

2.2.0.0 新增可选的 Windows 登录启动功能，会等待 Steam 启动和游戏更新，并提供错误 740 的处理指引。新功能默认关闭。
