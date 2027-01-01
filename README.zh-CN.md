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

**微软商店版 v2.3（`2.3.0.0`）** 已正式上架，适用于 Windows x64。商店负责签名并提供更新。若要使用新的托盘图标，请确认已安装 **2.4.0.0 或更高版本**。商店更新通过微软认证并发布后即可获取。

[GitHub v2.4 安装包（Windows x64）](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2.4/BongoCat-Hover-v2.4-Setup-x64.exe) · [SHA-256 校验文件](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2.4/SHA256SUMS.txt) · [发布说明](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.4)

GitHub 独立安装包**未经代码签名**，Windows 可能显示“未知发布者”。下方保留原版 v1、v2、v2.2 和 v2.3 的下载链接。

[代码签名政策](./CODE_SIGNING.md) · [MIT 许可证](./LICENSE) · [Windows 构建结果](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/actions/workflows/windows.yml) · [全部版本](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases)

本工具由第三方制作，修改前会备份 `BongoCat_Data\level0`。只改动其中控制悬停开关和界面勾选标记的两个值，保留物品、进度、Steam 云同步、游戏更新和注册表偏好设置。[游戏开发者解释了重启时清除勾选的原因](https://steamcommunity.com/app/3419430/discussions/0/588437021425671820/)

> **如果无法点击猫咪**，请通过任务栏或 **Alt+Tab** 切回 Bongo Cat，再按 **F4**。这会关闭本次运行的悬停半透明，同时退出游戏模式。

## 通过系统托盘退出 Bongo Cat

**需要 2.4.0.0 或更高版本。** 可从**概览**启动游戏，通过已启用**自动检查**的 Steam 启动，或在登录 Windows 时使用**自动启动**。

1. 要将猫咪留在桌面上，同时隐藏任务栏按钮，请打开游戏内的**设置 → 系统**，取消勾选**任务栏图标**。在游戏内重新勾选**鼠标悬停时半透明**后，任务栏按钮可能再次出现。
2. 要退出游戏，请右键单击 Windows 时钟旁系统托盘中的 **Bongo Cat** 图标，选择**退出 Bongo Cat**。若没有看到图标，请展开隐藏的图标。此命令会请求游戏正常关闭。若游戏仍在运行，请使用游戏内的退出功能。

游戏启动后，启动检查结束。独立的 `BongoCatTray.exe` 只在游戏运行期间保留，不添加新的启动项。直接运行 `BongoCat.exe` 时可能没有托盘图标。从“概览”单次启动时，工具最多等待游戏启动 60 秒。若更新耗时更久，请等更新完成，再通过已启用**自动检查**的 Steam 重新启动游戏。

## v2.3 推出的界面

工具采用深色磨砂界面，放大了**概览**中的 **Steam 设置**和**还原原版**按钮。把鼠标移到猫爪上即可预览半透明效果，不会改动游戏文件。鼠标悬停在标题上，或按 **Tab** 聚焦对应按钮，即可查看说明。

半透明关闭时，主按钮显示**开启并启动**，已开启时显示**检查并启动**。

<p align="center">
  <a href="./docs/screenshots/v2.3/zh-CN-Overview.png"><img src="./docs/screenshots/v2.3/zh-CN-Overview.png" width="720" alt="v2.3 中文概览，包含深色侧栏、悬停预览、Steam 设置和还原原版按钮"></a>
</p>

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
| **[微软商店版](https://apps.microsoft.com/detail/9N4TP2MHV8LW)（推荐）** | 可单次检查，也可在每次通过 Steam 启动前检查。 | 可通过 Windows 启动任务自动启动游戏。 |
| [GitHub v2.4](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.4) | 可单次检查，也可在每次通过 Steam 启动前检查。托盘图标保留至游戏退出。 | 可通过当前 Windows 用户的快捷方式自动启动游戏。 |
| [GitHub v2.3](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.3) | 可单次检查，也可安装启动器，在每次通过 Steam 启动前检查。 | 可通过当前 Windows 用户的快捷方式自动启动游戏。 |
| [GitHub v2.2](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.2) | 启动时检查，按需修复后退出。 | 可通过当前 Windows 用户的快捷方式自动启动游戏。 |
| [v2 · 原版安装包](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2/BongoCat-Hover-v2-Setup-x64.exe) | 每次通过 Steam 启动前检查一次，随后退出。 | 不自动启动游戏。 |
| [v1 · 托盘常驻版](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/v1) | PowerShell 常驻托盘，每 10 秒检查一次。 | 启动托盘监控程序，保留 Steam 启动选项。 |

**只保留一套检查工具和一个登录启动项。** 在 GitHub 版和商店版之间切换前，请先关闭原版本的登录启动项，并为每个已关联的 Steam 账户移除原版本的启动选项。请保留备份，两个版本都可以使用 `Documents\BongoCatHover\Backups`。

## 安装微软商店版

1. 在本机 Steam 库安装 Bongo Cat，运行一次并退出游戏。安装或更新 **[Hover Transparency Helper](https://apps.microsoft.com/detail/9N4TP2MHV8LW)**。
2. 如需单次启动，请在**概览**中选择**开启并启动**或**检查并启动**。如需每次从 Steam 启动前检查，请先退出 Steam 和游戏，再打开 **Steam 设置 → 自动检查**。
3. 若需保持 Steam 开启，可选择**复制启动选项**，将完整的一行粘贴到 **Bongo Cat → 属性 → 通用 → 启动选项**。若已有启动参数，请先备份并解决冲突。商店版使用已注册的别名 `%LOCALAPPDATA%\Microsoft\WindowsApps\HoverTransparencyHelper.exe`，启动器保留在应用包内。
4. 卸载前，请关闭**登录启动 → 自动启动**。退出 Steam 和 Bongo Cat 后，为每个已关联的账户关闭 **Steam 设置 → 自动检查**，再选择**概览 → 还原原版**。最后从 Windows 设置卸载。若已卸载，请先在 Steam 中移除失效的工具启动参数，再启动游戏。

[商店版指南](./msix/README.md) · [商店版隐私政策](./msix/PRIVACY.md) · [旧版商店 v2.2 指南](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/blob/2dcfde93b58523173d6d6a2a9db3fddfd9f9287d/msix/README.md)

## 安装 GitHub v2.4

请使用装有 .NET Framework 4.8 的 Windows x64 系统。在本机 Steam 库中运行一次 Bongo Cat 并退出。从同一发布页下载[安装包](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2.4/BongoCat-Hover-v2.4-Setup-x64.exe)和 [SHA256SUMS.txt](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2.4/SHA256SUMS.txt)。在下载目录中打开 PowerShell，运行以下命令。请先将结果与校验文件核对，再运行安装包。校验值可帮助核对文件内容，无法验证发布者身份。

```powershell
Get-FileHash -Algorithm SHA256 .\BongoCat-Hover-v2.4-Setup-x64.exe
```

如需**单次启动**，直接打开安装包，使用**概览**中的主按钮即可。此操作保留原有的 Steam 启动选项。如需在游戏更新后继续自动检查，请选择下列任一安装方式。

### 自动配置

1. 保存其他游戏中的进度，然后正常退出 Bongo Cat 和 Steam。安装器不会主动关闭游戏。
2. 选择 **Steam 设置 → 安装或修复**并确认。如果无法确定唯一的 Steam 账户，或 Bongo Cat 已有其他启动选项，安装器会停止自动配置。
3. 从 Steam 库或原有的 Steam 桌面快捷方式启动 Bongo Cat。先不要手动勾选，直接把鼠标移到猫咪上验证效果。直接运行 `BongoCat.exe` 会跳过检查。

### 保持 Steam 运行并手动配置

1. 在 GitHub 安装器中选择 **Steam 设置 → 复制启动选项**并确认。安装器会安装或更新启动器，并复制启动命令。
2. 在 Steam 库中右键 **Bongo Cat → 属性 → 通用 → 启动选项**。粘贴完整的一行，保留双引号和 `--steam %command%`。如果已有参数，请先备份原设置并解决冲突。
3. 关闭属性窗口，通过 Steam 启动游戏。[Steam 启动选项帮助](https://help.steampowered.com/en/faqs/view/7D01-D2DD-D75E-2955) · [Windows 上使用 %command% 的示例](https://github.com/mtkennerly/ludusavi/blob/master/docs/help/game-launch-wrapping.md#steam)

请保留 `Documents\BongoCatHover` 文件夹，其中包含 `BongoCatHover.exe`、`steamapps.path` 和 `Backups`。GitHub v2.4 会将托盘程序解压到 `Documents\BongoCatHover\Tray\<sha256>\BongoCatTray.exe`，其中 `<sha256>` 代表该文件的 SHA-256 摘要。请保留对应版本的安装包，方便以后更改设置。若移动游戏库，请重新执行**安装或修复**。

### 升级与旧版安装包

两种 v2.4 安装方式都会复制校验通过的 v1 备份、保留原件，并停用旧版托盘程序及其登录快捷方式。从 v2、v2.2 或 v2.3 升级时会沿用现有备份。已安装 GitHub 启动器的用户请用 v2.4 执行**安装或修复**，更新启动器后即可使用托盘功能。旧界面的操作步骤请参阅 [v2 和 v2.2 安装与还原指南](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/blob/2dcfde93b58523173d6d6a2a9db3fddfd9f9287d/README.zh-CN.md)。

- **v2.3** · [Windows x64 安装包](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2.3/BongoCat-Hover-v2.3-Setup-x64.exe) · [SHA-256](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2.3/SHA256SUMS.txt) · [发布说明](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.3)
- **v2.2** · [Windows x64 安装包](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2.2/BongoCat-Hover-v2.2-Setup-x64.exe) · [SHA-256](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2.2/SHA256SUMS.txt) · [发布说明](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.2)
- **v2** · [Windows x64 安装包](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2/BongoCat-Hover-v2-Setup-x64.exe) · [SHA-256](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2/SHA256SUMS.txt) · [发布说明](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2) · [源码](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/v2)

## 登录 Windows 后自动启动 Bongo Cat

登录启动**默认关闭**。先在 **Windows 设置 → 应用 → 启动**中启用 Steam，确保可以自动登录 Steam。请先停用旧的 Bongo Cat 启动项。商店启动任务与 GitHub 快捷方式可能同时存在，启用前请检查两处，只保留一种方式。

| 版本 | 开启方式 | 关闭方式（保留 Steam 设置） |
| --- | --- | --- |
| 微软商店版 v2.3 / v2.4 | 打开**登录启动 → 自动启动**。 | 关闭同一开关。 |
| GitHub v2.3 / v2.4 | 用上方任一方式安装启动器，再打开**登录启动 → 自动启动**。 | 关闭同一开关。 |
| 微软商店版 v2.2 | **登录启动 → 启用登录启动** | **登录启动 → 停用登录启动** |
| GitHub v2.2 | 安装完成后，在安装器中选择 **Windows 登录启动… → 启用**。 | **Windows 登录启动… → 移除登录快捷方式** |

- **微软商店版**使用包内的 Windows 启动任务，与 Steam 启动检查相互独立。若 Windows 已禁用该任务，请在“启动应用”中管理 **Hover Transparency Helper**，再回到工具刷新。
- **GitHub 版**在当前用户的启动文件夹中添加 `Bongo Cat (Steam).lnk`，保留同名的其他快捷方式。若工具提示冲突，请按 **Win+R** 输入 `shell:startup`，核对目标后再决定是否移走。GitHub 快捷方式指向 `Documents\BongoCatHover\BongoCatHover.exe`，参数为 `--login`。

登录时，工具会等待 Steam 运行满 **15 秒**并确认游戏更新已完成，总计最多等待 **120 秒**。随后检查悬停设置，在兼容的游戏版本上按需修复，启动游戏后退出。游戏已运行时会跳过重复启动。v2.4 的独立托盘图标会保留至游戏退出。如果等待超时，请在 Steam 完成更新后手动启动游戏。

## 停用或还原 GitHub v2.4

退出 Bongo Cat 和 Steam，运行对应版本的安装包。以下两项操作也会移除 GitHub 启动器创建的登录快捷方式，保留其他快捷方式和备份。

| 操作 | 结果 |
| --- | --- |
| 关闭 **Steam 设置 → 自动检查** | 移除当前账户中本工具的 Steam 启动选项。游戏文件保持不变，悬停半透明可能仍然开启。 |
| **概览 → 还原原版** | 停用当前账户的检查，只有还原后的文件与已验证的备份完全一致时才写入。 |

**如需卸载**，请先为每个已关联的账户停用检查，再还原原版。确认已移除启动选项和快捷方式，并测试游戏可从 Steam 正常启动。删除 `Documents\BongoCatHover` 前请另存需要保留的备份。若商店版还在使用此目录，请保留该目录。

**如果还原失败**，启动检查可能已经停用。请保留备份。若启动选项中仍有本工具添加的内容，请仅移除该部分，再从 Steam 打开**属性 → 已安装文件 → 验证游戏文件的完整性**。请勿用旧版本的场景文件覆盖不同版本。

## 安装或还原 v1

1. [下载 v1 源码压缩包](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/archive/refs/tags/v1.zip)并解压，使用 Windows PowerShell 5.1。必要时，将 `BongoCat-Hover.ps1` 中的 `$apps` 设为 Steam 库中的 `steamapps` 目录。默认路径为 `D:\Program Files (x86)\Steam\steamapps`。请保持 `BongoCat-Layout.cs` 的文件内容、编码和换行符不变。
2. 退出 Bongo Cat，先运行 `只读检查.cmd` 检查兼容性，再运行 `重新启用自动检查.cmd`。等托盘显示已开启后再启动游戏。
3. 若要停止后台检查并保留游戏文件，运行 `仅停用自动检查.cmd`。若要还原原版，请先关闭 Bongo Cat，再运行 v1 文件夹中的 `还原原版并停用.cmd`。确认还原成功前请保留 `%LOCALAPPDATA%\BongoCatHover\Backups`。

## 检查状态与排查问题

GitHub 启动器的日志位于 `Documents\BongoCatHover\status.txt`，商店版的日志位于 `Documents\BongoCatHover\store-status.txt`。最近一次通过 Steam 或登录启动的结果会覆盖上次记录。

| 记录或现象 | 处理方式 |
| --- | --- |
| `unchanged` | 已经开启，无需写入。 |
| `repaired` | 启动器已在游戏启动前重新开启悬停半透明。 |
| `SKIPPED` 或 `login` 伴随 `skipped` | 查看日志中的原因。等待 Steam 完成更新后重试。如果数据结构已变化，请等待兼容版本。 |
| `ERROR 740` 或登录后游戏未启动 | 在 Steam 中浏览 Bongo Cat 的已安装文件。右键 `BongoCat.exe` → **属性 → 兼容性**，取消勾选**以管理员身份运行此程序**。如果所在组织要求管理员权限，请保持登录启动关闭。 |
| `0x3` 或没有新记录 | 检查 Windows 启动应用和已安装的启动器。可修复安装，或仅移除本工具的 Steam 启动选项。 |

登录检查使用普通用户权限，不请求提升权限，不改动兼容性设置，也不会关闭用户账户控制。已测试 Steam 构建 `27626659`。未来版本可能改变数据结构。

## 源码与测试

参见[安装器构建文件](./packaging)、[原始 v2 安装包源码](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/19d65dff42f06912b35aa01b39146e125ea5dd78)和[维护者签名流程](./packaging/signpath/README.md)。构建 v2.4 的[托盘程序](./tray)还需包含 `gcc`、`windres` 和 `objdump` 的 x64 MinGW-w64。必要时，将 `BONGOCAT_MINGW_BIN` 设为工具链的 `bin` 文件夹。本机构建的文件未签名。MIT 许可证适用于本工具，Steam 和游戏由各自的发行方单独提供。

Windows PowerShell 5.1 源码工具包含用于自动配置的 `安装启动检查.cmd`、用于手动配置的 `生成启动选项.cmd` 和用于查看状态的 `只读检查.cmd`。请使用安装器管理登录快捷方式。集成测试需要自行提供同一版本的原始场景和全局文件。请勿上传游戏文件、备份、注册表快照或 Steam 账户数据。

```powershell
powershell.exe -NoProfile -File .\packaging\Build.ps1
powershell.exe -NoProfile -File .\tests\Build.ps1
powershell.exe -NoProfile -File .\tests\Options.ps1
powershell.exe -NoProfile -File .\tests\SignIn.ps1
powershell.exe -NoProfile -File .\tests\Launch.ps1 -Original "D:\copy\level0" -Globals "D:\copy\globalgamemanagers.assets"
powershell.exe -NoProfile -File .\tests\Setup.ps1 -Original "D:\copy\level0" -Globals "D:\copy\globalgamemanagers.assets"
```
