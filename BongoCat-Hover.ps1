#requires -Version 5.1
# Steam 3419430. Only the two validated serialized flags are editable.
[CmdletBinding()]
param([ValidateSet('Status','Enable','Restore','Install','Watch','Disable')][string]$Mode='Status')
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version 2
$apps = 'D:\Program Files (x86)\Steam\steamapps'
$dataDir = Join-Path $apps 'common\BongoCat\BongoCat_Data'
$level = Join-Path $dataDir 'level0'
$globals = Join-Path $dataDir 'globalgamemanagers.assets'
$manifest = Join-Path $apps 'appmanifest_3419430.acf'
$homeDir = Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'BongoCatHover'
$store = Join-Path $homeDir 'Backups'
$startupLink = Join-Path ([Environment]::GetFolderPath('Startup')) 'BongoCat Hover.lnk'
$watchFlag = Join-Path $homeDir 'watch.enabled'
$helper = Join-Path $homeDir 'BongoCat-Hover.ps1'
$shell = Join-Path $env:SystemRoot 'System32\WindowsPowerShell\v1.0\powershell.exe'
$sourceName = 'BongoCat-Layout.cs'
$sourceHash = '82D52F37FFCDBA3E12B4FE27E61C17EFF18F2448C936BFB2163331CA276C2F03'
$sessionKey = 'Local\BongoCatHover3419430.'

function Get-BytesHash([byte[]]$Bytes) {
    $sha = [Security.Cryptography.SHA256]::Create()
    try { return [BitConverter]::ToString($sha.ComputeHash($Bytes)).Replace('-','') }
    finally { $sha.Dispose() }
}
function Get-DiskHash([string]$Path) {
    $s = [IO.File]::OpenRead($Path)
    $sha = [Security.Cryptography.SHA256]::Create()
    try { return [BitConverter]::ToString($sha.ComputeHash($s)).Replace('-','') }
    finally { $s.Dispose(); $sha.Dispose() }
}
function Import-Layout {
    if ('BongoCatLayout' -as [type]) { return }
    $src = Join-Path $PSScriptRoot $sourceName
    if ((Get-DiskHash $src) -ne $sourceHash) { throw '布局检测器不匹配，已停止。请将原配的 .cs 和 .ps1 放在一起。' }
    Add-Type -Path $src
}
function Get-SteamBuild {
    $text = [IO.File]::ReadAllText($manifest)
    if ($text -notmatch '"appid"\s+"3419430"' -or $text -notmatch '"installdir"\s+"BongoCat"' -or
        $text -notmatch '"StateFlags"\s+"4"' -or $text -notmatch '"buildid"\s+"(\d{1,16})"') {
        throw 'Steam 未就绪，可能正在更新或验证。'
    }
    $id = $Matches[1]
    if ($text -match '"TargetBuildID"\s+"(\d+)"' -and $Matches[1] -notin @('0',$id)) {
        throw 'Steam 正在切换版本。'
    }
    return $id
}
function Test-GameOpen {
    return [bool]([Diagnostics.Process]::GetProcessesByName('BongoCat').Length)
}
function Get-SceneStamp {
    $parts = foreach ($path in @($manifest,$level,$globals)) {
        $f = Get-Item -LiteralPath $path
        if (($f.Attributes -band [IO.FileAttributes]::ReparsePoint) -or $f.Length -gt 64MB) {
            throw '文件属性或大小异常，已停止。'
        }
        "$($f.Length)-$($f.LastWriteTimeUtc.Ticks)"
    }
    return $parts -join '/'
}
function Assert-Idle {
    if (Test-GameOpen) { throw 'BongoCat 正在运行。请正常退出后重试。' }
}
function Save-Original([byte[]]$Bytes,[string]$Path,[string]$Hash) {
    $null = [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($Path))
    if (![IO.File]::Exists($Path)) {
        $s = [IO.File]::Open($Path,'CreateNew','Write','None')
        try { $s.Write($Bytes,0,$Bytes.Length); $s.Flush($true) } finally { $s.Dispose() }
    }
    if ((Get-DiskHash $Path) -ne $Hash) { throw "备份校验失败，保留现状。请检查 $Path" }
}
function Set-SceneBytes([byte[]]$Next,[string]$OldHash,[string]$NewHash,[string]$Stamp,[string]$Build) {
    $temp = Join-Path $dataDir ('bch-' + [guid]::NewGuid().ToString('N') + '.tmp')
    $previous = "$temp.previous"
    try {
        [IO.File]::WriteAllBytes($temp,$Next)
        if ((Get-DiskHash $temp) -ne $NewHash) { throw '临时文件校验失败。' }
        if ((Get-SceneStamp) -ne $Stamp -or (Get-SteamBuild) -ne $Build -or
            (Get-DiskHash $level) -ne $OldHash) { throw '检查期间文件已变化，取消本次写入。' }
        Assert-Idle
        [IO.File]::Replace($temp,$level,$previous)
        if ((Get-DiskHash $previous) -ne $OldHash -or (Get-DiskHash $level) -ne $NewHash) {
            if ((Get-DiskHash $level) -eq $NewHash) {
                [IO.File]::Replace($previous,$level,$temp)
                throw '检测到并发更新，已退回切换前的版本。'
            }
            throw "替换后内容变化，已停写。保留替换前的文件 $previous"
        }
        [IO.File]::Delete($previous)
    } finally {
        if ([IO.File]::Exists($temp)) { [IO.File]::Delete($temp) }
    }
}
function Invoke-HoverChange([string]$Action) {
    $mutex = [Threading.Mutex]::new($false, ($sessionKey+'Edit'))
    $locked = $false
    try {
        try { $locked = $mutex.WaitOne(5000) } catch [Threading.AbandonedMutexException] { $locked = $true }
        if (!$locked) { throw '另一个检查正在运行。' }
        if ($Action -ne 'Status') { Assert-Idle }
        Import-Layout
        $stamp = Get-SceneStamp
        $build = Get-SteamBuild
        $scene = [IO.File]::ReadAllBytes($level)
        $g = [IO.File]::ReadAllBytes($globals)
        $at = [BongoCatLayout]::Locate($scene,$g)
        $old = Get-BytesHash $scene
        $on = $scene[$at[0]] -eq 1
        $state = if ($on) { '已开启' } else { '已关闭' }
        if ($Action -eq 'Status') {
            return "Steam $build • 磁盘默认值$state • 开关和勾选标记一致 • SHA256 $old"
        }
        if ($Action -eq 'Watch' -and ![IO.File]::Exists($watchFlag)) { return '自动检查已停止。' }
        $enable = $Action -ne 'Restore'
        if ($on -eq $enable) { return "Steam $build • 默认值$state，无需修改。" }
        $next = [byte[]]$scene.Clone()
        $next[$at[0]] = $next[$at[1]] = [byte]$enable
        $new = Get-BytesHash $next
        $pos = [BongoCatLayout]::Locate($next,$g)
        if ($at[0] -ne $pos[0] -or $at[1] -ne $pos[1]) { throw '修改前后的数据结构不一致。' }
        $folder = Join-Path $store $build
        if ($enable) {
            $backup = Join-Path $folder "$old.original"
            Save-Original $scene $backup $old
        } else {
            # Ignore old builds unless reverting ONLY these two bytes matches a known original exactly.
            $backup = Join-Path $folder "$new.original"
            if (![IO.File]::Exists($backup) -and [IO.Directory]::Exists($store)) {
                foreach ($sub in [IO.Directory]::GetDirectories($store)) {
                    $candidate = Join-Path $sub "$new.original"
                    if ([IO.File]::Exists($candidate)) { $backup = $candidate; break }
                }
            }
            if (![IO.File]::Exists($backup) -or (Get-DiskHash $backup) -ne $new) {
                throw '没有与当前文件精确匹配的原版备份，不会用旧版覆盖新版。'
            }
        }
        Set-SceneBytes $next $old $new $stamp $build
        if ($enable) { return "Steam $build • 已开启悬停半透明，原版备份校验通过。" }
        return "Steam $build • 已还原，整份文件与原版备份完全一致。"
    } finally {
        if ($locked) { $mutex.ReleaseMutex() }
        $mutex.Dispose()
    }
}

function Set-WatchMessage([string]$Text,[string]$Short,[bool]$Notify=$false) {
    if ($script:lastMessage -eq $Text) { return }
    $script:lastMessage = $Text
    $script:tray.Text = "BongoCat • $Short"
    $script:label.Text = $Short
    $message = (Get-Date -Format 'yyyy-MM-dd HH:mm:ss') + [Environment]::NewLine + $Text
    [IO.File]::WriteAllText((Join-Path $homeDir 'status.txt'), $message, [Text.Encoding]::UTF8)
    if ($Notify) { $script:tray.ShowBalloonTip(5500,'BongoCat 悬停半透明',$Text,[Windows.Forms.ToolTipIcon]::Info) }
}
function Invoke-WatchTick {
    try {
        if (![IO.File]::Exists($watchFlag)) { [Windows.Forms.Application]::ExitThread(); return }
        $key = Get-SceneStamp
        if ($key -eq $script:checked) { return }
        if ($key -ne $script:pending) {
            $script:pending = $key
            $script:checked = ''
            $script:waitingForExit = $false
            Set-WatchMessage '正在等候 Steam 文件稳定。' '正在检查版本'
            return
        }
        if ($script:waitingForExit -and (Test-GameOpen)) { return }
        # Reading is safe during play. Never update an in-use scene.
        $status = Invoke-HoverChange 'Status'
        if ($status -match '默认值已开启') {
            $script:checked = $key
            Set-WatchMessage $status '悬停已开启 · 更新检查中'
            return
        }
        if (Test-GameOpen) {
            $script:waitingForExit = $true
            Set-WatchMessage '检测到默认值关闭。游戏运行期间不改文件，正常退出后将自动检查。' '等待退出后启用' $true
            return
        }
        $result = Invoke-HoverChange 'Watch'
        $script:checked = ''
        Set-WatchMessage $result '已重新启用 · 更新检查中' $true
    } catch {
        $detail = $_.Exception.GetBaseException().Message
        if ($_.Exception.GetBaseException() -is [IO.InvalidDataException]) {
            $script:checked = $script:pending
            Set-WatchMessage "新版结构不匹配，已停写。请保留当前文件。$detail" '版本不兼容 · 已停写' $true
        } else {
            Set-WatchMessage "未能完成检查，稍后重试。$detail" '等待重试'
        }
    }
}
function Start-HoverTray {
    if (![IO.File]::Exists($watchFlag)) { return }
    $single = [Threading.Mutex]::new($false,($sessionKey+'Tray'))
    $active = $false
    try {
        try { $active = $single.WaitOne(0) } catch [Threading.AbandonedMutexException] { $active = $true }
        if (!$active) { return }
        Add-Type -AssemblyName System.Windows.Forms
        Add-Type -AssemblyName System.Drawing
        [Windows.Forms.Application]::EnableVisualStyles()
        $script:tray = [Windows.Forms.NotifyIcon]::new()
        $menu = [Windows.Forms.ContextMenuStrip]::new()
        $script:tray.Icon = [Drawing.SystemIcons]::Information
        $script:tray.ContextMenuStrip = $menu
        $script:label = $menu.Items.Add('BongoCat 悬停半透明')
        $script:label.Enabled = $false
        $script:checked = ''
        $script:pending = ''
        $script:waitingForExit = $false
        $script:lastMessage = ''
        $null = $menu.Items.Add('查看状态').add_Click({
            $null = [Windows.Forms.MessageBox]::Show($script:lastMessage,'BongoCat 悬停半透明')
        })
        $null = $menu.Items.Add('立即检查').add_Click({
            $script:checked = ''
            Invoke-WatchTick
            $null = [Windows.Forms.MessageBox]::Show($script:lastMessage,'BongoCat 悬停半透明')
        })
        $null = $menu.Items.Add('打开备份文件夹').add_Click({
            if ([IO.Directory]::Exists($store)) { Start-Process -FilePath explorer.exe -ArgumentList ('"'+$store+'"') }
        })
        $null = $menu.Items.Add('本次退出检查').add_Click({ [Windows.Forms.Application]::ExitThread() })
        $null = $menu.Items.Add('停用更新检查，保留默认开启').add_Click({
            try { Disable-HoverWatch; [Windows.Forms.Application]::ExitThread() }
            catch { $null = [Windows.Forms.MessageBox]::Show($_.Exception.Message) }
        })
        $null = $menu.Items.Add('还原原版并停用检查').add_Click({
            try {
                Assert-Idle
                $r = [Windows.Forms.MessageBox]::Show('将恢复原版悬停设置并关闭自动检查，是否继续？','BongoCat','YesNo','Question')
                if ($r -ne [Windows.Forms.DialogResult]::Yes) { return }
                Disable-HoverWatch
                $msg = Invoke-HoverChange 'Restore'
                $null = [Windows.Forms.MessageBox]::Show($msg,'BongoCat')
                [Windows.Forms.Application]::ExitThread()
            } catch { $null = [Windows.Forms.MessageBox]::Show($_.Exception.Message,'BongoCat') }
        })
        $timer = [Windows.Forms.Timer]::new()
        $timer.Interval = 10000
        $timer.add_Tick({ Invoke-WatchTick })
        $script:tray.Visible = $true
        try {
            Invoke-WatchTick
            Start-Sleep -Seconds 2
            Invoke-WatchTick
            $timer.Start()
            [Windows.Forms.Application]::Run()
        } finally {
            $timer.Stop()
            $timer.Dispose()
            $script:tray.Visible = $false
            $script:tray.Dispose()
            $menu.Dispose()
        }
    } finally {
        if ($active) { $single.ReleaseMutex() }
        $single.Dispose()
    }
}
function Get-WatchLink {
    $wsh = New-Object -ComObject WScript.Shell
    $link = $wsh.CreateShortcut($startupLink)
    if ([IO.File]::Exists($startupLink) -and ($link.TargetPath -ne $shell -or !$link.Arguments.Contains('"' + $helper + '"'))) {
        throw '发现同名但不属于本工具的启动项，未覆盖。'
    }
    return $link
}
function Disable-HoverWatch {
    if ([IO.File]::Exists($watchFlag)) { [IO.File]::Delete($watchFlag) }
    if ([IO.File]::Exists($startupLink)) { $null = Get-WatchLink; [IO.File]::Delete($startupLink) }
}
function Install-HoverWatch {
    Import-Layout
    $link = Get-WatchLink
    $null = [IO.Directory]::CreateDirectory($homeDir)
    foreach ($item in @($sourceName,'BongoCat-Hover.ps1')) {
        $src = Join-Path $PSScriptRoot $item
        $dst = Join-Path $homeDir $item
        if ($src -ne $dst) { [IO.File]::Copy($src,$dst,$true) }
        if ((Get-DiskHash $src) -ne (Get-DiskHash $dst)) { throw "安装文件校验失败 $item" }
    }
    $arg = '-NoLogo -NoProfile -STA -WindowStyle Hidden -File "' + $helper + '" -Mode Watch'
    $link.TargetPath = $shell
    $link.Arguments = $arg
    $link.Description = 'BongoCat 悬停半透明 · Steam 更新后检查默认值。右键托盘图标可停用或还原。'
    $link.WorkingDirectory = $homeDir
    $link.IconLocation = (Join-Path $apps 'common\BongoCat\BongoCat.exe') + ',0'
    [IO.File]::WriteAllText($watchFlag, 'BongoCat 3419430')
    $link.Save()
    $null = Get-WatchLink
    Start-Process -FilePath $shell -ArgumentList $arg -WorkingDirectory $homeDir -WindowStyle Hidden
    '当前用户的托盘检查已启用。下次登录时自动启动。'
}

switch ($Mode) {
    'Status' { Invoke-HoverChange 'Status' }
    'Enable' { Invoke-HoverChange 'Enable' }
    'Restore' {
        Assert-Idle
        Disable-HoverWatch
        '已停用自动检查。'
        Invoke-HoverChange 'Restore'
    }
    'Install' { Install-HoverWatch }
    'Watch' { Start-HoverTray }
    'Disable' { Disable-HoverWatch; '已停用自动检查，游戏默认值保持不变。' }
}
