# Code signing policy

[English](#code-signing-policy) · [简体中文](#代码签名政策)

**v1 and v2 are unsigned.** Their existing downloads will stay available as published. A signed v2.1 is planned. SignPath Foundation approval has not been confirmed.

The following credit applies only to releases signed under the [SignPath Foundation program](https://signpath.org/terms) after approval.

> Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org)

## Team and release checks

The repository owner still needs to confirm these proposed roles.

| Role | Proposed member | Responsibility |
| --- | --- | --- |
| Author / committer | [stefanokratzdisteln-hash](https://github.com/stefanokratzdisteln-hash) | Maintain the code, build scripts and workflows. |
| Reviewer | [stefanokratzdisteln-hash](https://github.com/stefanokratzdisteln-hash) | Review changes from outside contributors before merging. |
| Release approver | [stefanokratzdisteln-hash](https://github.com/stefanokratzdisteln-hash) | Check the source revision and build, then manually approve each signing request. |

Before signing, all team members must use multi-factor authentication on GitHub and SignPath. The proposed process requires a traceable GitHub Actions build from this repository. Only the project’s own Windows launcher and installer are in scope. Steam, Bongo Cat, game data and third-party binaries are excluded.

Publishing a signed v2.1 requires project approval, manual approval of each signing request and verification of both the embedded launcher's and the installer's Windows Authenticode signatures. The release notes should identify the signed files and their SHA-256 checksums.

## Privacy policy

Bongo Cat Hover runs locally. Its installer, scripts and launcher do not collect telemetry or send files, account details or logs to the maintainers or to SignPath. Signing happens during the release build. Users do not need a SignPath account.

**What changes on your PC**

- **Both versions** read the Steam game manifest and Unity files to check compatibility. Before changing the hover default and its checkmark in `BongoCat_Data\level0`, the tool saves a copy of the original scene. The tool leaves game registry preferences unchanged.
- **v1** adds a Windows Startup shortcut for the current user and runs a PowerShell tray watcher. It keeps its files and backups under `%LOCALAPPDATA%\BongoCatHover`.
- **v2 and the proposed v2.1** check once per Steam launch. Setup reads the local Steam path and active account ID to locate the library and account settings. Automatic setup edits only Bongo Cat’s launch options (App ID `3419430`) in `localconfig.vdf` while Steam is closed. A temporary copy of this file may remain if the update fails. Manual setup lets you copy the launch option to the clipboard and enter it in Steam yourself.
- The v2 launcher, library path, scene backups and latest status are stored under `Documents\BongoCatHover`. Error messages may include local paths. Windows or your cloud provider may sync that folder if you have enabled sync.
- The optional `BongoCat-Compare.ps1` diagnostic can save game registry snapshots beside the script. Keep these snapshots, account files, backups and private paths out of public reports.

Steam and the game may use the network independently. See [Valve’s privacy policy](https://store.steampowered.com/privacy_agreement/) for Steam and [GitHub’s privacy statement](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement) for the download site.

Follow the [restore and uninstall instructions](./README.md) before deleting files. Remove the Steam launch option before deleting the v2 launcher. Keep the original backups until you have verified restoration.

---

# 代码签名政策

**v1 和 v2 均未签名。** 两个版本的原始下载文件将保留。项目计划发布签名版 v2.1，目前尚未确认获得 SignPath Foundation 批准。

以下署名仅适用于获批后通过 [SignPath Foundation 计划](https://signpath.org/terms) 签名的版本。

> 免费代码签名服务由 [SignPath.io](https://about.signpath.io) 提供，证书由 [SignPath Foundation](https://signpath.org) 提供。

## 团队职责与发布检查

以下分工尚待仓库所有者确认。

| 角色 | 拟任成员 | 职责 |
| --- | --- | --- |
| 作者与代码提交者 | [stefanokratzdisteln-hash](https://github.com/stefanokratzdisteln-hash) | 维护源代码、构建脚本和工作流。 |
| 代码审查者 | [stefanokratzdisteln-hash](https://github.com/stefanokratzdisteln-hash) | 合并前审查外部贡献者提交的更改。 |
| 发布审批者 | [stefanokratzdisteln-hash](https://github.com/stefanokratzdisteln-hash) | 核对源代码版本和构建结果，逐项人工审批签名请求。 |

开始签名前，所有团队成员须在 GitHub 和 SignPath 上使用多因素身份验证。按拟定流程，GitHub Actions 必须从本仓库的源代码构建程序，且构建过程可追溯。签名范围仅限本项目自行开发的 Windows 启动器和安装程序。Steam、Bongo Cat、游戏数据和第三方二进制文件均不在签名范围内。

只有在项目获批、每项签名请求均通过人工审批，且内嵌启动器与安装程序的 Windows Authenticode 签名均验证通过后，才可发布签名版 v2.1。发布说明应列出已签名的文件及其 SHA-256 校验值。

## 隐私政策

Bongo Cat Hover 在本机运行。安装程序、脚本和启动器均不收集遥测数据，也不会向维护者或 SignPath 发送文件、账户信息或日志。签名在发布构建阶段完成，用户无需注册 SignPath 账户。

**本机数据与配置变更**

- **两个现有版本**均读取 Steam 游戏清单和 Unity 文件以检查兼容性。在修改 `BongoCat_Data\level0` 中的悬停默认值和勾选标记前，工具会备份原始场景文件。游戏注册表偏好设置保持不变。
- **v1** 会在当前用户的 Windows 启动文件夹中添加快捷方式，并运行 PowerShell 托盘监控程序。程序文件和备份保存在 `%LOCALAPPDATA%\BongoCatHover` 下。
- **v2 和拟发布的 v2.1** 每次通过 Steam 启动游戏前检查一次。安装程序读取本机 Steam 路径和活动账户 ID 以定位游戏库及账户配置。自动安装在 Steam 退出后仅修改 `localconfig.vdf` 中 Bongo Cat 的启动选项（应用 ID 为 `3419430`）。如果更新失败，临时配置副本可能保留。手动安装时可将启动选项复制到剪贴板，再自行填入 Steam。
- v2 的启动器、游戏库路径、场景备份和最近一次运行状态保存在 `Documents\BongoCatHover` 下。错误信息可能包含本机路径。如果你启用了文件夹同步，Windows 或云服务商可能会同步这些文件。
- 可选的诊断脚本 `BongoCat-Compare.ps1` 能将游戏注册表快照保存到脚本所在目录。公开反馈问题时，请勿上传这些快照、账户文件、备份或私人路径。

Steam 和游戏可能独立联网。Steam 的相关说明见 [Valve 隐私政策](https://store.steampowered.com/privacy_agreement/)，下载网站的相关说明见 [GitHub 隐私声明](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement)。

删除文件前，请先按[还原和卸载说明](./README.zh-CN.md)操作。删除 v2 启动器前须移除其 Steam 启动选项。请保留原始备份，直到确认还原成功。
