# Code signing policy

[English](#code-signing-policy) · [简体中文](#代码签名政策)

**Recommended for Windows x64** · [Hover Transparency Helper on Microsoft Store](https://apps.microsoft.com/detail/9N4TP2MHV8LW). The Store has published v2.3 (`2.3.0.0`). It signs and distributes updates, including v2.4 (`2.4.0.0`) after certification and publication. The Store signature applies only to packages distributed through the Store. See the [Store privacy policy](./msix/PRIVACY.md).

**GitHub v2.4 is unsigned.** Windows may display “Unknown publisher”. The [release workflow](./.github/workflows/v24-installer.yml) tests the Windows build and publishes `BongoCat-Hover-v2.4-Setup-x64.exe` and `SHA256SUMS.txt` under the [v2.4 tag](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.4). Compare the installer’s SHA-256 with the file from the same release. Matching checksums help detect a damaged or different file. They cannot verify publisher identity. The original [v1](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/v1), [v2](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2), [v2.2](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.2) and [v2.3](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.3) downloads remain available and unsigned.

The following credit applies only to releases signed under the [SignPath Foundation program](https://signpath.org/terms) after approval.

> Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org)

## Team and release checks

The repository owner still needs to confirm these proposed roles.

| Role | Proposed member | Responsibility |
| --- | --- | --- |
| Author / committer | [stefanokratzdisteln-hash](https://github.com/stefanokratzdisteln-hash) | Maintain the code, build scripts and workflows. |
| Reviewer | [stefanokratzdisteln-hash](https://github.com/stefanokratzdisteln-hash) | Review changes from outside contributors before merging. |
| Release approver | [stefanokratzdisteln-hash](https://github.com/stefanokratzdisteln-hash) | Check the source revision and build, then manually approve each signing request. |

Before signing, all team members must use multi-factor authentication on GitHub and SignPath. The proposed process requires a traceable GitHub Actions build from this repository. Only the project’s own Windows launcher and installer are in scope. The workflow does not sign the embedded tray executable separately. Steam, Bongo Cat, game data and third-party binaries are excluded.

The [signed release workflow](./.github/workflows/windows.yml) reserves the separate tag `v2.4-signed`. SignPath Foundation has not approved this project. If approval is granted, the owner must approve each signing request and verify both Windows Authenticode signatures, first on the launcher and then on the installer containing that exact launcher. A passing test build cannot publish a signed release. A signed release must include its own checksums and preserve the original unsigned downloads.

## Privacy policy

Bongo Cat Hover runs locally. Its installer, scripts, launcher and tray app do not collect telemetry or send files, account details or logs to the maintainers or to SignPath. Signing happens during the release build. Users do not need a SignPath account.

**What changes on your PC**

- **All versions** read the Steam game manifest and Unity files to check compatibility. Before changing the hover default and its checkmark in `BongoCat_Data\level0`, the tool saves a copy of the original scene. The tool leaves game registry preferences unchanged.
- **v1** adds a Windows Startup shortcut for the current user and runs a PowerShell tray watcher. It keeps its files and backups under `%LOCALAPPDATA%\BongoCatHover`.
- **GitHub v2, v2.2, v2.3 and v2.4** can check once per Steam launch. Setup reads the local Steam path and active account ID to locate the library and account settings. Automatic setup edits only Bongo Cat’s launch options (App ID `3419430`) in `localconfig.vdf` while Steam is closed. A temporary copy of this file may remain if the update fails. Manual setup copies the launch option, including the local launcher path, to the clipboard for you to paste in Steam.
- **GitHub v2.3 and v2.4** also support a single launch from Overview without changing Steam options. Opening the installer checks status. Previewing the paw and reading hints leave game files unchanged.
- **GitHub v2.2, v2.3 and v2.4 sign-in launch** is optional and off by default. When you enable it, setup checks the game's compatibility flags using the local registry and a possible read-only WMI query, then adds `Bongo Cat (Steam).lnk` to the current user's Startup folder. It preserves unrelated shortcuts. The launcher waits up to 120 seconds for Steam and the game update, skips duplicates, checks the hover setting and exits after starting the game. It leaves compatibility settings unchanged and never requests administrator rights. Disabling checks or restoring through the installer also removes its own shortcut. Turn off the Store startup task separately before switching editions.
- GitHub v2, v2.2, v2.3 and v2.4 use `Documents\BongoCatHover` for `BongoCatHover.exe`, `steamapps.path`, `Backups` and `status.txt`. The Store package can share the backups and uses `store-status.txt` for its own log. Error messages may include local paths. Windows or your cloud provider may sync that folder if you have enabled sync.
- **GitHub v2.4** extracts the embedded tray app to `Documents\BongoCatHover\Tray\<sha256>\BongoCatTray.exe` and verifies its SHA-256 before starting it. Overview waits up to 60 seconds to find the game on a single launch. The tray app checks the game process ID, start time, executable path and Windows session. It reads the icon from the installed game, requests a normal close when you select **Exit Bongo Cat** and exits with the game. It adds no startup entry.
- The optional `BongoCat-Compare.ps1` diagnostic can save game registry snapshots beside the script. Keep these snapshots, account files, backups and private paths out of public reports.

Steam and the game may use the network independently. See [Valve’s privacy policy](https://store.steampowered.com/privacy_agreement/) for Steam and [GitHub’s privacy statement](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement) for the download site.

Follow the [restore and uninstall instructions](./README.md) before deleting files. Remove the Steam launch option and any sign-in shortcut before deleting the launcher. Keep the original backups until you have verified restoration.

---

# 代码签名政策

**Windows x64 推荐使用[微软商店版 Hover Transparency Helper](https://apps.microsoft.com/detail/9N4TP2MHV8LW)**。v2.3（`2.3.0.0`）已正式上架，商店负责签名与更新。v2.4（`2.4.0.0`）通过认证并发布后可从商店获取。商店签名仅适用于商店分发的程序包。参见[商店版隐私政策](./msix/PRIVACY.md)。

**GitHub v2.4 未签名。** Windows 可能显示“未知发布者”。[发布工作流](./.github/workflows/v24-installer.yml)测试 Windows 构建，并在 [v2.4 发布页](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.4)提供 `BongoCat-Hover-v2.4-Setup-x64.exe` 和 `SHA256SUMS.txt`。请将安装包的 SHA-256 与同一发布页的校验文件核对。校验值可以帮助发现文件损坏或内容不同的情况，无法验证发布者身份。原版 [v1](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/v1)、[v2](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2)、[v2.2](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.2) 和 [v2.3](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.3) 下载仍保留，也均未签名。

以下署名仅适用于获批后通过 [SignPath Foundation 计划](https://signpath.org/terms) 签名的版本。

> 免费代码签名服务由 [SignPath.io](https://about.signpath.io) 提供，证书由 [SignPath Foundation](https://signpath.org) 提供。

## 团队职责与发布检查

以下分工尚待仓库所有者确认。

| 角色 | 拟任成员 | 职责 |
| --- | --- | --- |
| 作者与代码提交者 | [stefanokratzdisteln-hash](https://github.com/stefanokratzdisteln-hash) | 维护源代码、构建脚本和工作流。 |
| 代码审查者 | [stefanokratzdisteln-hash](https://github.com/stefanokratzdisteln-hash) | 合并前审查外部贡献者提交的更改。 |
| 发布审批者 | [stefanokratzdisteln-hash](https://github.com/stefanokratzdisteln-hash) | 核对源代码版本和构建结果，逐项人工审批签名请求。 |

开始签名前，所有团队成员须在 GitHub 和 SignPath 上使用多因素身份验证。按拟定流程，GitHub Actions 必须从本仓库的源代码构建程序，且构建过程可追溯。签名范围仅限本项目自行开发的 Windows 启动器和安装程序。工作流不单独签署内嵌的托盘程序。Steam、Bongo Cat、游戏数据和第三方二进制文件均不在签名范围内。

[签名发布工作流](./.github/workflows/windows.yml)为独立签名版保留了 `v2.4-signed` 标签。项目尚未获得 SignPath Foundation 批准。若将来获批，仓库所有者须逐项人工审批签名请求，先验证启动器的 Windows Authenticode 签名，再验证内嵌同一启动器的安装包签名。仅通过测试构建无法发布签名版。签名版须提供独立校验值，并保留原有未签名下载文件。

## 隐私政策

Bongo Cat Hover 在本机运行。安装程序、脚本、启动器和托盘程序均不收集遥测数据，也不会向维护者或 SignPath 发送文件、账户信息或日志。签名在发布构建阶段完成，用户无需注册 SignPath 账户。

**本机数据与配置变更**

- **所有版本**均读取 Steam 游戏清单和 Unity 文件以检查兼容性。在修改 `BongoCat_Data\level0` 中的悬停默认值和勾选标记前，工具会备份原始场景文件。游戏注册表偏好设置保持不变。
- **v1** 会在当前用户的 Windows 启动文件夹中添加快捷方式，并运行 PowerShell 托盘监控程序。程序文件和备份保存在 `%LOCALAPPDATA%\BongoCatHover` 下。
- **GitHub v2、v2.2、v2.3 和 v2.4** 可在每次通过 Steam 启动游戏前检查一次。安装程序读取本机 Steam 路径和活动账户 ID 以定位游戏库及账户配置。自动安装在 Steam 退出后仅修改 `localconfig.vdf` 中 Bongo Cat 的启动选项（应用 ID 为 `3419430`）。如果更新失败，临时配置副本可能保留。手动安装时会将包含本机启动器路径的启动选项复制到剪贴板，由用户自行填入 Steam。
- **GitHub v2.3 和 v2.4** 还支持从“概览”单次启动，保留原有的 Steam 启动选项。打开安装器时会检查状态。预览猫爪效果和查看说明不会修改游戏文件。
- **GitHub v2.2、v2.3 和 v2.4 登录启动**由用户选择，默认关闭。启用时，安装器会读取本机注册表，也可能通过只读 WMI 查询检查游戏的兼容性标记，随后在当前用户的启动文件夹中添加 `Bongo Cat (Steam).lnk`。工具会保留其他快捷方式。启动器最多等待 120 秒，让 Steam 启动或完成游戏更新。工具会跳过重复启动，检查悬停设置并在启动游戏后退出，不改动兼容性设置，也不请求管理员权限。通过安装器停用检查或还原时也会移除工具创建的快捷方式。从商店版切换时，请单独停用商店启动任务。
- GitHub v2、v2.2、v2.3 和 v2.4 的 `BongoCatHover.exe`、`steamapps.path`、`Backups` 和 `status.txt` 保存在 `Documents\BongoCatHover` 下。商店版可共用备份，另用 `store-status.txt` 记录运行结果。错误信息可能包含本机路径。如果你启用了文件夹同步，Windows 或云服务商可能会同步这些文件。
- **GitHub v2.4** 将内嵌的托盘程序解压至 `Documents\BongoCatHover\Tray\<sha256>\BongoCatTray.exe`，启动前校验其 SHA-256。从“概览”单次启动时，工具会等待游戏启动，最长 60 秒。托盘程序会核对游戏进程 ID、启动时间、可执行文件路径和 Windows 会话，从本机安装的游戏中读取图标。选择**退出 Bongo Cat** 时，托盘程序请求游戏正常关闭，游戏退出后托盘程序自动结束，不添加新的启动项。
- 可选的诊断脚本 `BongoCat-Compare.ps1` 能将游戏注册表快照保存到脚本所在目录。公开反馈问题时，请勿上传这些快照、账户文件、备份或私人路径。

Steam 和游戏可能独立联网。Steam 的相关说明见 [Valve 隐私政策](https://store.steampowered.com/privacy_agreement/)，下载网站的相关说明见 [GitHub 隐私声明](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement)。

删除文件前，请先按[还原和卸载说明](./README.zh-CN.md)操作。删除启动器前须移除其 Steam 启动选项和登录快捷方式。请保留原始备份，直到确认还原成功。
