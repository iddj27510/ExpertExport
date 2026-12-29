#requires -Version 7.0
[CmdletBinding()]
param(
    [string]$Repo = 'D:\Projects\Autodesk\Add-in\ExpertExport',
    [string]$OutputRoot = 'D:\www'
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
    try { $output = & $Action *>&1; $code = $LASTEXITCODE }
    catch { $output = @($_.Exception.Message); $code = 1 }
    finally { $ErrorActionPreference = $previous }
    $text = (@($output | ForEach-Object { "$_" }) -join [Environment]::NewLine)
    [IO.File]::WriteAllText($LogPath, $text, [Text.UTF8Encoding]::new($false))
    Add-Line ($text -split '\r?\n' | Where-Object { $_ -notmatch '^\s*$' } | Select-Object -Last 60)
    return [pscustomobject]@{ ExitCode = $code; Output = $text }
}
function Get-TrxCounters([string]$Path) {
    if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) { return $null }
    $xml = [xml](Get-Content -LiteralPath $Path -Raw)
    $counters = $xml.TestRun.ResultSummary.Counters
    return [pscustomobject]@{
        Total = [int]$counters.total
        Passed = [int]$counters.passed
        Failed = [int]$counters.failed
    }
}

try {
    $repo = (Resolve-Path -LiteralPath $Repo).ProviderPath
    $stamp = Get-Date -Format 'yyyyMMdd-HHmmss-fff'
    $evidenceDir = Join-Path $OutputRoot "ExpertExport-Phase14-Source-$stamp"
    [IO.Directory]::CreateDirectory($evidenceDir) | Out-Null
    Add-Line 'EXPERT EXPORT - PHASE 14 INVENTOR THEME SOURCE VERIFICATION'
    Add-Line "Timestamp: $((Get-Date).ToUniversalTime().ToString('o'))"
    Add-Line "Repository: $repo"
    Add-Line "Evidence: $evidenceDir"

    $baseRoot = Join-Path $evidenceDir 'base'
    [IO.Directory]::CreateDirectory($baseRoot) | Out-Null
    $baseResult = Invoke-Logged 'Phase 6 source verification' (Join-Path $evidenceDir 'Base-Source-Verification.log') {
        & (Join-Path $repo 'scripts/verification/phase6_source_verify.ps1') -Repo $repo -OutputRoot $baseRoot
    }
    Check 'BASE_SOURCE_VERIFICATION' ($baseResult.ExitCode -eq 0) "exit=$($baseResult.ExitCode)"
    if ($baseResult.ExitCode -ne 0) { throw 'Base source verification failed.' }

    $uiTestDir = Join-Path $evidenceDir 'TestResults'
    [IO.Directory]::CreateDirectory($uiTestDir) | Out-Null
    $uiTestResult = Invoke-Logged 'UI theme tests' (Join-Path $evidenceDir 'UI-Tests.log') {
        & dotnet test (Join-Path $repo 'tests/InventorExport.UI.Tests/InventorExport.UI.Tests.csproj') -c Release --no-build --no-restore --logger "trx;LogFileName=ui-tests.trx" --results-directory $uiTestDir
    }
    Check 'UI_TESTS' ($uiTestResult.ExitCode -eq 0) "exit=$($uiTestResult.ExitCode)"
    if ($uiTestResult.ExitCode -ne 0) { throw 'UI theme tests failed.' }

    $xamlFiles = @(Get-ChildItem -LiteralPath (Join-Path $repo 'src/Common/UI') -Recurse -File -Filter '*.xaml' | Where-Object { $_.FullName -notmatch '\\(bin|obj)\\' })
    $hexMatches = @($xamlFiles | Select-String -Pattern '#[0-9A-Fa-f]{6,8}')
    Check 'NO_XAML_HEX_COLORS' ($hexMatches.Count -eq 0) (($hexMatches | ForEach-Object { "$($_.Path):$($_.LineNumber):$($_.Line.Trim())" }) -join ' || ')

    $namedBrushMatches = @($xamlFiles | Select-String -Pattern '(Background|Foreground|BorderBrush|Fill|Stroke)="(White|Black|DimGray|DarkGreen|DarkRed)"')
    Check 'NO_XAML_NAMED_COLOR_BRUSHES' ($namedBrushMatches.Count -eq 0) (($namedBrushMatches | ForEach-Object { "$($_.Path):$($_.LineNumber):$($_.Line.Trim())" }) -join ' || ')

    $runtimeCs = @(Get-ChildItem -LiteralPath (Join-Path $repo 'src/Common/UI') -Recurse -File -Filter '*.cs' | Where-Object { $_.FullName -notmatch '\\(bin|obj)\\' })
    $hardRgbMatches = @($runtimeCs | Select-String -Pattern 'Color\.FromRgb\(\s*(0x[0-9A-Fa-f]+|[0-9]+)')
    Check 'NO_HARDCODED_RGB_IN_UI' ($hardRgbMatches.Count -eq 0) (($hardRgbMatches | ForEach-Object { "$($_.Path):$($_.LineNumber):$($_.Line.Trim())" }) -join ' || ')

    $hardBrushMatches = @($runtimeCs | Select-String -Pattern 'Brushes\.(White|Black|DimGray|DarkGreen|DarkRed)|Colors\.(White|Black)')
    Check 'NO_HARDCODED_NAMED_BRUSHES_IN_UI' ($hardBrushMatches.Count -eq 0) (($hardBrushMatches | ForEach-Object { "$($_.Path):$($_.LineNumber):$($_.Line.Trim())" }) -join ' || ')

    $themeText = Get-Content -LiteralPath (Join-Path $repo 'src/Common/UI/InventorThemeService.cs') -Raw
    $requiredResources = @(
        'EE.WindowBackground', 'EE.ControlBackground', 'EE.SecondaryBackground', 'EE.HeaderBackground',
        'EE.AlternatingRowBackground', 'EE.Foreground', 'EE.MutedForeground', 'EE.Border', 'EE.Accent',
        'EE.AccentForeground', 'EE.Success', 'EE.SuccessForeground', 'EE.SuccessBackground',
        'EE.Warning', 'EE.WarningForeground', 'EE.WarningBackground', 'EE.Error', 'EE.ErrorForeground',
        'EE.ErrorBackground', 'EE.DisabledBackground', 'EE.DisabledForeground', 'EE.SelectionOverlay',
        'EE.TooltipBackground', 'EE.OverlayBackground'
    )
    $missingResources = @($requiredResources | Where-Object { -not $themeText.Contains('"' + $_ + '"') })
    Check 'THEME_RESOURCE_KEYS' ($missingResources.Count -eq 0) ("missing=" + ($missingResources -join ','))

    $windowFiles = @($runtimeCs | Where-Object { (Get-Content -LiteralPath $_.FullName -Raw) -match ':\s*Window\b' })
    $unthemedWindows = @($windowFiles | Where-Object { -not (Get-Content -LiteralPath $_.FullName -Raw).Contains('InventorThemeService.Apply(this)') })
    Check 'ALL_WINDOWS_APPLY_THEME' ($unthemedWindows.Count -eq 0) (($unthemedWindows | ForEach-Object { $_.FullName }) -join ' || ')

    $runtimeThemeScript = Join-Path $repo 'scripts/verification/phase14_theme_runtime_verify.ps1'
    $runtimeThemeText = if (Test-Path -LiteralPath $runtimeThemeScript -PathType Leaf) { Get-Content -LiteralPath $runtimeThemeScript -Raw } else { '' }
    Check 'THEME_RUNTIME_AUTOMATION_MARKERS' ($runtimeThemeText.Contains('PrintWindow') -and $runtimeThemeText.Contains('BitBlt') -and $runtimeThemeText.Contains('AutomationElement')) $runtimeThemeScript

    $baseEvidence = Get-ChildItem -LiteralPath $baseRoot -Directory -Filter 'ExpertExport-Phase6-Source-*' | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    $baseCounters = if ($baseEvidence) { Get-TrxCounters (Join-Path $baseEvidence.FullName 'TestResults\unit-tests.trx') } else { $null }
    $uiCounters = Get-TrxCounters (Join-Path $uiTestDir 'ui-tests.trx')
    if ($baseCounters -and $uiCounters) {
        $total = $baseCounters.Total + $uiCounters.Total
        $passed = $baseCounters.Passed + $uiCounters.Passed
        $failedCount = $baseCounters.Failed + $uiCounters.Failed
        Check 'UNIT_TEST_COUNTERS' ($failedCount -eq 0 -and $passed -eq $total) "total=$total passed=$passed failed=$failedCount"
    }
    else {
        Check 'UNIT_TEST_COUNTERS' $false 'TRX counters were not found.'
    }
}
catch {
    $script:failed = $true
    Add-Line "ERROR: $($_.Exception.Message)"
}
finally {
    Add-Line ''
    Add-Line ("RESULT: " + $(if ($script:failed) { 'FAIL' } else { 'PASS' }))
    if ($evidenceDir) { Add-Line "EVIDENCE: $evidenceDir" }
    Add-Line "UTC: $((Get-Date).ToUniversalTime().ToString('o'))"
    $output = $report -join [Environment]::NewLine
    if ($evidenceDir) { [IO.File]::WriteAllText((Join-Path $evidenceDir 'Report.txt'), $output, [Text.UTF8Encoding]::new($false)) }
    Write-Host $output
    try { Set-Clipboard -Value $output -ErrorAction Stop; Write-Host 'CLIPBOARD: PASS' }
    catch { Write-Host 'CLIPBOARD: UNAVAILABLE' }
}
if ($script:failed) { throw 'Phase 14 theme source verification failed.' }
