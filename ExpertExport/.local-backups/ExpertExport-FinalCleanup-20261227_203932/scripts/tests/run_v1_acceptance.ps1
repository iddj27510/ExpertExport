#requires -Version 5.1
[CmdletBinding()]
param(
    [string]$Repo = 'D:\projects\Autodesk\Add-in\ExpertExport',
    [string]$ResultsRoot = '',
    [string]$ExpectedHead = '',
    [string]$ExpectedBranch = '',
    [switch]$AllowDirty
)

$ErrorActionPreference = 'Stop'
$requiredFilter = 'Category!=Later&Category!=Performance&Category!=InventorRuntime&Category!=UIAutomation&Category!=OutOfScope'
$lines = [System.Collections.Generic.List[string]]::new()
$failed = $false
$locationPushed = $false
$resultsRootResolved = ''

function Add-Line([string]$Text) {
    $lines.Add($Text)
    Write-Host $Text
}
function Check([string]$Name, [bool]$Passed, [string]$Detail = '') {
    $status = if ($Passed) { 'PASS' } else { 'FAIL' }
    $script:failed = $script:failed -or (-not $Passed)
    $line = "$Name=$status"
    if ($Detail) { $line += " | $Detail" }
    Add-Line $line
}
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
    Add-Line ("DOTNET_EXIT=" + $code + " | " + $LogPath)
    [pscustomobject]@{ Output = $output; ExitCode = $code }
}
function Invoke-Script {
    param([string]$FilePath, [string[]]$Arguments)
    $oldPreference = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    try {
        $output = @(& (Get-Process -Id $PID).Path -NoProfile -ExecutionPolicy Bypass -File $FilePath @Arguments 2>&1 | ForEach-Object { $_.ToString() })
        $code = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = $oldPreference
    }
    [pscustomobject]@{ Output = $output; ExitCode = $code }
}
function Get-CoverageSummary([string]$Label, [string]$Directory) {
    $file = Get-ChildItem -LiteralPath $Directory -Recurse -File -Filter 'coverage.cobertura.xml' -ErrorAction SilentlyContinue |
        Sort-Object LastWriteTimeUtc -Descending | Select-Object -First 1
    if ($null -eq $file) {
        Add-Line "${Label}_COVERAGE=MISSING"
        return $null
    }
    [xml]$xml = [IO.File]::ReadAllText($file.FullName)
    $lineRate = [double]$xml.DocumentElement.GetAttribute('line-rate')
    $branchRate = [double]$xml.DocumentElement.GetAttribute('branch-rate')
    Add-Line "${Label}_COVERAGE=PASS | line=$lineRate branch=$branchRate | $($file.FullName)"
    return [pscustomobject]@{ LineRate = $lineRate; BranchRate = $branchRate; Path = $file.FullName }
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
    Add-Line 'EXPERT EXPORT - V1 REQUIRED ACCEPTANCE'
    Add-Line ('TIMESTAMP_UTC=' + (Get-Date).ToUniversalTime().ToString('o'))
    $repoPath = (Resolve-Path -LiteralPath $Repo).ProviderPath
    Add-Line ("REPOSITORY=" + $repoPath)
    if ([string]::IsNullOrWhiteSpace($ResultsRoot)) {
        $ResultsRoot = Join-Path 'D:\www' ('ExpertExport-V1Acceptance-' + (Get-Date -Format 'yyyyMMdd_HHmmss'))
    }
    $resultsRootResolved = [IO.Path]::GetFullPath($ResultsRoot)
    [IO.Directory]::CreateDirectory($resultsRootResolved) | Out-Null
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
    if ([string]::IsNullOrWhiteSpace($branch)) { throw 'Unable to determine current Git branch.' }
    if ($ExpectedBranch) {
        if ($branch -ne $ExpectedBranch) {
            Check 'EXPECTED_BRANCH' $false $branch
            throw "Unexpected branch. Expected $ExpectedBranch, found $branch."
        }
        Check 'EXPECTED_BRANCH' $true $branch
    }
    else {
        Add-Line 'EXPECTED_BRANCH=CURRENT | ' + $branch
    }
    if ($ExpectedHead) {
        if ($head -ne $ExpectedHead) {
            Check 'EXPECTED_HEAD' $false $head
            throw "Unexpected HEAD. Expected $ExpectedHead, found $head."
        }
        Check 'EXPECTED_HEAD' $true $head
    }
    if (-not $AllowDirty -and $dirty.Count -gt 0) { throw 'Worktree is dirty. Use -AllowDirty only after reviewing the existing changes.' }

    $contract = Join-Path $repoPath 'documents\automation\V1-Automation-Contract.md'
    if (-not (Test-Path -LiteralPath $contract -PathType Leaf)) {
        Check 'V1_AUTOMATION_CONTRACT' $false $contract
        throw "V1 automation contract not found: $contract"
    }
    Check 'V1_AUTOMATION_CONTRACT' $true $contract
    $contractText = [IO.File]::ReadAllText($contract)
    $requiredTokens = @('ProAutomation', 'submit', 'status', 'cancel', 'Start-ExpertExportJob', 'Get-ExpertExportJob', 'Stop-ExpertExportJob')
    $missing = @($requiredTokens | Where-Object { -not $contractText.Contains($_) })
    if ($missing.Count -gt 0) {
        Check 'V1_AUTOMATION_CONTRACT_TOKENS' $false ("missing=" + ($missing -join ','))
        throw 'V1 automation contract is incomplete.'
    }
    Check 'V1_AUTOMATION_CONTRACT_TOKENS' $true

    $restore = Invoke-DotNet -Arguments @('restore', 'ExpertExport.sln', '--locked-mode', '--verbosity', 'minimal') -LogPath (Join-Path $resultsRootResolved 'restore.log')
    Check 'RESTORE' ($restore.ExitCode -eq 0)
    if ($restore.ExitCode -ne 0) { throw 'Restore failed.' }

    $build = Invoke-DotNet -Arguments @('build', 'ExpertExport.sln', '--configuration', 'Release', '--no-restore', '--verbosity', 'minimal', '-p:TreatWarningsAsErrors=true', '-p:NuGetAudit=false') -LogPath (Join-Path $resultsRootResolved 'build.log')
    Check 'BUILD' ($build.ExitCode -eq 0)
    if ($build.ExitCode -ne 0) { throw 'Build failed.' }

    $engineDir = Join-Path $resultsRootResolved 'engines'
    $uiDir = Join-Path $resultsRootResolved 'ui'
    [IO.Directory]::CreateDirectory($engineDir) | Out-Null
    [IO.Directory]::CreateDirectory($uiDir) | Out-Null

    $engine = Invoke-DotNet -Arguments @(
        'test', 'tests/InventorExport.Engines.Tests/InventorExport.Engines.Tests.csproj',
        '--configuration', 'Release', '--no-build', '--no-restore',
        '--filter', $requiredFilter, '--collect:XPlat Code Coverage',
        '--results-directory', $engineDir, '--logger', 'trx;LogFileName=engine-v1.trx'
    ) -LogPath (Join-Path $resultsRootResolved 'engine-test.log')
    Check 'ENGINE_TEST_EXIT' ($engine.ExitCode -eq 0)

    $ui = Invoke-DotNet -Arguments @(
        'test', 'tests/InventorExport.UI.Tests/InventorExport.UI.Tests.csproj',
        '--configuration', 'Release', '--no-build', '--no-restore',
        '--filter', $requiredFilter, '--collect:XPlat Code Coverage',
        '--results-directory', $uiDir, '--logger', 'trx;LogFileName=ui-v1.trx'
    ) -LogPath (Join-Path $resultsRootResolved 'ui-test.log')
    Check 'UI_TEST_EXIT' ($ui.ExitCode -eq 0)

    $assertScript = Join-Path $repoPath 'scripts\tests\assert_required_trx.ps1'
    $engineTrx = Get-ChildItem -LiteralPath $engineDir -Recurse -File -Filter '*.trx' | Select-Object -First 1
    $uiTrx = Get-ChildItem -LiteralPath $uiDir -Recurse -File -Filter '*.trx' | Select-Object -First 1
    if ($null -eq $engineTrx) { throw 'Engine TRX is missing.' }
    if ($null -eq $uiTrx) { throw 'UI TRX is missing.' }
    $engineAssert = Invoke-Script -FilePath $assertScript -Arguments @('-TrxPath', $engineTrx.FullName)
    Add-Line ($engineAssert.Output -join [Environment]::NewLine)
    Check 'ENGINE_REQUIRED_TRX' ($engineAssert.ExitCode -eq 0)
    $uiAssert = Invoke-Script -FilePath $assertScript -Arguments @('-TrxPath', $uiTrx.FullName)
    Add-Line ($uiAssert.Output -join [Environment]::NewLine)
    Check 'UI_REQUIRED_TRX' ($uiAssert.ExitCode -eq 0)

    $engineCoverage = Get-CoverageSummary 'ENGINE' $engineDir
    $uiCoverage = Get-CoverageSummary 'UI' $uiDir
    Check 'COVERAGE_BASELINE' ($null -ne $engineCoverage -and $null -ne $uiCoverage)

    Add-Line 'INVENTOR_RUNTIME=PENDING'
    Add-Line 'PERFORMANCE_GATE=PENDING'
    Add-Line 'UIAUTOMATION_GATE=PENDING'
    Add-Line 'LATER_GATE=NOT_V1'
    Add-Line 'INSTALLER_GATE=PENDING_TASK60'
    Add-Line 'COVERAGE_THRESHOLD=NOT_SET_BEFORE_BASELINE'
    Add-Line 'COMMIT=NOT_PERFORMED'
    Add-Line 'PUSH=NOT_PERFORMED'
    Add-Line 'NEXT=Review Windows evidence, then run Inventor runtime and installer gates separately.'
}
catch {
    $failed = $true
    Add-Line ("ERROR=" + $_.Exception.Message)
    Add-Line 'NEXT=Stop, preserve evidence and report the exact failure.'
}
finally {
    if ($locationPushed) { Pop-Location }
    Add-Line ("RESULT=" + $(if ($failed) { 'FAIL' } else { 'PASS' }))
    if ($resultsRootResolved) { Add-Line ("RESULTS=" + $resultsRootResolved) }
    Add-Line ("UTC=" + (Get-Date).ToUniversalTime().ToString('o'))
    Write-ClipboardReport ($lines -join [Environment]::NewLine)
}

if ($failed) { exit 1 }
exit 0
