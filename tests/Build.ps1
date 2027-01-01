#requires -Version 5.1
# Offline smoke tests. No game files, Steam client or signing credentials required.
[CmdletBinding()]
param([string]$OutputDir = (Join-Path (Split-Path $PSScriptRoot -Parent) 'dist\test'))
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$build = Join-Path $repo 'packaging\Build.ps1'
$verify = Join-Path $repo 'packaging\Verify.ps1'
$launcher = Join-Path $OutputDir 'BongoCatHover.exe'
$setup = Join-Path $OutputDir 'BongoCat-Hover-v2.2-Setup-x64.exe'
& $build -OutputDir $OutputDir
& $verify -Launcher $launcher -Setup $setup -Unsigned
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
& $verify -Launcher $standalone -Unsigned
Assert-UnsignedRejected { & $build -SignedLauncher $standalone -OutputDir $split }
Write-Output 'PASS metadata, resource bytes, SignPath file rules and rejection of unsigned release inputs.'
