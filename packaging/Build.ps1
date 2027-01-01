# Windows PowerShell 5.1. Build both files locally or split the build for SignPath.
#requires -Version 5.1
[CmdletBinding(DefaultParameterSetName='Local')]
param(
    [string]$OutputDir = (Join-Path (Split-Path $PSScriptRoot -Parent) 'dist'),
    [Parameter(ParameterSetName='Launcher', Mandatory)][switch]$LauncherOnly,
    [Parameter(ParameterSetName='Installer', Mandatory)][string]$SignedLauncher
)
$ErrorActionPreference='Stop'
$repo=Split-Path $PSScriptRoot -Parent
$csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$tmp=Join-Path ([IO.Path]::GetTempPath()) ('hover-'+[guid]::NewGuid().ToString('N'))
$null=[IO.Directory]::CreateDirectory($tmp)
$out=[IO.Directory]::CreateDirectory($ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputDir)).FullName
$asset='BongoCat-Hover-v2.4-Setup-x64.exe'
$icon=Join-Path $tmp 'Hover.ico'
$launcher=Join-Path $tmp 'BongoCatHover.exe'
$tray=Join-Path $tmp 'BongoCatTray.exe'
$setup=Join-Path $tmp $asset

function New-SetupIcon {
    Add-Type -AssemblyName System.Drawing
    $images=@()
    foreach ($size in 16,24,32,48,64,128,256) {
        $bmp=[Drawing.Bitmap]::new($size,$size)
        $g=[Drawing.Graphics]::FromImage($bmp)
        $g.SmoothingMode='AntiAlias'
        $g.ScaleTransform(($size/64.0),($size/64.0))
        $blue=[Drawing.SolidBrush]::new([Drawing.Color]::FromArgb(32,83,177))
        $teal=[Drawing.SolidBrush]::new([Drawing.Color]::FromArgb(100,220,222))
        $g.FillEllipse($blue,0,0,64,64)
        $g.FillEllipse($teal,12,10,29,29)
        $arrow=[Drawing.Point[]]@(
            [Drawing.Point]::new(21,19),[Drawing.Point]::new(51,34),[Drawing.Point]::new(38,37),
            [Drawing.Point]::new(45,49),[Drawing.Point]::new(38,53),[Drawing.Point]::new(31,40),
            [Drawing.Point]::new(23,49))
        $g.FillPolygon([Drawing.Brushes]::White,$arrow)
        $ms=[IO.MemoryStream]::new()
        $bmp.Save($ms,[Drawing.Imaging.ImageFormat]::Png)
        $images+=,@(($size%256),$ms.ToArray())
        $ms.Dispose(); $g.Dispose(); $bmp.Dispose(); $blue.Dispose(); $teal.Dispose()
    }
    $w=[IO.BinaryWriter]::new([IO.File]::Create($icon))
    try {
        $w.Write([uint16]0); $w.Write([uint16]1); $w.Write([uint16]$images.Count)
        $offset=6+16*$images.Count
        foreach($im in $images) {
            $w.Write([byte]$im[0]); $w.Write([byte]$im[0]); $w.Write([uint16]0)
            $w.Write([uint16]1); $w.Write([uint16]32)
            $w.Write([int]$im[1].Length); $w.Write([int]$offset)
            $offset+=$im[1].Length
        }
        foreach($im in $images) { $w.Write([byte[]]$im[1]) }
    } finally { $w.Dispose() }
}

try {
    $opts=@('/nologo','/target:winexe','/optimize+','/platform:x64','/codepage:65001','/warnaserror+',
        "/resource:$repo\LICENSE,LICENSE","/resource:$tray,BongoCatTray.exe")
    if ($PSCmdlet.ParameterSetName -eq 'Installer') {
        [IO.File]::Copy((Get-Item -LiteralPath $SignedLauncher).FullName,$launcher)
        # The installer must contain the tray covered by the signed launcher,
        # even when the second build runs on another machine.
        $embeddedTray=$null
        & "$PSScriptRoot\Verify.ps1" -Launcher $launcher -TrayPayload ([ref]$embeddedTray)
        [IO.File]::WriteAllBytes($tray,$embeddedTray)
    } else {
        & "$repo\tray\Build.ps1" -OutputFile $tray
        if (![IO.File]::Exists($tray)) { throw 'Native tray build failed.' }
        & $csc @opts "/out:$launcher" "$repo\Launcher.cs" "$repo\BongoCat-Layout.cs"
        if ($LASTEXITCODE) { throw 'Launcher build failed.' }
        [IO.File]::Copy($launcher,(Join-Path $out 'BongoCatHover.exe'),$true)
        if ($LauncherOnly) { return }
    }
    New-SetupIcon
    $opts+=@('/define:STANDALONE','/main:DesktopSetup',"/out:$setup","/win32icon:$icon","/resource:$icon,Hover.ico",
        "/win32manifest:$PSScriptRoot\Setup.manifest","/resource:$launcher,BongoCatHover.exe",
        '/reference:System.Drawing.dll','/reference:System.Windows.Forms.dll','/reference:System.Management.dll')
    $sources=@("$PSScriptRoot\Setup.cs","$PSScriptRoot\SetupEngine.cs","$PSScriptRoot\SteamOptions.cs",
        "$repo\LoginCompatibility.cs","$repo\Launcher.cs","$repo\BongoCat-Layout.cs",
        "$repo\msix\StoreWindow.cs","$repo\msix\StoreStyle.cs","$repo\msix\StoreArt.cs","$repo\msix\StoreRipple.cs")
    & $csc @opts @sources
    if ($LASTEXITCODE) { throw 'Setup build failed.' }
    $target=Join-Path $out $asset
    [IO.File]::WriteAllBytes($target,[IO.File]::ReadAllBytes($setup))
    # The signed release gets a new checksum only after both signatures pass.
    if ($SignedLauncher) { return }
    $sha=[Security.Cryptography.SHA256]::Create()
    try { $hash=[BitConverter]::ToString($sha.ComputeHash([IO.File]::ReadAllBytes($target))).Replace('-','').ToLowerInvariant() }
    finally { $sha.Dispose() }
    [IO.File]::WriteAllText((Join-Path $out 'SHA256SUMS.txt'),"$hash  $asset" + [Environment]::NewLine,[Text.Encoding]::ASCII)
    "$hash  $asset"
} finally {
    foreach ($p in $launcher,$icon,$setup,$tray) { if ([IO.File]::Exists($p)) { [IO.File]::Delete($p) } }
    if (![IO.Directory]::GetFileSystemEntries($tmp).Length) { [IO.Directory]::Delete($tmp,$false) }
}
