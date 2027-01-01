#requires -Version 5.1
# Offline smoke tests. No game files, Steam client or signing credentials required.
[CmdletBinding()]
param([string]$OutputDir = (Join-Path (Split-Path $PSScriptRoot -Parent) 'dist\test'))
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$build = Join-Path $repo 'packaging\Build.ps1'
$verify = Join-Path $repo 'packaging\Verify.ps1'
$launcher = Join-Path $OutputDir 'BongoCatHover.exe'
$setup = Join-Path $OutputDir 'BongoCat-Hover-v2.4-Setup-x64.exe'
& $build -OutputDir $OutputDir
$tray = $null
& $verify -Launcher $launcher -Setup $setup -Unsigned -TrayPayload ([ref]$tray)
# Inspect the raw native payload from our own local build without starting it.
# A matching pair of old launchers and tray binaries is not enough for v2.4.
$probe = Join-Path (Get-Item -LiteralPath $OutputDir).FullName ('tray-' + [guid]::NewGuid().ToString('N') + '.exe')
$copy = [IO.File]::Open($probe,[IO.FileMode]::CreateNew,[IO.FileAccess]::Write,[IO.FileShare]::None)
try {
    try { $copy.Write($tray,0,$tray.Length) } finally { $copy.Dispose() }
    $native = [Diagnostics.FileVersionInfo]::GetVersionInfo($probe)
    if ($native.OriginalFilename -cne 'BongoCatTray.exe' -or $native.ProductName -cne 'Bongo Cat Hover' -or
        $native.ProductVersion -cne '2.4.0.0' -or $native.FileVersion -cne '2.4.0.0') {
        throw 'Unexpected embedded tray metadata.'
    }
} finally {
    if ([IO.File]::Exists($probe)) { [IO.File]::Delete($probe) }
}
foreach ($kind in 'launcher','installer') {
    $file = if ($kind -eq 'launcher') { $launcher } else { $setup }
    $info = (Get-Item -LiteralPath $file).VersionInfo
    [xml]$config = Get-Content -LiteralPath "$repo\packaging\signpath\$kind.xml" -Raw
    $pe = $config.'artifact-configuration'.'zip-file'.'pe-file'
    if ($config.DocumentElement.NamespaceURI -cne 'http://signpath.io/artifact-configuration/v1' -or
        $pe.path -cne [IO.Path]::GetFileName($file) -or !$pe.SelectSingleNode("*[local-name()='authenticode-sign']") -or
        $pe.'product-name' -cne $info.ProductName -or $pe.'file-version' -cne $info.FileVersion -or
        $pe.'product-version' -cne $info.ProductVersion) { throw "Incorrect SignPath configuration for $kind." }
}
function Assert-UnsignedRejected([scriptblock]$Test) {
    try { & $Test }
    catch {
        if ($_.Exception.Message -notmatch 'Status NotSigned') { throw }
        return
    }
    throw 'A release check accepted an unsigned file.'
}
Assert-UnsignedRejected { & $verify -Launcher $launcher -Setup $setup }
$split = Join-Path $OutputDir 'split'
& $build -LauncherOnly -OutputDir $split
$standalone = Join-Path $split 'BongoCatHover.exe'
# .NET Framework cannot reflection-load another build of the same assembly
# identity into a domain that already holds the first build.
& "$PSHOME\powershell.exe" -NoProfile -NonInteractive -File $verify -Launcher $standalone -Unsigned
if ($LASTEXITCODE) { throw 'Standalone launcher verification failed.' }
Assert-UnsignedRejected { & $build -SignedLauncher $standalone -OutputDir $split }
Write-Output 'PASS installer, launcher and native tray, SignPath file rules and rejection of unsigned release inputs.'
