#requires -Version 5.1
# Only the dedicated GitHub Actions job may publish this fixed release.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$repo = 'stefanokratzdisteln-hash/BongoCat-Transparency-Issue'
$sha = $env:GITHUB_SHA
$tag = 'v2.3-signed'
if ($env:GITHUB_ACTIONS -cne 'true' -or $env:GITHUB_REPOSITORY -cne $repo -or
    $env:GITHUB_EVENT_NAME -cne 'workflow_dispatch' -or $env:GITHUB_REF -cne 'refs/heads/main' -or
    $env:GITHUB_ACTOR -cne 'stefanokratzdisteln-hash' -or $env:GITHUB_TRIGGERING_ACTOR -cne $env:GITHUB_ACTOR -or
    $sha -cnotmatch '^[0-9a-f]{40}$' -or !$env:GH_TOKEN) {
    throw 'Owner dispatch on main required.'
}
function Invoke-ReleaseGitHub {
    $result = & gh @args
    if ($LASTEXITCODE) { throw "GitHub command failed ($LASTEXITCODE). Check for an incomplete draft before retrying." }
    return $result
}
function Confirm-Revision {
    $main = Invoke-ReleaseGitHub api "repos/$repo/git/ref/heads/main" --jq '.object.sha'
    if ($main -cne $sha) { throw 'main changed. Review the new revision before signing.' }
    $matches = Invoke-ReleaseGitHub api "repos/$repo/git/matching-refs/tags/$tag" --jq '.[].ref'
    if (@($matches) -ccontains "refs/tags/$tag") { throw "Refusing to replace $tag." }
}

$dir = Join-Path (Split-Path $PSScriptRoot -Parent) 'dist'
$launcher = Join-Path $dir 'launcher\BongoCatHover.exe'
$asset = 'BongoCat-Hover-v2.3-Setup-x64.exe'
$setup = Join-Path $dir "installer\$asset"
& "$PSScriptRoot\Verify.ps1" -Launcher $launcher -Setup $setup
Confirm-Revision
$installerHash = (Get-FileHash -LiteralPath $setup -Algorithm SHA256).Hash.ToLowerInvariant()
$launcherHash = (Get-FileHash -LiteralPath $launcher -Algorithm SHA256).Hash.ToLowerInvariant()
$sums = Join-Path $dir 'SHA256SUMS.txt'
[IO.File]::WriteAllText($sums, "$installerHash  $asset" + [Environment]::NewLine, [Text.Encoding]::ASCII)
$hashes = @{ 'SHA256SUMS.txt' = (Get-FileHash -LiteralPath $sums -Algorithm SHA256).Hash.ToLowerInvariant() }
$hashes[$asset] = $installerHash
$notes = [IO.File]::ReadAllText("$PSScriptRoot\release-notes.md").Replace('@SETUP@',$installerHash).Replace('@LAUNCHER@',$launcherHash)
$notesPath = Join-Path $dir 'notes.md'
[IO.File]::WriteAllText($notesPath,$notes,[Text.UTF8Encoding]::new($false))
Invoke-ReleaseGitHub release create $tag --repo $repo --draft --target $sha --title 'Bongo Cat Hover v2.3 for Windows x64' --notes-file $notesPath $setup $sums
$id = Invoke-ReleaseGitHub release view $tag --repo $repo --json databaseId --jq '.databaseId'
if ($id -notmatch '^\d+$') { throw 'Missing draft ID.' }
$endpoint = "repos/$repo/releases/$id"
$draft = (Invoke-ReleaseGitHub api $endpoint) -join [Environment]::NewLine | ConvertFrom-Json
if (!$draft.draft -or $draft.tag_name -cne $tag -or $draft.target_commitish -cne $sha -or $draft.assets.Count -ne 2) {
    throw 'Unexpected release draft.'
}
foreach ($file in $draft.assets) {
    if (!$hashes.ContainsKey($file.name) -or $file.state -cne 'uploaded' -or
        $file.digest -cne ('sha256:' + $hashes[$file.name])) { throw 'Release asset mismatch.' }
    $hashes.Remove($file.name)
}
if ($hashes.Count) { throw 'Missing release files.' }
Confirm-Revision
# Create a new tag atomically. Do not update a tag that already exists.
Invoke-ReleaseGitHub api -X POST "repos/$repo/git/refs" -f "ref=refs/tags/$tag" -f "sha=$sha" --silent
Invoke-ReleaseGitHub api -X PATCH $endpoint -F draft=false -f make_latest=true --jq '.html_url'
