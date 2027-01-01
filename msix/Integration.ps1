#requires -Version 5.1
# Supply a matching stock scene and globals. Only the temporary copies are modified.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Original,
    [Parameter(Mandatory)][string]$Globals,
    [string]$WorkRoot = [IO.Path]::GetTempPath()
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$repo = Split-Path -Parent $PSScriptRoot
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$parent = (Get-Item -LiteralPath $WorkRoot).FullName
$name = 'msix-test-' + [guid]::NewGuid().ToString('N')
$path = Join-Path $parent $name
if ($path.StartsWith(($repo + '\'), [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Choose a temporary directory outside the source tree.'
}
$box = (New-Item -ItemType Directory -Path $path).FullName
try {
    foreach ($source in @(@($Original,'original'), @($Globals,'globals'))) {
        [IO.File]::Copy((Get-Item -LiteralPath $source[0]).FullName,(Join-Path $box $source[1]))
    }
    # TESTING bases its backups at the executable. Match the synthetic Documents path.
    $homeDir = [IO.Directory]::CreateDirectory("$box\Docs\BongoCatHover").FullName
    $exe = Join-Path $homeDir 'Integration.exe'
    $sources = @(
        "$repo\Launcher.cs", "$repo\LoginCompatibility.cs", "$repo\BongoCat-Layout.cs",
        "$repo\packaging\SetupEngine.cs", "$repo\packaging\SteamOptions.cs",
        "$PSScriptRoot\StoreEngine.cs", "$PSScriptRoot\StoreStyle.cs", "$PSScriptRoot\StoreArt.cs",
        "$PSScriptRoot\StoreRipple.cs", "$PSScriptRoot\StoreWindow.cs", "$PSScriptRoot\Integration.cs"
    )
    & $csc /nologo /target:exe /platform:x64 /codepage:65001 /main:Integration `
        '/define:MSIX,TESTING,SETUP_TEST' /reference:System.Drawing.dll /reference:System.Windows.Forms.dll `
        /reference:System.Runtime.dll /reference:System.Management.dll `
        "/reference:$env:WINDIR\System32\WinMetadata\Windows.Foundation.winmd" `
        "/reference:$env:WINDIR\System32\WinMetadata\Windows.ApplicationModel.winmd" `
        "/out:$exe" @sources
    if ($LASTEXITCODE) { throw 'MSIX integration harness compilation failed.' }
    & $exe $box
    if ($LASTEXITCODE) { throw 'MSIX integration checks failed.' }
    # Configuration, status and restore must not install a loose tray in Documents or Startup.
    if (Get-ChildItem -LiteralPath $box -Recurse -File -Filter 'BongoCatTray.exe') {
        throw 'A package-only tray executable was copied into the simulated user profile.'
    }
} finally {
    $actual = Get-Item -LiteralPath $box
    if ($actual.FullName -eq $path -and $name -match '^msix-test-[0-9a-f]{32}$' -and
        !($actual.Attributes -band [IO.FileAttributes]::ReparsePoint) -and
        !(Get-ChildItem -LiteralPath $box -Recurse -Force -Attributes ReparsePoint)) {
        Remove-Item -LiteralPath $actual.FullName -Recurse -Force
    } else {
        throw 'The test folder changed. Automatic cleanup skipped.'
    }
}
