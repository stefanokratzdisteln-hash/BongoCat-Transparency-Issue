$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. (Join-Path $PSScriptRoot '..\SteamOptions.ps1')
$tmpDir = Join-Path ([IO.Path]::GetTempPath()) ('BongoVdf-'+[guid]::NewGuid().ToString('N'))
$null = [IO.Directory]::CreateDirectory($tmpDir)
$fixture = Join-Path $tmpDir 'localconfig.vdf'
$utf = [Text.UTF8Encoding]::new($false,$true)
$option = '"C:\Test\X Y(z)\a&b!123\Bongo launcher.exe" --steam %command%'
$template = @'
"UserLocalConfigStore"
{
    "unrelated" { "3419430" "1234" }
    "Software"
    {
        "Valve"
        {
            "Steam"
            {
                "apps"
                {
                    "100" { "LaunchOptions" "-novid" }
                    // test "3419430" "LaunchOptions"
                    "3419430"
                    {
                        "BadgeData" { "LaunchOptions" "ignore" }
                        "cloud" "foo\"x\"\\//}"
                        "nested" { "3419430" { "LaunchOptions" "ignore" } }
                        "Playtime" "500"
                    }
                }
            }
        }
    }
    "apps" { "3419430" { "LaunchOptions" "ignore" } }
    "other" { "3419430" "456" }
}
'@
$template = $template.Replace('    ',[string][char]9).Replace([string][char]13,'')
$short = '"UserLocalConfigStore"{"Software"{"Valve"{"Steam"{"apps"{"3419430"{}}}}}}'
$script:isRunning = $false
function Test-BongoClientRunning { return $script:isRunning }
function Save([string]$txt) { [IO.File]::WriteAllBytes($fixture,$utf.GetBytes($txt)) }
function Load { return $utf.GetString([IO.File]::ReadAllBytes($fixture)) }
function Run-Case($mode) { return Set-BongoSteamOption -Path $fixture -Option $option -Mode $mode }
function Assert-Same($a,$b) { if (![String]::Equals($a,$b,[StringComparison]::Ordinal)) { throw "Expected $b got $a" } }
function Must-Block($mode) {
    $prev=[IO.File]::ReadAllBytes($fixture)
    $fail=$false
    try { Run-Case $mode } catch { $fail=$true; "Blocked $($_.Exception.Message)" }
    if (!$fail) { throw 'Should have blocked' }
    Assert-Same ([Convert]::ToBase64String([IO.File]::ReadAllBytes($fixture))) ([Convert]::ToBase64String($prev))
}
foreach($t in @($template,$template.ToLowerInvariant(),$template.Replace([string][char]10,[Environment]::NewLine),([char]0xFEFF+$template),$short,($template + [char]10))) {
    Save $t
    Assert-Same (Run-Case Read) ''
    Assert-Same (Run-Case Install) 'Installed'
    Assert-Same (Run-Case Read) $option
    Assert-Same (Run-Case Install) 'Unchanged'
    Assert-Same (Run-Case Remove) 'Removed'
    Assert-Same (Run-Case Remove) 'Unchanged'
    Assert-Same (Load) $t
}
Save $template
$script:isRunning=$true
Must-Block Install
$script:isRunning=$false
Save ($template.Replace('"Playtime" "500"','"launchoptions" ""'))
Assert-Same (Run-Case Read) ''
Assert-Same (Run-Case Install) 'Installed'
Assert-Same (Run-Case Read) $option
$script:isRunning=$true
Must-Block Remove
$script:isRunning=$false
Assert-Same (Run-Case Remove) 'Removed'
Save ($template.Replace('"Playtime" "500"','"launchoptions" "-skip"'))
Must-Block Install
Must-Block Remove
Assert-Same (Run-Case Read) '-skip'
foreach ($bad in @($template.Replace('"Playtime" "500"','"launchoptions" "a" "LaunchOptions" "b"'),$template.Replace('"Playtime" "500"','"launchoptions" {}'),$template.Replace('"Valve"','"Valv"'),$template.Replace('"3419430"','"3419431"'),($template + '}'), ($template + 'x'), ($template + '"bad'), ($template + '{'),$short.Replace('"3419430"{}','"3419430"{}"3419430"{}'),$short.Replace('"3419430"{}','"3419430""abc"'))) {
    Save $bad
    Must-Block Install
}
[IO.File]::WriteAllBytes($fixture,[byte[]]@(255,255,255))
Must-Block Install
Save $template
[IO.File]::Delete($fixture)
[IO.Directory]::Delete($tmpDir,$false)
'VDF TESTS PASSED'
