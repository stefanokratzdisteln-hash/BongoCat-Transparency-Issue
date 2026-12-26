# 只读检查 HKCU。Guide 仅在本脚本旁新建快照，不会启动或关闭游戏。
[CmdletBinding()]
param(
    [ValidateSet('Status','Guide','Compare')][string]$Mode = 'Status',
    [string]$Before,
    [string]$After
)
$ErrorActionPreference = 'Stop'
$branch = 'Software\Irox Games\BongoCat'
$header = "[HKEY_CURRENT_USER\$branch]"

function Test-BongoRunning {
    return [bool](Get-Process -Name BongoCat -ErrorAction SilentlyContinue)
}

function Show-BongoStatus {
    $key = [Microsoft.Win32.Registry]::CurrentUser.OpenSubKey($branch, $false)
    if (!$key) { throw "当前用户下未找到 $header" }
    try {
        if (Test-BongoRunning) { 'BongoCat 正在运行。当前注册表值可能与界面不同。' }
        else { 'BongoCat 已退出。' }
        "共 $($key.ValueCount) 项，以下列出相关值（十进制）。"
        foreach ($name in ($key.GetValueNames() | Sort-Object)) {
            if ($name -notmatch 'Transluc|Transparen|Hover|Mouse|Cursor|Taskbar|Snap|AutoHide|LOCK_POSITION|TOPMOST|WINDOW_SESSION_OPEN') { continue }
            $v = $key.GetValue($name)
            if ($key.GetValueKind($name) -ne 'DWord' -or $v -isnot [int]) { $v = '非标准整数，数据已隐藏' }
            "$name = $v"
        }
    } finally { $key.Dispose() }
}

function Read-BongoSnapshot([string]$file) {
    if (!$file) { throw 'Compare 需要 -Before 和 -After 两个导出文件路径。' }
    $text = Get-Content -LiteralPath $file -Raw
    $inside = $false
    $items = @{}
    # 合并跨行的 hex 和 hex(4)，保留整个值，避免将八字节数据截成四字节。
    foreach ($line in (($text -replace '\\\r?\n[ \t]*','') -split '\r?\n')) {
        if ($line.StartsWith('[')) { $inside = $line.Trim() -eq $header; continue }
        if (!$inside -or !$line.Trim() -or $line.StartsWith(';')) { continue }
        if ($line -notmatch '^(?:"((?:[^"\\]|\\.)*)"|@)=(.+)$') { throw "无法解析导出文件 $file" }
        $name = if ($line.StartsWith('@')) { '@' } else { $Matches[1] }
        $data = $Matches[2]
        if ($data -match '^hex(?:\([a-f0-9]+\))?:') { $data = ($data -replace '\s','').ToLowerInvariant() }
        if ($data -match '^dword:([a-f0-9]{1,8})$') { $data = [Convert]::ToUInt32($Matches[1],16).ToString() }
        $items[$name] = [pscustomobject]@{ Name = $name; Data = $data }
    }
    if (!$items.Count) { throw "$file 中未找到 $header 的值。" }
    return $items
}

function Format-BongoData($item) {
    if ($null -eq $item) { return '不存在' }
    if ($item.Data -match '^\d+$') { return $item.Data }
    if ($item.Data -match '^hex\(4\):') { return '[非标准 DWORD，数据已隐藏]' }
    return '[数据已隐藏]'
}

function Compare-BongoSnapshot([string]$aPath, [string]$bPath) {
    $a = Read-BongoSnapshot $aPath
    $b = Read-BongoSnapshot $bPath
    $delta = Compare-Object -ReferenceObject @($a.Values) -DifferenceObject @($b.Values) -Property Name,Data -CaseSensitive
    $names = @($delta | Select-Object -ExpandProperty Name | Sort-Object -Unique)
    "A 有 $($a.Count) 项，B 有 $($b.Count) 项，差异共 $($names.Count) 项。按 A → B 显示。"
    foreach ($name in $names) {
        $old = Format-BongoData $a[$name]
        $new = Format-BongoData $b[$name]
        if ($old -eq $new) { "$name    值已变化 $new" }
        else { "$name    $old → $new" }
    }
    '仅列差异项。计时器和会话标识常随启动变化。未列出某项表示两份快照中的值相同或均不存在。'
}

function Save-BongoSnapshot([string]$file) {
    if (Test-BongoRunning) { throw 'BongoCat 仍在运行。请正常退出后再试。' }
    if (Test-Path -LiteralPath $file) { throw "已有同名文件，未覆盖 $file" }
    & "$env:SystemRoot\System32\reg.exe" export "HKCU\$branch" $file | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "导出失败 $file" }
    if (Test-BongoRunning) { throw '导出期间游戏已启动，请重新采集。' }
    "已保存 $file"
}

switch ($Mode) {
    'Status'  { Show-BongoStatus }
    'Compare' { Compare-BongoSnapshot $Before $After }
    'Guide' {
        '注册表只读。快照含用户数据，请勿公开或双击导入。任一步输入其他内容即可停止。'
        '先用游戏菜单或托盘正常退出，等待 Steam 显示可以再次启动。'
        if ((Read-Host '输入 A 导出退出后的基线备份') -ne 'A') { return }
        if (Test-BongoRunning) { throw 'BongoCat 仍在运行，请正常退出后再试。' }
        $folder = Join-Path $PSScriptRoot ('Snapshots-' + (Get-Date -Format 'yyyyMMdd-HHmmss-fff'))
        $null = New-Item -ItemType Directory -Path $folder
        $Before = Join-Path $folder 'A.reg'
        $After = Join-Path $folder 'B.reg'
        Save-BongoSnapshot $Before
        '从 Steam 启动一次，仅切换「鼠标悬停时半透明」并确认。保持超时等其余设置不变。'
        '关闭设置，等待几秒，然后用与上次相同的方法正常退出。'
        if ((Read-Host '本轮已完成并退出后，输入 B 导出并对比') -ne 'B') { return }
        Save-BongoSnapshot $After
        Compare-BongoSnapshot $Before $After
        '再次以同样方式启动，检查勾选状态和实际悬停效果。'
    }
}
