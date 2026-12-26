# Bongo Cat Hover · v2

Windows 版 Steam Bongo Cat（App ID `3419430`）的非官方小工具。启动游戏之前检查「鼠标悬停时半透明」及勾选标记，需要时备份并开启。游戏启动后检查器立即退出，不设登录启动项、计划任务或托盘进程。

| 版本 | 运行时机 | 游戏运行期间 |
| --- | --- | --- |
| [v1](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/v1) | 当前用户登录后每 10 秒检查 | PowerShell 托盘进程常驻，曾测得工作集约 102 MB |
| v2 | 每次由 Steam 启动 Bongo Cat 前检查一次 | 检查器已退出，无常驻进程 |

[游戏开发者解释过重启时清除勾选的原因](https://steamcommunity.com/app/3419430/discussions/0/588437021425671820/)。工具修改本地游戏文件，可能因更新失效。如果无法点击猫咪，通过 Alt+Tab 或任务栏切回 Bongo Cat 并按 **F4** 即可临时关闭。F4 也会退出游戏模式。

## 安装

使用 64 位 Windows、Windows PowerShell 5.1 和系统自带的 .NET Framework 4.x 编译器。解压完整源码，保留所有文件。工具在本机编译启动器。请从可信来源获取源码并在运行前检查脚本。以下两种方式任选一种。

### 从 Steam 属性设置，其他游戏可以保持运行

1. 双击 **生成启动选项.cmd**。工具会检测 Steam 库、安装启动器，并停用本工具 v1 的托盘及登录启动项。
2. 在 Steam 库中右键 **Bongo Cat → 属性 → 通用 → 启动选项**。如果框内已存在其他参数，请先保留原设置，避免直接覆盖。若为空，将脚本输出的整行粘贴进去，保留双引号和最后的 `%command%`。
3. 下次通过 Steam 库或原来的 Steam 桌面快捷方式启动即可。直接运行游戏目录中的 BongoCat.exe 会跳过本次检查。启动器、备份和状态记录存放在 Windows 的“文档”文件夹下的 BongoCatHover 目录，请勿在使用期间移动它。若游戏原有的兼容性设置要求管理员权限，仍需在启动时确认 Windows 提示。

[Steam 启动选项帮助](https://help.steampowered.com/en/faqs/view/7D01-D2DD-D75E-2955) · [Windows 上使用 %command% 的示例](https://github.com/mtkennerly/ludusavi/blob/master/docs/help/game-launch-wrapping.md#steam)

### 退出 Steam 后自动配置

正常退出 Bongo Cat 和 Steam，再双击 **安装启动检查.cmd**。安装器仅设置当前 Steam 账户中 Bongo Cat 的启动选项，不覆盖已有的其他参数。无法识别唯一账户时请改用上面的属性设置。工具不主动关闭 Steam 或任何游戏。

## 状态、更新与还原

- **只读检查.cmd** 显示磁盘默认值、启动选项和最近一次启动记录。日志位于 `文档\BongoCatHover\status.txt`。其中 `unchanged` 表示无需改动，`repaired` 表示已重新启用，`SKIPPED` 表示此次没有应用修复。磁盘上已开启和启动器已经接入 Steam 是两个独立状态。
- Steam 更新或验证游戏文件后，在下一次由 Steam 启动时检查。工具不在后台轮询。它验证文件格式、组件类型及引用关系，重新定位字段，不依赖固定文件偏移。若版本不兼容或 Steam 仍在更新，保留文件并尝试正常启动游戏。无法保证未来版本都兼容。
- 首次修改前，按构建编号和 SHA-256 把原版保存在 `文档\BongoCatHover\Backups`。安装时会复制校验通过的 v1 备份，并保留其原件。只改变 `BongoCat_Data\level0` 内的两个布尔值，写入后重新校验。工具不写入游戏注册表、物品或存档。
- **仅停用自动检查.cmd** 在游戏和 Steam 退出后移除本工具的启动选项，保留当前游戏默认值。也可以只在 Steam 属性中删除由本工具生成的启动选项。
- **还原原版并停用.cmd** 需要先退出游戏和 Steam。它解除本工具的启动选项，仅在可逐字节还原到已有备份的情况下恢复原版。若新版不兼容，先清除启动选项，再使用 Steam 验证游戏文件。
- 若遇到路径错误（0x3），请确认“文档”中的启动器仍存在并重新生成启动选项，或先清空本工具的启动选项恢复直接启动。若游戏被移动到其他库，请重新安装或生成启动选项。卸载时先解除启动选项，确认还原成功后再删除本工具目录。

## 开发与测试

`BongoCat-Hover.ps1` 负责本机安装、管理和还原。`Launcher.cs` 和 `BongoCat-Layout.cs` 编译为一次性启动器。`SteamOptions.ps1` 在 Steam 完全退出时可对本游戏的选项作定点更改。`BongoCat-Compare.ps1` 仅供可选的注册表只读排查。

以下测试使用临时文件和模拟进程。第二项需要自行提供同一版本的原始场景与对应全局文件。请勿上传游戏文件、备份、注册表快照或 Steam 配置。

    powershell.exe -NoProfile -File .\tests\Options.ps1
    powershell.exe -NoProfile -File .\tests\Launch.ps1 -Original "D:\copy\level0" -Globals "D:\copy\globalgamemanagers.assets"

已验证 Windows Steam 构建 27626659 的数据结构。测试覆盖更新覆盖文件、构建编号变化、备份和还原、未知结构、并发运行保护、参数传递以及检查器先于游戏退出。
