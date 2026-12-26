# Windows PowerShell 5.1. Dot-source this file. Never serialize the rest of the VDF.
function Test-BongoClientRunning {
    return [bool](Get-Process -Name steam,BongoCat -ErrorAction SilentlyContinue)
}

function Find-BongoVdfOption([string]$Text) {
    $keys = @('UserLocalConfigStore','Software','Valve','Steam','apps','3419430')
    $seen = @{}
    $stack = [Collections.Generic.Stack[bool]]::new()
    $key = $entry = $value = $close = $null
    $at = 0
    # Quoted tokens, braces, whitespace and comments. Refuse gaps or malformed pairs.
    $lex = '\G(?:"(?:[^"\\\r\n]|\\[^\r\n])*"|[{}]|[ \t\r\n]+|//[^\r\n]*|\A\uFEFF)'
    foreach ($t in [regex]::Matches($Text,$lex)) {
        $at = $t.Index + $t.Length
        $token = $t.Value
        if ($token[0] -notin @('"','{','}')) { continue }
        $depth = $stack.Count
        $matchPath = ($depth -eq 0 -or $stack.Peek())
        if ($token -eq '}') {
            if ($null -ne $key -or !$depth) { throw 'Unexpected VDF closing brace.' }
            if ($matchPath -and $depth -eq $keys.Length) { $close = $t.Index }
            $null = $stack.Pop()
        } elseif ($null -eq $key) {
            if ($token -eq '{') { throw 'Missing VDF key.' }
            $key = $t
        } else {
            $name = $key.Value.Substring(1,$key.Length-2)
            $branch = $matchPath -and $depth -lt $keys.Length -and $name -eq $keys[$depth]
            if ($branch) {
                if ($token -ne '{' -or $seen[$depth]) { throw 'Ambiguous Steam app hierarchy.' }
                $seen[$depth] = $true
            }
            if ($matchPath -and $depth -eq $keys.Length -and $name -eq 'LaunchOptions') {
                if ($token -eq '{' -or $null -ne $entry) { throw 'Ambiguous LaunchOptions.' }
                $entry = $key
                $value = $t
            }
            if ($token -eq '{') { $stack.Push($branch) }
            $key = $null
        }
    }
    if ($at -ne $Text.Length -or $stack.Count -or $null -ne $key -or $null -eq $close) {
        throw 'Invalid Steam configuration or missing Bongo Cat app block.'
    }
    $raw = ''
    if ($null -ne $value) { $raw = $value.Value.Substring(1,$value.Length-2) -creplace '\\([\\"])','$1' }
    return [pscustomobject]@{ Raw=$raw; Entry=$entry; Value=$value; Close=$close }
}

function Set-BongoSteamOption {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)][string]$Path,
        [string]$Option = '',
        [ValidateSet('Read','Install','Remove')][string]$Mode = 'Read'
    )
    $ErrorActionPreference = 'Stop'
    $file = Get-Item -LiteralPath $Path
    if ($file.Name -ne 'localconfig.vdf' -or $file.PSIsContainer -or
        ($file.Attributes -band [IO.FileAttributes]::ReparsePoint)) { throw 'Expected a regular localconfig.vdf.' }
    $path = $file.FullName
    $utf = [Text.UTF8Encoding]::new($false,$true)
    # Decode bytes directly so that an initial UTF-8 BOM survives all text edits.
    $before = $utf.GetString([IO.File]::ReadAllBytes($path))
    $slot = Find-BongoVdfOption $before
    if ($Mode -eq 'Read') { return $slot.Raw }
    if ([string]::IsNullOrWhiteSpace($Option) -or $Option -match '[\x00-\x1f]') { throw 'Invalid launch option.' }
    if ($slot.Raw.Length -and !$slot.Raw.Equals($Option,[StringComparison]::Ordinal)) {
        throw 'Existing Steam launch options differ. No changes made.'
    }
    if (($Mode -eq 'Install') -eq ($slot.Raw.Length -gt 0)) { return 'Unchanged' }
    if (Test-BongoClientRunning) { throw 'Exit Steam and Bongo Cat before changing launch options.' }
    $quoted = '"' + $Option.Replace('\','\\').Replace('"','\"') + '"'
    if ($Mode -eq 'Remove') {
        $start = $slot.Entry.Index
        $end = $slot.Value.Index + $slot.Value.Length
        $line = $before.LastIndexOf([char]10,$start) + 1
        $tail = [regex]::Match($before.Substring($end),'^[ \t]*\r?\n')
        if ($tail.Success -and $before.Substring($line,$start-$line) -match '^[ \t]*$') {
            $start = $line
            $end += $tail.Length
        } elseif ($before[$end] -eq ' ' -and $end + 1 -eq $slot.Close) { ++$end }
        $after = $before.Remove($start,$end-$start)
        $result = 'Removed'
    } else {
        if ($null -ne $slot.Value) {
            $after = $before.Remove($slot.Value.Index,$slot.Value.Length).Insert($slot.Value.Index,$quoted)
        } else {
            $line = $before.LastIndexOf([char]10,$slot.Close) + 1
            $indent = $before.Substring($line,$slot.Close-$line)
            $pair = '"LaunchOptions"' + "`t`t" + $quoted
            if ($line -gt 0 -and $indent -match '^[ \t]*$') {
                $nl = if ($line -ge 2 -and $before[$line-2] -eq [char]13) { "`r`n" } else { "`n" }
                $after = $before.Insert($line,$indent + "`t" + $pair + $nl)
            } else { $after = $before.Insert($slot.Close,$pair + ' ') }
        }
        $result = 'Installed'
    }
    $check = Find-BongoVdfOption $after
    $expected = if ($Mode -eq 'Remove') { '' } else { $Option }
    if (!$expected.Equals($check.Raw,[StringComparison]::Ordinal)) { throw 'Launch option verification failed.' }
    $tmp = $path + '.' + [Guid]::NewGuid().ToString('N') + '.tmp'
    $bak = $tmp + '.previous'
    try {
        [IO.File]::WriteAllBytes($tmp,$utf.GetBytes($after))
        if (!$before.Equals($utf.GetString([IO.File]::ReadAllBytes($path))) -or (Test-BongoClientRunning)) {
            throw 'Steam started or configuration changed. Please retry after exit.'
        }
        # Keep the private rollback copy only until verification succeeds.
        [IO.File]::Replace($tmp,$path,$bak)
        if (!$after.Equals($utf.GetString([IO.File]::ReadAllBytes($path)))) {
            throw "Concurrent write after replacement. Previous file retained at $bak"
        }
        if (!$before.Equals($utf.GetString([IO.File]::ReadAllBytes($bak)))) {
            [IO.File]::Replace($bak,$path,$tmp)
            throw 'Concurrent write detected. Previous file restored.'
        }
        [IO.File]::Delete($bak)
        return $result
    } finally { if ([IO.File]::Exists($tmp)) { [IO.File]::Delete($tmp) } }
}
