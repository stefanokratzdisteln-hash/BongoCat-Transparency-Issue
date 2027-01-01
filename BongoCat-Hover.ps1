#requires -Version 5.1
# Windows only. This script runs at install/repair time, never at logon or game launch.
[CmdletBinding()]
param(
    [ValidateSet('Status','Prepare','Install','Enable','Disable','Restore','Option')][string]$Mode='Status',
    [string]$SteamApps,
    [string]$SteamUser
)
Set-StrictMode -Version 2
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot 'SteamOptions.ps1')
# Packaged hosts may redirect writes under LocalAppData to a private app container.
# Steam needs a stable per-user location it can also see.
$oldBase=Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'BongoCatHover'
$base=Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'BongoCatHover'
$exe=Join-Path $base 'BongoCatHover.exe'
$paths=Join-Path $base 'steamapps.path'
$option='"'+$exe+'" --steam %command%'
$steamRoot=[IO.Path]::GetFullPath((Get-ItemPropertyValue -LiteralPath 'HKCU:\Software\Valve\Steam' -Name SteamPath))
$utf=[Text.UTF8Encoding]::new($false)

function Find-BongoLibrary {
    $all=@()
    if ($SteamApps) { $all=@($SteamApps) }
    else {
        if ([IO.File]::Exists($paths)) { $all+=[IO.File]::ReadAllText($paths).Trim() }
        $all+=Join-Path $steamRoot 'steamapps'
        $list=Join-Path $steamRoot 'steamapps\libraryfolders.vdf'
        if ([IO.File]::Exists($list)) {
            foreach ($row in [regex]::Matches([IO.File]::ReadAllText($list),'(?im)^\s*"path"\s+"([^"]+)"')) {
                $all+=Join-Path ($row.Groups[1].Value.Replace('\\','\')) 'steamapps'
            }
        }
    }
    foreach ($entry in $all) {
        if ($entry -match '^[a-z]:[\\/]' -and [IO.File]::Exists((Join-Path $entry 'appmanifest_3419430.acf')) -and
            [IO.File]::Exists((Join-Path $entry 'common\BongoCat\BongoCat.exe'))) { return [IO.Path]::GetFullPath($entry) }
    }
    throw '找不到游戏，请用 -SteamApps 指定包含 appmanifest_3419430.acf 的 steamapps 文件夹。'
}

function Find-BongoConfig {
    $profiles=Join-Path $steamRoot 'userdata'
    $account=$SteamUser
    if (!$account) { $account=Get-ItemPropertyValue -LiteralPath 'HKCU:\Software\Valve\Steam\ActiveProcess' -Name ActiveUser -ErrorAction SilentlyContinue }
    if ($account -and [string]$account -ne '0') {
        if ([string]$account -notmatch '^[0-9]{1,10}$') { throw 'Steam 用户编号格式错误。' }
        $file=Join-Path $profiles "$account\config\localconfig.vdf"
        if (![IO.File]::Exists($file)) { throw '缺少当前 Steam 用户配置。' }
        return $file
    }
    $found=@(foreach ($p in Get-ChildItem -LiteralPath $profiles -Directory) {
        if ($p.Name -notmatch '^[1-9][0-9]{0,9}$') { continue }
        $file=Join-Path $p.FullName 'config\localconfig.vdf'
        if ([IO.File]::Exists($file) -and [IO.File]::ReadAllText($file) -match '"3419430"\s*\{') { $file }
    })
    if ($found.Count -ne 1) { throw '无法唯一确定 Steam 用户，请指定 -SteamUser 或手动设置启动选项。' }
    return $found[0]
}

function Remove-OldWatcher {
    $link=Join-Path ([Environment]::GetFolderPath('Startup')) 'BongoCat Hover.lnk'
    if ([IO.File]::Exists($link)) {
        $obj=(New-Object -ComObject WScript.Shell).CreateShortcut($link)
        $old=Join-Path $oldBase 'BongoCat-Hover.ps1'
        if (!$obj.Arguments.Contains('"'+$old+'" -Mode Watch') -or [IO.Path]::GetFileName($obj.TargetPath) -ne 'powershell.exe') {
            throw '发现其他程序的同名启动项，未修改。'
        }
        [IO.File]::Delete($link)
    }
    $flag=Join-Path $oldBase 'watch.enabled'
    if ([IO.File]::Exists($flag)) { [IO.File]::Delete($flag) }
    $timer=[Diagnostics.Stopwatch]::StartNew()
    do {
        $mutex=$null
        if (![Threading.Mutex]::TryOpenExisting('Local\BongoCatHover3419430.Tray',[ref]$mutex)) { return }
        $mutex.Dispose()
        Start-Sleep -Milliseconds 400
    } while ($timer.Elapsed.TotalSeconds -lt 16)
    throw 'v1 尚未退出。请关闭旧版托盘检查后重试。'
}

function Copy-VerifiedBackups {
    $oldStore=Join-Path $oldBase 'Backups'
    if (![IO.Directory]::Exists($oldStore)) { return }
    foreach ($dir in Get-ChildItem -LiteralPath $oldStore -Directory) {
        if ($dir.Name -notmatch '^[0-9]{1,16}$' -or ($dir.Attributes -band [IO.FileAttributes]::ReparsePoint)) { continue }
        foreach ($file in Get-ChildItem -LiteralPath $dir.FullName -File -Filter '*.original') {
            if ($file.Name -notmatch '^[0-9a-f]{64}\.original$' -or $file.Length -gt 64MB -or
                ($file.Attributes -band [IO.FileAttributes]::ReparsePoint)) { continue }
            $dest=Join-Path $base ('Backups\'+$dir.Name+'\'+$file.Name)
            if ([IO.File]::Exists($dest)) { continue }
            $bytes=[IO.File]::ReadAllBytes($file.FullName)
            $sha=[Security.Cryptography.SHA256]::Create()
            try { $hash=[BitConverter]::ToString($sha.ComputeHash($bytes)).Replace('-','') }
            finally { $sha.Dispose() }
            if ($hash -ne $file.BaseName) { throw 'v1 备份校验失败，未迁移。' }
            $null=[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($dest))
            Set-LocalFile $dest $bytes
        }
    }
}

function Invoke-BongoTool([string]$Action) {
    if (![IO.File]::Exists($exe)) { throw '尚未安装 v2，请先运行安装脚本。' }
    $output=& $exe $Action | Out-String
    if ($LASTEXITCODE -ne 0) { throw "检查器返回 $LASTEXITCODE。$output" }
    $output.Trim()
}

function Set-LocalFile([string]$To,[byte[]]$Content) {
    if ([IO.File]::Exists($To) -and [Convert]::ToBase64String([IO.File]::ReadAllBytes($To)) -ceq [Convert]::ToBase64String($Content)) { return }
    $stage=$To+'.'+[guid]::NewGuid().ToString('N')+'.tmp'
    try {
        [IO.File]::WriteAllBytes($stage,$Content)
        if ([IO.File]::Exists($To)) {
            $prev=$stage+'.previous'
            # EFS can deny ReplaceFile even when both local files are encrypted.
            # Rename within the same private directory and keep the previous file for rollback.
            [IO.File]::Move($To,$prev)
            try { [IO.File]::Move($stage,$To) }
            catch { [IO.File]::Move($prev,$To); throw }
            [IO.File]::Delete($prev)
        } else { [IO.File]::Move($stage,$To) }
    } finally { if ([IO.File]::Exists($stage)) { [IO.File]::Delete($stage) } }
}

function Install-BongoTool {
    $apps=Find-BongoLibrary
    $compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    $null=[IO.Directory]::CreateDirectory($base)
    $stage=Join-Path $base ('build-'+[guid]::NewGuid().ToString('N'))
    $null=[IO.Directory]::CreateDirectory($stage)
    $program=Join-Path $stage 'BongoCatHover.exe'
    $config=Join-Path $stage 'steamapps.path'
    try {
        $launcher=Join-Path $PSScriptRoot 'Launcher.cs'
        $layout=Join-Path $PSScriptRoot 'BongoCat-Layout.cs'
        & $compiler /nologo /target:winexe /platform:x64 /codepage:65001 /optimize+ /warnaserror+ "/resource:$PSScriptRoot\LICENSE,LICENSE" "/out:$program" $launcher $layout
        if ($LASTEXITCODE -ne 0) { throw '编译启动器失败，未更改游戏配置。' }
        [IO.File]::WriteAllText($config,$apps,$utf)
        $verified=& $program --status | Out-String
        if ($LASTEXITCODE -ne 0) { throw "游戏检查未通过，未安装。$verified" }
        Copy-VerifiedBackups
        Remove-OldWatcher
        Set-LocalFile $paths ([IO.File]::ReadAllBytes($config))
        Set-LocalFile $exe ([IO.File]::ReadAllBytes($program))
        foreach ($n in 'Launcher.cs','BongoCat-Layout.cs','SteamOptions.ps1','BongoCat-Hover.ps1','LICENSE') {
            $src=Join-Path $PSScriptRoot $n
            $dest=Join-Path $base $n
            if ($src -ne $dest) { Set-LocalFile $dest ([IO.File]::ReadAllBytes($src)) }
        }
        "v2 已安装。$($verified.Trim())"
    } finally {
        foreach ($item in @($program,$config)) { if ([IO.File]::Exists($item)) { [IO.File]::Delete($item) } }
        if (![IO.Directory]::GetFileSystemEntries($stage).Length) { [IO.Directory]::Delete($stage,$false) }
    }
}

switch ($Mode) {
    'Option' { $option }
    'Status' {
        Invoke-BongoTool '--status'
        try {
            $current=Set-BongoSteamOption -Path (Find-BongoConfig) -Mode Read
            if ($current -ceq $option) { 'Steam 启动选项已配置。' }
            elseif ($current) { 'Steam 中已有其他启动选项。' }
            else { 'Steam 尚未设置启动选项。' }
        } catch { '无法读取启动选项，请到 Steam 的游戏属性中检查。' }
        $history=Join-Path $base 'status.txt'
        if ([IO.File]::Exists($history)) {
            $last=[IO.File]::ReadAllText($history)
            if ($last.Contains(' | v2 | ') -or $last.Contains(' | v2.1 | ') -or $last.Contains(' | v2.2 | ') -or $last.Contains(' | v2.3 | ') -or $last.Contains(' | v2.4 | ')) { "最近一次启动记录 $($last.Trim())" }
        }
    }
    'Prepare' { Install-BongoTool; '在 Steam 游戏属性中粘贴以下整行启动选项。'; $option }
    'Install' {
        $file=Find-BongoConfig
        $current=Set-BongoSteamOption -Path $file -Mode Read
        if ($current -and $current -cne $option) { throw '此游戏已有其他启动选项，未覆盖。' }
        if (!$current -and (Test-BongoClientRunning)) { throw '请先正常退出 BongoCat 和 Steam 再安装，或用 -Mode Prepare 后手动粘贴启动选项。' }
        Install-BongoTool
        Set-BongoSteamOption -Path $file -Option $option -Mode Install
        '配置已完成。下一次从 Steam 启动时将先检查并按需修复。'
    }
    'Enable' { Invoke-BongoTool '--enable' }
    { $_ -in 'Disable','Restore' } {
        $file=Find-BongoConfig
        Set-BongoSteamOption -Path $file -Option $option -Mode Remove
        '已解除本工具的启动选项。'
        if ($Mode -eq 'Restore') { Invoke-BongoTool '--restore' }
    }
}
