#requires -Version 5.1
# Runs exclusively inside a disposable GitHub-hosted Windows Server 2025 VM.
# No credentials, private keys, packages or test reports leave that VM.
$ErrorActionPreference = 'Stop'
$owner = 'stefanokratzdisteln-hash'
if ($env:GITHUB_ACTIONS -cne 'true' -or $env:MSIX_TEST_HOST -cne 'github-hosted' -or
    $env:RUNNER_OS -cne 'Windows' -or $env:RUNNER_ARCH -cne 'X64' -or
    $env:GITHUB_REPOSITORY -cne "$owner/BongoCat-Transparency-Issue" -or
    $env:GITHUB_REF -cne 'refs/heads/msix-store' -or $env:GITHUB_ACTOR -cne $owner -or
    $env:GITHUB_TRIGGERING_ACTOR -cne $owner -or $env:GITHUB_EVENT_NAME -notin 'push','workflow_dispatch' -or
    !$env:RUNNER_TEMP -or $PSVersionTable.PSEdition -ne 'Desktop') {
    throw 'This test is restricted to the owner and the hosted msix-store workflow.'
}
$os = Get-CimInstance Win32_OperatingSystem
if ($os.ProductType -ne 3 -or $os.Caption -notmatch 'Windows Server 2025' -or
    !([Security.Principal.WindowsPrincipal]::new([Security.Principal.WindowsIdentity]::GetCurrent())).IsInRole(
        [Security.Principal.WindowsBuiltInRole]::Administrator)) {
    throw 'Requires the disposable Windows Server 2025 administrator runner.'
}
Write-Host "OS $($os.Caption), session $([Diagnostics.Process]::GetCurrentProcess().SessionId), interactive $([Environment]::UserInteractive)"

$identity = 'HoverTransparencyHelper.Preview'
$publisher = 'CN=HoverTransparencyHelperPreview'
$aliasPath = Join-Path $env:LOCALAPPDATA 'Microsoft\WindowsApps\HoverTransparencyHelper.exe'
$trayAlias = Join-Path $env:LOCALAPPDATA 'Microsoft\WindowsApps\BongoCatTray.exe'
$homeDir = Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'BongoCatHover'
$marker = Join-Path $homeDir 'store-selftest.txt'
$hadHome = Test-Path -LiteralPath $homeDir
if ((Get-AppxPackage -Name $identity) -or (Test-Path -LiteralPath $aliasPath) -or
    (Test-Path -LiteralPath $trayAlias) -or (Get-Process -Name BongoCatTray -ErrorAction SilentlyContinue) -or
    (Test-Path -LiteralPath $marker)) { throw 'Expected a clean runner.' }

$temp = (Get-Item -LiteralPath $env:RUNNER_TEMP).FullName
$label = 'hover-msix-' + [guid]::NewGuid().ToString('N')
$work = (New-Item -ItemType Directory -Path (Join-Path $temp $label)).FullName
$cert = $null
$family = $null

function Assert-ExecutionAlias([string]$ExpectedFamily) {
    if ([IO.File]::Exists($marker)) { [IO.File]::Delete($marker) }
    $limit = [DateTime]::UtcNow.AddSeconds(30)
    while (![IO.File]::Exists($aliasPath) -and [DateTime]::UtcNow -lt $limit) {
        Start-Sleep -Milliseconds 500
    }
    if (![IO.File]::Exists($aliasPath)) { throw 'No app execution alias appeared after registration.' }
    $start = [Diagnostics.ProcessStartInfo]::new($aliasPath, '--self-test')
    $start.UseShellExecute = $false
    $process = [Diagnostics.Process]::Start($start)
    try {
        if (!$process.WaitForExit(30000)) {
            $process.Kill()
            throw 'Timed out waiting for the alias self-test.'
        }
        if ($process.ExitCode -ne 0) { throw "Alias self-test exit code $($process.ExitCode)." }
    } finally { $process.Dispose() }
    if (![IO.File]::Exists($marker) -or [IO.File]::ReadAllText($marker).Trim() -cne "PASS $ExpectedFamily") {
        throw 'The self-test did not report the installed package family.'
    }
    Write-Host "PASS execution alias launched $ExpectedFamily with package identity."
}

function Remove-Preview {
    $installed = @(Get-AppxPackage -Name $identity)
    foreach ($app in $installed) {
        if ($app.Publisher -cne $publisher) { throw 'Unexpected package publisher during cleanup.' }
        Remove-AppxPackage -Package $app.PackageFullName
    }
    $limit = [DateTime]::UtcNow.AddSeconds(20)
    while ([IO.File]::Exists($aliasPath) -and [DateTime]::UtcNow -lt $limit) {
        Start-Sleep -Milliseconds 500
    }
    if ((Get-AppxPackage -Name $identity) -or [IO.File]::Exists($aliasPath) -or
        [IO.File]::Exists($trayAlias) -or (Get-Process -Name BongoCatTray -ErrorAction SilentlyContinue)) {
        throw 'Package, alias or tray process remained after removal.'
    }
}

try {
    $id = 'microsoft.windows.sdk.buildtools'
    $sdk = '10.0.26100.9457'
    $nupkg = Join-Path $work 'buildtools.nupkg'
    $ProgressPreference = 'SilentlyContinue'
    Invoke-WebRequest -UseBasicParsing -TimeoutSec 180 -OutFile $nupkg -Uri "https://api.nuget.org/v3-flatcontainer/$id/$sdk/$id.$sdk.nupkg"
    if ((Get-FileHash -Algorithm SHA256 -LiteralPath $nupkg).Hash -cne
        '4C2E0D85F3490E7F7C065C35B4C47FE913B1BC9627E9711AE349B2CDC7EDC791') {
        throw 'Windows SDK package digest mismatch.'
    }
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [IO.Compression.ZipFile]::ExtractToDirectory($nupkg,$work)
    $tools = Join-Path $work 'bin\10.0.26100.0\x64'
    foreach ($exe in 'makeappx.exe','makepri.exe','signtool.exe') {
        $sig = Get-AuthenticodeSignature -LiteralPath (Join-Path $tools $exe)
        if ($sig.Status -ne 'Valid' -or $sig.SignerCertificate.GetNameInfo('SimpleName',$false) -cne 'Microsoft Corporation') {
            throw "Untrusted Windows SDK tool $exe."
        }
    }

    # Pin the original v2.3 release for the upgrade test.
    $baseline = '2e7997f29c5190129b387ab882bf95c6249e0430'
    $oldSource = Join-Path $work 'previous'
    $oldArchive = Join-Path $work 'previous.zip'
    & git -C (Split-Path -Parent $PSScriptRoot) archive --format=zip "--output=$oldArchive" $baseline
    if ($LASTEXITCODE) { throw 'The previous Store release is missing from the checkout.' }
    [IO.Compression.ZipFile]::ExtractToDirectory($oldArchive,$oldSource)
    $versions = '2.3.0.0','2.4.0.0'
    $packages = @{}
    $trayHash = $null
    foreach ($version in $versions) {
        $output = (New-Item -ItemType Directory -Path (Join-Path $work $version)).FullName
        $buildScript = if ($version -ceq $versions[0]) { "$oldSource\msix\Build.ps1" } else { "$PSScriptRoot\Build.ps1" }
        & $buildScript -ToolsDir $tools -OutputDir $output -Version $version
        $files = @(Get-ChildItem -LiteralPath $output -File -Filter '*.msix')
        if ($files.Count -ne 1) { throw "Expected exactly one preview package for $version." }
        $packages[$version] = $files[0].FullName
        $archive = [IO.Compression.ZipFile]::OpenRead($packages[$version])
        try {
            if ($archive.GetEntry('AppxSignature.p7x')) { throw 'Expected an unsigned preview.' }
            $reader = [IO.StreamReader]::new($archive.GetEntry('AppxManifest.xml').Open())
            try { [xml]$manifest = $reader.ReadToEnd() } finally { $reader.Dispose() }
            $meta = $manifest.Package.Identity
            if ($meta.Name -cne $identity -or $meta.Publisher -cne $publisher -or
                $meta.Version -cne $version -or $meta.ProcessorArchitecture -cne 'x64') {
                throw 'Refusing to install a package that is not the expected preview.'
            }
            $tasks = $manifest.SelectNodes("//*[local-name()='Extension' and @Category='windows.startupTask']")
            $trayEntry = $archive.GetEntry('BongoCatTray.exe')
            if ([bool]$trayEntry -ne ($version -ceq $versions[1]) -or
                $manifest.SelectNodes("//*[local-name()='Application']").Count -ne 1 -or
                $manifest.SelectNodes("//*[local-name()='ExecutionAlias']").Count -ne 1 -or
                $manifest.SelectNodes("//*[local-name()='StartupTask']").Count -ne 1 -or
                $manifest.OuterXml -match 'BongoCatTray\.exe') {
                throw "Unexpected tray packaging or activation entry for $version."
            }
            if ($trayEntry) {
                $stream = $trayEntry.Open()
                try { $trayHash = (Get-FileHash -InputStream $stream -Algorithm SHA256).Hash }
                finally { $stream.Dispose() }
            }
            $loginExe = $archive.GetEntry('HoverLogin.exe')
            if (!$loginExe -or $tasks.Count -ne 1 -or $tasks[0].Executable -cne 'HoverLogin.exe' -or
                $tasks[0].EntryPoint -cne 'Windows.FullTrustApplication' -or
                $tasks[0].StartupTask.TaskId -cne 'HoverLogin' -or $tasks[0].StartupTask.Enabled -cne 'false') {
                throw "Expected one opt-in Windows sign-in task in $version."
            }
        } finally { $archive.Dispose() }
    }

    # Release the unpacked executable before cleanup by rendering in a separate process.
    & "$PSHOME\powershell.exe" -NoProfile -NonInteractive -STA -File "$PSScriptRoot\Test-Window.ps1" -BuildFolder (Join-Path $work $versions[1])
    if ($LASTEXITCODE) { throw 'Offline window tests failed on the new package.' }

    # Private key never exported. Trust only the public leaf on this short-lived VM.
    $options = @{
        Type = 'Custom'
        Subject = $publisher
        KeyUsage = 'DigitalSignature'
        KeyExportPolicy = 'NonExportable'
        CertStoreLocation = 'Cert:\CurrentUser\My'
        TextExtension = @('2.5.29.37={text}1.3.6.1.5.5.7.3.3','2.5.29.19={text}')
        NotAfter = (Get-Date).AddDays(1)
    }
    $cert = New-SelfSignedCertificate @options
    $thumb = $cert.Thumbprint
    $public = Join-Path $work 'preview.cer'
    $null = Export-Certificate -Cert $cert -FilePath $public
    $null = Import-Certificate -FilePath $public -CertStoreLocation 'Cert:\LocalMachine\TrustedPeople'
    foreach ($version in $versions) {
        $package = $packages[$version]
        & "$tools\signtool.exe" sign /fd SHA256 /s My /sha1 $thumb $package
        if ($LASTEXITCODE) { throw "Unable to sign disposable fixture $version." }
        # Windows deployment checks the package signature, contents and publisher.
        Add-AppxPackage -Path $package
        $apps = @(Get-AppxPackage -Name $identity)
        if ($apps.Count -ne 1 -or $apps[0].Version.ToString() -cne $version -or
            $apps[0].Publisher -cne $publisher -or $apps[0].Status.ToString() -ne 'Ok' -or
            !$apps[0].PackageFamilyName -or ($family -and $family -cne $apps[0].PackageFamilyName)) {
            throw "Unexpected identity, version or status after deploying $version."
        }
        $family = $apps[0].PackageFamilyName
        $loginInstalled = [IO.File]::Exists((Join-Path $apps[0].InstallLocation 'HoverLogin.exe'))
        if (!$loginInstalled) { throw "Missing installed sign-in executable for $version." }
        $trayPath = Join-Path $apps[0].InstallLocation 'BongoCatTray.exe'
        if ([IO.File]::Exists($trayPath) -ne ($version -ceq $versions[1]) -or [IO.File]::Exists($trayAlias)) {
            throw "Unexpected installed tray or alias for $version."
        }
        if ($version -ceq $versions[1] -and (Get-FileHash -LiteralPath $trayPath -Algorithm SHA256).Hash -cne $trayHash) {
            throw 'Installed tray does not match the packaged executable.'
        }
        Write-Host "PASS deployed $version as $family."
        Assert-ExecutionAlias $family
        if (Get-Process -Name BongoCatTray -ErrorAction SilentlyContinue) { throw 'Self-test left a running tray.' }
    }
    & "$PSScriptRoot\Test-SteamLaunch.ps1" -Workspace $work -AliasPath $aliasPath
    Remove-Preview
    Write-Host 'PASS removed the package and its execution alias. No tray process remains.'
    & "$PSScriptRoot\Test-StoreKit.ps1" -PackagePath $package -ReportDir (Join-Path $work 'WACK')
} finally {
    try {
        if ($cert) { Remove-Preview }
    } finally {
        try {
            if ($cert) {
                $leaf = "Cert:\LocalMachine\TrustedPeople\$thumb"
                try {
                    if (Test-Path -LiteralPath $leaf) { Remove-Item -LiteralPath $leaf -Force }
                } finally {
                    Remove-Item -LiteralPath "Cert:\CurrentUser\My\$thumb" -DeleteKey -Force
                }
            }
        } finally {
            if ([IO.File]::Exists($marker)) { [IO.File]::Delete($marker) }
            if (!$hadHome -and [IO.Directory]::Exists($homeDir) -and ![IO.Directory]::GetFileSystemEntries($homeDir).Length) {
                [IO.Directory]::Delete($homeDir,$false)
            }
            $actual = Get-Item -LiteralPath $work
            if ($actual.FullName -eq (Join-Path $temp $label) -and $label -match '^hover-msix-[a-f0-9]{32}$' -and
                !($actual.Attributes -band [IO.FileAttributes]::ReparsePoint) -and
                !(Get-ChildItem -LiteralPath $work -Recurse -Force -Attributes ReparsePoint)) {
                Remove-Item -LiteralPath $actual.FullName -Force -Recurse
            }
        }
    }
}
