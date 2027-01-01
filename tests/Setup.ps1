# Windows PowerShell 5.1. The two supplied files are read only. All writes stay in a new test directory.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Original,
    [Parameter(Mandatory)][string]$Globals,
    [string]$WorkRoot = [IO.Path]::GetTempPath()
)
$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
$csc = "$env:SystemRoot\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$parent = (Get-Item -LiteralPath $WorkRoot).FullName
$name = 'setup-' + [guid]::NewGuid().ToString('N').Substring(0,10)
$box = (New-Item -ItemType Directory -Path (Join-Path $parent $name)).FullName
try {
    foreach ($source in @(@($Original,'original'),@($Globals,'globals'))) {
        $inputFile = (Get-Item -LiteralPath $source[0]).FullName
        [IO.File]::WriteAllBytes((Join-Path $box $source[1]),[IO.File]::ReadAllBytes($inputFile))
    }
    $launcher = "$box\payload.exe"
    $tests = "$box\SetupTests.exe"
    & $csc /nologo /codepage:65001 /target:winexe /define:TESTING /reference:System.Windows.Forms.dll /reference:System.Management.dll "/out:$launcher" `
        "$repo\Launcher.cs" "$repo\BongoCat-Layout.cs" "$repo\LoginCompatibility.cs"
    if ($LASTEXITCODE) { throw 'Test launcher compilation failed.' }
    & $csc /nologo /codepage:65001 /target:exe /define:SETUP_TEST /main:SetupTests /reference:Microsoft.CSharp.dll /reference:System.Management.dll `
        "/resource:$launcher,BongoCatHover.exe" "/out:$tests" "$repo\packaging\SetupEngine.cs" `
        "$repo\packaging\SteamOptions.cs" "$repo\BongoCat-Layout.cs" "$repo\LoginCompatibility.cs" "$PSScriptRoot\SetupTests.cs"
    if ($LASTEXITCODE) { throw 'Setup test compilation failed.' }
    & $tests
    if ($LASTEXITCODE) { throw 'Setup integration tests failed.' }
} finally {
    $actual = Get-Item -LiteralPath $box
    if ($actual.FullName -eq (Join-Path $parent $name) -and $name -match '^setup-[0-9a-f]{10}$' -and
        !($actual.Attributes -band [IO.FileAttributes]::ReparsePoint) -and
        !(Get-ChildItem -LiteralPath $box -Recurse -Force -Attributes ReparsePoint)) {
        Remove-Item -LiteralPath $actual.FullName -Recurse -Force
    }
}
