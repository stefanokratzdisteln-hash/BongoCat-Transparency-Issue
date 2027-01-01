#requires -Version 5.1
# Generated Unity records and isolated fake Steam libraries only.
[CmdletBinding()]
param()
$ErrorActionPreference='Stop'
$repo=Split-Path $PSScriptRoot -Parent
$csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$parent=(Get-Item -LiteralPath ([IO.Path]::GetTempPath())).FullName
$dir=Join-Path $parent ('hover-login-'+[guid]::NewGuid().ToString('N'))
$data=Join-Path $dir 'BongoCat_Data'
try {
    $null=[IO.Directory]::CreateDirectory($data)
    & $csc /nologo /target:exe /platform:x64 "/out:$dir\Scene.exe" "$repo\msix\SyntheticScene.cs" "$repo\BongoCat-Layout.cs"
    if ($LASTEXITCODE) { throw 'Could not compile the synthetic data generator.' }
    & "$dir\Scene.exe" $data
    if ($LASTEXITCODE) { throw 'Could not generate the test library.' }
    $fixture=@{Original="$data\level0";Globals="$data\globalgamemanagers.assets"}
    & "$PSScriptRoot\Launch.ps1" @fixture
    & "$PSScriptRoot\Setup.ps1" @fixture
    & "$repo\msix\Integration.ps1" @fixture
    & $csc /nologo /target:exe /codepage:65001 /reference:System.Management.dll "/out:$dir\Compatibility.exe" "$repo\LoginCompatibility.cs" "$PSScriptRoot\Compatibility.cs"
    if ($LASTEXITCODE) { throw 'Could not compile compatibility checks.' }
    & "$dir\Compatibility.exe" $dir
    if ($LASTEXITCODE) { throw 'Compatibility check failed.' }
} finally {
    if (Test-Path -LiteralPath $dir) {
        $item=Get-Item -LiteralPath $dir
        if ($item.FullName -eq $dir -and $item.Name -match '^hover-login-[a-f0-9]{32}$' -and
            !($item.Attributes -band [IO.FileAttributes]::ReparsePoint) -and
            !(Get-ChildItem -LiteralPath $dir -Recurse -Force -Attributes ReparsePoint)) {
            Remove-Item -LiteralPath $dir -Recurse -Force
        }
    }
}
