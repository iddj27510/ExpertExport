#requires -Version 5.1
[CmdletBinding()]
param(
    [string]$Repo = 'D:\projects\Autodesk\Add-in\ExpertExport',
    [string]$ResultsRoot = '',
    [string]$ExpectedHead = '',
    [switch]$AllowDirty,
    [switch]$RunInventor,
    [string]$InventorSample = '',
    [switch]$RunPerformance,
    [switch]$RunLater,
    [switch]$RunUiAutomation,
    [switch]$RunInstallerSmoke,
    [switch]$RunMsiLifecycle,
    [string]$MsiMetadataPath = ''
)

$ErrorActionPreference = 'Stop'
$lines = [System.Collections.Generic.List[string]]::new()
$failed = $false
$pending = $false
$locationPushed = $false
$oldInventorOptIn = $env:EXPERTEXPORT_RUN_INVENTOR_TESTS
$oldInventorSample = $env:EXPERTEXPORT_INVENTOR_SAMPLE

function Add-Line([string]$Text) {
    $lines.Add($Text)
    Write-Host $Text
}
function Set-Fail([string]$Text) { $script:failed = $true; Add-Line $Text }
function Set-Pending([string]$Text) { $script:pending = $true; Add-Line $Text }
function Invoke-Git {
    param([string[]]$Arguments)
    $oldPreference = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    try {
        $output = @(& git -c core.safecrlf=false @Arguments 2>&1 | ForEach-Object { $_.ToString() })
        $code = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = $oldPreference
    }
    [pscustomobject]@{ Output = $output; ExitCode = $code }
}
function Invoke-DotNet {
    param([string[]]$Arguments, [string]$LogPath)
    $oldPreference = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    try {
        $output = @(& dotnet @Arguments 2>&1 | ForEach-Object { $_.ToString() })
        $code = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = $oldPreference
    }
    [IO.File]::WriteAllLines($LogPath, $output, [Text.UTF8Encoding]::new($false))
    [pscustomobject]@{ Output = $output; ExitCode = $code }
}
function Invoke-Script {
    param([string]$FilePath, [string[]]$Arguments, [string]$LogPath, [switch]$UsePwsh)
    $oldPreference = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    try {
        $hostPath = if ($UsePwsh) { (Get-Command pwsh -ErrorAction Stop).Source } else { (Get-Process -Id $PID).Path }
        $output = @(& $hostPath -NoProfile -ExecutionPolicy Bypass -File $FilePath @Arguments 2>&1 | ForEach-Object { $_.ToString() })
        $code = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = $oldPreference
    }
    [IO.File]::WriteAllLines($LogPath, $output, [Text.UTF8Encoding]::new($false))
    [pscustomobject]@{ Output = $output; ExitCode = $code }
}
function Get-TrxSummary([string]$TrxPath) {
    if (-not (Test-Path -LiteralPath $TrxPath -PathType Leaf)) { return $null }
    [xml]$xml = [IO.File]::ReadAllText($TrxPath)
    $counters = $xml.SelectSingleNode("//*[local-name()='Counters']")
    if ($null -eq $counters) { return $null }
    [pscustomobject]@{
        Total = [int]$counters.total
        Passed = [int]$counters.passed
        Failed = [int]$counters.failed
        NotExecuted = [int]$counters.notExecuted
    }
}
function Write-ClipboardReport([string]$Text) {
    $final = $Text
    try {
        Set-Clipboard -Value $final -ErrorAction Stop
        $readback = Get-Clipboard -Raw
        $baseOk = $readback.TrimEnd([char[]]"`r`n") -eq $final.TrimEnd([char[]]"`r`n")
        $final = $final + [Environment]::NewLine + ('CLIPBOARD_READBACK=' + $(if ($baseOk) { 'PASS' } else { 'FAIL' }))
        Set-Clipboard -Value $final -ErrorAction Stop
        $finalReadback = Get-Clipboard -Raw
        if ($finalReadback.TrimEnd([char[]]"`r`n") -ne $final.TrimEnd([char[]]"`r`n")) {
            $final = $final -replace 'CLIPBOARD_READBACK=(PASS|FAIL)$', 'CLIPBOARD_READBACK=FAIL'
            Set-Clipboard -Value $final -ErrorAction Stop
        }
    }
    catch {
        $final = $final + [Environment]::NewLine + 'CLIPBOARD_READBACK=UNAVAILABLE'
    }
    Write-Host $final
}

try {
    Add-Line 'EXPERT EXPORT - GROUP 5 COMPATIBILITY RUNNER'
    Add-Line ('TIMESTAMP_UTC=' + (Get-Date).ToUniversalTime().ToString('o'))
    $repoPath = (Resolve-Path -LiteralPath $Repo).ProviderPath
    if ([string]::IsNullOrWhiteSpace($ResultsRoot)) {
        $ResultsRoot = Join-Path 'D:\www' ('ExpertExport-Group5Tests-' + (Get-Date -Format 'yyyyMMdd_HHmmss'))
    }
    $resultsRootResolved = [IO.Path]::GetFullPath($ResultsRoot)
    [IO.Directory]::CreateDirectory($resultsRootResolved) | Out-Null
    Add-Line ("REPOSITORY=" + $repoPath)
    Add-Line ("RESULTS=" + $resultsRootResolved)

    Push-Location -LiteralPath $repoPath
    $locationPushed = $true
    $branch = ((Invoke-Git -Arguments @('branch', '--show-current')).Output -join '').Trim()
    $head = ((Invoke-Git -Arguments @('rev-parse', 'HEAD')).Output -join '').Trim()
    $status = Invoke-Git -Arguments @('status', '--porcelain=1', '-uall')
    if ($status.ExitCode -ne 0) { throw 'git status failed.' }
    $dirty = @($status.Output | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
    Add-Line ("BRANCH=" + $branch)
    Add-Line ("HEAD=" + $head)
    Add-Line ("DIRTY_FILES=" + $dirty.Count)
    if ($ExpectedHead -and $head -ne $ExpectedHead) { throw "Unexpected HEAD. Expected $ExpectedHead, found $head." }
    if (-not $AllowDirty -and $dirty.Count -gt 0) { throw 'Worktree is dirty. Re-run with -AllowDirty only after reviewing the changes.' }

    $v1Root = Join-Path $resultsRootResolved 'v1'
    $v1Args = @('-Repo', $repoPath, '-ResultsRoot', $v1Root)
    if ($ExpectedHead) { $v1Args += @('-ExpectedHead', $ExpectedHead) }
    if ($AllowDirty) { $v1Args += '-AllowDirty' }
    $v1 = Invoke-Script -FilePath (Join-Path $repoPath 'scripts\tests\run_v1_acceptance.ps1') -Arguments $v1Args -LogPath (Join-Path $resultsRootResolved 'v1-acceptance.log')
    Add-Line ($v1.Output -join [Environment]::NewLine)
    if ($v1.ExitCode -ne 0 -or ($v1.Output -join [Environment]::NewLine) -notmatch 'RESULT=PASS') {
        Set-Fail 'V1_REQUIRED_GATE=FAIL'
    }
    else {
        Add-Line 'V1_REQUIRED_GATE=PASS'
    }

    $optionalGates = @(
        [pscustomobject]@{ Name = 'PERFORMANCE'; Enabled = [bool]$RunPerformance; Filter = 'Category=Performance'; Directory = 'performance' },
        [pscustomobject]@{ Name = 'LATER'; Enabled = [bool]$RunLater; Filter = 'Category=Later'; Directory = 'later' },
        [pscustomobject]@{ Name = 'UIAUTOMATION'; Enabled = [bool]$RunUiAutomation; Filter = 'Category=UIAutomation'; Directory = 'ui-automation' },
        [pscustomobject]@{ Name = 'INVENTOR_RUNTIME'; Enabled = [bool]$RunInventor; Filter = 'Category=InventorRuntime'; Directory = 'inventor-runtime' }
    )
    foreach ($gate in $optionalGates) {
        if (-not $gate.Enabled) {
            Set-Pending ($gate.Name + '_GATE=PENDING_NOT_REQUESTED')
            continue
        }
        if ($gate.Name -eq 'INVENTOR_RUNTIME') {
            $env:EXPERTEXPORT_RUN_INVENTOR_TESTS = '1'
            if (-not [string]::IsNullOrWhiteSpace($InventorSample)) { $env:EXPERTEXPORT_INVENTOR_SAMPLE = $InventorSample }
        }
        $gateDir = Join-Path $resultsRootResolved $gate.Directory
        [IO.Directory]::CreateDirectory($gateDir) | Out-Null
        $project = if ($gate.Name -in @('UIAUTOMATION', 'INVENTOR_RUNTIME')) {
            'tests/InventorExport.UI.Tests/InventorExport.UI.Tests.csproj'
        }
        else {
            'tests/InventorExport.Engines.Tests/InventorExport.Engines.Tests.csproj'
        }
        $result = Invoke-DotNet -Arguments @(
            'test', $project, '--configuration', 'Release', '--no-build', '--no-restore',
            '--filter', $gate.Filter, '--results-directory', $gateDir,
            '--logger', ('trx;LogFileName=' + $gate.Name.ToLowerInvariant() + '.trx')
        ) -LogPath (Join-Path $resultsRootResolved ($gate.Name.ToLowerInvariant() + '-test.log'))
        $trx = Get-ChildItem -LiteralPath $gateDir -Recurse -File -Filter '*.trx' | Select-Object -First 1
        $summary = if ($trx) { Get-TrxSummary $trx.FullName } else { $null }
        if ($null -eq $summary) {
            Set-Fail ($gate.Name + '_GATE=FAIL_TRX_MISSING')
        }
        elseif ($summary.Failed -ne 0 -or $result.ExitCode -ne 0) {
            Set-Fail ($gate.Name + '_GATE=FAIL')
        }
        elseif ($summary.NotExecuted -ne 0) {
            Set-Pending ($gate.Name + '_GATE=PENDING_NOT_EXECUTED')
        }
        elseif ($summary.Total -le 0) {
            Set-Pending ($gate.Name + '_GATE=PENDING_EMPTY')
        }
        else {
            Add-Line ($gate.Name + '_GATE=PASS')
        }
        Add-Line ("{0}_TESTS total={1} passed={2} failed={3} notExecuted={4}" -f $gate.Name, $summary.Total, $summary.Passed, $summary.Failed, $summary.NotExecuted)
    }

    $installerContract = Join-Path $repoPath 'installer\tests\installer_contract_tests.ps1'
    if (Test-Path -LiteralPath $installerContract -PathType Leaf) {
        $contract = Invoke-Script -FilePath $installerContract -Arguments @() -LogPath (Join-Path $resultsRootResolved 'installer-contract.log')
        if ($contract.ExitCode -ne 0 -or ($contract.Output -join [Environment]::NewLine) -notmatch 'RESULT:\s*PASS') {
            Set-Fail 'INSTALLER_CONTRACT_GATE=FAIL'
        }
        else { Add-Line 'INSTALLER_CONTRACT_GATE=PASS' }
    }
    else { Set-Pending 'INSTALLER_CONTRACT_GATE=PENDING_TASK60' }

    foreach ($optionalInstaller in @(
        [pscustomobject]@{ Name = 'INSTALLER_SMOKE'; Enabled = [bool]$RunInstallerSmoke; Path = 'installer\tests\installer_smoke_test.ps1' },
        [pscustomobject]@{ Name = 'MSI_LIFECYCLE'; Enabled = [bool]$RunMsiLifecycle; Path = 'installer\tests\msi_lifecycle_test.ps1' }
    )) {
        if (-not $optionalInstaller.Enabled) {
            Set-Pending ($optionalInstaller.Name + '_GATE=PENDING_NOT_REQUESTED')
            continue
        }
        $scriptPath = Join-Path $repoPath $optionalInstaller.Path
        if (-not (Test-Path -LiteralPath $scriptPath -PathType Leaf)) {
            Set-Pending ($optionalInstaller.Name + '_GATE=PENDING_TASK60')
            continue
        }
        if ($optionalInstaller.Name -eq 'MSI_LIFECYCLE') {
            $argsForGate = @('-Repo', $repoPath, '-EvidenceRoot', $resultsRootResolved)
            if ([string]::IsNullOrWhiteSpace($MsiMetadataPath)) {
                Set-Pending 'MSI_LIFECYCLE_GATE=PENDING_METADATA_REQUIRED'
                continue
            }
            $argsForGate += @('-MetadataPath', $MsiMetadataPath)
        }
        else {
            $argsForGate = @('-EvidenceRoot', $resultsRootResolved)
        }
        $gateResult = Invoke-Script -FilePath $scriptPath -Arguments $argsForGate -LogPath (Join-Path $resultsRootResolved ($optionalInstaller.Name.ToLowerInvariant() + '.log')) -UsePwsh
        if ($gateResult.ExitCode -ne 0 -or ($gateResult.Output -join [Environment]::NewLine) -notmatch 'RESULT[=:]\s*PASS') {
            Set-Fail ($optionalInstaller.Name + '_GATE=FAIL')
        }
        else { Add-Line ($optionalInstaller.Name + '_GATE=PASS') }
    }

    Add-Line 'COVERAGE_THRESHOLD=NOT_SET_BEFORE_BASELINE'
    Add-Line 'COMMIT=NOT_PERFORMED'
    Add-Line 'PUSH=NOT_PERFORMED'
    Add-Line 'NEXT=Review V1 evidence and run requested optional gates separately.'
}
catch {
    Set-Fail ("ERROR=" + $_.Exception.Message)
    Add-Line 'NEXT=Stop, preserve evidence and report the exact failure.'
}
finally {
    if ($null -ne $oldInventorOptIn) { $env:EXPERTEXPORT_RUN_INVENTOR_TESTS = $oldInventorOptIn } else { Remove-Item Env:EXPERTEXPORT_RUN_INVENTOR_TESTS -ErrorAction SilentlyContinue }
    if ($null -ne $oldInventorSample) { $env:EXPERTEXPORT_INVENTOR_SAMPLE = $oldInventorSample } else { Remove-Item Env:EXPERTEXPORT_INVENTOR_SAMPLE -ErrorAction SilentlyContinue }
    if ($locationPushed) { Pop-Location }
    $result = if ($failed) { 'FAIL' } elseif ($pending) { 'PENDING' } else { 'PASS' }
    Add-Line ("RESULT=" + $result)
    Add-Line ("UTC=" + (Get-Date).ToUniversalTime().ToString('o'))
    Write-ClipboardReport ($lines -join [Environment]::NewLine)
}

if ($failed) { exit 1 }
if ($pending) { exit 2 }
exit 0
