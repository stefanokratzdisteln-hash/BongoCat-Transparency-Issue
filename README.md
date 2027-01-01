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

**Microsoft Store v2.3 (`2.3.0.0`)** has been released for Windows x64. The Store signs the package and delivers updates. For the new tray icon, check that the installed version is **2.4.0.0 or later**. Store updates become available after Microsoft certification and publication.

[GitHub v2.4 installer for Windows x64](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2.4/BongoCat-Hover-v2.4-Setup-x64.exe) · [SHA-256 checksums](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2.4/SHA256SUMS.txt) · [Release notes](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.4)

The standalone GitHub installer is **unsigned**. Windows may display “Unknown publisher”. The original v1, v2, v2.2 and v2.3 downloads remain available below.

[Code signing policy](./CODE_SIGNING.md) · [MIT license](./LICENSE) · [Windows build results](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/actions/workflows/windows.yml) · [All releases](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases)

This unofficial utility backs up `BongoCat_Data\level0` before changing two values for the hover setting and its checkmark. It leaves inventory, progress, Steam Cloud, game updates and registry preferences alone. [Why the setting normally resets](https://steamcommunity.com/app/3419430/discussions/0/588437021425671820/)

> **If you cannot click the cat**, focus Bongo Cat using the taskbar or **Alt+Tab**, then press **F4**. This turns off hover transparency for the current session and also exits Gaming Mode.

## Close Bongo Cat from the system tray

**Requires version 2.4.0.0 or later.** Launch Bongo Cat from **Overview**, through Steam with **Automatic checks** enabled, or at Windows sign-in with **Automatic launch** enabled.

1. To keep the cat on your desktop and hide its taskbar button, open **Settings → System** in the game and clear **Taskbar Icon**. Checking **Translucent On Hover** again in the game may bring the button back.
2. To quit, right-click **Bongo Cat** in the Windows system tray near the clock and choose **Exit Bongo Cat**. Check the hidden icons if necessary. The command asks the game to close normally. If the game stays open, use its own exit control.

The launch check ends after starting the game. A separate `BongoCatTray.exe` runs only while the game is open and adds no startup entry. Running `BongoCat.exe` directly may skip the tray. For a single launch from Overview, the helper waits up to 60 seconds for the game to start. If an update takes longer, let it finish and relaunch through Steam with **Automatic checks** enabled.

## The interface introduced in v2.3

The dark, frosted interface brings larger **Steam setup** and **Restore original** buttons to **Overview**. Hover over the paw to preview the fade without changing the game. Hover over a heading or press **Tab** to focus its action and read a tip.

The main button shows **Enable and play** when the setting is off and **Check and play** when it is on.

<p align="center">
  <a href="./docs/screenshots/v2.3/en-US-Overview.png"><img src="./docs/screenshots/v2.3/en-US-Overview.png" width="720" alt="English v2.3 Overview with a dark sidebar, hover preview and controls for Steam setup and restoring game files"></a>
</p>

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
| **[Microsoft Store](https://apps.microsoft.com/detail/9N4TP2MHV8LW) (recommended)** | Check once or before each Steam launch. | Optional Windows startup task. |
| [GitHub v2.4](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.4) | Check once or before each Steam launch. The tray icon stays until the game exits. | Optional shortcut for your Windows account. |
| [GitHub v2.3](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.3) | Check once or install the launcher for checks before each Steam launch. | Optional shortcut for your Windows account. |
| [GitHub v2.2](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.2) | Checks and repairs on launch, then exits. | Optional shortcut for your Windows account. |
| [v2 · Original installer](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2/BongoCat-Hover-v2-Setup-x64.exe) | Once per Steam launch, then exits. | No automatic game launch. |
| [v1 · Tray watcher](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/v1) | Every 10 seconds. PowerShell stays in the tray. | Starts the watcher and leaves Steam launch options alone. |

**Use one checker and one sign-in method.** Before switching between GitHub and the Store, turn off the previous edition’s sign-in entry and remove its launch option from each linked Steam account. Keep your backups. Both editions can use `Documents\BongoCatHover\Backups`.

## Install from Microsoft Store

1. Install Bongo Cat in a local Steam library, run it once and close the game. Install or update **[Hover Transparency Helper](https://apps.microsoft.com/detail/9N4TP2MHV8LW)**.
2. For a single launch, open **Overview** and choose **Enable and play** or **Check and play**. For checks before every Steam launch, close Steam and the game, then turn on **Steam setup → Automatic checks**.
3. To set up checks with Steam open, choose **Copy launch option** and paste the full line into **Bongo Cat → Properties → General → Launch Options**. Preserve existing options and resolve conflicts first. The Store uses the registered alias `%LOCALAPPDATA%\Microsoft\WindowsApps\HoverTransparencyHelper.exe`. It keeps the launcher inside the package.
4. Before uninstalling, turn off **Windows sign-in → Automatic launch**. Exit Steam and Bongo Cat, turn off **Steam setup → Automatic checks** for every linked account, then choose **Overview → Restore original**. Uninstall in Windows Settings. If you already uninstalled, remove the stale helper command from Steam before starting the game.

[Store guide](./msix/README.md) · [Store privacy policy](./msix/PRIVACY.md) · [Previous Store v2.2 guide](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/blob/2dcfde93b58523173d6d6a2a9db3fddfd9f9287d/msix/README.md)

## Install GitHub v2.4

Use Windows x64 with .NET Framework 4.8. Run Bongo Cat once in a local Steam library and exit the game. Download the [installer](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2.4/BongoCat-Hover-v2.4-Setup-x64.exe) and [SHA256SUMS.txt](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2.4/SHA256SUMS.txt) from the same release. Run this PowerShell command in the download folder and compare the result with the checksum before running setup. A match checks file contents but cannot verify the publisher.

```powershell
Get-FileHash -Algorithm SHA256 .\BongoCat-Hover-v2.4-Setup-x64.exe
```

For a **single launch**, open the installer and use the main button in **Overview**. This leaves Steam launch options unchanged. To keep checking after game updates, choose one setup method below.

### Automatic setup

1. Save your work in other games, then exit Bongo Cat and Steam normally. Setup never closes games for you.
2. Choose **Steam setup → Install or repair** and confirm. The installer stops if it cannot identify the Steam account or if Bongo Cat has different launch options.
3. Start Bongo Cat from the Steam library or its usual Steam shortcut. Check the hover effect before touching the checkbox. Running `BongoCat.exe` directly skips the check.

### Manual setup with Steam open

1. In the GitHub installer, choose **Steam setup → Copy launch option** and confirm. This installs or updates the launcher and copies its command.
2. In Steam, right-click **Bongo Cat → Properties → General → Launch Options**. Paste the complete line, including quotes and `--steam %command%`. Save existing options and resolve conflicts first.
3. Close Properties and launch the game through Steam. [Steam launch options help](https://help.steampowered.com/en/faqs/view/7D01-D2DD-D75E-2955) · [Windows example using %command%](https://github.com/mtkennerly/ludusavi/blob/master/docs/help/game-launch-wrapping.md#steam)

Keep `Documents\BongoCatHover` in place. It contains `BongoCatHover.exe`, `steamapps.path` and `Backups`. GitHub v2.4 extracts its tray app to `Documents\BongoCatHover\Tray\<sha256>\BongoCatTray.exe`, where `<sha256>` is the file’s SHA-256 digest. Keep the matching installer for later changes. If you move the library, run **Install or repair** again.

### Upgrades and earlier installers

Either v2.4 setup method copies verified v1 backups, keeps the originals and retires the old tray watcher and startup shortcut. Upgrading from v2, v2.2 or v2.3 keeps existing backups. Run **Install or repair** with v2.4 to update an existing GitHub launcher for tray support. For the previous interface, use the [v2 and v2.2 installation and restore guide](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/blob/2dcfde93b58523173d6d6a2a9db3fddfd9f9287d/README.md).

- **v2.3** · [Windows x64 installer](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2.3/BongoCat-Hover-v2.3-Setup-x64.exe) · [SHA-256](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2.3/SHA256SUMS.txt) · [Release notes](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.3)
- **v2.2** · [Windows x64 installer](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2.2/BongoCat-Hover-v2.2-Setup-x64.exe) · [SHA-256](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2.2/SHA256SUMS.txt) · [Release notes](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2.2)
- **v2** · [Windows x64 installer](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2/BongoCat-Hover-v2-Setup-x64.exe) · [SHA-256](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/download/v2/SHA256SUMS.txt) · [Release notes](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2) · [Source](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/v2)

## Start Bongo Cat at Windows sign-in

Sign-in launch is **off by default**. In **Windows Settings → Apps → Startup**, enable Steam and make sure it can sign you in. Disable older Bongo Cat startup entries first. A Store task and a GitHub shortcut can coexist, so check both before enabling one.

| Edition | Turn on | Turn off without changing Steam |
| --- | --- | --- |
| Microsoft Store v2.3 / v2.4 | Turn on **Windows sign-in → Automatic launch**. | Turn off the same switch. |
| GitHub v2.3 / v2.4 | Install the launcher using either setup method, then turn on **Windows sign-in → Automatic launch**. | Turn off the same switch. |
| Microsoft Store v2.2 | **Windows sign-in → Enable at sign-in** | **Windows sign-in → Disable at sign-in** |
| GitHub v2.2 | After installation, open **Windows sign-in… → Enable** in the installer. | **Windows sign-in… → Remove shortcut** |

- **Microsoft Store** uses a packaged Windows startup task. It works independently of Steam checks. If Windows has disabled the task, manage **Hover Transparency Helper** in Startup apps and refresh the helper.
- **GitHub** creates `Bongo Cat (Steam).lnk` in the current user’s Startup folder. Any unrelated shortcut of the same name stays untouched. If the app reports a conflict, press **Win+R**, enter `shell:startup` and check the target before moving anything. The GitHub shortcut points to `Documents\BongoCatHover\BongoCatHover.exe` with `--login`.

At sign-in the helper waits until Steam has been running for at least **15 seconds** and any game update has finished. It waits up to **120 seconds** in total. It checks the setting, repairs it if needed on a compatible build, starts the game once and exits. With v2.4, the separate tray icon remains until the game closes. If the wait expires, let Steam finish updating and start the game manually.

## Disable or restore GitHub v2.4

Exit Bongo Cat and Steam. Run the matching installer. Both actions below remove the GitHub launcher’s own sign-in shortcut. They preserve unrelated shortcuts and backups.

| Action | Result |
| --- | --- |
| Turn off **Steam setup → Automatic checks** | Removes this tool’s Steam launch option for the current account. The game file stays unchanged, so hover transparency may remain on. |
| **Overview → Restore original** | Disables checks for this account and restores the original only when it matches a verified backup. |

**To uninstall**, disable checks for all linked accounts and restore the original. Verify the launch option and shortcut are gone and test a normal Steam launch. Save any backups you want to keep before deleting `Documents\BongoCatHover`. Keep the folder if the Store edition uses it.

**If restoration fails**, checks may already be disabled. Keep the backups. Remove only the helper’s entry from Launch Options if it remains, then use **Properties → Installed Files → Verify integrity of game files** in Steam. Never overwrite a different build with an old scene.

## Install or restore v1

1. [Download the v1 source ZIP](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/archive/refs/tags/v1.zip) and extract it. Use Windows PowerShell 5.1. If needed, set `$apps` in `BongoCat-Hover.ps1` to your Steam library’s `steamapps` directory. The default is `D:\Program Files (x86)\Steam\steamapps`. Keep `BongoCat-Layout.cs` byte-for-byte unchanged.
2. Exit Bongo Cat, run `只读检查.cmd` to check compatibility, then run `重新启用自动检查.cmd`. Wait for the tray to report that hover is on before launching the game.
3. To stop the watcher but keep the game file, run `仅停用自动检查.cmd`. To restore the original, close Bongo Cat and run `还原原版并停用.cmd` from the v1 folder. Keep `%LOCALAPPDATA%\BongoCatHover\Backups` until you verify the result.

## Check status and troubleshoot

Open `Documents\BongoCatHover\status.txt` for the GitHub launcher or `Documents\BongoCatHover\store-status.txt` for the Store app. The latest Steam or sign-in launch replaces the previous result.

| Entry or symptom | What to do |
| --- | --- |
| `unchanged` | The setting was already on. No write was needed. |
| `repaired` | The launcher restored the hover default before starting the game. |
| `SKIPPED` or `login` with `skipped` | Check the reason. Finish any Steam update and try again. If the layout changed, wait for a compatible release. |
| `ERROR 740` or no game after sign-in | In Steam, browse Bongo Cat’s installed files. Right-click `BongoCat.exe` → **Properties → Compatibility** and clear **Run this program as an administrator**. If your organization requires elevation, leave sign-in launch off. |
| `0x3` or no new log | Check Windows Startup apps and the installed launcher. Repair the installation or remove only the helper’s Steam launch option. |

The sign-in check runs with normal user permissions. It does not request elevation, change compatibility settings or disable User Account Control. Tested with Steam build `27626659`. Future game layouts may differ.

## Source and tests

See the [installer build files](./packaging), [original v2 installer sources](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/19d65dff42f06912b35aa01b39146e125ea5dd78) and [maintainer signing process](./packaging/signpath/README.md). Building v2.4 also requires x64 MinGW-w64 with `gcc`, `windres` and `objdump` for [the tray app](./tray). If needed, set `BONGOCAT_MINGW_BIN` to the toolchain’s `bin` folder. Local builds are unsigned. The MIT license applies to this utility. Steam and Bongo Cat are distributed separately.

The Windows PowerShell 5.1 source tools include `安装启动检查.cmd` for automatic setup, `生成启动选项.cmd` for manual setup and `只读检查.cmd` for status. Use the installer for the sign-in shortcut. For integration tests, supply an original scene and matching globals. Do not publish game files, backups, registry snapshots or Steam account data.

```powershell
powershell.exe -NoProfile -File .\packaging\Build.ps1
powershell.exe -NoProfile -File .\tests\Build.ps1
powershell.exe -NoProfile -File .\tests\Options.ps1
powershell.exe -NoProfile -File .\tests\SignIn.ps1
powershell.exe -NoProfile -File .\tests\Launch.ps1 -Original "D:\copy\level0" -Globals "D:\copy\globalgamemanagers.assets"
powershell.exe -NoProfile -File .\tests\Setup.ps1 -Original "D:\copy\level0" -Globals "D:\copy\globalgamemanagers.assets"
```
