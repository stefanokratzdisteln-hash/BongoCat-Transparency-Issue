# Hover Transparency Helper · MSIX

[English](#hover-transparency-helper--msix) · [简体中文](#微软商店版本)

This branch adapts the Windows v2 launch check for the Microsoft Store. The [v1 source](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/v1), [v2 installer](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2) and the SignPath release workflow are separate. No Microsoft Store approval or signing is implied.

## Using the packaged app

The app requires Windows x64 with .NET Framework 4.8, Steam and a locally installed copy of Bongo Cat. Run the game once. The helper uses only current-user access. It needs permission to write to the game data folder. Close the game before making changes.

- **Overview → Check and play** verifies the scene and its Unity metadata, backs up the original if a change is needed, changes two flags and opens Steam. The helper exits. This action leaves Steam launch options alone.
- **Steam setup → Enable checks** adds a one-shot check before each Steam launch. Close Steam and the game first. If you have v1 or v2 installed, disable its checker before switching. Keep the verified backups in `Documents\BongoCatHover\Backups`. Automatic setup refuses to replace other launch options.
- **Copy launch option** gives the same command for manual setup with Steam open. Keep any existing options and resolve conflicts first. Check the Windows app execution alias if the link is unavailable. No copy of the launcher is installed in Documents.
- The Steam command uses the package's registered `HoverTransparencyHelper.exe` alias with `--steam %command%`. It checks only app `3419430`. A changed or unknown layout is skipped. See `Documents\BongoCatHover\store-status.txt` for the latest launch result. Press **F4** with the game focused to turn off the effect for the session.

## Restore and uninstall

1. Exit Steam and Bongo Cat. Use **Steam setup → Disable checks** for every linked Steam account. Alternatively, remove only this app’s command from Bongo Cat’s Steam launch options.
2. Choose **Overview → Restore original**. The app requires an exact, verified backup. If restoration is unavailable, keep the backups and use Steam’s game file verification.
3. Check that Bongo Cat starts from Steam without the helper. Uninstall the helper in Windows Settings. Backups and the latest log in Documents remain under your control.
4. If you uninstalled first, remove the stale launch option in Steam before starting the game. Windows removes the registered alias during uninstall.

## Build and verification

Use Windows PowerShell 5.1 and the x64 Windows SDK tools. The [deployment workflow](../.github/workflows/msix-test.yml) uses version `10.0.26100.9457` of [Microsoft.Windows.SDK.BuildTools](https://www.nuget.org/packages/Microsoft.Windows.SDK.BuildTools/10.0.26100.9457). Its [disposable VM test](./Test-Deployment.ps1) downloads the pinned package, checks the digest and verifies the Microsoft tool signatures. No test certificate is installed on an end user's computer.

From the repository root, point `$sdk` at the folder containing `makeappx.exe` and `makepri.exe`. Use a fresh output directory.

```powershell
$sdk = 'C:\SDK\bin\10.0.26100.0\x64'
.\msix\Build.ps1 -ToolsDir $sdk -OutputDir .\dist\preview
.\msix\Capture.ps1 -BuildFolder .\dist\preview -Destination .\dist\images
.\msix\Integration.ps1 -Original 'D:\copy\level0' -Globals 'D:\copy\globalgamemanagers.assets'
```

The default unsigned preview has a placeholder identity. Do not distribute, submit or install it as a production app. Capture uses the unpacked app screens on a compatible desktop. The repository contains no game content. The isolated [synthetic launch tests](./Test-SteamLaunch.ps1) use [purpose-built sample data](./SyntheticScene.cs).

## Store submission

Before building the submission package, reserve the exact product name and obtain the three public manifest fields in [Partner Center](https://partner.microsoft.com/dashboard/apps-and-games/overview). Use an external JSON file with the keys `Name`, `Publisher`, `PublisherDisplayName` and `DisplayName`. The first three values must match Product identity. The fourth is the exact reserved product name. No secrets are needed.

```powershell
.\msix\Build.ps1 -ToolsDir $sdk -OutputDir .\dist\store -Version 2.0.0.0 -IdentityFile D:\private\identity.json
```

Retest the final identity and version on a clean Windows device. Check the Windows App Certification Kit report independently of the deployment job. The owner reviews [listing copy](./Store-listing.md), [privacy](./PRIVACY.md), [certification notes](./Certification.md), screenshots, rights, age ratings, markets and availability, then confirms submission in Partner Center. The Store handles distribution signing after certification. It does not sign the standalone v2 EXE.

---

# 微软商店版本

本分支以 v2 的启动检查为基础，适配 Windows x64 的 MSIX 打包与微软商店。原有 [v1 源码](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/v1)、[v2 安装包](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2)和 SignPath 工作流独立保留。此处提供开发及测试资料，商店审核和签名须另行完成。

## 使用

需已安装 .NET Framework 4.8、Steam 及本地 Windows 版 Bongo Cat。先运行一次游戏。修改前关闭游戏，并确认当前用户有游戏数据目录的写入权限。

- **概览 → 检查并启动**会验证场景和 Unity 元数据，需要修改时先备份原文件，再改动两个标记。工具通过 Steam 启动游戏后退出，保留 Steam 原有的启动选项。
- **Steam 设置 → 启用启动检查**可沿用原有 Steam 库和桌面快捷方式。请先退出 Steam 和游戏。使用过 v1 或 v2 的用户应先停用原检查器，保留 `Documents\BongoCatHover\Backups` 中的备份。自动设置遇到已有的其他启动参数会停止。
- 通过**复制启动选项**可在 Steam 运行时手动设置。先保存已有选项并处理冲突。若关联不可用，请检查 Windows 应用执行别名。MSIX 不会向“文档”目录另装可执行文件。
- Steam 使用 `HoverTransparencyHelper.exe` 注册别名和 `--steam %command%` 启动程序，仅针对应用 `3419430`。遇到无法识别的游戏结构时跳过修改。最近一次结果保存在 `Documents\BongoCatHover\store-status.txt`。选中游戏窗口并按 **F4** 可临时关闭效果。

## 还原和卸载

1. 退出 Steam 和游戏，在**Steam 设置 → 停用启动检查**中为每个已关联的 Steam 账户分别停用。也可在 Steam 的 Bongo Cat 启动选项里仅移除本工具对应的命令。
2. 选择**概览 → 还原原版**。工具只接受完全匹配的已验证备份。若无法还原，请保留备份并通过 Steam 验证游戏文件。
3. 确认不依赖本工具也能正常启动游戏，再通过 Windows 设置卸载应用。“文档”目录下的备份和最近一次启动记录由用户自行保留或删除。
4. 若先卸载了本工具，Windows 已删除其执行别名。请先在 Steam 中移除失效的启动选项再启动游戏。

## 构建和验证

请使用 Windows PowerShell 5.1、x64 Windows SDK 工具和上方英文部分的命令。默认构建使用预览标识，不能作为正式应用安装、发布或上传。隔离测试使用合成数据，不需要将游戏文件上传到仓库。

## 上架

请在 [Partner Center](https://partner.microsoft.com/dashboard/apps-and-games/overview) 预留应用名称，将产品标识中的三项公开字段及预留名称写入仓库外的 JSON 文件，分别对应 `Name`、`Publisher`、`PublisherDisplayName` 和 `DisplayName`。使用上方带 `-IdentityFile` 的命令生成正式候选包，重新测试并核对 Windows 应用认证工具包的独立报告。所有者须核对[商店文案](./Store-listing.md)、[隐私政策](./PRIVACY.md)、[审核说明](./Certification.md)、截图、权利、年龄分级、市场和可用性，最后在微软页面亲自确认提交。商店审核后的签名仅适用于商店分发的包。
