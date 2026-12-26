<p align="right">
  <a href="./README.md">English</a> · <strong>简体中文</strong>
</p>

# Bongo Cat Hover

让 Windows Steam 版 Bongo Cat（应用编号 `3419430`）默认开启**鼠标悬停时半透明**。把鼠标移到猫咪上，猫咪会变淡，移开后恢复。

**[下载 Windows x64 版 v2 安装包](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2/BongoCat-Hover-v2-Setup-x64.exe)** · [SHA-256 校验文件](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2/SHA256SUMS.txt) · [发布说明](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2)

**v1 和 v2 均未签名。** [v2.1 发布工作流](./.github/workflows/windows.yml)要求项目获得 SignPath Foundation 批准，且安装包和内嵌启动器的签名都通过验证。请在[发布页](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases)查看已发布的版本。测试通过本身不能说明已发布签名版。

[代码签名政策（Code signing policy）](./CODE_SIGNING.md) · [MIT 许可证](./LICENSE) · [Windows 构建结果](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/actions/workflows/windows.yml)

本工具由第三方制作，修改 `BongoCat_Data\level0` 中的两个值，分别控制悬停开关和界面勾选标记。写入前会备份原文件，不改动物品、进度或注册表偏好设置。[游戏开发者解释了重启时清除勾选的原因](https://steamcommunity.com/app/3419430/discussions/0/588437021425671820/)。

> **如果无法点击猫咪**，请通过任务栏或 **Alt+Tab** 切回 Bongo Cat，再按 **F4**。这会关闭本次运行的悬停半透明，同时退出游戏模式。

## 选择版本

| | [v1 · 托盘常驻版](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/v1) | [v2 · 启动检查版](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/v2) |
| --- | --- | --- |
| 检查时机 | 登录 Windows 后每 10 秒检查一次 | 每次通过 Steam 启动 Bongo Cat 前检查一次 |
| Steam 更新或验证游戏文件后 | 等文件稳定且游戏退出后重新检查 | 下次通过 Steam 启动时重新检查 |
| 游戏运行期间 | PowerShell 常驻托盘，曾在一台电脑上测得约 102 MB 内存占用 | 启动器已退出，没有常驻检查器或登录启动项 |
| Steam 启动选项 | 保持原样 | 仅为 Bongo Cat 指定启动器 |
| 备份位置 | `%LOCALAPPDATA%\BongoCatHover\Backups` | `Documents\BongoCatHover\Backups` |

**日常使用推荐 v2。** 如果需要保留原有的 Steam 启动选项，并且可以接受后台常驻，可选 v1。请勿同时运行两个版本。

## 安装 v2

请使用装有 .NET Framework 4.8 的 Windows x64 系统和本地 Steam 库。先安装 Bongo Cat 并至少运行一次。安装包已包含编译好的启动器，无需自行编译或安装开发工具。

### 自动配置

1. 下载上方的 `BongoCat-Hover-v2-Setup-x64.exe`。该安装包**未经代码签名**。运行前，请在下载目录打开 PowerShell，执行下方命令，将 SHA-256 与 `SHA256SUMS.txt` 中的值核对。
2. 保存其他 Steam 游戏中的进度，然后正常退出 Bongo Cat 和 Steam。安装器不会主动关闭游戏。
3. 运行安装包，选择**安装或修复**并确认。如果无法确定唯一账户，或 Bongo Cat 已有不同的启动选项，安装器会停止自动配置。
4. 打开 Steam，从游戏库或原来的 Steam 桌面快捷方式启动 Bongo Cat。先不要手动勾选，直接将鼠标移到猫咪上验证效果。直接运行 `BongoCat.exe` 会跳过检查。

```powershell
Get-FileHash -Algorithm SHA256 .\BongoCat-Hover-v2-Setup-x64.exe
```

安装器将 `BongoCatHover.exe`、游戏库路径和备份放在 Windows **文档**下的 **BongoCatHover** 文件夹。使用期间请勿移动该文件夹。需要停用或还原时，请再次运行同一个安装包，也可以重新下载。

### 保持 Steam 运行并手动配置

1. 选择**手动设置** → **安装启动器** → **复制启动选项**。
2. 在 Steam 库中右键 **Bongo Cat → 属性 → 通用 → 启动选项**。粘贴完整的一行，保留双引号和 `%command%`。如果已有其他参数，请先保存原设置并解决冲突，再继续操作。
3. 关闭属性窗口，通过 Steam 启动游戏。检查将在下次启动时执行。

[Steam 启动选项帮助](https://help.steampowered.com/en/faqs/view/7D01-D2DD-D75E-2955) · [Windows 上使用 %command% 的示例](https://github.com/mtkennerly/ludusavi/blob/master/docs/help/game-launch-wrapping.md#steam)

### 从 v1 升级

任选一种 v2 安装方式。安装器会复制校验通过的 v1 备份，保留原件，并停用旧版托盘程序及登录启动项。以后若移动游戏库，请再次执行**安装或修复**。

## 停用或还原 v2

退出 Bongo Cat 和 Steam。再次打开 v2 安装包，按需选择以下操作。

| 操作 | 结果 |
| --- | --- |
| **停用检查** | 移除本工具的启动选项，保留当前游戏文件，因此悬停半透明可能仍然开启。 |
| **还原原版** | 先移除本工具的启动选项，只有还原后的文件与已验证的备份完全一致时才写入。备份会保留。 |

**如需卸载**，请先还原原版，确认本工具的启动选项已移除，并测试游戏可从 Steam 正常启动。之后可删除**文档**下的 **BongoCatHover** 文件夹。若需保留备份，请先将其另存。

**如果还原失败**，启动检查可能已经停用。请保留备份。若启动选项中仍有本工具添加的内容，请仅移除该部分，再从 Steam 打开**属性 → 已安装文件 → 验证游戏文件的完整性**。请勿用旧版本的场景文件覆盖不同版本。

## 安装或还原 v1

1. [下载 v1 源码压缩包](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/archive/refs/tags/v1.zip)并解压，使用 Windows PowerShell 5.1。必要时，将 `BongoCat-Hover.ps1` 中的 `$apps` 设为 Steam 库中的 `steamapps` 目录。默认路径为 `D:\Program Files (x86)\Steam\steamapps`。请保持 `BongoCat-Layout.cs` 的文件内容、编码和换行符不变。
2. 退出 Bongo Cat，先运行 `只读检查.cmd` 检查兼容性，再运行 `重新启用自动检查.cmd`。等托盘显示已开启后再启动游戏。
3. 若要停止后台检查并保留游戏文件，运行 `仅停用自动检查.cmd`。若要还原原版，请先关闭 Bongo Cat，再运行 v1 文件夹中的 `还原原版并停用.cmd`。确认还原成功前请保留备份文件夹。

## 检查状态与排查问题

从 Steam 启动后，打开 `Documents\BongoCatHover\status.txt` 查看最近一次启动记录。

| 记录或现象 | 处理方式 |
| --- | --- |
| `unchanged` | 已经开启，无需写入。 |
| `repaired` | 启动器已在游戏启动前重新开启悬停半透明。 |
| `SKIPPED` | 查看日志中的原因。等待 Steam 完成更新后重试。如果数据结构已变化，请等待兼容版本。 |
| `0x3` 或没有新记录 | 检查“文档”中的启动器是否仍在原位。可重新安装，或清除本工具的启动选项以恢复直接启动。 |

已测试 Steam 构建 `27626659`。未来版本可能改变数据结构。若游戏本身设置为以管理员身份运行，启动时仍可能出现 Windows 确认提示。

## 源码与测试

v2 标签保留了原始启动器源码。[安装器构建文件](./packaging)和双语文档位于默认分支。源码包还提供 `安装启动检查.cmd` 用于自动配置、`生成启动选项.cmd` 用于手动配置、`只读检查.cmd` 用于查看状态。这些脚本使用 Windows PowerShell 5.1 和 .NET Framework 编译器。

[原始 v2 安装包源码](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/19d65dff42f06912b35aa01b39146e125ea5dd78)仍可获取。使用 `main` 在本机构建会生成未签名的 v2.1 开发文件。签名版 v2.1 须经[维护者签名流程](./packaging/signpath/README.md)发布。MIT 许可证适用于本工具。Steam 和游戏由各自的发行方单独提供。

请在仓库根目录执行以下命令。集成测试需要自行提供同一版本的原始场景和全局文件。请勿上传游戏文件、备份、注册表快照或 Steam 账户数据。

```powershell
powershell.exe -NoProfile -File .\packaging\Build.ps1
powershell.exe -NoProfile -File .\tests\Build.ps1
powershell.exe -NoProfile -File .\tests\Options.ps1
powershell.exe -NoProfile -File .\tests\Launch.ps1 -Original "D:\copy\level0" -Globals "D:\copy\globalgamemanagers.assets"
powershell.exe -NoProfile -File .\tests\Setup.ps1 -Original "D:\copy\level0" -Globals "D:\copy\globalgamemanagers.assets"
```
