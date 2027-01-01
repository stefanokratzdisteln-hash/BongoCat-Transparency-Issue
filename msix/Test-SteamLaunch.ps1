#requires -Version 5.1
# A disposable clean VM with a real MSIX registration and a fabricated Steam library.
[CmdletBinding()]
param([Parameter(Mandatory)][string]$Workspace,[Parameter(Mandatory)][string]$AliasPath)
$ErrorActionPreference='Stop'
if ($env:GITHUB_ACTIONS -cne 'true' -or $env:MSIX_TEST_HOST -cne 'github-hosted' -or
    $env:GITHUB_REPOSITORY -cne 'stefanokratzdisteln-hash/BongoCat-Transparency-Issue' -or
    $env:GITHUB_REF -cne 'refs/heads/msix-store' -or !$env:RUNNER_TEMP -or
    (Get-CimInstance Win32_OperatingSystem).ProductType -ne 3 -or
    (Get-AppxPackage -Name HoverTransparencyHelper.Preview).Version -ne '2.4.0.0') {throw 'Isolated GitHub Windows Server VM and v2.4 preview required.'}
$base=(Get-Item -LiteralPath $Workspace).FullName
if ((Split-Path $base -Parent) -ne (Get-Item -LiteralPath $env:RUNNER_TEMP).FullName -or
    (Split-Path $base -Leaf) -notmatch '^hover-msix-[0-9a-f]{32}$') {throw 'Unexpected test workspace.'}
$key='HKCU:\Software\Valve\Steam'
if ((Test-Path -LiteralPath $key) -or (Get-Process -Name steam,BongoCat,BongoCatTray -ErrorAction SilentlyContinue)) {
    throw 'This VM already contains Steam or related processes.'
}
$repo=Split-Path $PSScriptRoot -Parent
$steam=Join-Path $base 'Isolated Steam Library'
$apps=Join-Path $steam 'steamapps'
$game=Join-Path $apps 'common\BongoCat'
$data=Join-Path $game 'BongoCat_Data'
$null=[IO.Directory]::CreateDirectory($data)
$homeFolder=Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'BongoCatHover'
$stock="$data\level0"
$csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
& $csc /nologo /target:exe /platform:x64 "/out:$base\Fixture.exe" "$PSScriptRoot\SyntheticScene.cs" "$repo\BongoCat-Layout.cs"
if ($LASTEXITCODE) {throw 'Failed to build fixture.'}
& "$base\Fixture.exe" $data
if ($LASTEXITCODE) {throw 'Failed to generate synthetic data.'}
$original=[IO.File]::ReadAllBytes($stock)
$off=(Get-FileHash -LiteralPath $stock).Hash
$on=(Get-FileHash -LiteralPath "$data\enabled.expected").Hash
if ($on -ceq $off) {throw 'Invalid synthetic scene.'}
& "$PSScriptRoot\Integration.ps1" -Original $stock -Globals "$data\globalgamemanagers.assets" -WorkRoot $env:RUNNER_TEMP
$src=@'
using System;
using System.IO;
using System.Security.Cryptography;
class Probe {
  static int Main(string[] args) {
    string root=AppDomain.CurrentDomain.BaseDirectory;
    if (!String.Equals(root.TrimEnd('\\'), Environment.CurrentDirectory.TrimEnd('\\'),StringComparison.OrdinalIgnoreCase)
      || args.Length != 3 || args[0]!="-probe" || args[1]!="two words" || args[2]!="A&B") return 3;
    string hash=BitConverter.ToString(SHA256.Create().ComputeHash(File.ReadAllBytes(root+@"BongoCat_Data\level0"))).Replace("-","");
    File.WriteAllText(root+"probe.tmp",hash);
    File.Move(root+"probe.tmp",root+"probe.ok");
    for (int i=0;i<500 && !File.Exists(root+"release");i++) System.Threading.Thread.Sleep(50);
    return 0;
  }
}
'@
[IO.File]::WriteAllText("$base\Probe.cs",$src)
& $csc /nologo /target:winexe "/out:$game\BongoCat.exe" "$base\Probe.cs"
if ($LASTEXITCODE) {throw 'Failed to build probe.'}
function Confirm-Launch([int]$Build,[string]$Expected,[string]$Outcome) {
    $meta='"appid" "3419430"','"installdir" "BongoCat"','"StateFlags" "4"',('"buildid" "'+$Build+'"')
    [IO.File]::WriteAllLines("$apps\appmanifest_3419430.acf",[string[]]$meta)
    foreach ($file in "$game\release","$game\probe.ok","$homeFolder\store-status.txt") { [IO.File]::Delete($file) }
    $argsLine='--steam "'+$game+'\BongoCat.exe" -probe "two words" "A&B"'
    $si=[Diagnostics.ProcessStartInfo]::new($AliasPath,$argsLine)
    $si.UseShellExecute=$false
    $proc=[Diagnostics.Process]::Start($si)
    try {
        if (!$proc.WaitForExit(12000) -or $proc.ExitCode) {throw 'Packaged launch failed or stayed resident.'}
        $until=[DateTime]::UtcNow.AddSeconds(7)
        while (![IO.File]::Exists("$game\probe.ok") -and [DateTime]::UtcNow -lt $until) {Start-Sleep -Milliseconds 50}
        if ([IO.File]::ReadAllText("$game\probe.ok") -cne $Expected -or
            (Get-FileHash -LiteralPath $stock).Hash -cne $Expected -or
            ![IO.File]::ReadAllText("$homeFolder\store-status.txt").Contains($Outcome) -or
            !(Get-Process -Name BongoCat -ErrorAction SilentlyContinue)) { throw "Unexpected launch result $Outcome." }
        if ($Outcome -eq 'repaired' -and (Get-FileHash -LiteralPath "$homeFolder\Backups\$Build\$off.original").Hash -cne $off) {
            throw 'Missing verified backup.'
        }
        Write-Host "PASS installed alias, build $Build, $Outcome, synthetic child arguments, directory and launcher exit."
    } finally {
        [IO.File]::WriteAllText("$game\release","done")
        $proc.Dispose()
        # A Server runner may lack Explorer. Allow the tray to stop without requiring an icon.
        $until=[DateTime]::UtcNow.AddSeconds(30)
        while (Get-Process -Name BongoCat,BongoCatTray -ErrorAction SilentlyContinue) {
            if ([DateTime]::UtcNow -ge $until) {throw 'The synthetic game or its tray did not exit.'}
            Start-Sleep -Milliseconds 100
        }
    }
}
$null=New-Item -Path $key -Force
try {
    $null=New-ItemProperty -LiteralPath $key -Name SteamPath -Value $steam -PropertyType String
    Confirm-Launch 91 $on 'repaired'
    Confirm-Launch 91 $on 'unchanged'
    [IO.File]::WriteAllBytes($stock,$original)
    Confirm-Launch 92 $on 'repaired'
    [IO.File]::WriteAllText($stock,'unrecognized synthetic data')
    Confirm-Launch 93 (Get-FileHash -LiteralPath $stock).Hash 'SKIPPED'
} finally {
    Remove-ItemProperty -LiteralPath $key -Name SteamPath
    if (!(Get-ChildItem -LiteralPath $key) -and !(Get-Item -LiteralPath $key).Property) {Remove-Item -LiteralPath $key}
}
