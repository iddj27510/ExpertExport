#requires -Version 7.0
[CmdletBinding()]
param(
    [string]$MetadataPath = '',
    [string]$Repo = 'D:\projects\Autodesk\Add-in\ExpertExport',
    [string]$EvidenceRoot = ''
)

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
$script:failed = $false
$script:uninstalled = $false

function Add-Line([string]$Text) { $report.Add($Text) }
function Assert-Check([bool]$Condition, [string]$Name, [string]$Detail = '') {
    if ($Condition) {
        Add-Line "PASS: $Name $Detail"
    }
    else {
        $script:failed = $true
        Add-Line "FAIL: $Name $Detail"
    }
}

function Open-TestRegistryBase {
    return [Microsoft.Win32.RegistryKey]::OpenBaseKey(
        [Microsoft.Win32.RegistryHive]::LocalMachine,
        [Microsoft.Win32.RegistryView]::Registry64)
}
function Test-TestRegistryKey {
    $base = Open-TestRegistryBase
    try { return ($null -ne $base.OpenSubKey($metadata.registryKey, $false)) }
    finally { $base.Dispose() }
}
function Remove-TestRegistryKey {
    $base = Open-TestRegistryBase
    try {
        if ($null -ne $base.OpenSubKey($metadata.registryKey, $false)) {
            $base.DeleteSubKeyTree($metadata.registryKey, $true)
        }
    }
    finally { $base.Dispose() }
}
function Invoke-Msi {
    param(
        [Parameter(Mandatory = $true)][string[]]$Arguments,
        [Parameter(Mandatory = $true)][string]$LogPath,
        [int]$TimeoutSeconds = 300
    )

    $startInfo = [System.Diagnostics.ProcessStartInfo]::new()
    $startInfo.FileName = Join-Path $env:WINDIR 'System32\msiexec.exe'
    foreach ($argument in $Arguments) { $startInfo.ArgumentList.Add($argument) }
    $startInfo.UseShellExecute = $false
    $startInfo.CreateNoWindow = $true
    $startInfo.RedirectStandardOutput = $true
    $startInfo.RedirectStandardError = $true

    $process = [System.Diagnostics.Process]::new()
    $process.StartInfo = $startInfo
    if (-not $process.Start()) { throw 'msiexec.exe could not be started.' }
    $stdoutTask = $process.StandardOutput.ReadToEndAsync()
    $stderrTask = $process.StandardError.ReadToEndAsync()
    if (-not $process.WaitForExit($TimeoutSeconds * 1000)) {
        $process.Kill($true)
        throw "msiexec timed out after $TimeoutSeconds seconds."
    }
    $stdout = $stdoutTask.GetAwaiter().GetResult()
    $stderr = $stderrTask.GetAwaiter().GetResult()
    $output = ($stdout + [Environment]::NewLine + $stderr).Trim()
    [IO.File]::WriteAllText($LogPath, $output, [Text.UTF8Encoding]::new($false))
    return [pscustomobject]@{ ExitCode = $process.ExitCode; Output = $output; LogPath = $LogPath }
}

function Get-ExpectedMainHash([int]$Year) {
    $tfm = switch ($Year) {
        { $_ -in @(2022, 2023, 2024) } { 'net48' }
        { $_ -in @(2025, 2026) } { 'net8.0-windows' }
        2027 { 'net10.0-windows' }
        default { throw "Unsupported Inventor year: $Year" }
    }
    $path = Join-Path $Repo "artifacts\publish\$tfm\InventorExport.MainAddIn.dll"
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Expected publish DLL not found: $path" }
    return (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash
}

function Test-PayloadState([string]$Phase) {
    $all = $true
    foreach ($year in 2022..2027) {
        $folder = Join-Path $metadata.installRoot "Autodesk\ApplicationPlugins\ExpertExport-$year"
        $marker = Join-Path $folder 'ExpertExport.version'
        $dll = Join-Path $folder 'InventorExport.MainAddIn.dll'
        $folderOk = Test-Path -LiteralPath $folder -PathType Container
        $markerOk = $folderOk -and (Test-Path -LiteralPath $marker -PathType Leaf) -and ((Get-Content -LiteralPath $marker -Raw).Trim() -eq $metadata.version)
        $dllOk = Test-Path -LiteralPath $dll -PathType Leaf
        $hashOk = $false
        if ($dllOk) {
            $actual = (Get-FileHash -LiteralPath $dll -Algorithm SHA256).Hash
            $hashOk = $actual -eq (Get-ExpectedMainHash $year)
        }
        $ok = $folderOk -and $markerOk -and $dllOk -and $hashOk
        if (-not $ok) { $all = $false }
        Assert-Check $ok "${Phase}_PAYLOAD_$year" "folder=$folderOk marker=$markerOk dll=$dllOk hash=$hashOk"
    }
    return $all
}

function Test-RegistryState([string]$Phase, [bool]$Expected) {
    $base = Open-TestRegistryBase
    $key = $null
    $exists = $false
    $ok = $false
    try {
        $key = $base.OpenSubKey($metadata.registryKey, $false)
        $exists = $null -ne $key
        $ok = $exists -eq $Expected
        if ($exists -and $Expected) {
            foreach ($year in 2022..2027) {
                if ($key.GetValue("Inventor$year", $null) -ne 1) { $ok = $false }
            }
        }
    }
    finally {
        if ($null -ne $key) { $key.Dispose() }
        $base.Dispose()
    }
    Assert-Check $ok "${Phase}_REGISTRY" "exists=$exists expected=$Expected view=Registry64"
    return $ok
}

function Test-ProductRegistration([bool]$Expected) {
    $roots = @(
        'HKLM:\Software\Microsoft\Windows\CurrentVersion\Uninstall',
        'HKLM:\Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall',
        'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall'
    )
    $found = $false
    foreach ($root in $roots) {
        if (-not (Test-Path -LiteralPath $root)) { continue }
        $matches = @(Get-ChildItem -LiteralPath $root -ErrorAction SilentlyContinue | Where-Object { $_.PSChildName -eq $metadata.productCode })
        if ($matches.Count -gt 0) { $found = $true }
    }
    Assert-Check ($found -eq $Expected) "PRODUCT_REGISTRATION" "found=$found expected=$Expected"
    return $found -eq $Expected
}

try {
    Add-Line 'EXPERT EXPORT - MSI LIFECYCLE TEST'
    Add-Line "Timestamp: $((Get-Date).ToString('o'))"

    $isAdmin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
    if (-not $isAdmin) { throw 'MSI lifecycle test requires an elevated Administrator session.' }

    if ([string]::IsNullOrWhiteSpace($MetadataPath)) {
        $MetadataPath = Get-ChildItem -LiteralPath (Join-Path $Repo 'artifacts\msi-test') -Recurse -File -Filter 'metadata.json' |
            Sort-Object LastWriteTimeUtc -Descending | Select-Object -First 1 -ExpandProperty FullName
    }
    if ([string]::IsNullOrWhiteSpace($MetadataPath) -or -not (Test-Path -LiteralPath $MetadataPath -PathType Leaf)) {
        throw 'MSI test metadata was not found. Run build_msi.ps1 -TestMode first.'
    }

    $metadata = Get-Content -LiteralPath $MetadataPath -Raw | ConvertFrom-Json
    if ([string]::IsNullOrWhiteSpace($metadata.productCode)) { throw 'metadata.productCode is missing.' }
    if (-not $metadata.installRoot.StartsWith((Join-Path $env:ProgramData 'ExpertExport-MsiTest-'))) { throw 'Refusing a non-isolated install root.' }
    if (-not $metadata.registryKey.StartsWith('Software\ExpertExport\MSI-Test\')) { throw 'Refusing a non-isolated registry key.' }
    if (-not (Test-Path -LiteralPath $metadata.msiPath -PathType Leaf)) { throw "Test MSI not found: $($metadata.msiPath)" }
    $msiHash = (Get-FileHash -LiteralPath $metadata.msiPath -Algorithm SHA256).Hash
    Assert-Check ($msiHash -eq $metadata.sha256) 'MSI_HASH_MATCH' $msiHash
    $signature = Get-AuthenticodeSignature -FilePath $metadata.msiPath
    Assert-Check ($null -ne $signature.SignerCertificate) 'MSI_SIGNER_PRESENT' $signature.SignerCertificate.Subject
    Assert-Check ($signature.SignerCertificate.Subject -eq 'CN=Expert Export Development (Self-Signed)') 'MSI_DEV_CERTIFICATE' $signature.SignerCertificate.Thumbprint

    $productionDll = Join-Path $env:ProgramData 'Autodesk\ApplicationPlugins\ExpertExport-2027\InventorExport.MainAddIn.dll'
    $productionHashBefore = if (Test-Path -LiteralPath $productionDll -PathType Leaf) { (Get-FileHash -LiteralPath $productionDll -Algorithm SHA256).Hash } else { 'ABSENT' }

    if ([string]::IsNullOrWhiteSpace($EvidenceRoot)) {
        $EvidenceRoot = Join-Path 'D:\www' ("ExpertExport-MsiLifecycle-$($metadata.version)-" + (Get-Date -Format 'yyyyMMdd_HHmmss'))
    }
    [System.IO.Directory]::CreateDirectory($EvidenceRoot) | Out-Null
    $repoEvidenceRoot = Join-Path $Repo ("artifacts\msi-test\$($metadata.testId)\lifecycle-" + (Get-Date -Format 'yyyyMMdd_HHmmss'))
    Add-Line "REPO_EVIDENCE_ROOT=$repoEvidenceRoot"
    Add-Line "EVIDENCE_ROOT=$EvidenceRoot"
    Add-Line "METADATA=$MetadataPath"
    Add-Line "MSI=$($metadata.msiPath)"
    Add-Line "PRODUCT_CODE=$($metadata.productCode)"
    Add-Line "UPGRADE_CODE=$($metadata.upgradeCode)"
    Add-Line "INSTALL_ROOT=$($metadata.installRoot)"
    Add-Line "REGISTRY_KEY=HKLM\$($metadata.registryKey)"
    Add-Line "MSI_SHA256=$($metadata.sha256)"

    if (Test-Path -LiteralPath $metadata.installRoot) { throw "Isolated install root already exists: $($metadata.installRoot)" }
    if (Test-TestRegistryKey) { throw "Isolated registry key already exists: HKLM\$($metadata.registryKey) (Registry64)" }

    $install = Invoke-Msi -Arguments @('/i', $metadata.msiPath, '/qn', '/norestart', '/l*v', (Join-Path $EvidenceRoot '01-install.log')) -LogPath (Join-Path $EvidenceRoot '01-install-output.log')
    Add-Line "INSTALL_EXIT=$($install.ExitCode)"
    Assert-Check ($install.ExitCode -in @(0, 3010, 1641)) 'FRESH_INSTALL' "exit=$($install.ExitCode)"
    Assert-Check (Test-Path -LiteralPath $metadata.installRoot -PathType Container) 'INSTALL_ROOT_CREATED'
    [void](Test-PayloadState 'FRESH_INSTALL')
    [void](Test-RegistryState 'FRESH_INSTALL' $true)
    [void](Test-ProductRegistration $true)

    $repair = Invoke-Msi -Arguments @('/i', $metadata.productCode, '/qn', 'REINSTALL=ALL', 'REINSTALLMODE=vomus', '/norestart', '/l*v', (Join-Path $EvidenceRoot '02-repair.log')) -LogPath (Join-Path $EvidenceRoot '02-repair-output.log')
    Add-Line "REPAIR_EXIT=$($repair.ExitCode)"
    Assert-Check ($repair.ExitCode -in @(0, 3010, 1641)) 'REPAIR' "exit=$($repair.ExitCode)"
    [void](Test-PayloadState 'REPAIR')
    [void](Test-RegistryState 'REPAIR' $true)

    $reinstall = Invoke-Msi -Arguments @('/i', $metadata.msiPath, '/qn', '/norestart', '/l*v', (Join-Path $EvidenceRoot '03-reinstall.log')) -LogPath (Join-Path $EvidenceRoot '03-reinstall-output.log')
    Add-Line "REINSTALL_EXIT=$($reinstall.ExitCode)"
    Assert-Check ($reinstall.ExitCode -in @(0, 3010, 1641)) 'SAME_VERSION_REINSTALL' "exit=$($reinstall.ExitCode)"
    [void](Test-PayloadState 'REINSTALL')
    [void](Test-RegistryState 'REINSTALL' $true)

    $uninstall = Invoke-Msi -Arguments @('/x', $metadata.productCode, '/qn', '/norestart', '/l*v', (Join-Path $EvidenceRoot '04-uninstall.log')) -LogPath (Join-Path $EvidenceRoot '04-uninstall-output.log')
    Add-Line "UNINSTALL_EXIT=$($uninstall.ExitCode)"
    Assert-Check ($uninstall.ExitCode -in @(0, 3010, 1641)) 'UNINSTALL' "exit=$($uninstall.ExitCode)"
    $script:uninstalled = $true
    Assert-Check (-not (Test-Path -LiteralPath $metadata.installRoot)) 'UNINSTALL_DIRECTORY_CLEAN'
    [void](Test-RegistryState 'UNINSTALL' $false)
    [void](Test-ProductRegistration $false)

    $residuals = @(Get-ChildItem -Path (Join-Path $env:ProgramData 'ExpertExport-MsiTest-*') -ErrorAction SilentlyContinue | Where-Object { $_.Name -eq "ExpertExport-MsiTest-$($metadata.testId)" })
    Assert-Check ($residuals.Count -eq 0) 'NO_TEST_ROOT_RESIDUALS'
    $productionHashAfter = if (Test-Path -LiteralPath $productionDll -PathType Leaf) { (Get-FileHash -LiteralPath $productionDll -Algorithm SHA256).Hash } else { 'ABSENT' }
    Assert-Check ($productionHashAfter -eq $productionHashBefore) 'PRODUCTION_DEPLOYMENT_UNCHANGED' "before=$productionHashBefore after=$productionHashAfter"
}
catch {
    $script:failed = $true
    Add-Line "ERROR=$($_.Exception.Message)"
}
finally {
    if ($null -ne $metadata) {
        if (-not $script:uninstalled -and -not [string]::IsNullOrWhiteSpace($metadata.productCode)) {
            try {
                $cleanupLog = if ($EvidenceRoot) { Join-Path $EvidenceRoot '99-cleanup-uninstall.log' } else { Join-Path $env:TEMP 'ExpertExport-Msi-Cleanup.log' }
                [void](Invoke-Msi -Arguments @('/x', $metadata.productCode, '/qn', '/norestart', '/l*v', $cleanupLog) -LogPath ($cleanupLog + '.output.txt') -TimeoutSeconds 180)
            }
            catch { Add-Line "CLEANUP_UNINSTALL_ERROR=$($_.Exception.Message)" }
        }
        if (Test-Path -LiteralPath $metadata.installRoot) {
            try { Remove-Item -LiteralPath $metadata.installRoot -Recurse -Force } catch { Add-Line "CLEANUP_ERROR=$($_.Exception.Message)" }
        }
        try { Remove-TestRegistryKey } catch { Add-Line "REGISTRY_CLEANUP_ERROR=$($_.Exception.Message)" }
    }
}

$summary = [ordered]@{
    timestampUtc = (Get-Date).ToUniversalTime().ToString('o')
    version = if ($null -ne $metadata) { $metadata.version } else { $null }
    result = if ($script:failed) { 'FAIL' } else { 'PASS' }
    evidenceRoot = $EvidenceRoot
    repoEvidenceRoot = $repoEvidenceRoot
    metadataPath = $MetadataPath
    checks = @($report | Where-Object { $_ -match '^(PASS|FAIL):' })
}
if ($EvidenceRoot) {
    [IO.File]::WriteAllText((Join-Path $EvidenceRoot 'Summary.json'), ($summary | ConvertTo-Json -Depth 5), [Text.UTF8Encoding]::new($false))
}
Add-Line "RESULT=$($summary.result)"
if ($EvidenceRoot) { Add-Line "SUMMARY=$(Join-Path $EvidenceRoot 'Summary.json')" }

$text = $report -join [Environment]::NewLine
if ($EvidenceRoot) {
    [IO.File]::WriteAllText((Join-Path $EvidenceRoot 'Lifecycle.log'), $text, [Text.UTF8Encoding]::new($false))
}

if ($EvidenceRoot -and $repoEvidenceRoot) {
    try {
        [IO.Directory]::CreateDirectory($repoEvidenceRoot) | Out-Null
        Get-ChildItem -LiteralPath $EvidenceRoot -File | Copy-Item -Destination $repoEvidenceRoot -Force
        $sourceSummary = Join-Path $EvidenceRoot 'Summary.json'
        $targetSummary = Join-Path $repoEvidenceRoot 'Summary.json'
        $copyOk = (Test-Path -LiteralPath $targetSummary -PathType Leaf) -and
            ((Get-FileHash -LiteralPath $sourceSummary -Algorithm SHA256).Hash -eq (Get-FileHash -LiteralPath $targetSummary -Algorithm SHA256).Hash)
        Assert-Check $copyOk 'REPO_EVIDENCE_COPY' $repoEvidenceRoot
    }
    catch {
        Assert-Check $false 'REPO_EVIDENCE_COPY' $_.Exception.Message
    }
}

$summary['result'] = if ($script:failed) { 'FAIL' } else { 'PASS' }
$summary['checks'] = @($report | Where-Object { $_ -match '^(PASS|FAIL):' })
if ($EvidenceRoot) {
    [IO.File]::WriteAllText((Join-Path $EvidenceRoot 'Summary.json'), ($summary | ConvertTo-Json -Depth 5), [Text.UTF8Encoding]::new($false))
}
$text = $report -join [Environment]::NewLine
if ($EvidenceRoot) {
    [IO.File]::WriteAllText((Join-Path $EvidenceRoot 'Lifecycle.log'), $text, [Text.UTF8Encoding]::new($false))
}
if ($EvidenceRoot -and $repoEvidenceRoot -and (Test-Path -LiteralPath $repoEvidenceRoot)) {
    Get-ChildItem -LiteralPath $EvidenceRoot -File | Copy-Item -Destination $repoEvidenceRoot -Force
}
$text | Set-Clipboard
Write-Host $text
if ($script:failed) { throw "MSI lifecycle test failed. Evidence: $EvidenceRoot; Repository evidence: $repoEvidenceRoot" }
