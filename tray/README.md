# Bongo Cat tray menu

The launcher supplies two decimal arguments, the child process ID and its creation time in Windows FILETIME units. The tray verifies the process, session and Steam game path before it creates an icon. It reads the icon from the local installation. No game artwork is included.

The menu follows the Windows display language. **Exit Bongo Cat** posts `WM_CLOSE` only to the matching Unity window. If the game is busy or declines the request, the tray does not force it to close. The main loop waits on the process handle and window messages, including Explorer restart notifications. An open menu finishes when the game exits.

## Build and test on Windows x64

Use x64 MinGW-w64 with GCC, windres and objdump. Set `BONGOCAT_MINGW_BIN` to the toolchain's bin folder if it is outside PATH. The test requires an interactive desktop. It starts a temporary test window, inspects the native menu and checks normal exit, duplicate requests, stale identifiers and cleanup. It never opens the installed game.

```powershell
.\tray\Build.ps1 -OutputFile .\dist\tray\BongoCatTray.exe
.\tray\Test-Tray.ps1 -Exe .\dist\tray\BongoCatTray.exe
```

## 简体中文

启动器向托盘程序传入游戏进程 ID 和创建时间。托盘程序核对进程、会话和本机 Steam 安装路径，从已安装的游戏中读取图标。菜单语言跟随 Windows 的显示语言。

选择「退出 Bongo Cat」后，托盘程序仅向对应的 Unity 游戏窗口发送正常关闭请求。游戏繁忙或未响应时不会被强制结束。游戏退出后托盘图标与托盘程序都会消失。

构建需要 x64 MinGW-w64 的 GCC、windres 和 objdump。如有需要，把环境变量 `BONGOCAT_MINGW_BIN` 设为工具链的 bin 文件夹。在 Windows 交互式桌面运行上面的测试命令，会使用临时测试窗口验证托盘菜单和退出行为。
