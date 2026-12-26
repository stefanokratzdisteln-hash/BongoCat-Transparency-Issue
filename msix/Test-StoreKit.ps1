#requires -Version 5.1
# Optional Windows App Certification Kit checks on the disposable deployment VM.
# A deployment test pass is independent of the WACK result and Store certification.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$PackagePath,
    [Parameter(Mandatory)][string]$ReportDir
)
$ErrorActionPreference = 'Stop'

function Invoke-AppCert([string]$Stage, [string]$Arguments, [int]$Seconds) {
    $options = @{
        FilePath = $appcert
        ArgumentList = $Arguments
        WorkingDirectory = Split-Path -Parent $appcert
        RedirectStandardOutput = Join-Path $folder "$Stage.out.log"
        RedirectStandardError = Join-Path $folder "$Stage.err.log"
        WindowStyle = 'Hidden'
        PassThru = $true
    }
    $process = Start-Process @options
    try {
        $null = $process.Handle
        if (!$process.WaitForExit($Seconds * 1000)) {
            if (!$process.HasExited) {
                # Restrict termination to the exact process tree this job started.
                $stop = Start-Process -FilePath "$env:SystemRoot\System32\taskkill.exe" -WindowStyle Hidden -PassThru -ArgumentList "/PID $($process.Id) /T /F"
                try { $null = $stop.WaitForExit(5000) } finally { $stop.Dispose() }
                if (!$process.HasExited) { $process.Kill() }
            }
            throw "appcert $Stage timed out after $Seconds seconds."
        }
        Write-Host "WACK $Stage exit code $($process.ExitCode)."
        return $process.ExitCode
    } finally { $process.Dispose() }
}

$folder = $null
try {
    if ($env:GITHUB_ACTIONS -cne 'true' -or $env:MSIX_TEST_HOST -cne 'github-hosted' -or
        $env:GITHUB_REPOSITORY -cne 'stefanokratzdisteln-hash/BongoCat-Transparency-Issue' -or
        $env:GITHUB_REF -cne 'refs/heads/msix-store' -or !$env:RUNNER_TEMP -or
        $env:RUNNER_OS -cne 'Windows' -or (Get-CimInstance Win32_OperatingSystem).Caption -notmatch 'Windows Server 2025') {
        throw 'Restricted to the disposable Windows Server 2025 deployment runner.'
    }
    $temp = (Get-Item -LiteralPath $env:RUNNER_TEMP).FullName.TrimEnd('\') + '\'
    $path = [IO.Path]::GetFullPath($ReportDir)
    if (!$path.StartsWith($temp,[StringComparison]::OrdinalIgnoreCase) -or $path -eq $temp) {
        throw 'The report directory must be under RUNNER_TEMP.'
    }
    $folder = [IO.Directory]::CreateDirectory($path).FullName
    $report = Join-Path $folder 'Certification.xml'
    if (Test-Path -LiteralPath $report) { throw 'A fresh certification report directory is required.' }
    $PackagePath=(Get-Item -LiteralPath $PackagePath).FullName
    if (!$PackagePath.StartsWith($temp,[StringComparison]::OrdinalIgnoreCase) -or
        [IO.Path]::GetFileName($PackagePath) -cne 'HoverTransparencyHelper-Preview-2.0.1.0-x64.msix') {
        throw 'Expected the preview package created by this test.'
    }

    $roots = @(
        [Microsoft.Win32.Registry]::GetValue('HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows Kits\Installed Roots','KitsRoot10',$null)
        [Microsoft.Win32.Registry]::GetValue('HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Microsoft\Windows Kits\Installed Roots','KitsRoot10',$null)
        "$env:ProgramFiles\Windows Kits\10"
        "${env:ProgramFiles(x86)}\Windows Kits\10"
    )
    $appcert = $null
    foreach ($root in $roots) {
        if (!$root) { continue }
        $candidate = Join-Path $root 'App Certification Kit\appcert.exe'
        if ([IO.File]::Exists($candidate)) { $appcert = $candidate; break }
    }
    if (!$appcert) {
        throw 'appcert.exe is absent. No SDK was installed. Run the Windows App Certification Kit from the Windows SDK on a supported Windows desktop before submission.'
    }
    $sig = Get-AuthenticodeSignature -LiteralPath $appcert
    if ($sig.Status -ne 'Valid' -or $sig.SignerCertificate.GetNameInfo('SimpleName',$false) -notlike 'Microsoft*') {
        throw 'Cannot verify the preinstalled Microsoft appcert.exe.'
    }
    Write-Host "WACK using $appcert on the signed test package."
    if ((Invoke-AppCert 'reset' 'reset' 30) -ne 0) { throw 'appcert reset failed.' }
    $command = 'test -appxpackagepath "{0}" -reportoutputpath "{1}"' -f $PackagePath,$report
    $exit = Invoke-AppCert 'test' $command 300
    if (![IO.File]::Exists($report)) { throw "No XML report was generated (exit $exit)." }
    $xml = [xml]::new()
    $xml.XmlResolver = $null
    $xml.Load($report)
    $result = $xml.DocumentElement.GetAttribute('OVERALL_RESULT')
    # Only the dedicated hosted VM has run the probe. No user data is present.
    if ($result -ne 'PASS') {
        $nodes = @($xml.SelectNodes("//*") | Where-Object {
            @($_.Attributes | Where-Object { $_.Value -match '^(?:fail|failed|failure|error)$' }).Count -gt 0
        })
        foreach ($node in ($nodes | Where-Object { $_.LocalName -ne 'REPORT' } | Select-Object -First 10)) {
            $line = ($node.OuterXml -replace '\s+',' ')
            Write-Host $line.Substring(0,[Math]::Min(3600,$line.Length))
        }
        $info = ($xml.DocumentElement.InnerText -replace '\s+',' ')
        Write-Host $info.Substring(0,[Math]::Min(3000,$info.Length))
        if ($nodes.Count -lt 2) {
            $head = ($xml.DocumentElement.OuterXml -replace '\s+',' ')
            Write-Host $head.Substring(0,[Math]::Min(3400,$head.Length))
        }
        Get-Content -LiteralPath "$folder\test.out.log","$folder\test.err.log" -ErrorAction SilentlyContinue |
            Select-Object -Last 16 | ForEach-Object { Write-Host $_ }
    }
    $issues = @($xml.SelectNodes("//TEST[RESULT='FAIL' or @RESULT='FAIL']"))
    Write-Host "WACK OVERALL_RESULT=$result, failed checks=$($issues.Count)."
    foreach ($issue in ($issues | Select-Object -First 10)) {
        $name = ($issue.GetAttribute('NAME') -replace '[\r\n]+',' ').Trim()
        Write-Warning "WACK $name (optional=$($issue.GetAttribute('OPTIONAL'))) $($issue.SelectSingleNode('.//MESSAGE/@TEXT').Value)"
    }
    if ($exit -ne 0 -or $result -notin 'Pass','Passed' -or $issues.Count) {
        throw "No clean WACK pass. Review Certification.xml and rerun on a supported Windows desktop."
    }
    Write-Host 'PASS Windows App Certification Kit on the preview. Store certification is still required.'
} catch {
    $detail = 'WACK unconfirmed. ' + $_.Exception.Message
    Write-Warning $detail
    if ($folder) { Set-Content -LiteralPath (Join-Path $folder 'wack-warning.txt') -Value $detail -Encoding UTF8 -ErrorAction SilentlyContinue }
}
