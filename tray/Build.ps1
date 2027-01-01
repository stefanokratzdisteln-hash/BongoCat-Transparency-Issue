#requires -Version 5.1
# x64 MinGW-w64 GCC, windres and the Windows system DLLs only.
[CmdletBinding()]
param([Parameter(Mandatory)][string]$OutputFile,[string]$Toolchain=$env:BONGOCAT_MINGW_BIN)
$ErrorActionPreference='Stop'
$dest=$ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputFile)
$parent=[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($dest)).FullName
if([IO.Path]::GetFileName($dest) -cne 'BongoCatTray.exe'){throw 'Expected an output path ending in BongoCatTray.exe.'}
if(!$Toolchain){
    $found=Get-Command gcc.exe -CommandType Application -ErrorAction SilentlyContinue | Select-Object -First 1
    $paths=@()
    if($found){$paths+=Split-Path -Parent $found.Source}
    $paths+=@('C:\mingw64\bin','C:\msys64\mingw64\bin','C:\msys64\ucrt64\bin','C:\ProgramData\mingw64\mingw64\bin')
    foreach($bin in $paths){
        if((Test-Path -LiteralPath "$bin\windres.exe") -and (Test-Path -LiteralPath "$bin\gcc.exe") -and
           (& "$bin\gcc.exe" -dumpmachine) -eq 'x86_64-w64-mingw32'){$Toolchain=$bin;break}
    }
}
if(!$Toolchain){throw 'Install x64 MinGW-w64 GCC and windres or set BONGOCAT_MINGW_BIN to their bin directory.'}
$Toolchain=(Get-Item -LiteralPath $Toolchain).FullName
$obj=Join-Path $parent ('tray-'+[guid]::NewGuid().ToString('N')+'.o')
$old=$env:PATH
Push-Location -LiteralPath $PSScriptRoot
try{
    $env:PATH=$Toolchain+';'+$old
    if((& "$Toolchain\gcc.exe" -dumpmachine) -ne 'x86_64-w64-mingw32'){throw 'Require x64 MinGW-w64.'}
    & "$Toolchain\windres.exe" -i Tray.rc -o $obj
    if($LASTEXITCODE){throw 'Tray resource compilation failed.'}
    & "$Toolchain\gcc.exe" -std=c11 -Wall -Wextra -Werror -Os -s -municode -mwindows -ffunction-sections -fdata-sections '-Wl,--gc-sections,--nxcompat,--dynamicbase,--no-insert-timestamp' -static-libgcc BongoCatTray.c $obj -lshell32 -luser32 -o $dest
    if($LASTEXITCODE){throw 'Tray build failed.'}
    $file=Get-Item -LiteralPath $dest
    if($file.VersionInfo.FileVersion -ne '2.4.0.0'){throw 'Unexpected tray version.'}
    $deps=& "$Toolchain\objdump.exe" -p $dest
    if($LASTEXITCODE){throw 'Tray dependency check failed.'}
    foreach($line in $deps){
        if($line -match 'DLL Name:\s*(\S+)' -and $Matches[1] -notin @('kernel32.dll','msvcrt.dll','user32.dll','shell32.dll','ucrtbase.dll') -and
           $Matches[1] -notmatch '^api-ms-win-crt-[a-z0-9-]+\.dll$'){throw "Unexpected tray dependency: $line"}
    }
    Write-Host "PASS native tray $($file.VersionInfo.FileVersion) x64 ($($file.Length) bytes)."
} finally {
    if(Test-Path -LiteralPath $obj){Remove-Item -LiteralPath $obj}
    $env:PATH=$old
    Pop-Location
}
