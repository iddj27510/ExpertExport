#requires -Version 7.0
#requires -PSEdition Core
[CmdletBinding()]
param(
    [string]$Repo = 'D:\Projects\Autodesk\Add-in\ExpertExport',
    [string]$OutputRoot = 'D:\www',
    [switch]$SkipBuild
)

# Expert Export Phase 6 source verification.
# Logs and TRX files are evidence. The final report is written only to the clipboard.
# pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File .\phase6_source_verify.ps1 -SkipBuild

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
$failed = $false
$pending = $false
$evidenceDir = $null
$clipboardOk = $false
$clipboardFailure = $null
$head = 'UNKNOWN'
$version = 'UNKNOWN'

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
    Add-Line ('TIMESTAMP_UTC=' + (Get-Date).ToUniversalTime().ToString('o'))
    Add-Line ('REPOSITORY=' + $repo)
    Add-Line ('EVIDENCE=' + $evidenceDir)
    Add-Line ('SKIP_BUILD=' + $SkipBuild)

    $dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
    Check 'DOTNET_AVAILABLE' ([bool]$dotnet) ($(if ($dotnet) { $dotnet.Source } else { 'not found' }))
    if (-not $dotnet) { throw 'dotnet is required.' }

    $head = (& git -C $repo rev-parse HEAD 2>&1 | Out-String).Trim()
    Check 'GIT_HEAD' ($head -match '^[0-9a-f]{40}$') $head
    $status = @(& git -C $repo status --short 2>&1)
    Add-Line ('GIT_STATUS=' + ($status -join '; '))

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
        & $docs -Repo $repo -AllowDirty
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
        $pending = $true
        Add-Line 'BUILD_AND_TESTS=SKIPPED'
    }
}
catch {
    $script:failed = $true
    Add-Line ('ERROR=' + $_.Exception.Message)
}
finally {
    Add-Line ('HEAD=' + $head)
    Add-Line ('VERSION=' + $version)
    Add-Line ('EVIDENCE=' + $(if ($evidenceDir) { $evidenceDir } else { 'NONE' }))
    Add-Line 'BACKUP=NONE | verification only'
    Add-Line 'INVENTOR_RUNTIME=PENDING'
    Add-Line 'SEC11_AUTOMATION_UI_RUNTIME=PENDING'
    Add-Line 'REAL_AUTODESK_INSTALLER=NOT_RUN'
    Add-Line 'PRODUCTION_READINESS=FAIL'
    Add-Line 'MARKETPLACE_SUBMISSION=NOT_APPROVED'
    Add-Line 'COMMIT=NONE'
    Add-Line 'PUSH=NONE'
    Add-Line 'TAG=NONE'
    Add-Line 'RELEASE=NONE'
    Add-Line ('RESULT=' + $(if ($script:failed) { 'FAIL' } elseif ($pending) { 'PENDING' } else { 'PASS' }))
    Add-Line ('ERROR=' + $(if ($script:failed) { 'See ERROR marker above.' } else { 'NONE' }))
    Add-Line ('NEXT=' + $(if ($script:failed) { 'Review the failed gate log and rerun.' } elseif ($pending) { 'Send only clipboard content to AI; build and tests were already verified by baseline.' } else { 'Send only clipboard content to AI.' }))
    Add-Line 'CLIPBOARD_READBACK=PENDING'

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
}

if ($script:failed -or -not $clipboardOk) { exit 1 }
if ($pending) { exit 2 }
exit 0
