[CmdletBinding()]
param(
    [string]$Repo = 'D:\projects\Autodesk\Add-in\ExpertExport',
    [string]$OutputRoot = 'D:\www',
    [string]$ExpectedHead = 'bcc24b4dbb12cd35356d93a76a664740bd3ad946',
    [string]$ExpectedBranch = 'security/harden-sec11-bounds-20261228_123310'
)

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
$steps = [System.Collections.Generic.List[string]]::new()
$timestamp = [DateTime]::UtcNow.ToString('o')
$stamp = [DateTime]::UtcNow.ToString('yyyyMMdd_HHmmss')
$evidenceDir = Join-Path $OutputRoot ("ExpertExport-SEC11AutomationUI-" + $stamp)
$resultsDir = Join-Path $evidenceDir 'trx'
$testLog = Join-Path $evidenceDir 'dotnet-test.log'
$failedStep = 'NONE'
$errorMessage = $null
$runtimeResult = 'PENDING'
$allowedDirtyFiles = @(
    'tests/InventorExport.UI.Tests/AutomationWindowUiAutomationTests.cs',
    'scripts/verification/sec11_automation_ui_runtime_verify.ps1'
)

function Add-Report([string]$Line) { $report.Add($Line) }
function Add-Step([string]$Step, [string]$State, [string]$Detail) {
    $line = "$Step=$State | $Detail"
    $steps.Add($line)
    Add-Report $line
}
function Save-Lines([string]$Path, [string[]]$Lines) {
    [System.IO.File]::WriteAllLines($Path, $Lines, [System.Text.UTF8Encoding]::new($false))
}
function Invoke-Git([string[]]$Arguments) {
    $output = & git -c core.autocrlf=true -C $Repo @Arguments 2>&1
    if ($LASTEXITCODE -ne 0) { throw ('git ' + ($Arguments -join ' ') + ' failed: ' + ($output -join ' ')) }
    return (($output | ForEach-Object { $_.ToString().TrimEnd("`r") }) -join [Environment]::NewLine).Trim()
}

try {
    Add-Report 'EXPERT EXPORT - SEC11 AUTOMATION UI RUNTIME'
    Add-Report ("TIMESTAMP_UTC=" + $timestamp)
    Add-Report ("REPO=" + $Repo)
    Add-Report ("OUTPUT_ROOT=" + $OutputRoot)
    Add-Report ("EXPECTED_HEAD=" + $ExpectedHead)
    Add-Report ("EXPECTED_BRANCH=" + $ExpectedBranch)
    New-Item -ItemType Directory -Path $evidenceDir -Force | Out-Null
    New-Item -ItemType Directory -Path $resultsDir -Force | Out-Null
    Add-Report ("EVIDENCE_DIR=" + $evidenceDir)

    if (-not (Test-Path -LiteralPath $Repo -PathType Container)) { throw 'Repository path does not exist.' }
    if (-not (Test-Path -LiteralPath (Join-Path $Repo 'ExpertExport.sln') -PathType Leaf)) { throw 'ExpertExport.sln was not found.' }
    $project = Join-Path $Repo 'tests\InventorExport.UI.Tests\InventorExport.UI.Tests.csproj'
    if (-not (Test-Path -LiteralPath $project -PathType Leaf)) { throw 'UI test project was not found.' }
    Add-Step 'REQUIRED_FILES' 'PASS' 'repository and UI test project'

    $headBefore = Invoke-Git @('rev-parse', 'HEAD')
    $branchBefore = Invoke-Git @('branch', '--show-current')
    $dirtyBefore = @((Invoke-Git @('status', '--porcelain')) -split "\r?\n" | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
    $dirtyBeforePaths = @($dirtyBefore | ForEach-Object { $_.Substring(3).Replace('\', '/') })
    $unexpectedDirtyBefore = @($dirtyBeforePaths | Where-Object { $allowedDirtyFiles -notcontains $_ })
    Add-Report ("HEAD_BEFORE=" + $headBefore)
    Add-Report ("BRANCH_BEFORE=" + $branchBefore)
    Add-Report ("DIRTY_FILES_BEFORE=" + $dirtyBefore.Count)
    Add-Report ("ALLOWED_DIRTY_FILES=" + ($allowedDirtyFiles -join ','))
    if ($headBefore -ne $ExpectedHead) { throw ('Unexpected HEAD: ' + $headBefore) }
    if ($branchBefore -ne $ExpectedBranch) { throw ('Unexpected branch: ' + $branchBefore) }
    if ($unexpectedDirtyBefore.Count -ne 0) { throw ('Worktree contains unexpected changes: ' + ($unexpectedDirtyBefore -join ', ')) }
    Add-Step 'EXPECTED_GIT_STATE' 'PASS' $headBefore
    Add-Step 'CLEAN_OR_ALLOWED_TREE_BEFORE' 'PASS' ('dirty=' + $dirtyBefore.Count + ' unexpected=0')

    $os = [Environment]::OSVersion.VersionString
    if ($os -notmatch 'Microsoft Windows') { throw 'This runtime gate requires Windows.' }
    Add-Step 'WINDOWS_HOST' 'PASS' $os

    $env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
    $env:DOTNET_NOLOGO = '1'
    $arguments = @(
        'test', $project,
        '--configuration', 'Release',
        '--filter', 'FullyQualifiedName~AutomationWindowUiAutomationTests',
        '--logger', 'trx;LogFileName=sec11-automation-ui.trx',
        '--results-directory', $resultsDir,
        '--nologo'
    )
    Write-Host ('RUNNING=dotnet ' + ($arguments -join ' '))
    & dotnet @arguments *> $testLog
    $testExit = $LASTEXITCODE
    Add-Report ("DOTNET_TEST_EXIT=" + $testExit)
    Add-Report ("DOTNET_TEST_LOG=" + $testLog)
    if ($testExit -ne 0) {
        $tail = if (Test-Path -LiteralPath $testLog) { Get-Content -LiteralPath $testLog -Tail 80 } else { @() }
        Add-Report ("DOTNET_TEST_TAIL=" + (($tail -join ' | ').Replace("`r", ' ').Replace("`n", ' ')))
        throw ('dotnet test failed with exit code ' + $testExit)
    }

    $trx = Join-Path $resultsDir 'sec11-automation-ui.trx'
    if (-not (Test-Path -LiteralPath $trx -PathType Leaf)) { throw 'TRX file was not produced.' }
    [xml]$xml = Get-Content -LiteralPath $trx -Raw
    $ns = [System.Xml.XmlNamespaceManager]::new($xml.NameTable)
    $ns.AddNamespace('t', 'http://microsoft.com/schemas/VisualStudio/TeamTest/2010')
    $counters = $xml.SelectSingleNode('//t:ResultSummary/t:Counters', $ns)
    if ($null -eq $counters) { throw 'TRX counters were not found.' }
    $total = [int]$counters.total
    $passed = [int]$counters.passed
    $failed = [int]$counters.failed
    $notExecuted = [int]$counters.notExecuted
    Add-Report ("SEC11_TRX=PASS | total=$total passed=$passed failed=$failed notExecuted=$notExecuted | $trx")
    if ($total -ne 3 -or $passed -ne 3 -or $failed -ne 0 -or $notExecuted -ne 0) {
        throw ('Unexpected SEC11 UI test result: total=' + $total + ' passed=' + $passed + ' failed=' + $failed + ' notExecuted=' + $notExecuted)
    }

    $headAfter = Invoke-Git @('rev-parse', 'HEAD')
    $branchAfter = Invoke-Git @('branch', '--show-current')
    $dirtyAfter = @((Invoke-Git @('status', '--porcelain')) -split "\r?\n" | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
    $dirtyAfterPaths = @($dirtyAfter | ForEach-Object { $_.Substring(3).Replace('\', '/') })
    Add-Report ("HEAD_AFTER=" + $headAfter)
    Add-Report ("BRANCH_AFTER=" + $branchAfter)
    Add-Report ("DIRTY_FILES_AFTER=" + $dirtyAfter.Count)
    $dirtyDiff = @(Compare-Object ($dirtyBeforePaths | Sort-Object) ($dirtyAfterPaths | Sort-Object))
    if ($headAfter -ne $ExpectedHead -or $branchAfter -ne $ExpectedBranch -or $dirtyDiff.Count -ne 0) {
        throw 'Repository state changed during the runtime gate.'
    }
    Add-Step 'WORKTREE_UNCHANGED' 'PASS' ('dirty=' + $dirtyAfter.Count + ' delta=0')

    $runtimeResult = 'PASS'
    Add-Step 'SEC11_AUTOMATION_UI_RUNTIME' 'PASS' 'AutomationWindow WPF runtime; total=3 passed=3 failed=0 notExecuted=0'
    Add-Step 'SEC11_OPEN_AUTOMATION_V1_POLICY' 'PASS' 'OpenAutomation remains disabled in V1; direct runtime harness does not expose Later features'
}
catch {
    $failedStep = 'EXCEPTION'
    $errorMessage = $_.Exception.Message
    $runtimeResult = 'FAIL'
    Add-Report ("ERROR=" + $errorMessage)
    Add-Step 'SEC11_AUTOMATION_UI_RUNTIME' 'FAIL' $errorMessage
}
finally {
    Add-Report ("HEAD=" + $(if ($headBefore) { $headBefore } else { 'UNKNOWN' }))
    Add-Report ("BRANCH=" + $(if ($branchBefore) { $branchBefore } else { 'UNKNOWN' }))
    Add-Report ("DIRTY_FILES_AFTER=" + $(if ($null -ne $dirtyAfter) { $dirtyAfter.Count } else { 'UNKNOWN' }))
    Add-Report ("SEC11_AUTOMATION_UI_RUNTIME=" + $runtimeResult)
    Add-Report 'INVENTOR_2022_2026_RUNTIME=PENDING'
    Add-Report 'VAULT_RUNTIME=PENDING'
    Add-Report 'SEC13_CUSTODY_EVIDENCE=PENDING'
    Add-Report 'PRODUCTION_SIGNING=BLOCKED'
    Add-Report 'COMMIT=NONE'
    Add-Report 'PUSH=NONE'
    Add-Report 'TAG=NONE'
    Add-Report 'RELEASE=NONE'
    Add-Report 'INSTALLER=NONE'
    Add-Report ("RESULT=" + $(if ($runtimeResult -eq 'PASS') { 'PASS' } else { 'FAIL' }))
    Add-Report ("FAILED_STEP=" + $failedStep)
    Add-Report ("ERROR=" + $(if ($errorMessage) { $errorMessage } else { 'NONE' }))
    Add-Report ("NEXT=" + $(if ($runtimeResult -eq 'PASS') { 'Review the TRX and update documentation; remaining host and custody gates stay open.' } else { 'Review the test log and TRX; rerun after correcting the failure.' }))
    Add-Report 'CLIPBOARD_READBACK=PENDING'

    try {
        New-Item -ItemType Directory -Path $evidenceDir -Force | Out-Null
        Save-Lines (Join-Path $evidenceDir 'report.txt') $report.ToArray()
        Save-Lines (Join-Path $evidenceDir 'steps.txt') $steps.ToArray()
    }
    catch {
        Write-Host ('EVIDENCE_SAVE=FAIL | ' + $_.Exception.Message)
    }

    $clipboardOk = $false
    $clipboardFailure = $null
    $clipboardText = $report -join [Environment]::NewLine
    try {
        Set-Clipboard -Value $clipboardText
        $readback = (Get-Clipboard -Raw).TrimEnd([char[]]@([char]13, [char]10))
        if ($readback -ne $clipboardText.TrimEnd([char[]]@([char]13, [char]10))) { throw 'Clipboard readback mismatch.' }
        $finalText = $clipboardText.Replace('CLIPBOARD_READBACK=PENDING', 'CLIPBOARD_READBACK=PASS')
        Set-Clipboard -Value $finalText
        $finalReadback = (Get-Clipboard -Raw).TrimEnd([char[]]@([char]13, [char]10))
        if ($finalReadback -ne $finalText.TrimEnd([char[]]@([char]13, [char]10))) { throw 'Final clipboard readback mismatch.' }
        $clipboardOk = $true
        Write-Host 'CLIPBOARD_READBACK=PASS'
    }
    catch {
        $clipboardFailure = $_.Exception.Message
        Write-Host ('CLIPBOARD_READBACK=FAIL | ' + $clipboardFailure)
    }

    $clipboardMarkerIndex = $report.IndexOf('CLIPBOARD_READBACK=PENDING')
    if ($clipboardMarkerIndex -ge 0) {
        $report[$clipboardMarkerIndex] = if ($clipboardOk) { 'CLIPBOARD_READBACK=PASS' } else { 'CLIPBOARD_READBACK=FAIL | ' + $clipboardFailure }
    }
    try { Save-Lines (Join-Path $evidenceDir 'report.txt') $report.ToArray() } catch {}
}

if ($runtimeResult -ne 'PASS') { exit 1 }
exit 0
