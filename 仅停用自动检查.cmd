@echo off
setlocal
set "TOOL=%~dp0BongoCat-Hover.ps1"
if not exist "%TOOL%" set "TOOL=%USERPROFILE%\Documents\BongoCatHover\BongoCat-Hover.ps1"
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoLogo -NoProfile -File "%TOOL%" -Mode Disable
set "RC=%ERRORLEVEL%"
pause
exit /b %RC%
