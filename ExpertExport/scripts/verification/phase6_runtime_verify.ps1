#requires -Version 5.1
#requires -PSEdition Core
[CmdletBinding()]
param(
    [string]$Repo = 'D:\Projects\Autodesk\Add-in\ExpertExport',
    [string]$OutputRoot = 'D:\www',
    [string]$PositiveFixture = 'D:\projects\Autodesk\- samples\Autodesk\inventor-sheet-metal-punchtool-new-ide-files\Metric\DimpleSimple_Metric.ipt',
    [string]$NegativeFixture = 'D:\projects\Autodesk\- samples\Autodesk\intr2024M03_data\Printer-Sheet-Metal\Motor Bracket_001.ipt',
    [string]$InventorExe = 'C:\Program Files\Autodesk\Inventor 2027\Bin\Inventor.exe',
    [string]$PluginRoot = 'C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2027',
    [string]$ExpectedMainAddInHash = '',
    [int]$TimeoutSeconds = 300
)

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
$failed = $false
$evidenceDir = $null
$clipboardOk = $false
$head = 'UNKNOWN'
$version = 'UNKNOWN'
$runtimeResult = 'PENDING'

function Add-Line([string]$Text) { $report.Add($Text) }
function Check([string]$Name, [bool]$Passed, [string]$Detail = '') {
    $status = if ($Passed) { 'PASS' } else { 'FAIL' }
    $script:failed = $script:failed -or (-not $Passed)
    $line = "$Name=$status"
    if ($Detail) { $line += " | $Detail" }
    Add-Line $line
    Write-Host $line
}
function Wait-Job([string]$Id, [int]$Timeout = 300) {
    $watch = [Diagnostics.Stopwatch]::StartNew()
    do {
        $job = Get-ExpertExportJob -Id $Id
        $process = Get-Process Inventor -ErrorAction SilentlyContinue | Select-Object -First 1
        $responding = if ($process) { [string]$process.Responding } else { 'NO_PROCESS' }
        Add-Line "JOB_POLL id=$Id status=$($job.status) error=$($job.lastError) inventor_responding=$responding elapsed=$([int]$watch.Elapsed.TotalSeconds)s"
        if ($job.status -in @('Pending', 'Processing', 'CancelRequested')) { Start-Sleep -Seconds 3 }
    } while ($job.status -in @('Pending', 'Processing', 'CancelRequested') -and $watch.Elapsed.TotalSeconds -lt $Timeout)
    return $job
}

try {
    $repo = (Resolve-Path -LiteralPath $Repo).ProviderPath
    $head = (& git -C $repo rev-parse HEAD).Trim()
    $stamp = Get-Date -Format 'yyyyMMdd-HHmmss-fff'
    $evidenceDir = Join-Path $OutputRoot "ExpertExport-Phase6-Runtime-$stamp"
    [IO.Directory]::CreateDirectory($evidenceDir) | Out-Null

    Add-Line 'EXPERT EXPORT - PHASE 6 INVENTOR RUNTIME VERIFICATION'
    Add-Line "Timestamp: $((Get-Date).ToUniversalTime().ToString('o'))"
    Add-Line "Repository: $repo"
    Add-Line "HEAD: $head"
    Add-Line "Evidence: $evidenceDir"

    Check 'POSITIVE_FIXTURE' (Test-Path -LiteralPath $PositiveFixture -PathType Leaf) $PositiveFixture
    Check 'NEGATIVE_FIXTURE' (Test-Path -LiteralPath $NegativeFixture -PathType Leaf) $NegativeFixture
    if (-not (Test-Path -LiteralPath $PositiveFixture -PathType Leaf)) { throw "Positive fixture not found: $PositiveFixture" }
    if (-not (Test-Path -LiteralPath $NegativeFixture -PathType Leaf)) { throw "Negative fixture not found: $NegativeFixture" }

    . (Join-Path $repo 'installer/_version.ps1')
    $version = Assert-ExpertExportVersionConsistency -Root $repo
    Check 'VERSION_CONSISTENCY' ($version -match '^\d+\.\d+\.\d+$') $version

    $dll = Join-Path $PluginRoot 'InventorExport.MainAddIn.dll'
    $manifest = Join-Path $PluginRoot 'ExpertExport.Inventor.addin'
    Check 'DEPLOYED_FILES' ((Test-Path -LiteralPath $dll -PathType Leaf) -and (Test-Path -LiteralPath $manifest -PathType Leaf)) $PluginRoot
    if (-not (Test-Path -LiteralPath $dll -PathType Leaf)) { throw "Deployed MainAddIn not found: $dll" }
    $deployedHash = (Get-FileHash -LiteralPath $dll -Algorithm SHA256).Hash
    $deployedVersion = (Get-Item -LiteralPath $dll).VersionInfo.FileVersion
    Add-Line "DEPLOYED_MAINADDIN_SHA256=$deployedHash"
    Add-Line "DEPLOYED_VERSION=$deployedVersion"
    Check 'DEPLOYED_VERSION' ($deployedVersion -eq "$($version).0") "expected=$($version).0 actual=$deployedVersion"
    if ($ExpectedMainAddInHash) {
        Check 'DEPLOYED_HASH' ($deployedHash -eq $ExpectedMainAddInHash) "expected=$ExpectedMainAddInHash actual=$deployedHash"
    }
    else {
        Add-Line 'DEPLOYED_HASH=RECORDED_ONLY'
    }

    $cli = Join-Path $repo 'artifacts\automation\ExpertExport.Automation.Cli.dll'
    Check 'AUTOMATION_CLI' (Test-Path -LiteralPath $cli -PathType Leaf) $cli
    if (-not (Test-Path -LiteralPath $cli -PathType Leaf)) { throw "Automation CLI not found: $cli" }
    $env:EXPERTEXPORT_AUTOMATION_CLI = $cli
    Import-Module (Join-Path $repo 'scripts/automation/ExpertExport.Automation.psd1') -Force

    $process = Get-Process Inventor -ErrorAction SilentlyContinue | Where-Object { $_.MainWindowHandle -ne 0 } | Select-Object -First 1
    if (-not $process) {
        Check 'INVENTOR_EXECUTABLE' (Test-Path -LiteralPath $InventorExe -PathType Leaf) $InventorExe
        if (-not (Test-Path -LiteralPath $InventorExe -PathType Leaf)) { throw "Inventor executable not found: $InventorExe" }
        Start-Process -FilePath $InventorExe | Out-Null
        $deadline = (Get-Date).AddSeconds(120)
        do {
            Start-Sleep -Seconds 2
            $process = Get-Process Inventor -ErrorAction SilentlyContinue | Where-Object { $_.MainWindowHandle -ne 0 } | Select-Object -First 1
        } while (-not $process -and (Get-Date) -lt $deadline)
    }
    Check 'INVENTOR_RUNNING' ([bool]$process) $(if ($process) { "pid=$($process.Id)" } else { 'not running' })
    if (-not $process) { throw 'Inventor did not start.' }
    Start-Sleep -Seconds 15

    $activationCandidates = @()
    $localLogRoot = Join-Path $env:LOCALAPPDATA 'ExpertExport\logs'
    if (Test-Path -LiteralPath $localLogRoot -PathType Container) {
        $activationCandidates += @(Get-ChildItem -LiteralPath $localLogRoot -Filter 'ExpertExport-*.log' -File -ErrorAction SilentlyContinue)
    }
    $legacyActivationLog = Join-Path $env:TEMP 'ExpertExport_Activate.log'
    if (Test-Path -LiteralPath $legacyActivationLog -PathType Leaf) { $activationCandidates += @(Get-Item -LiteralPath $legacyActivationLog) }
    $activationLogItem = $activationCandidates | Where-Object { $_.LastWriteTime -ge $process.StartTime.AddSeconds(-5) } | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    $activationText = if ($activationLogItem) { Get-Content -LiteralPath $activationLogItem.FullName -Raw } else { '' }
    if ([string]::IsNullOrWhiteSpace($activationText)) {
        Add-Line 'SYSTEM_DETECTION_LOG=SKIPPED | Local logging is disabled and no legacy activation log exists.'
    } else {
        $detectionMatches = [regex]::Matches($activationText, '(?m)^.*SystemDetection:.*$')
        $detectionLine = if ($detectionMatches.Count -gt 0) { $detectionMatches[$detectionMatches.Count - 1].Value.Trim() } else { '' }
        Check 'SYSTEM_DETECTION_LOG' (-not [string]::IsNullOrWhiteSpace($detectionLine)) $detectionLine
        if (-not [string]::IsNullOrWhiteSpace($detectionLine)) {
            $yearMatch = [regex]::Match($detectionLine, 'Inventor=(\d{4})')
            $detectedYear = if ($yearMatch.Success) { [int]$yearMatch.Groups[1].Value } else { 0 }
            Check 'INVENTOR_VERSION_DETECTED' ($detectedYear -ge 2022) "year=$detectedYear"
            Check 'INVENTOR_VERSION_SUPPORTED' ($detectionLine -match 'Supported=True') $detectionLine
            $requiredDetectionTokens = @('Vault=', 'OS=', 'DotNet=', 'MemoryAvailableGiB=', 'Apprentice=')
            $missingDetectionTokens = @($requiredDetectionTokens | Where-Object { -not $detectionLine.Contains($_) })
            Check 'SYSTEM_DETECTION_FIELDS' ($missingDetectionTokens.Count -eq 0) ("missing=" + ($missingDetectionTokens -join ','))
        }
    }

    $requiredCommands = @('Start-ExpertExportJob', 'Get-ExpertExportJob', 'Stop-ExpertExportJob')
    $missingCommands = @($requiredCommands | Where-Object { -not (Get-Command -Name $_ -ErrorAction SilentlyContinue) })
    Check 'AUTOMATION_V1_COMMANDS' ($missingCommands.Count -eq 0) ("missing=" + ($missingCommands -join ','))

    $dxfOutput = Join-Path $evidenceDir 'Dxf'
    $dxfKey = "phase6-dxf-$stamp"
    $dxf = Start-ExpertExportJob -Source $PositiveFixture -Output $dxfOutput -Format DXF -FileNameTemplate '{doc:Name}' -OutputLayout Flat -DisplayName 'Phase 6 DXF Positive' -IdempotencyKey $dxfKey
    $dxf = Wait-Job $dxf.id $TimeoutSeconds
    Check 'DXF_POSITIVE' ($dxf.status -eq 'Succeeded') "id=$($dxf.id) status=$($dxf.status) error=$($dxf.lastError)"
    $dxf = Get-ExpertExportJob -Id $dxf.id
    Check 'DXF_VERIFY' ($dxf.verifyStatus -eq 'Passed') $dxf.verifyMessage
    $dxfFiles = @(Get-ChildItem -LiteralPath $dxfOutput -Recurse -File -Filter '*.dxf' -ErrorAction SilentlyContinue)
    Check 'DXF_FILE' ($dxfFiles.Count -ge 1 -and (($dxfFiles | Measure-Object Length -Sum).Sum -gt 0)) "files=$($dxfFiles.Count)"

    $dxfDuplicate = Start-ExpertExportJob -Source $PositiveFixture -Output $dxfOutput -Format DXF -FileNameTemplate '{doc:Name}' -OutputLayout Flat -DisplayName 'Phase 6 DXF Duplicate' -IdempotencyKey $dxfKey
    Check 'DXF_IDEMPOTENT' ($dxfDuplicate.id -eq $dxf.id) "first=$($dxf.id) second=$($dxfDuplicate.id)"

    $negativeOutput = Join-Path $evidenceDir 'Negative'
    $negative = Start-ExpertExportJob -Source $NegativeFixture -Output $negativeOutput -Format DXF -FileNameTemplate '{doc:Name}' -OutputLayout Flat -DisplayName 'Phase 6 Empty Fixture' -IdempotencyKey "phase6-negative-$stamp"
    $negative = Wait-Job $negative.id $TimeoutSeconds
    Check 'EMPTY_FIXTURE_ERROR' ($negative.status -eq 'Failed' -and [string]$negative.lastError -match 'E_DXF_NO_GEOMETRY') "status=$($negative.status) error=$($negative.lastError)"
    $negativeFiles = @(Get-ChildItem -LiteralPath $negativeOutput -Recurse -File -Filter '*.dxf' -ErrorAction SilentlyContinue)
    Check 'EMPTY_FIXTURE_NO_OUTPUT' ($negativeFiles.Count -eq 0) "files=$($negativeFiles.Count)"

    $stepOutput = Join-Path $evidenceDir 'Step'
    $step = Start-ExpertExportJob -Source $PositiveFixture -Output $stepOutput -Format STEP -FileNameTemplate '{doc:Name}' -OutputLayout Flat -DisplayName 'Phase 6 STEP Positive' -IdempotencyKey "phase6-step-$stamp"
    $step = Wait-Job $step.id $TimeoutSeconds
    Check 'STEP_POSITIVE' ($step.status -eq 'Succeeded') "id=$($step.id) status=$($step.status) error=$($step.lastError)"
    $step = Get-ExpertExportJob -Id $step.id
    Check 'STEP_VERIFY' ($step.verifyStatus -eq 'Passed') $step.verifyMessage
    $stepFiles = @(Get-ChildItem -LiteralPath $stepOutput -Recurse -File -ErrorAction SilentlyContinue | Where-Object { $_.Extension -in @('.step', '.stp') })
    Check 'STEP_FILE' ($stepFiles.Count -ge 1 -and (($stepFiles | Measure-Object Length -Sum).Sum -gt 0)) "files=$($stepFiles.Count)"

    $pdfOutput = Join-Path $evidenceDir 'Pdf'
    $pdf = Start-ExpertExportJob -Source $PositiveFixture -Output $pdfOutput -Format PDF -FileNameTemplate '{doc:Name}' -OutputLayout Flat -DisplayName 'Phase 6 PDF Positive' -IdempotencyKey "phase6-pdf-$stamp"
    $pdf = Wait-Job $pdf.id $TimeoutSeconds
    Check 'PDF_POSITIVE' ($pdf.status -eq 'Succeeded') "id=$($pdf.id) status=$($pdf.status) error=$($pdf.lastError)"
    $pdf = Get-ExpertExportJob -Id $pdf.id
    Check 'PDF_VERIFY' ($pdf.verifyStatus -eq 'Passed') $pdf.verifyMessage
    $pdfFiles = @(Get-ChildItem -LiteralPath $pdfOutput -Recurse -File -Filter '*.pdf' -ErrorAction SilentlyContinue)
    Check 'PDF_FILE' ($pdfFiles.Count -ge 1 -and (($pdfFiles | Measure-Object Length -Sum).Sum -gt 0)) "files=$($pdfFiles.Count)"
    if ($pdfFiles.Count -ge 1) {
        $pdfHash = (Get-FileHash -LiteralPath $pdfFiles[0].FullName -Algorithm SHA256).Hash
        Add-Line "PDF_SHA256=$pdfHash | $($pdfFiles[0].FullName)"
    }

    $cancelOutput = Join-Path $evidenceDir 'Cancel'
    $cancel = Start-ExpertExportJob -Source $PositiveFixture -Output $cancelOutput -Format DXF -FileNameTemplate '{doc:Name}' -OutputLayout Flat -DisplayName 'Phase 6 Cancel' -IdempotencyKey "phase6-cancel-$stamp"
    try { Stop-ExpertExportJob -Id $cancel.id | Out-Null }
    catch { Add-Line "CANCEL_REQUEST_ERROR: $($_.Exception.Message)" }
    $cancel = Wait-Job $cancel.id $TimeoutSeconds
    Check 'QUEUE_CANCEL' ($cancel.status -in @('Canceled', 'Cancelled')) "id=$($cancel.id) status=$($cancel.status) error=$($cancel.lastError)"

    $jobIds = @($dxf.id, $negative.id, $step.id, $pdf.id, $cancel.id) | Where-Object { -not [string]::IsNullOrWhiteSpace($_) } | Select-Object -Unique
    $persistedJobs = @($jobIds | ForEach-Object { Get-ExpertExportJob -Id $_ })
    Check 'QUEUE_PERSISTENCE' ($persistedJobs.Count -eq $jobIds.Count) ("expected=$($jobIds.Count) actual=$($persistedJobs.Count)")

    $manual = @(
        'PHASE 6 V1 MANUAL CHECKLIST',
        '- Quick Export from the main window.',
        '- Delivery ZIP packaging.',
        '- Reset to Defaults confirmation, backup and restored values.',
        '- Escape closes the main Expert Export window.',
        '- Onboarding dismissal persists after X and Escape.',
        '- Offline export with network disabled.',
        '- Manual DPI 150% and 200%.',
        '- High Contrast visual sign-off.',
        '- Screen-reader sign-off.',
        '- Installer fresh install, upgrade, repair, reinstall, uninstall and settings preservation.',
        '- Inventor 2022-2026 and Windows 10 evidence if those targets remain claimed.'
    )
    [IO.File]::WriteAllLines((Join-Path $evidenceDir 'Manual-Checklist.txt'), $manual, [Text.UTF8Encoding]::new($false))
    $laterManual = @(
        'PHASE 6 LATER MANUAL CHECKS, NOT V1 GATE',
        '- Watch Folder detection and export.',
        '- Scheduling trigger and execution.'
    )
    [IO.File]::WriteAllLines((Join-Path $evidenceDir 'Later-Manual-Checklist.txt'), $laterManual, [Text.UTF8Encoding]::new($false))
    Add-Line 'MANUAL_CHECKLIST: V1 only; Later checks are recorded separately.'
    $runtimeResult = if ($script:failed) { 'FAIL' } else { 'PASS' }
}
catch {
    $script:failed = $true
    $runtimeResult = 'FAIL'
    Add-Line "ERROR: $($_.Exception.Message)"
}
finally {
    Add-Line ('HEAD=' + $head)
    Add-Line ('VERSION=' + $version)
    Add-Line ('EVIDENCE=' + $(if ($evidenceDir) { $evidenceDir } else { 'NONE' }))
    Add-Line 'BACKUP=NONE | verification only; plugin deployment was not performed by this script'
    Add-Line ('INVENTOR_2027_FULL_EXPORT_RUNTIME=' + $runtimeResult)
    Add-Line 'INVENTOR_2022_2026_RUNTIME=BLOCKED_NOT_INSTALLED'
    Add-Line 'WINDOWS_10_RUNTIME=BLOCKED_NOT_AVAILABLE'
    Add-Line 'VAULT_RUNTIME=PENDING'
    Add-Line 'SEC13_CUSTODY_EVIDENCE=PENDING'
    Add-Line 'PRODUCTION_SIGNING=BLOCKED'
    Add-Line 'PRODUCTION_READINESS=FAIL'
    Add-Line 'MARKETPLACE_SUBMISSION=NOT_APPROVED'
    Add-Line 'COMMIT=NONE'
    Add-Line 'PUSH=NONE'
    Add-Line 'TAG=NONE'
    Add-Line 'RELEASE=NONE'
    Add-Line ('RESULT=' + $(if ($script:failed) { 'FAIL' } else { 'PASS' }))
    Add-Line ('ERROR=' + $(if ($script:failed) { 'See ERROR marker above.' } else { 'NONE' }))
    Add-Line ('NEXT=' + $(if ($script:failed) { 'Review the failed runtime log and rerun after correcting the cause.' } else { 'Send only clipboard content to AI; remaining host and custody gates stay open.' }))
    Add-Line 'CLIPBOARD_READBACK=PENDING'

    $output = $report -join [Environment]::NewLine
    Write-Host $output
    try {
        Set-Clipboard -Value $output
        $readback = (Get-Clipboard -Raw).TrimEnd([char[]]@([char]13, [char]10))
        if ($readback -ne $output.TrimEnd([char[]]@([char]13, [char]10))) { throw 'Clipboard readback mismatch.' }
        $finalText = $output.Replace('CLIPBOARD_READBACK=PENDING', 'CLIPBOARD_READBACK=PASS')
        Set-Clipboard -Value $finalText
        $finalReadback = (Get-Clipboard -Raw).TrimEnd([char[]]@([char]13, [char]10))
        if ($finalReadback -ne $finalText.TrimEnd([char[]]@([char]13, [char]10))) { throw 'Final clipboard readback mismatch.' }
        $clipboardOk = $true
        Write-Host 'CLIPBOARD_READBACK=PASS'
    }
    catch { Write-Host ('CLIPBOARD_READBACK=FAIL | ' + $_.Exception.Message) }
}
if ($script:failed -or -not $clipboardOk) { exit 1 }
exit 0
