#requires -Version 7.0
[CmdletBinding()]
param(
    [string]$Repo = 'D:\Projects\Autodesk\Add-in\ExpertExport',
    [string]$OutputRoot = 'D:\www',
    [switch]$SkipBuild
)

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
$failed = $false
$evidenceDir = $null

function Add-Line([string]$Text) { $report.Add($Text) }
function Check([string]$Name, [bool]$Passed, [string]$Detail = '') {
    $status = if ($Passed) { 'PASS' } else { 'FAIL' }
    $script:failed = $script:failed -or (-not $Passed)
    $line = "$Name=$status"
    if ($Detail) { $line += " | $Detail" }
    Add-Line $line
    Write-Host $line
}
function Invoke-Logged([string]$Name, [string]$LogPath, [scriptblock]$Action) {
    Add-Line ''
    Add-Line "STEP: $Name"
    $previous = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    try {
        $output = & $Action 2>&1
        $code = $LASTEXITCODE
    }
    catch {
        $output = @($_.Exception.Message)
        $code = 1
    }
    finally {
        $ErrorActionPreference = $previous
    }
    $text = (@($output | ForEach-Object { "$_" }) -join [Environment]::NewLine)
    [IO.File]::WriteAllText($LogPath, $text, [Text.UTF8Encoding]::new($false))
    Add-Line ($text -split '\r?\n' | Where-Object { $_ -notmatch '^\s*$' } | Select-Object -Last 40)
    return [pscustomobject]@{ ExitCode = $code; Output = $text }
}

try {
    $repo = (Resolve-Path -LiteralPath $Repo).ProviderPath
    $stamp = Get-Date -Format 'yyyyMMdd-HHmmss-fff'
    $evidenceDir = Join-Path $OutputRoot "ExpertExport-Phase6-Source-$stamp"
    [IO.Directory]::CreateDirectory($evidenceDir) | Out-Null

    Add-Line 'EXPERT EXPORT - PHASE 6 SOURCE VERIFICATION'
    Add-Line "Timestamp: $((Get-Date).ToUniversalTime().ToString('o'))"
    Add-Line "Repository: $repo"
    Add-Line "Evidence: $evidenceDir"

    $dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
    Check 'DOTNET_AVAILABLE' ([bool]$dotnet) ($(if ($dotnet) { $dotnet.Source } else { 'not found' }))
    if (-not $dotnet) { throw 'dotnet is required.' }

    $head = (& git -C $repo rev-parse HEAD 2>&1 | Out-String).Trim()
    Check 'GIT_HEAD' ($head -match '^[0-9a-f]{40}$') $head
    $status = @(& git -C $repo status --short 2>&1)
    Add-Line "GIT_STATUS: $($status -join '; ')"

    . (Join-Path $repo 'installer/_version.ps1')
    $version = Assert-ExpertExportVersionConsistency -Root $repo
    Check 'VERSION_CONSISTENCY' ($version -match '^\d+\.\d+\.\d+$') $version

    $policy = Join-Path $repo 'scripts/security/validate_powershell_policy.ps1'
    $policyResult = Invoke-Logged 'PowerShell policy' (Join-Path $evidenceDir 'PowerShell-Policy.log') {
        & $policy -Root $repo
    }
    Check 'POWERSHELL_POLICY' ($policyResult.ExitCode -eq 0) "exit=$($policyResult.ExitCode)"

    $static = Join-Path $repo 'scripts/security/validate_ci_static.ps1'
    $staticResult = Invoke-Logged 'CI static validation' (Join-Path $evidenceDir 'CI-Static.log') {
        & $static -Root $repo
    }
    Check 'CI_STATIC' ($staticResult.ExitCode -eq 0) "exit=$($staticResult.ExitCode)"

    $docs = Join-Path $repo 'scripts/docs/verify_documentation.ps1'
    $docsResult = Invoke-Logged 'Documentation verification' (Join-Path $evidenceDir 'Documentation.log') {
        & $docs -Repo $repo -AllowDirty -AllowPendingReleaseTag
    }
    Check 'DOCUMENTATION' ($docsResult.ExitCode -eq 0) "exit=$($docsResult.ExitCode)"

    if (-not $SkipBuild) {
        $restore = Invoke-Logged 'dotnet restore' (Join-Path $evidenceDir 'Restore.log') {
            & dotnet restore (Join-Path $repo 'ExpertExport.sln') --locked-mode --verbosity minimal
        }
        Check 'RESTORE' ($restore.ExitCode -eq 0) "exit=$($restore.ExitCode)"

        $build = Invoke-Logged 'dotnet build' (Join-Path $evidenceDir 'Build.log') {
            & dotnet build (Join-Path $repo 'ExpertExport.sln') -c Release --no-restore --verbosity minimal -p:TreatWarningsAsErrors=true -p:NuGetAudit=false
        }
        Check 'BUILD' ($build.ExitCode -eq 0) "exit=$($build.ExitCode)"

        $testDir = Join-Path $evidenceDir 'TestResults'
        $test = Invoke-Logged 'dotnet test' (Join-Path $evidenceDir 'Tests.log') {
            & dotnet test (Join-Path $repo 'tests/InventorExport.Engines.Tests/InventorExport.Engines.Tests.csproj') -c Release --no-build --no-restore --logger "trx;LogFileName=unit-tests.trx" --results-directory $testDir
        }
        $passedMatch = [regex]::Match($test.Output, 'Passed:\s*(\d+)')
        $failedMatch = [regex]::Match($test.Output, 'Failed:\s*(\d+)')
        $passedCount = if ($passedMatch.Success) { [int]$passedMatch.Groups[1].Value } else { 0 }
        $failedCount = if ($failedMatch.Success) { [int]$failedMatch.Groups[1].Value } else { -1 }
        Check 'UNIT_TESTS' ($test.ExitCode -eq 0 -and $failedCount -eq 0 -and $passedCount -gt 0) "passed=$passedCount failed=$failedCount exit=$($test.ExitCode)"
    }
    else {
        Add-Line 'BUILD_AND_TESTS=SKIPPED'
    }

    $summary = [ordered]@{
        timestampUtc = (Get-Date).ToUniversalTime().ToString('o')
        repository = $repo
        head = $head
        version = $version
        result = if ($script:failed) { 'FAIL' } else { 'PASS' }
        evidenceDirectory = $evidenceDir
    }
    [IO.File]::WriteAllText((Join-Path $evidenceDir 'Summary.json'), ($summary | ConvertTo-Json -Depth 4), [Text.UTF8Encoding]::new($false))
}
catch {
    $script:failed = $true
    Add-Line "ERROR: $($_.Exception.Message)"
}
finally {
    Add-Line ''
    Add-Line ("RESULT: " + $(if ($script:failed) { 'FAIL' } else { 'PASS' }))
    if ($evidenceDir -and (Test-Path -LiteralPath $evidenceDir)) {
        Add-Line "EVIDENCE: $evidenceDir"
    }
    Add-Line "UTC: $((Get-Date).ToUniversalTime().ToString('o'))"
    $output = $report -join [Environment]::NewLine
    if ($evidenceDir -and (Test-Path -LiteralPath $evidenceDir)) {
        [IO.File]::WriteAllText((Join-Path $evidenceDir 'Report.txt'), $output, [Text.UTF8Encoding]::new($false))
    }
    Write-Host $output
    try { Set-Clipboard -Value $output -ErrorAction Stop; Write-Host 'CLIPBOARD: PASS' }
    catch { Write-Host 'CLIPBOARD: UNAVAILABLE' }
}
if ($script:failed) { throw 'Phase 6 source verification failed.' }
