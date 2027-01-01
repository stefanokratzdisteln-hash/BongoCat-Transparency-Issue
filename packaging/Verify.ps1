#requires -Version 5.1
# Run with Windows PowerShell. Only the unsigned build tests may pass -Unsigned.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Launcher,
    [ValidateNotNullOrEmpty()][string]$Setup,
    [switch]$Unsigned,
    [ref]$TrayPayload
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
if ($PSVersionTable.PSEdition -ne 'Desktop') {
    throw 'Run Verify.ps1 with powershell.exe (Windows PowerShell 5.1).'
}

function Assert-ReleaseFile([string]$Path, [string]$Name) {
    $item = Get-Item -LiteralPath $Path
    if ($item -isnot [IO.FileInfo] -or $item.Name -cne $Name) {
        throw "Expected a file named $Name."
    }
    $info = [Diagnostics.FileVersionInfo]::GetVersionInfo($item.FullName)
    if ($info.ProductName -cne 'Bongo Cat Hover' -or
        $info.ProductVersion -cne '2.4.0.0' -or $info.FileVersion -cne '2.4.0.0') {
        throw "Unexpected product or version in $Name."
    }

    # Windows verifies the file digest, certificate chain and Authenticode trust.
    $sig = Get-AuthenticodeSignature -LiteralPath $item.FullName
    if ($Unsigned) {
        if ($sig.Status -ne 'NotSigned') { throw "Expected an unsigned build of $Name." }
        return $item.FullName
    }
    if ($sig.Status -ne 'Valid' -or $sig.SignatureType -ne 'Authenticode') {
        throw "A valid embedded Authenticode signature is required for $Name. Status $($sig.Status)."
    }
    $signer = $sig.SignerCertificate
    if ($signer.GetNameInfo('SimpleName', $false) -cne 'SignPath Foundation') {
        throw "Unexpected publisher for $Name."
    }
    $codeSigning = '1.3.6.1.5.5.7.3.3'
    if ($signer.Extensions['2.5.29.37'].EnhancedKeyUsages.Value -notcontains $codeSigning) {
        throw "Missing code signing EKU for $Name."
    }
    if (!$sig.TimeStamperCertificate -or
        $sig.TimeStamperCertificate.Extensions['2.5.29.37'].EnhancedKeyUsages.Value -notcontains '1.3.6.1.5.5.7.3.8') {
        throw "A trusted timestamp is required for $Name."
    }
    # This gate applies to fresh releases. Require a currently valid signing chain.
    $chain = [Security.Cryptography.X509Certificates.X509Chain]::new()
    try {
        $null = $chain.ChainPolicy.ApplicationPolicy.Add([Security.Cryptography.Oid]::new($codeSigning))
        $chain.ChainPolicy.RevocationMode = 'Online'
        $chain.ChainPolicy.RevocationFlag = 'ExcludeRoot'
        if (!$chain.Build($signer)) {
            throw "Untrusted signing chain for $Name. $($chain.ChainStatus.Status -join ', ')"
        }
    } finally { $chain.Dispose() }
    return $item.FullName
}

function Read-EmbeddedFile([Reflection.Assembly]$Assembly, [string]$Name) {
    $resource = $Assembly.GetManifestResourceInfo($Name)
    if (!$resource -or !$resource.ResourceLocation.HasFlag([Reflection.ResourceLocation]::Embedded) -or
        !$resource.ResourceLocation.HasFlag([Reflection.ResourceLocation]::ContainedInManifestFile)) {
        throw "Missing embedded resource $Name."
    }
    $source = $Assembly.GetManifestResourceStream($Name)
    $copy = [IO.MemoryStream]::new()
    try {
        $source.CopyTo($copy)
        return ,$copy.ToArray()
    } finally { $copy.Dispose(); $source.Dispose() }
}

# Reflection-only loading never executes the installer or any of its payloads.
$launcherName = 'BongoCatHover.exe'
$trayName = 'BongoCatTray.exe'
$launcherPath = Assert-ReleaseFile $Launcher $launcherName
$launcherBytes = [IO.File]::ReadAllBytes($launcherPath)
$launcherAssembly = [Reflection.Assembly]::ReflectionOnlyLoad($launcherBytes)
$tray = Read-EmbeddedFile $launcherAssembly $trayName
if ($tray.Length -lt 64 -or [BitConverter]::ToUInt16($tray,0) -ne 0x5a4d) {
    throw 'The embedded tray has no DOS header.'
}
$pe = [BitConverter]::ToInt32($tray,60)
if ($pe -lt 64 -or $pe -gt ($tray.Length - 94) -or
    [BitConverter]::ToUInt32($tray,$pe) -ne 0x4550 -or
    [BitConverter]::ToUInt16($tray,$pe+4) -ne 0x8664 -or
    [BitConverter]::ToUInt16($tray,$pe+24) -ne 0x20b -or
    [BitConverter]::ToUInt16($tray,$pe+92) -ne 2) {
    throw 'The embedded tray must be an x64 Windows GUI executable.'
}
if ($PSBoundParameters.ContainsKey('Setup')) {
    $setupPath = Assert-ReleaseFile $Setup 'BongoCat-Hover-v2.4-Setup-x64.exe'
    $setupAssembly = [Reflection.Assembly]::ReflectionOnlyLoad([IO.File]::ReadAllBytes($setupPath))
    if (![Linq.Enumerable]::SequenceEqual((Read-EmbeddedFile $setupAssembly $launcherName), $launcherBytes)) {
        throw 'The embedded launcher differs from the verified launcher.'
    }
    if (![Linq.Enumerable]::SequenceEqual((Read-EmbeddedFile $setupAssembly $trayName), $tray)) {
        throw 'The installer and launcher contain different tray programs.'
    }
    Write-Output 'Verified installer metadata, embedded launcher and identical tray payloads.'
}
if ($PSBoundParameters.ContainsKey('TrayPayload')) { $TrayPayload.Value = $tray }
if ($Unsigned) { Write-Output 'Unsigned build check passed. This file is ineligible for a signed release.' }
else { Write-Output 'Verified timestamped SignPath Foundation release signature(s).' }
