<p align="right">
  <strong>English</strong> · <a href="./README.zh-CN.md">简体中文</a>
</p>

# Bongo Cat Hover

Make **Translucent on Hover** the default in the Windows Steam edition of Bongo Cat (App ID `3419430`). Move the pointer over the cat to fade it, then move away to bring it back.

**[Download the v2 installer for Windows x64](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2/BongoCat-Hover-v2-Setup-x64.exe)** · [SHA-256 checksums](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2/SHA256SUMS.txt) · [Release notes](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2)

**v1 and v2 are unsigned.** The [v2.1 release workflow](./.github/workflows/windows.yml) requires SignPath Foundation approval and verified signatures on both the installer and the embedded launcher. See [Releases](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases) for published builds. A passing test run alone does not indicate a signed release.

[Code signing policy](./CODE_SIGNING.md) · [MIT license](./LICENSE) · [Windows build results](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/actions/workflows/windows.yml)

This unofficial tool edits two values in `BongoCat_Data\level0`, one for the setting and one for its checkmark. It backs up the original before writing. It leaves inventory, progress and registry preferences alone. The [game developer explains why the setting normally resets](https://steamcommunity.com/app/3419430/discussions/0/588437021425671820/).

> **If you cannot click the cat**, focus Bongo Cat using the taskbar or **Alt+Tab**, then press **F4**. This turns off hover transparency for the current session and also exits Gaming Mode.

## Choose a version

| | [v1 · Tray watcher](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/v1) | [v2 · Launch check](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/v2) |
| --- | --- | --- |
| When it runs | At Windows sign-in, then every 10 seconds | Once before each Steam launch of Bongo Cat |
| After Steam updates or verifies the game | Rechecks after the files settle and the game closes | Rechecks at the next Steam launch |
| While you play | PowerShell stays in the tray, about 102 MB observed on one PC | The launcher exits. No resident checker or sign-in task |
| Steam launch options | No change | Adds a launcher for Bongo Cat only |
| Backup location | `%LOCALAPPDATA%\BongoCatHover\Backups` | `Documents\BongoCatHover\Backups` |

**Choose v2 for normal use.** Use v1 if you need to leave Steam launch options unchanged and accept a background process. Run only one version at a time.

## Install v2

Use Windows x64 with .NET Framework 4.8 and a local Steam library. Install Bongo Cat and run it once. The installer includes the compiled launcher. You do not need to compile the source or install a development kit.

### Automatic setup

1. Download `BongoCat-Hover-v2-Setup-x64.exe` above. The installer is **unsigned**. Verify its SHA-256 against `SHA256SUMS.txt` before running it. In PowerShell, from the download folder, run the command below.
2. Save any work in other Steam games, then exit Bongo Cat and Steam normally. The installer never closes games for you.
3. Run the installer, select **Install or repair**, and confirm. The installer stops if the account is ambiguous or Bongo Cat already has different launch options.
4. Open Steam and launch Bongo Cat from the library or its original Steam desktop shortcut. Hover over the cat without touching the checkbox. Running `BongoCat.exe` directly skips the check.

```powershell
Get-FileHash -Algorithm SHA256 .\BongoCat-Hover-v2-Setup-x64.exe
```

The installer places `BongoCatHover.exe`, the library path and backups in the **BongoCatHover** folder under Windows **Documents**. Keep that folder in place. Keep or re-download the installer to disable checks or restore the original later.

### Manual setup with Steam open

1. Select **Set up manually** → **Install launcher** → **Copy launch option**.
2. In Steam, right-click **Bongo Cat → Properties → General → Launch Options**. Paste the complete line, including the quotes and `%command%`. If the field contains other options, preserve them and resolve the conflict before proceeding.
3. Close Properties and launch the game through Steam. The check runs on the next launch.

[Steam launch options help](https://help.steampowered.com/en/faqs/view/7D01-D2DD-D75E-2955) · [Windows example using %command%](https://github.com/mtkennerly/ludusavi/blob/master/docs/help/game-launch-wrapping.md#steam)

### Upgrade from v1

Follow either v2 installation method. Setup copies verified v1 backups, retains the originals and stops the old tray watcher and its sign-in shortcut. If you change the Steam library later, run **Install or repair** again.

## Disable or restore v2

Exit Bongo Cat and Steam. Open the same v2 installer and choose the action you need.

| Action | Result |
| --- | --- |
| **Disable checks** | Removes this tool’s launch option. Keeps the current game file, so hover may remain enabled. |
| **Restore original** | Removes this tool’s launch option first, then restores the original when the resulting file exactly matches a verified backup. Keeps the backups. |

**To uninstall**, first restore the original, confirm the tool’s launch option is gone and test a normal Steam launch. You can then delete the **BongoCatHover** folder under **Documents**. Save a copy of the backups first if you want to keep them.

**If restoration fails**, checks may already be disabled. Keep the backups. Remove only this tool’s entry from Launch Options if it remains, then use **Properties → Installed Files → Verify integrity of game files** in Steam. Never copy an old build’s scene over a different build.

## Install or restore v1

1. [Download the v1 source ZIP](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/archive/refs/tags/v1.zip) and extract it. Use Windows PowerShell 5.1. If necessary, set `$apps` in `BongoCat-Hover.ps1` to your Steam library’s `steamapps` directory. The default is `D:\Program Files (x86)\Steam\steamapps`. Keep `BongoCat-Layout.cs` byte-for-byte unchanged.
2. Exit Bongo Cat, run `只读检查.cmd` to check compatibility, then run `重新启用自动检查.cmd`. Wait for the tray to report that hover is on before launching the game.
3. To stop the watcher but keep the game file, run `仅停用自动检查.cmd`. To restore the original, close Bongo Cat and run `还原原版并停用.cmd` from the v1 folder. Keep the backup folder until you verify the result.

## Check status and troubleshoot

Open `Documents\BongoCatHover\status.txt` after a Steam launch. The last entry reports what the launcher did.

| Entry or symptom | What to do |
| --- | --- |
| `unchanged` | The setting was already on. No write was needed. |
| `repaired` | The launcher restored the hover default before the game started. |
| `SKIPPED` | Check the reason in the log. Finish any Steam update and try again. If the layout has changed, wait for a compatible release. |
| `0x3` or no new log entry | Check that the launcher still exists under Documents. Reinstall it or clear the tool’s launch option to start the game directly. |

Tested with Steam build `27626659`. Future game layouts may differ. A game configured to run as administrator can still display its normal Windows confirmation prompt.

## Source and tests

The v2 tag preserves the original launcher sources. The [installer build files](./packaging) and bilingual documentation are on the default branch. The source package also supports `安装启动检查.cmd` for automatic setup, `生成启动选项.cmd` for manual setup and `只读检查.cmd` for status. These scripts use Windows PowerShell 5.1 and the .NET Framework compiler.

The [original v2 installer sources](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/19d65dff42f06912b35aa01b39146e125ea5dd78) remain available. Local builds from `main` produce unsigned v2.1 development files. Only the [maintainer signing process](./packaging/signpath/README.md) can publish a signed v2.1 release. The MIT license applies to this tool. Steam and the game are distributed separately.

Run these commands from the repository root. Supply an original scene and matching globals for the integration tests. Do not publish game files, backups, registry snapshots or Steam account data.

```powershell
powershell.exe -NoProfile -File .\packaging\Build.ps1
powershell.exe -NoProfile -File .\tests\Build.ps1
powershell.exe -NoProfile -File .\tests\Options.ps1
powershell.exe -NoProfile -File .\tests\Launch.ps1 -Original "D:\copy\level0" -Globals "D:\copy\globalgamemanagers.assets"
powershell.exe -NoProfile -File .\tests\Setup.ps1 -Original "D:\copy\level0" -Globals "D:\copy\globalgamemanagers.assets"
```
