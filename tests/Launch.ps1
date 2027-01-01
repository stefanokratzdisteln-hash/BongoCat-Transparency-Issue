# Windows PowerShell 5.1. Supply an unmodified level0 (or v1 backup) and the matching globals.
# Example: .\tests\Launch.ps1 -Original 'D:\copy\level0' -Globals 'D:\copy\globalgamemanagers.assets'
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Original,
    [string]$Globals,
    [string]$WorkRoot = [IO.Path]::GetTempPath()
)
$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
$csc = "$env:SystemRoot\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$Original = (Get-Item -LiteralPath $Original).FullName
if (!$Globals) { $Globals = Join-Path (Split-Path -Parent $Original) 'globalgamemanagers.assets' }
$stock = [IO.File]::ReadAllBytes($Original)
$globalData = [IO.File]::ReadAllBytes((Get-Item -LiteralPath $Globals).FullName)
$detector = Join-Path $repo 'BongoCat-Layout.cs'
if (!('BongoCatLayout' -as [type])) { Add-Type -Path $detector }
$offsets = [BongoCatLayout]::Locate($stock,$globalData)
if ($stock[$offsets[0]] -ne 0) { throw 'Expected an unmodified original with hover disabled.' }
$enabled = [byte[]]$stock.Clone()
foreach ($offset in $offsets) { $enabled[$offset] = 1 }

function Measure-Bytes([byte[]]$Data) {
    $sha = [Security.Cryptography.SHA256]::Create()
    try { [BitConverter]::ToString($sha.ComputeHash($Data)).Replace('-','') }
    finally { $sha.Dispose() }
}
function Assert-Test([bool]$OK,[string]$Message) {
    if (!$OK) { throw $Message }
}
function Set-TestBuild([int]$Id=27626659,[int]$State=4,[int]$Target=$Id) {
    $acf = @"
"AppState"
{
    "appid" "3419430"
    "installdir" "BongoCat"
    "StateFlags" "$State"
    "buildid" "$Id"
    "TargetBuildID" "$Target"
}
"@
    [IO.File]::WriteAllText("$apps\appmanifest_3419430.acf",$acf)
}
function Invoke-Launcher([string]$Arguments,[switch]$ExpectError,[int]$ExpectedCode=-1) {
    $info = [Diagnostics.ProcessStartInfo]::new($launcher,$Arguments)
    $info.WorkingDirectory = $box
    $info.CreateNoWindow = $true
    $info.UseShellExecute = $false
    $info.RedirectStandardOutput = !$Arguments.StartsWith('--steam') -and $Arguments -ne '--login'
    $p = [Diagnostics.Process]::Start($info)
    try {
        Assert-Test ($p.WaitForExit(6000)) "Launcher did not exit promptly ($Arguments)"
        $out = if ($info.RedirectStandardOutput) { $p.StandardOutput.ReadToEnd() }
        Assert-Test (($p.ExitCode -ne 0) -eq $ExpectError.IsPresent) "Exit $($p.ExitCode) for $Arguments $out"
        if ($ExpectedCode -ge 0) { Assert-Test ($p.ExitCode -eq $ExpectedCode) "Expected $ExpectedCode, got $($p.ExitCode)" }
    } finally { $p.Dispose() }
}
function Assert-Scene([string]$Expected) {
    Assert-Test ((Measure-Bytes ([IO.File]::ReadAllBytes($scene))) -eq $Expected) 'Unexpected scene contents'
}
function Test-Launch([string]$Expected,[string]$Outcome='repaired',[switch]$Login) {
    $probe = "$game\probe.txt"
    $release = "$game\release"
    $child = $null
    [IO.File]::Delete($probe)
    [IO.File]::Delete($release)
    [IO.File]::Delete("$box\status.txt")
    try {
        if ($Login) { Invoke-Launcher '--login' }
        else { Invoke-Launcher ('--steam "' + $exe + '" -sample "two words" "" "a\"b" "C:\space here\\" "猫 & 100%"') }
        $until = [DateTime]::UtcNow.AddSeconds(5)
        while (![IO.File]::Exists($probe) -and [DateTime]::UtcNow -lt $until) { Start-Sleep -Milliseconds 50 }
        $rows = [IO.File]::ReadAllLines($probe)
        $child = [Diagnostics.Process]::GetProcessById([int]$rows[0])
        Assert-Test (!$child.HasExited) 'Launcher stayed resident for the lifetime of the game'
        Assert-Test ($rows[1] -eq $game -and $rows[2] -eq $Expected) 'Wrong working directory or pre-launch scene'
        $want = @('-sample','two words','','a"b','C:\space here\','猫 & 100%')
        if ($Login) { Assert-Test ($rows.Length -eq 3) 'Unexpected login arguments' }
        else { Assert-Test (($rows[3..($rows.Length-1)] -join '|') -ceq ($want -join '|')) 'Arguments changed' }
        $log = [IO.File]::ReadAllText("$box\status.txt")
        Assert-Test ($log.Contains($Outcome) -and $log.Contains('launched')) 'Unexpected launch status'
        Assert-Scene $Expected
    } finally {
        [IO.File]::WriteAllText($release,'done')
        if ($child) {
            Assert-Test ($child.WaitForExit(5000)) 'Synthetic child did not exit'
            $child.Dispose()
        }
    }
}

$parent = (Get-Item -LiteralPath $WorkRoot).FullName
$name = 'test-' + [guid]::NewGuid().ToString('N').Substring(0,10)
$box = (New-Item -ItemType Directory -Path (Join-Path $parent $name)).FullName
$apps = "$box\Steam Library\steamapps"
$game = "$apps\common\BongoCat"
$scene = "$game\BongoCat_Data\level0"
$exe = "$game\BongoCat.exe"
$launcher = "$box\BongoCatHover.exe"
$off = Measure-Bytes $stock
$on = Measure-Bytes $enabled
try {
    $null = [IO.Directory]::CreateDirectory("$game\BongoCat_Data")
    [IO.File]::WriteAllText("$box\steamapps.path",$apps)
    [IO.File]::WriteAllBytes("$game\BongoCat_Data\globalgamemanagers.assets",$globalData)
    [IO.File]::WriteAllBytes($scene,$stock)
    Set-TestBuild
    $fake = @'
using System;
using System.IO;
using System.Diagnostics;
using System.Security.Cryptography;
class Probe {
    static void Main(string[] args) {
        string dir = AppDomain.CurrentDomain.BaseDirectory;
        string sha = BitConverter.ToString(SHA256.Create().ComputeHash(
            File.ReadAllBytes(dir + @"BongoCat_Data\level0"))).Replace("-", "");
        File.WriteAllLines(dir + "pending", new[] {
            Process.GetCurrentProcess().Id.ToString(), Environment.CurrentDirectory, sha });
        File.AppendAllLines(dir + "pending", args);
        File.Move(dir + "pending", dir + "probe.txt");
        for (int i = 0; i < 300 && !File.Exists(dir + "release"); ++i)
            System.Threading.Thread.Sleep(50);
    }
}
'@
    [IO.File]::WriteAllText("$box\Probe.cs",$fake)
    & $csc /nologo /target:winexe "/out:$exe" "$box\Probe.cs"
    Assert-Test ($LASTEXITCODE -eq 0) 'Fake game compile failed'
    & $csc /nologo /target:winexe /define:TESTING /reference:System.Windows.Forms.dll "/out:$launcher" "$repo\Launcher.cs" $detector
    Assert-Test ($LASTEXITCODE -eq 0) 'Launcher compile failed'

    Invoke-Launcher '--status'
    Assert-Scene $off
    Invoke-Launcher '--enable'
    Assert-Scene $on
    $stamp = [IO.File]::GetLastWriteTimeUtc($scene)
    Invoke-Launcher '--enable'
    Test-Launch $on 'unchanged'
    Assert-Test ([IO.File]::GetLastWriteTimeUtc($scene) -eq $stamp) 'Rewrote an already enabled file'
    Assert-Scene $on
    Invoke-Launcher '--restore'
    Assert-Scene $off
    'PASS status, enable, idempotence and exact restore'

    Invoke-Launcher '--enable'
    [IO.File]::WriteAllBytes($scene,$stock)
    Test-Launch $on
    Set-TestBuild 27626660
    [IO.File]::WriteAllBytes($scene,$stock)
    Test-Launch $on
    foreach ($id in 27626659,27626660) {
        $bytes = [IO.File]::ReadAllBytes("$box\Backups\$id\$off.original")
        Assert-Test ((Measure-Bytes $bytes) -eq $off) "Missing original for build $id"
    }
    Invoke-Launcher '--restore'
    Assert-Scene $off
    'PASS Steam overwrite, new build, per-build backups, child arguments and nonresident launcher'

    Set-TestBuild 27626660 1024 27626661
    Invoke-Launcher '--enable' -ExpectError
    Assert-Scene $off
    Set-TestBuild 27626660 4 27626661
    Invoke-Launcher '--enable' -ExpectError
    Assert-Scene $off
    Set-TestBuild 27626660
    [IO.File]::WriteAllText("$box\simulated-running.flag",'test')
    Invoke-Launcher '--enable' -ExpectError
    [IO.File]::Delete("$game\probe.txt")
    Invoke-Launcher ('--steam "' + $exe + '"')
    Assert-Test ([IO.File]::ReadAllText("$box\status.txt").Contains('duplicate') -and ![IO.File]::Exists("$game\probe.txt")) 'Duplicate launch'
    Assert-Scene $off
    [IO.File]::Delete("$box\simulated-running.flag")
    'PASS pending build, update in progress and simulated running-game guards'

    Invoke-Launcher '--login' -ExpectError -ExpectedCode 4
    Invoke-Launcher '--login other.exe' -ExpectError -ExpectedCode 2
    Assert-Scene $off
    [IO.File]::WriteAllText("$box\simulated-steam.flag",'test')
    Set-TestBuild 27626660 1024 27626661
    Invoke-Launcher '--login' -ExpectError -ExpectedCode 4
    Assert-Scene $off
    Set-TestBuild 27626660
    [IO.File]::WriteAllText("$box\simulated-running.flag",'test')
    Invoke-Launcher '--login'
    Assert-Scene $off
    [IO.File]::Delete("$box\simulated-running.flag")
    Test-Launch $on -Login
    Test-Launch $on 'unchanged' -Login
    'PASS login waits for Steam, pending update, duplicate, repair and quick exit'

    [IO.File]::WriteAllText("$box\simulated-740.flag",'test')
    [IO.File]::Delete("$game\probe.txt")
    Invoke-Launcher '--login' -ExpectError -ExpectedCode 740
    Assert-Test ([IO.File]::ReadAllText("$box\status.txt").Contains('ERROR 740') -and ![IO.File]::Exists("$game\probe.txt")) 'Login elevation retry'
    Invoke-Launcher ('--steam "' + $exe + '"') -ExpectError -ExpectedCode 740
    Assert-Test ([IO.File]::ReadAllText("$box\status.txt").Contains('ERROR 740') -and ![IO.File]::Exists("$game\probe.txt")) 'Elevation fallback or missing 740 status'
    [IO.File]::Delete("$box\simulated-740.flag")
    'PASS no shell retry on elevation request'

    $unknown = [byte[]]$stock.Clone()
    $unknown[$offsets[1]] = 1
    [IO.File]::WriteAllBytes($scene,$unknown)
    Invoke-Launcher '--enable' -ExpectError
    Test-Launch (Measure-Bytes $unknown) 'SKIPPED'
    'PASS unrecognized layout left untouched, status recorded, game still launched'
} finally {
    $resolved = (Get-Item -LiteralPath $box).FullName
    if ($resolved -eq (Join-Path $parent $name) -and $name -match '^test-[0-9a-f]{10}$' -and
        !((Get-Item -LiteralPath $box).Attributes -band [IO.FileAttributes]::ReparsePoint) -and
        !(Get-ChildItem -LiteralPath $box -Recurse -Force -Attributes ReparsePoint)) {
        Remove-Item -LiteralPath $resolved -Recurse -Force
    }
}
