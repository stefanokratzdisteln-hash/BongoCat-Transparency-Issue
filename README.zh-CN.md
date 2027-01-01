<p align="right">
  <a href="./README.md">English</a> · <strong>简体中文</strong>
</p>

# Bongo Cat Hover

<a href="https://apps.microsoft.com/detail/9N4TP2MHV8LW">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://get.microsoft.com/images/zh-cn%20light.svg">
    <img src="https://get.microsoft.com/images/zh-cn%20dark.svg" alt="从微软商店获取 Hover Transparency Helper" width="161" height="44">
  </picture>
</a>

让 Windows Steam 版 Bongo Cat（应用编号 `3419430`）默认开启**鼠标悬停时半透明**。把鼠标移到猫咪上，猫咪会变淡，移开后恢复。

**[从微软商店安装 Hover Transparency Helper](https://apps.microsoft.com/detail/9N4TP2MHV8LW)（推荐）**

**v2.2 已正式上架微软商店**，适用于 Windows x64，程序包版本为 `2.2.0.0`。商店负责签名和提供更新。新版支持登录 Windows 后自动启动 Bongo Cat，此功能默认关闭。

下方仍提供 GitHub v2.2 独立安装包以及原版 v1、v2 的下载链接。

[代码签名政策](./CODE_SIGNING.md) · [MIT 许可证](./LICENSE) · [Windows 构建结果](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/actions/workflows/windows.yml) · [全部版本](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases)

本工具由第三方制作，修改前会备份 `BongoCat_Data\level0`。只改动其中控制悬停开关和界面勾选标记的两个值，保留物品、进度、Steam 云同步、游戏更新和注册表偏好设置。[游戏开发者解释了重启时清除勾选的原因](https://steamcommunity.com/app/3419430/discussions/0/588437021425671820/)

> **如果无法点击猫咪**，请通过任务栏或 **Alt+Tab** 切回 Bongo Cat，再按 **F4**。这会关闭本次运行的悬停半透明，同时退出游戏模式。

## 悬停效果预览

<table align="center">
  <tr>
    <th align="center">鼠标移开</th>
    <th align="center">鼠标悬停</th>
    <th align="center">游戏内设置</th>
  </tr>
  <tr>
    <td align="center" valign="middle">
      <a href="./docs/screenshots/bongo-cat-normal.png"><img src="./docs/screenshots/preview/bongo-cat-normal.png" width="197" alt="猫咪和鼓正常显示，完全不透明"></a>
    </td>
    <td align="center" valign="middle">
      <a href="./docs/screenshots/bongo-cat-hover.png"><img src="./docs/screenshots/preview/bongo-cat-hover.png" width="219" alt="猫咪和鼓变为半透明，表情菜单仍清晰可见"></a>
    </td>
    <td align="center" valign="middle">
      <a href="./docs/screenshots/bongo-cat-settings.png"><img src="./docs/screenshots/bongo-cat-settings.png" width="190" alt="Bongo Cat 的交互设置中已勾选鼠标悬停时半透明"></a>
    </td>
  </tr>
</table>

在 Bongo Cat 中打开 **设置 → 交互设置**，确认已勾选 **鼠标悬停时半透明**。图中的 **1 秒**超时时间仅为示例。点击任意预览图可查看完整原图。

## 选择版本

| 版本 | 检查时机 | 登录 Windows 后的行为 |
| --- | --- | --- |
| **[微软商店版 v2.2](https://apps.microsoft.com/detail/9N4TP2MHV8LW)（推荐）** | 可单次检查，也可在每次通过 Steam 启动时检查。 | 可通过 Windows 启动任务自动启动游戏。 |
| [GitHub v2.2](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.2) | 启动时检查，按需修复后退出。 | 可通过当前 Windows 用户的快捷方式自动启动游戏。 |
| [v2 · 原版安装包](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2/BongoCat-Hover-v2-Setup-x64.exe) | 每次通过 Steam 启动前检查一次，随后退出。 | 不自动启动游戏。 |
| [v1 · 托盘常驻版](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/v1) | PowerShell 常驻托盘，每 10 秒检查一次。 | 启动托盘监控程序，保留 Steam 启动选项。 |

**只保留一套检查工具和一个登录启动项。** 如果现有方案已能正常开机启动，可继续使用。切换版本前，请先停用旧版检查器和登录启动项，并保留备份。[v2 校验文件](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2/SHA256SUMS.txt) · [v2 发布说明](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2) · [v2 源码](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/v2)

## 安装微软商店版

1. 通过 Steam 安装 Bongo Cat 并运行一次。退出游戏，在微软商店安装或更新 **Hover Transparency Helper**。
2. 选择**概览 → 检查并启动**可执行单次检查。如需在每次通过 Steam 启动时检查，请先退出 Steam 和游戏，再选择 **Steam 设置 → 启用启动检查**。
3. 卸载前，如果已启用登录启动，请先将其关闭。退出 Steam 和游戏，为每个已关联的账户选择 **Steam 设置 → 停用启动检查**，再选择**概览 → 还原原版**。最后从 Windows 设置卸载。[商店版指南](./msix/README.md) · [隐私政策](./msix/PRIVACY.md)

## 安装 GitHub v2.2 或 v2

[GitHub v2.2 安装包（Windows x64）](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2.2/BongoCat-Hover-v2.2-Setup-x64.exe) · [SHA-256 校验文件](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2.2/SHA256SUMS.txt) · [v2.2 发布说明](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.2)

GitHub v2.2 安装包**未经代码签名**，Windows 可能显示“未知发布者”。校验值可用于核对文件内容，无法验证发布者身份。[签名工作流](./.github/workflows/windows.yml)为独立签名版保留了 `v2.2-signed` 标签，须等 SignPath Foundation 批准并通过两项签名验证后才可发布。

请使用装有 .NET Framework 4.8 的 Windows x64 系统和本地 Steam 库。先安装 Bongo Cat 并至少运行一次。两个安装包都已包含编译好的启动器。

### 自动配置

1. 在同一版本的发布页下载安装包和 `SHA256SUMS.txt`，运行前核对 SHA-256。在下载目录中打开 PowerShell，执行下方命令。使用原版时，请将文件名换成 `BongoCat-Hover-v2-Setup-x64.exe`。
2. 保存其他游戏中的进度，然后正常退出 Bongo Cat 和 Steam。安装器不会主动关闭游戏。
3. 运行安装包，选择**安装或修复**。如果无法确定唯一的 Steam 账户，或 Bongo Cat 已有其他启动选项，安装器会停止自动配置。
4. 从 Steam 库或原有的 Steam 桌面快捷方式启动 Bongo Cat。先不要手动勾选，直接将鼠标移到猫咪上验证效果。直接运行 `BongoCat.exe` 会跳过检查。

```powershell
Get-FileHash -Algorithm SHA256 .\BongoCat-Hover-v2.2-Setup-x64.exe
```

请保留 `Documents\BongoCatHover` 文件夹，其中包含 `BongoCatHover.exe`、游戏库路径和 `Backups` 备份目录。日后如需更改设置，请使用同一版本的安装包，也可以重新下载。

### 保持 Steam 运行并手动配置

1. 选择**手动设置 → 安装启动器 → 复制启动选项**。
2. 在 Steam 库中右键 **Bongo Cat → 属性 → 通用 → 启动选项**。粘贴完整的一行，保留双引号和 `%command%`。如果已有参数，请先备份原设置并解决冲突。
3. 关闭属性窗口，通过 Steam 启动游戏。[Steam 启动选项帮助](https://help.steampowered.com/en/faqs/view/7D01-D2DD-D75E-2955) · [Windows 上使用 %command% 的示例](https://github.com/mtkennerly/ludusavi/blob/master/docs/help/game-launch-wrapping.md#steam)

### 从 v1 或 v2 升级

任选一种 v2.2 安装方式。安装器会复制校验通过的 v1 备份，保留原件，并停用旧版托盘程序及其登录快捷方式。从 v2 升级时会沿用现有备份。以后若移动游戏库，请再次执行**安装或修复**。

## 登录 Windows 后自动启动 Bongo Cat

此功能**默认关闭**。先在 **Windows 设置 → 应用 → 启动**中启用 Steam，确保可以自动登录 Steam。添加新启动项前，请停用旧的 Bongo Cat 登录启动项。

| 版本 | 开启方式 | 关闭方式（保留 Steam 设置） |
| --- | --- | --- |
| 微软商店版 v2.2 | **登录启动 → 启用登录启动** | **登录启动 → 停用登录启动** |
| GitHub v2.2 | 安装完成后，在安装器中选择 **Windows 登录启动… → 启用**。 | **Windows 登录启动… → 移除登录快捷方式** |

GitHub v2.2 会在当前用户的启动文件夹中添加 `Bongo Cat (Steam).lnk`。若有同名的其他快捷方式，安装器会保留原文件并提示冲突。按 **Win+R**，输入 `shell:startup`，核实原快捷方式后再决定是否移走。商店版使用 Windows 启动任务。若 Windows 已禁用该任务，请从**设置 → 应用 → 启动**中管理。

**验证方法**　下次登录时，工具会等待 Steam 运行满 **15 秒**并确认游戏更新已完成，总计最多等待 **120 秒**。随后检查悬停设置，按需修复，启动游戏后退出。游戏已运行时会跳过重复启动。如果等待超时，请完成更新后，在已启用启动检查的情况下从 Steam 启动游戏。

## 停用或还原 GitHub v2.2 或 v2

退出 Bongo Cat 和 Steam，运行对应版本的安装包。GitHub v2.2 的以下两项操作也会移除本版本创建的登录快捷方式，其他快捷方式保留。

| 操作 | 结果 |
| --- | --- |
| **停用检查** | 移除本工具的 Steam 启动选项，保留当前游戏文件，因此悬停半透明可能仍然开启。 |
| **还原原版** | 停用检查，只有还原后的文件与已验证的备份完全一致时才写入。备份会保留。 |

**如需卸载**，请先还原原版，确认已移除本工具的启动选项和快捷方式，并测试游戏可从 Steam 正常启动。另存需要保留的备份后，可删除 `Documents\BongoCatHover`。商店版也可以使用这些备份。

**如果还原失败**，启动检查可能已经停用。请保留备份。若启动选项中仍有本工具添加的内容，请仅移除该部分，再从 Steam 打开**属性 → 已安装文件 → 验证游戏文件的完整性**。请勿用旧版本的场景文件覆盖不同版本。

## 安装或还原 v1

1. [下载 v1 源码压缩包](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/archive/refs/tags/v1.zip)并解压，使用 Windows PowerShell 5.1。必要时，将 `BongoCat-Hover.ps1` 中的 `$apps` 设为 Steam 库中的 `steamapps` 目录。默认路径为 `D:\Program Files (x86)\Steam\steamapps`。请保持 `BongoCat-Layout.cs` 的文件内容、编码和换行符不变。
2. 退出 Bongo Cat，先运行 `只读检查.cmd` 检查兼容性，再运行 `重新启用自动检查.cmd`。等托盘显示已开启后再启动游戏。
3. 若要停止后台检查并保留游戏文件，运行 `仅停用自动检查.cmd`。若要还原原版，请先关闭 Bongo Cat，再运行 v1 文件夹中的 `还原原版并停用.cmd`。确认还原成功前请保留 `%LOCALAPPDATA%\BongoCatHover\Backups`。

## 检查状态与排查问题

GitHub 启动器的日志位于 `Documents\BongoCatHover\status.txt`，商店版的日志位于 `Documents\BongoCatHover\store-status.txt`。最近一次检查会覆盖上次记录。

| 记录或现象 | 处理方式 |
| --- | --- |
| `unchanged` | 已经开启，无需写入。 |
| `repaired` | 启动器已在游戏启动前重新开启悬停半透明。 |
| `SKIPPED` 或 `login` 伴随 `skipped` | 查看日志中的原因。等待 Steam 完成更新后重试。如果数据结构已变化，请等待兼容版本。 |
| `ERROR 740` 或登录后游戏未启动 | 在 Steam 中浏览 Bongo Cat 的已安装文件。右键 `BongoCat.exe` → **属性 → 兼容性**，取消勾选**以管理员身份运行此程序**。如果所在组织要求管理员权限，请保持登录启动关闭。 |
| `0x3` 或没有新记录 | 检查 Windows 启动应用和已安装的启动器。可修复安装，或仅移除本工具的 Steam 启动选项。 |

v2.2 登录检查使用普通用户权限，不请求提升权限，不改动兼容性设置，也不会关闭用户账户控制。已测试 Steam 构建 `27626659`。未来版本可能改变数据结构。

## 源码与测试

参见[安装器构建文件](./packaging)、[原始 v2 安装包源码](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/19d65dff42f06912b35aa01b39146e125ea5dd78)和[维护者签名流程](./packaging/signpath/README.md)。本机构建的文件未签名。MIT 许可证适用于本工具，Steam 和游戏由各自的发行方单独提供。

Windows PowerShell 5.1 源码工具包含用于自动配置的 `安装启动检查.cmd`、用于手动配置的 `生成启动选项.cmd` 和用于查看状态的 `只读检查.cmd`。请使用安装器管理登录快捷方式。集成测试需要自行提供同一版本的原始场景和全局文件。请勿上传游戏文件、备份、注册表快照或 Steam 账户数据。

```powershell
powershell.exe -NoProfile -File .\packaging\Build.ps1
powershell.exe -NoProfile -File .\tests\Build.ps1
powershell.exe -NoProfile -File .\tests\Options.ps1
powershell.exe -NoProfile -File .\tests\Launch.ps1 -Original "D:\copy\level0" -Globals "D:\copy\globalgamemanagers.assets"
powershell.exe -NoProfile -File .\tests\Setup.ps1 -Original "D:\copy\level0" -Globals "D:\copy\globalgamemanagers.assets"
```
