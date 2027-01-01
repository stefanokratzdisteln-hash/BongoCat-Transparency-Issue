<p align="right">
  <strong>English</strong> · <a href="./README.zh-CN.md">简体中文</a>
</p>

# Bongo Cat Hover

<a href="https://apps.microsoft.com/detail/9N4TP2MHV8LW">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://get.microsoft.com/images/en-us%20light.svg">
    <img src="https://get.microsoft.com/images/en-us%20dark.svg" alt="Get Hover Transparency Helper from the Microsoft Store" width="161" height="44">
  </picture>
</a>

Make **Translucent on Hover** the default in Bongo Cat for Windows on Steam (App ID `3419430`). Move the pointer over the cat to fade it, then move away to bring it back.

**[Install Hover Transparency Helper from the Microsoft Store](https://apps.microsoft.com/detail/9N4TP2MHV8LW) (recommended)**

**v2.2 is now available on the Microsoft Store** for Windows x64 (package version `2.2.0.0`). The Store signs the package and delivers updates. You can now start Bongo Cat automatically when you sign in to Windows. This option is off by default.

The standalone GitHub v2.2 installer and the original v1 and v2 downloads remain available below.

[Code signing policy](./CODE_SIGNING.md) · [MIT license](./LICENSE) · [Windows build results](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/actions/workflows/windows.yml) · [All releases](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases)

This unofficial utility backs up `BongoCat_Data\level0` before changing two values for the hover setting and its checkmark. It leaves inventory, progress, Steam Cloud, game updates and registry preferences alone. [Why the setting normally resets](https://steamcommunity.com/app/3419430/discussions/0/588437021425671820/)

> **If you cannot click the cat**, focus Bongo Cat using the taskbar or **Alt+Tab**, then press **F4**. This turns off hover transparency for the current session and also exits Gaming Mode.

## Hover preview

<table align="center">
  <tr>
    <th align="center">Pointer away</th>
    <th align="center">Pointer over the cat</th>
    <th align="center">In-game settings</th>
  </tr>
  <tr>
    <td align="center" valign="middle">
      <a href="./docs/screenshots/bongo-cat-normal.png"><img src="./docs/screenshots/preview/bongo-cat-normal.png" width="197" alt="Bongo Cat and the drums are fully visible"></a>
    </td>
    <td align="center" valign="middle">
      <a href="./docs/screenshots/bongo-cat-hover.png"><img src="./docs/screenshots/preview/bongo-cat-hover.png" width="219" alt="The cat and drums fade while the emote menu stays visible"></a>
    </td>
    <td align="center" valign="middle">
      <a href="./docs/screenshots/bongo-cat-settings.png"><img src="./docs/screenshots/bongo-cat-settings.png" width="190" alt="Translucent On Hover is checked in Bongo Cat’s Interaction settings"></a>
    </td>
  </tr>
</table>

In Bongo Cat, open **Settings → Interaction** to check that **Translucent On Hover** is enabled. The **1s** timeout shown here is an example. Select any image to see the original screenshot.

## Choose a version

| Version | When it runs | What happens at Windows sign-in |
| --- | --- | --- |
| **[Microsoft Store v2.2](https://apps.microsoft.com/detail/9N4TP2MHV8LW) (recommended)** | Check once or enable checks on every Steam launch. | Optionally starts the game using a Windows startup task. |
| [GitHub v2.2](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.2) | Checks and repairs on launch, then exits. | Optionally starts the game with a shortcut for your Windows account. |
| [v2 · Original installer](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2/BongoCat-Hover-v2-Setup-x64.exe) | Once per Steam launch, then exits. | No automatic game launch. |
| [v1 · Tray watcher](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/v1) | Every 10 seconds. PowerShell stays in the tray. | Starts the watcher and leaves Steam launch options alone. |

**Use one checker and one sign-in option.** If a previous setup already starts Bongo Cat correctly, you can keep it. Before switching versions, disable the old checker and sign-in entry. Keep your backups. [v2 checksums](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2/SHA256SUMS.txt) · [v2 release notes](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2) · [v2 source](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/v2)

## Install from Microsoft Store

1. Install Bongo Cat from Steam and launch it once. Exit the game. Install or update **Hover Transparency Helper** through the Microsoft Store.
2. Choose **Overview → Check and play** for one launch. To check on every Steam launch, close Steam and the game and use **Steam setup → Enable checks**.
3. Before uninstalling, disable sign-in launch if present. Close Steam and the game, choose **Steam setup → Disable checks** for each linked account, then **Overview → Restore original**. Uninstall in Windows Settings. [Store guide](./msix/README.md) · [Privacy policy](./msix/PRIVACY.md)

## Install GitHub v2.2 or v2

[GitHub v2.2 installer for Windows x64](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2.2/BongoCat-Hover-v2.2-Setup-x64.exe) · [SHA-256 checksums](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2.2/SHA256SUMS.txt) · [v2.2 release notes](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.2)

The GitHub v2.2 installer **is unsigned**. Windows may show “Unknown publisher”. A checksum helps you compare downloads. It cannot verify the publisher. The [signing workflow](./.github/workflows/windows.yml) reserves `v2.2-signed` for a separate release after SignPath Foundation approval and verification of both signatures.

Use Windows x64 with .NET Framework 4.8 and a local Steam library. Install Bongo Cat and run it once. Both installers include a compiled launcher.

### Automatic setup

1. Download the installer and `SHA256SUMS.txt` from the same release. Compare the SHA-256 before running the installer. From the download folder, run the command below in PowerShell. Substitute `BongoCat-Hover-v2-Setup-x64.exe` for the original version.
2. Save your work in other games, then exit Bongo Cat and Steam normally. The installer never closes games for you.
3. Run the installer and select **Install or repair**. Setup stops if it cannot identify the Steam account or if Bongo Cat has different launch options.
4. Launch Bongo Cat from the Steam library or its usual desktop shortcut. Hover over the cat without touching the checkbox. Running `BongoCat.exe` directly skips the check.

```powershell
Get-FileHash -Algorithm SHA256 .\BongoCat-Hover-v2.2-Setup-x64.exe
```

Keep `Documents\BongoCatHover` in place. It contains `BongoCatHover.exe`, the library path and `Backups`. Keep or re-download the matching installer to change settings later.

### Manual setup with Steam open

1. Select **Set up manually → Install launcher → Copy launch option**.
2. In Steam, right-click **Bongo Cat → Properties → General → Launch Options**. Paste the complete line, including quotes and `%command%`. Save any existing options and resolve conflicts first.
3. Close Properties and launch the game through Steam. [Steam launch options help](https://help.steampowered.com/en/faqs/view/7D01-D2DD-D75E-2955) · [Windows example using %command%](https://github.com/mtkennerly/ludusavi/blob/master/docs/help/game-launch-wrapping.md#steam)

### Upgrade from v1 or v2

Use either v2.2 setup method. Setup copies verified v1 backups, keeps the original copies and stops the old tray watcher and its sign-in shortcut. A v2 upgrade keeps existing backups. If you move the Steam library later, run **Install or repair** again.

## Start Bongo Cat at Windows sign-in

This feature is **off by default**. In **Windows Settings → Apps → Startup**, enable Steam and make sure it can sign you in. Disable any older Bongo Cat startup entry before adding another.

| Edition | Turn on | Turn off without changing Steam |
| --- | --- | --- |
| Microsoft Store v2.2 | **Windows sign-in → Enable at sign-in** | **Windows sign-in → Disable at sign-in** |
| GitHub v2.2 | After installation, open **Windows sign-in… → Enable** in the installer. | **Windows sign-in… → Remove shortcut** |

GitHub v2.2 adds `Bongo Cat (Steam).lnk` to the current user’s Startup folder. It will not overwrite another shortcut with that name. Press **Win+R**, enter `shell:startup` and inspect the existing shortcut before moving it. The Store version uses a Windows startup task instead. If Windows has disabled the task, manage it in **Settings → Apps → Startup**.

**What to expect.** At the next sign-in, the helper waits until Steam has been running for at least **15 seconds** and the game update has finished. It waits up to **120 seconds** in total. It then checks the hover settings, repairs them if needed, starts the game and exits. It skips a duplicate launch. If the wait expires, finish updating and launch through Steam with checks enabled.

## Disable or restore GitHub v2.2 or v2

Exit Bongo Cat and Steam. Run the matching installer. For GitHub v2.2, both actions also remove its own sign-in shortcut. Unrelated shortcuts stay in place.

| Action | Result |
| --- | --- |
| **Disable checks** | Removes this tool’s Steam launch option. The game file stays unchanged, so hover transparency may remain on. |
| **Restore original** | Disables checks and restores the original only when the result matches a verified backup. Keeps the backups. |

**To uninstall**, restore the original, verify the launch option and shortcut are gone and test a normal Steam launch. You may then delete `Documents\BongoCatHover` after saving any backups you want to keep. The Store edition can share those backups.

**If restoration fails**, the checks may already be disabled. Keep the backups. Remove only the helper’s entry from Launch Options if it remains, then use **Properties → Installed Files → Verify integrity of game files** in Steam. Never overwrite a different build with an old scene.

## Install or restore v1

1. [Download the v1 source ZIP](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/archive/refs/tags/v1.zip) and extract it. Use Windows PowerShell 5.1. If needed, set `$apps` in `BongoCat-Hover.ps1` to your Steam library’s `steamapps` directory. The default is `D:\Program Files (x86)\Steam\steamapps`. Keep `BongoCat-Layout.cs` byte-for-byte unchanged.
2. Exit Bongo Cat, run `只读检查.cmd` to check compatibility, then run `重新启用自动检查.cmd`. Wait for the tray to report that hover is on before launching the game.
3. To stop the watcher but keep the game file, run `仅停用自动检查.cmd`. To restore the original, close Bongo Cat and run `还原原版并停用.cmd` from the v1 folder. Keep `%LOCALAPPDATA%\BongoCatHover\Backups` until you verify the result.

## Check status and troubleshoot

Open `Documents\BongoCatHover\status.txt` for the GitHub launcher or `Documents\BongoCatHover\store-status.txt` for the Store app. The latest check replaces the previous result.

| Entry or symptom | What to do |
| --- | --- |
| `unchanged` | The setting was already on. No write was needed. |
| `repaired` | The launcher restored the hover default before starting the game. |
| `SKIPPED` or `login` with `skipped` | Check the reason. Finish any Steam update and try again. If the layout changed, wait for a compatible release. |
| `ERROR 740` or no game after sign-in | In Steam, browse Bongo Cat’s installed files. Right-click `BongoCat.exe` → **Properties → Compatibility** and clear **Run this program as an administrator**. If your organization requires elevation, leave sign-in launch off. |
| `0x3` or no new log | Check Windows Startup apps and the installed launcher. Repair the installation or remove only the helper’s Steam launch option. |

The v2.2 login check runs with normal user permissions. It does not request elevation, change compatibility settings or disable User Account Control. Tested with Steam build `27626659`. Future game layouts may differ.

## Source and tests

See the [installer build files](./packaging), [original v2 installer sources](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/19d65dff42f06912b35aa01b39146e125ea5dd78) and [maintainer signing process](./packaging/signpath/README.md). Local builds are unsigned. The MIT license applies to this utility. Steam and Bongo Cat are distributed separately.

The Windows PowerShell 5.1 source tools include `安装启动检查.cmd` for automatic setup, `生成启动选项.cmd` for manual setup and `只读检查.cmd` for status. Use the installer for the sign-in shortcut. For integration tests, supply an original scene and matching globals. Do not publish game files, backups, registry snapshots or Steam account data.

```powershell
powershell.exe -NoProfile -File .\packaging\Build.ps1
powershell.exe -NoProfile -File .\tests\Build.ps1
powershell.exe -NoProfile -File .\tests\Options.ps1
powershell.exe -NoProfile -File .\tests\Launch.ps1 -Original "D:\copy\level0" -Globals "D:\copy\globalgamemanagers.assets"
powershell.exe -NoProfile -File .\tests\Setup.ps1 -Original "D:\copy\level0" -Globals "D:\copy\globalgamemanagers.assets"
```
