#requires -Version 5.1
# Use Microsoft's Windows SDK, .NET Framework compiler and only this repository's files.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$ToolsDir,
    [Parameter(Mandatory)][string]$OutputDir,
    [ValidatePattern('^[1-9]\d{0,4}\.\d{1,5}\.\d{1,5}\.0$')][string]$Version='2.3.0.0',
    [string]$IdentityFile
)
$ErrorActionPreference='Stop'
Set-StrictMode -Version Latest
$repo=Split-Path -Parent $PSScriptRoot
$sdk=(Get-Item -LiteralPath $ToolsDir).FullName
$csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$dst=[IO.Directory]::CreateDirectory($ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputDir)).FullName
$outType='Preview'
$xml=[xml][IO.File]::ReadAllText("$PSScriptRoot\AppxManifest.xml")
$pkg=$xml.Package
$pkg.Identity.Version=$Version
if ($IdentityFile) {
    $identity=[IO.File]::ReadAllText((Get-Item -LiteralPath $IdentityFile).FullName) | ConvertFrom-Json
    foreach ($field in 'Name','Publisher','PublisherDisplayName','DisplayName') {
        $v=$identity.$field
        if ($v -isnot [string] -or [string]::IsNullOrWhiteSpace($v) -or $v -ne $v.Trim() -or $v -match '[\x00-\x1f]') {
            throw "Invalid $field in the Partner Center identity."
        }
    }
    if ($identity.Name -notmatch '^[a-zA-Z0-9.-]{3,50}$' -or $identity.Name -eq $pkg.Identity.Name -or
        $identity.Publisher -notmatch '^CN=.+' -or $identity.Publisher -eq $pkg.Identity.Publisher -or
        $identity.Publisher -match '2\.25\.311729368913984317654407730594956997722' -or
        $identity.PublisherDisplayName -eq $pkg.Properties.PublisherDisplayName) {throw 'Real Partner Center identity values are required.'}
    $pkg.Identity.Name=$identity.Name
    $pkg.Identity.Publisher=$identity.Publisher
    $pkg.Properties.PublisherDisplayName=$identity.PublisherDisplayName
    $pkg.Properties.DisplayName=$identity.DisplayName
    $pkg.Applications.Application.VisualElements.DisplayName=$identity.DisplayName
    $outType='Store'
}
$app='HoverTransparencyHelper'
$startup=$pkg.SelectSingleNode(".//*[local-name()='StartupTask']")
$startup.DisplayName=$pkg.Properties.DisplayName
$target=Join-Path $dst "$app-$outType-$Version-x64.msix"
if (Test-Path -LiteralPath $target) { throw 'Use a new output folder or increment the version.' }
$workDir=[IO.Directory]::CreateDirectory((Join-Path $dst ('build-'+[guid]::NewGuid().ToString('N')))).FullName
$stage=[IO.Directory]::CreateDirectory((Join-Path $workDir 'package')).FullName
$marketing=Join-Path $dst 'artwork'
& "$PSScriptRoot\MakeAssets.ps1" -Stage $stage -Marketing $marketing
$xml.Save("$stage\AppxManifest.xml")
$desktop=[xml][IO.File]::ReadAllText("$PSScriptRoot\Desktop.manifest")
$desktop.assembly.assemblyIdentity.version=$Version
$desktop.Save("$workDir\Desktop.manifest")
# Use Base64 for the reserved display name to avoid treating Partner Center inputs as C# syntax.
$encoded=[Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($pkg.Properties.DisplayName))
$metadata=@"
using System.Reflection;
[assembly:AssemblyVersion("$Version")]
[assembly:AssemblyFileVersion("$Version")]
[assembly:AssemblyTitle("Hover Transparency Helper")]
[assembly:AssemblyProduct("Hover Transparency Helper")]
internal static class StoreIdentity {
 public static readonly string Title = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String("$encoded"));
}
"@
[IO.File]::WriteAllText("$workDir\Identity.cs",$metadata)
Copy-Item -LiteralPath "$repo\LICENSE" -Destination "$stage\LICENSE.txt"
$metadataDir=Join-Path $env:WINDIR 'System32\WinMetadata'
$opts=@('/nologo','/target:winexe','/platform:x64','/codepage:65001','/optimize+','/warnaserror+',
    '/reference:System.Drawing.dll','/reference:System.Windows.Forms.dll','/reference:System.Management.dll',
    '/reference:System.Runtime.dll',"/reference:$metadataDir\Windows.Foundation.winmd",
    "/reference:$metadataDir\Windows.ApplicationModel.winmd",
    "/win32icon:$marketing\Hover.ico","/resource:$marketing\Hover.ico,Hover.ico")
$sources=@("$workDir\Identity.cs","$repo\Launcher.cs","$repo\LoginCompatibility.cs","$repo\BongoCat-Layout.cs",
    "$repo\packaging\SetupEngine.cs","$repo\packaging\SteamOptions.cs","$PSScriptRoot\StoreEngine.cs",
    "$PSScriptRoot\StoreStyle.cs","$PSScriptRoot\StoreArt.cs","$PSScriptRoot\StoreRipple.cs","$PSScriptRoot\StoreWindow.cs")
& $csc @opts '/define:MSIX' "/win32manifest:$workDir\Desktop.manifest" "/out:$stage\$app.exe" @sources
if ($LASTEXITCODE) {throw 'Desktop build failed.'}
# A startupTask activates a packaged EXE without custom arguments. Keep the UI and alias separate.
$desktop.assembly.assemblyIdentity.name='HoverLogin'
$desktop.Save("$workDir\Login.manifest")
& $csc @opts '/define:MSIX,LOGIN_ONLY' "/win32manifest:$workDir\Login.manifest" "/out:$stage\HoverLogin.exe" @sources
if ($LASTEXITCODE) {throw 'Sign-in launch build failed.'}
$pri="$sdk\makepri.exe"
$config="$workDir\pri.xml"
& $pri createconfig /cf $config /dq en-US /pv 10.0.0 /o | Out-Null
if ($LASTEXITCODE) {throw 'MakePRI configuration failed.'}
$cfg=[xml][IO.File]::ReadAllText($config)
$null=$cfg.resources.RemoveChild($cfg.resources.packaging)
$cfg.Save($config)
& $pri new /pr $stage /cf $config /mn "$stage\AppxManifest.xml" /of "$stage\resources.pri" /o | Out-Null
if ($LASTEXITCODE) {throw 'Resource indexing failed.'}
# Preserve MakeAppx validation. Never use /nv or mix the output with a package source tree.
$partial="$workDir\validated.msix"
& "$sdk\makeappx.exe" pack /d $stage /p $partial /h SHA256 /o /v | Out-File "$workDir\pack.log"
if ($LASTEXITCODE) {Get-Content "$workDir\pack.log" -Tail 30; throw 'MakeAppx pack failed.'}
$verify="$workDir\unpacked"
& "$sdk\makeappx.exe" unpack /p $partial /d $verify /o | Out-File "$workDir\unpack.log"
if ($LASTEXITCODE) {throw 'MakeAppx unpack failed.'}
foreach ($file in (Get-ChildItem $stage -Recurse -File)) {
    $rel=$file.FullName.Substring($stage.Length+1)
    if ($rel -notmatch '^(AppxManifest\.xml|resources\.pri|LICENSE\.txt|HoverTransparencyHelper\.exe|HoverLogin\.exe|Assets\\[A-Za-z0-9.-]+\.png)$') {
        throw "Unexpected file $rel."
    }
    if ($rel -eq 'AppxManifest.xml') {continue}
    if ((Get-FileHash -LiteralPath $file.FullName).Hash -cne (Get-FileHash -LiteralPath "$verify\$rel").Hash) {
        throw "Unpack mismatch for $rel."
    }
}
$test=([xml][IO.File]::ReadAllText("$verify\AppxManifest.xml")).Package
$alias=$test.SelectSingleNode(".//*[local-name()='ExecutionAlias']")
$tasks=$test.SelectNodes(".//*[local-name()='Extension' and @Category='windows.startupTask']")
$login=$test.SelectSingleNode(".//*[local-name()='StartupTask']")
if ($test.Identity.Name -cne $pkg.Identity.Name -or $test.Identity.Publisher -cne $pkg.Identity.Publisher -or
    $test.Identity.Version -cne $Version -or $test.Properties.DisplayName -cne $pkg.Properties.DisplayName -or
    $test.Properties.PublisherDisplayName -cne $pkg.Properties.PublisherDisplayName -or
    $alias.Alias -cne "$app.exe" -or $tasks.Count -ne 1 -or $tasks[0].Executable -cne 'HoverLogin.exe' -or
    $tasks[0].EntryPoint -cne 'Windows.FullTrustApplication' -or $login.TaskId -cne 'HoverLogin' -or
    $login.Enabled -cne 'false' -or $login.DisplayName -cne $pkg.Properties.DisplayName -or
    ![IO.File]::Exists("$verify\HoverLogin.exe")) {
    throw 'Packaged metadata mismatch.'
}
[IO.File]::Move($partial,$target)
$sha=(Get-FileHash -LiteralPath $target).Hash.ToLowerInvariant()
[IO.File]::WriteAllText("$target.sha256","$sha  " + [IO.Path]::GetFileName($target) + [Environment]::NewLine)
Write-Host "PASS $outType x64 $Version packaged, validated and extracted. SHA-256 $sha"
if (!$IdentityFile) { Write-Host 'Preview for isolated tests only. Do not upload to Partner Center.' }
