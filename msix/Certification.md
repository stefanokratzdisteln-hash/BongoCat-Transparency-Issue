# Partner Center review notes

## Notes for certification

Hover Transparency Helper is an independent, offline Win32 desktop utility. It requires no helper account, payment, subscription, or background service. Its game-specific functionality requires the Windows Steam client and a separate local installation of Bongo Cat (Steam App ID 3419430). No Steam account credentials are requested or bundled. No game code or game assets are distributed.

1. Launch the app without Steam. The Overview page explains that the game is unavailable. Select Check details, Help or the language button. Reading status makes no changes.
2. With Steam and a compatible local copy of Bongo Cat installed, run the game once, then close it. The app needs write access to that game data folder. Refresh Overview. The UI displays the Steam build number and current state. A known compatible game build is 27626659.
3. Choose Check and play and review the confirmation. This checks the Unity scene layout and, if needed, saves the original under Documents\BongoCatHover\Backups before changing the two hover values in BongoCat_Data\level0. Steam starts Bongo Cat. Hover the pointer over the cat and move it away. Press F4 while focused if needed.
4. To test the optional launch integration, exit the game and Steam. Select Steam setup, Enable checks and confirm. If there are multiple ambiguous accounts, use Copy launch option and paste it into Bongo Cat's Steam properties instead. Do not overwrite unrelated launch options. Start the game through Steam. The packaged helper validates the game path, checks once and exits. A layout it cannot identify is left unchanged. The helper does not update itself.
5. To remove the integration, close Steam and the game, then use Disable checks on each linked account. Alternatively clear only this helper's launch option manually. Use Restore original with the game closed. Restoration requires an exact verified backup. After removal of the option, uninstall the app in Windows Settings. The user's backups remain in Documents.

## Restricted capability justification

### runFullTrust

The application is a packaged .NET Framework WinForms desktop utility running as the current Windows user. It reads the installed Steam path, local account and game metadata. With user consent it backs up the local game scene in Documents and changes only two validated flags for hover transparency and its checkmark. The optional Steam integration adds or removes this app's launch option for App ID 3419430 in the user's local Steam configuration while Steam is closed. It launches Steam or the verified installed game path and exits. These desktop file and process operations require runFullTrust. The app requests no administrator elevation, installs no service, contains no driver and sends no telemetry. The game may separately prompt for elevation if configured that way by the user.

## Windows App Certification Kit compatibility note

The optional Blocked executables check flags System.Diagnostics.Process.Start. The helper opens Steam with the fixed game URI, starts the installed BongoCat.exe after validating its location when invoked by Steam, and can open the backups folder in Explorer. These actions require desktop Windows outside S mode. The app does not download or install executable files. All helper code is in the package.

## Listing links

- [Privacy policy](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/blob/msix-store/msix/PRIVACY.md)
- [Support](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/issues)
- [Source and license](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/msix-store)
