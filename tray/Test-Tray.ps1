# Run this interaction test on a Windows desktop, not a headless service.
[CmdletBinding()]
param([Parameter(Mandatory)][string]$Exe,[string]$Toolchain=$env:BONGOCAT_MINGW_BIN)
$ErrorActionPreference='Stop'
$exe=(Get-Item -LiteralPath $Exe).FullName
if([IO.Path]::GetFileName($exe) -cne 'BongoCatTray.exe' -or
   (Get-Item -LiteralPath $exe).VersionInfo.FileVersion -ne '2.4.0.0'){throw 'Use the v2.4 tray build'}
$work=[IO.Directory]::CreateDirectory((Join-Path ([IO.Path]::GetTempPath()) ('BongoTrayTest-'+[guid]::NewGuid().ToString('N')))).FullName
$folder=[IO.Directory]::CreateDirectory("$work\steamapps\common\BongoCat").FullName
$dummy=Join-Path $folder 'BongoCat.exe'
$compiler=if($Toolchain){Join-Path $Toolchain 'gcc.exe'}else{'gcc.exe'}
$oldPath=$env:Path
try {
    if($Toolchain){$env:Path=$Toolchain+';'+$oldPath}
    & $compiler -std=c11 -Os -s -municode -mwindows -static-libgcc "$PSScriptRoot\TestWindow.c" -o $dummy
    if($LASTEXITCODE){throw 'Build the test window with x64 MinGW-w64 GCC'}
} finally {$env:Path=$oldPath}
Add-Type -Path "$PSScriptRoot\InspectTray.cs"
$null=[InspectTray]::SetThreadDpiAwarenessContext(-4)
$group='BongoCatHover.LocalTray.3419430'
function Get-TestWindow([Diagnostics.Process]$proc,[string]$class){
    for($i=0;$i -lt 65;$i++){
        if($proc.HasExited){throw "Exited early $class, code $($proc.ExitCode)"}
        $h=[InspectTray]::Find($proc.Id,$class)
        if($h -ne [IntPtr]::Zero){return $h}
        Start-Sleep -Milliseconds 40
    }
    throw "Missing test window $class"
}
function Open-TestMenu($helper,$owner){
    $null=[InspectTray]::SetForegroundWindow($owner)
    $null=[InspectTray]::PostMessage($owner,0x8031,([IntPtr](600+65536*530)),([IntPtr](65536+123)))
    $menu=Get-TestWindow $helper '#32768'
    $item=[InspectTray]::Text($menu)
    if($item -cnotin @('Exit Bongo Cat',([string][char]0x9000+[char]0x51FA+' Bongo Cat'))){throw "Menu mismatch $item"}
    Write-Host "Verified $item"
    return $menu
}
function Start-PrivateTray($idNumber,$stamp){
    return Start-Process -FilePath $exe -ArgumentList @([string]$idNumber,[string]$stamp) -WindowStyle Hidden -PassThru
}
function Confirm-Exit([Diagnostics.Process]$p,[int]$code){
    if(!$p.WaitForExit(3700) -or $p.ExitCode -ne $code){throw "Expected $code, got $($p.ExitCode)"}
}
function Close-TestWindow($p,$class) {
    if($p -and !$p.HasExited -and $p.Path -in @($exe,$dummy)){
        $h=[InspectTray]::Find($p.Id,$class)
        if($h -ne [IntPtr]::Zero){$null=[InspectTray]::PostMessage($h,16,0,0)}
    }
}
$me=Get-Process -Id $PID
Confirm-Exit (Start-PrivateTray $me.Id $me.StartTime.ToFileTimeUtc()) 3
'PASS ignore unrelated process'
foreach($mode in @('menu','normal','menuOpen')){
    $fake=$null;$helper=$null
    try{
        $fake=Start-Process -FilePath $dummy -WindowStyle Hidden -PassThru
        $fw=Get-TestWindow $fake 'UnityWndClass'
        $stamp=$fake.StartTime.ToFileTimeUtc()
        if($mode -eq 'menu'){Confirm-Exit (Start-PrivateTray $fake.Id ($stamp+1)) 3}
        $helper=Start-PrivateTray $fake.Id $stamp
        $owner=Get-TestWindow $helper $group
        Start-Sleep -Milliseconds 220
        if(![InspectTray]::HasIcon($owner)){throw 'Missing icon'}
        if($mode -eq 'menu'){
            Confirm-Exit (Start-PrivateTray $fake.Id $stamp) 4
            'PASS stale PID, duplicate guard and icon'
            $menu=Open-TestMenu $helper $owner
            if($fake.Path -ine $dummy -or $helper.Path -ine $exe){throw 'Not the test instance'}
            $null=[InspectTray]::PostMessage($menu,0x100,40,0)
            Start-Sleep -Milliseconds 110
            $null=[InspectTray]::PostMessage($menu,0x100,13,0)
        }else{
            if($mode -eq 'menuOpen'){$menu=Open-TestMenu $helper $owner}
            $null=[InspectTray]::PostMessage($fw,16,0,0)
        }
        Confirm-Exit $fake 27
        Confirm-Exit $helper 0
        "PASS $mode, dummy received WM_CLOSE and tray exited"
    }finally{
        Close-TestWindow $helper $group
        Close-TestWindow $fake 'UnityWndClass'
    }
}

# Clean up only the executable and empty directories created for this run.
[IO.File]::Delete($dummy)
foreach($path in @($folder,"$work\steamapps\common","$work\steamapps",$work)){[IO.Directory]::Delete($path,$false)}
