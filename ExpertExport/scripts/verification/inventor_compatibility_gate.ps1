#requires -Version 7.0
[CmdletBinding()]
param(
    [string]$Repo = 'D:\Projects\Autodesk\Add-in\ExpertExport',
    [string]$OutputRoot = 'D:\www',
    [ValidateRange(2022, 2027)][int]$ExpectedYear = 2027,
    [string]$InventorExe = '',
    [string]$PluginRoot = '',
    [string]$Framework = '',
    [ValidateSet('', 'INSTALLED', 'NOT_INSTALLED')][string]$ExpectedVaultState = '',
    [string]$PositiveFixture = 'D:\projects\Autodesk\- samples\Autodesk\inventor-sheet-metal-punchtool-new-ide-files\Metric\DimpleSimple_Metric.ipt',
    [string]$PartFixture = '',
    [string]$AssemblyFixture = '',
    [string]$DrawingFixture = '',
    [int]$TimeoutSeconds = 300
)

# Runs the Phase 16 deployment/runtime verifier and the Phase 15 ribbon verifier
# against one Inventor version. No prompt, pause or append redirection is used.
$ErrorActionPreference = 'Stop'
$lines = [System.Collections.Generic.List[string]]::new()
$failed = $false
$evidenceDir = $null
$reportPath = $null

function Add-Line([string]$Text) {
    $lines.Add($(Get-Date -Format 'yyyy-MM-dd HH:mm:ss') + ' | ' + $Text)
    Write-Host $Text
}
function Check([string]$Name, [bool]$Passed, [string]$Detail = '') {
    if (-not $Passed) { $script:failed = $true }
    $status = if ($Passed) { 'PASS' } else { 'FAIL' }
    $line = "$Name=$status"
    if ($Detail) { $line += " | $Detail" }
    Add-Line $line
}
function Reset-InventorAfterRuntime {
    $processes = @(Get-Process -Name Inventor -ErrorAction SilentlyContinue)
    if ($processes.Count -eq 0) { Add-Line 'INVENTOR_RESET_BEFORE_RIBBON=PASS | already_stopped'; return }
    Add-Line ("INVENTOR_RESET_REQUESTED processes=" + $processes.Count)

    $app = $null
    try { $app = New-Object -ComObject Inventor.Application } catch {}
    if ($null -eq $app) { throw 'Inventor is running but COM attachment failed before ribbon reset.' }

    foreach ($document in @($app.Documents)) {
        $path = [string]$document.FullFileName
        $allowed = $path.StartsWith($OutputRoot, [StringComparison]::OrdinalIgnoreCase) -or
            [string]::Equals($path, $PositiveFixture, [StringComparison]::OrdinalIgnoreCase) -or
            [string]::Equals($path, $PartFixture, [StringComparison]::OrdinalIgnoreCase) -or
            [string]::Equals($path, $AssemblyFixture, [StringComparison]::OrdinalIgnoreCase) -or
            [string]::Equals($path, $DrawingFixture, [StringComparison]::OrdinalIgnoreCase)
        if (-not $allowed) { throw ("Inventor has a non-test document open before ribbon reset: " + $path) }
        try { $document.Close($true) } catch { Add-Line ('INVENTOR_RESET_DOCUMENT_CLOSE_WARNING=' + $_.Exception.Message) }
    }

    try { $app.Quit() } catch { Add-Line ('INVENTOR_RESET_QUIT_WARNING=' + $_.Exception.Message) }
    $watch = [Diagnostics.Stopwatch]::StartNew()
    do {
        Start-Sleep -Seconds 2
        $processes = @(Get-Process -Name Inventor -ErrorAction SilentlyContinue)
    } while ($processes.Count -gt 0 -and $watch.Elapsed.TotalSeconds -lt 30)

    if ($processes.Count -gt 0) {
        Add-Line 'INVENTOR_RESET_FORCE_STOP=only verified test documents were open'
        $processes | Stop-Process -Force -ErrorAction SilentlyContinue
        $watch.Restart()
        do {
            Start-Sleep -Seconds 1
            $processes = @(Get-Process -Name Inventor -ErrorAction SilentlyContinue)
        } while ($processes.Count -gt 0 -and $watch.Elapsed.TotalSeconds -lt 15)
    }
    if ($processes.Count -gt 0) { throw ('Inventor did not stop before ribbon verification: ' + (($processes | ForEach-Object Id) -join ',')) }
    Add-Line 'INVENTOR_RESET_BEFORE_RIBBON=PASS'
}

function Invoke-Verifier([string]$Name, [string]$ScriptPath, [hashtable]$Parameters, [string]$LogPath) {
    Add-Line "STEP=$Name"
    $output = @()
    $thrown = $null
    try { $output = @(& $ScriptPath @Parameters *>&1) }
    catch { $thrown = $_ }
    $text = (@($output | ForEach-Object { [string]$_ }) -join [Environment]::NewLine)
    [IO.File]::WriteAllText($LogPath, $text, [Text.UTF8Encoding]::new($false))
    $passed = ($null -eq $thrown) -and ($text -match 'RESULT:\s*PASS' -or $text -match 'RESULT=PASS')
    Check $Name $passed $(if ($thrown) { $thrown.Exception.Message } elseif (-not $passed) { 'verifier did not report PASS' } else { "log=$LogPath" })
    return $passed
}

try {
    $repoItem = Get-Item -LiteralPath $Repo -ErrorAction Stop
    $repoPath = [string]$repoItem.FullName
    if ([string]::IsNullOrWhiteSpace($repoPath)) { throw "Repository path could not be resolved: $Repo" }
    if ([string]::IsNullOrWhiteSpace($InventorExe)) { $InventorExe = "C:\Program Files\Autodesk\Inventor $ExpectedYear\Bin\Inventor.exe" }
    if ([string]::IsNullOrWhiteSpace($PluginRoot)) { $PluginRoot = "C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-$ExpectedYear" }
    if ([string]::IsNullOrWhiteSpace($Framework)) {
        $Framework = if ($ExpectedYear -le 2024) { 'net48' } elseif ($ExpectedYear -le 2026) { 'net8.0-windows' } else { 'net10.0-windows' }
    }
    $templateRoot = "C:\Users\Public\Documents\Autodesk\Inventor $ExpectedYear\Templates\en-US"
    if ([string]::IsNullOrWhiteSpace($PartFixture)) { $PartFixture = Join-Path $templateRoot 'Standard.ipt' }
    if ([string]::IsNullOrWhiteSpace($AssemblyFixture)) { $AssemblyFixture = Join-Path $templateRoot 'Standard.iam' }
    if ([string]::IsNullOrWhiteSpace($DrawingFixture)) { $DrawingFixture = Join-Path $templateRoot 'Standard.idw' }

    New-Item -ItemType Directory -Path $OutputRoot -Force | Out-Null
    $stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
    $runtimeTag = "Inventor$ExpectedYear"
    $evidenceDir = Join-Path $OutputRoot "ExpertExport-CompatibilityGate-$runtimeTag-$stamp"
    [IO.Directory]::CreateDirectory($evidenceDir) | Out-Null
    $reportPath = Join-Path $OutputRoot "ExpertExport-CompatibilityGate-Report-$runtimeTag-$stamp.txt"

    Add-Line 'EXPERT EXPORT - INVENTOR COMPATIBILITY GATE'
    Add-Line "REPOSITORY=$repoPath"
    Add-Line "EXPECTED_YEAR=$ExpectedYear"
    Add-Line "FRAMEWORK=$Framework"
    Add-Line "INVENTOR_EXE=$InventorExe"
    Add-Line "PLUGIN_ROOT=$PluginRoot"
    if (-not [string]::IsNullOrWhiteSpace($ExpectedVaultState)) { Add-Line "EXPECTED_VAULT_STATE=$ExpectedVaultState" }
    Add-Line "EVIDENCE=$evidenceDir"
    Add-Line ('SCRIPT_SHA256=' + (Get-FileHash -LiteralPath $PSCommandPath -Algorithm SHA256).Hash)

    $positiveFixtureSource = 'supplied'
    if (-not (Test-Path -LiteralPath $PositiveFixture -PathType Leaf) -and (Test-Path -LiteralPath $PartFixture -PathType Leaf)) {
        $PositiveFixture = $PartFixture
        $positiveFixtureSource = 'Standard.ipt fallback'
    }

    Check 'INVENTOR_EXECUTABLE' (Test-Path -LiteralPath $InventorExe -PathType Leaf) $InventorExe
    Check 'POSITIVE_FIXTURE' (Test-Path -LiteralPath $PositiveFixture -PathType Leaf) "$PositiveFixture | source=$positiveFixtureSource"
    Check 'ASSEMBLY_TEMPLATE' (Test-Path -LiteralPath $AssemblyFixture -PathType Leaf) $AssemblyFixture
    if (-not (Test-Path -LiteralPath $InventorExe -PathType Leaf)) { throw "Inventor executable not found: $InventorExe" }
    if (-not (Test-Path -LiteralPath $PositiveFixture -PathType Leaf)) { throw "Positive fixture not found: $PositiveFixture" }
    if (-not (Test-Path -LiteralPath $AssemblyFixture -PathType Leaf)) { throw "Assembly template not found: $AssemblyFixture" }

    $runtimeScript = Join-Path $repoPath 'scripts\verification\phase16_runtime_matrix_verify.ps1'
    $ribbonScript = Join-Path $repoPath 'scripts\verification\phase15_ribbon_runtime_verify.ps1'
    Check 'RUNTIME_VERIFIER_PRESENT' (Test-Path -LiteralPath $runtimeScript -PathType Leaf) $runtimeScript
    Check 'RIBBON_VERIFIER_PRESENT' (Test-Path -LiteralPath $ribbonScript -PathType Leaf) $ribbonScript
    if (-not (Test-Path -LiteralPath $runtimeScript -PathType Leaf)) { throw "Runtime verifier not found: $runtimeScript" }
    if (-not (Test-Path -LiteralPath $ribbonScript -PathType Leaf)) { throw "Ribbon verifier not found: $ribbonScript" }

    Add-Line 'STEP=SOURCE_BUILD'
    $buildLog = Join-Path $evidenceDir 'Source-Build.log'
    $buildOutput = @(& dotnet build (Join-Path $repoPath 'ExpertExport.sln') --configuration Release --nologo --verbosity minimal -p:TreatWarningsAsErrors=true -p:NuGetAudit=false 2>&1)
    $buildExit = $LASTEXITCODE
    $buildText = (@($buildOutput | ForEach-Object { [string]$_ }) -join [Environment]::NewLine)
    [IO.File]::WriteAllText($buildLog, $buildText, [Text.UTF8Encoding]::new($false))
    Check 'SOURCE_BUILD' ($buildExit -eq 0) "exit=$buildExit log=$buildLog"
    if ($buildExit -ne 0) { throw 'Solution build failed before runtime verification.' }

    $runtimePass = Invoke-Verifier 'RUNTIME_EXPORT_AND_DEPENDENCY' $runtimeScript @{
        Repo = $repoPath
        OutputRoot = $OutputRoot
        InventorExe = $InventorExe
        PluginRoot = $PluginRoot
        ExpectedYear = $ExpectedYear
        Framework = $Framework
        RuntimeTag = $runtimeTag
        ExpectedVaultState = $ExpectedVaultState
        PositiveFixture = $PositiveFixture
        AssemblyTemplate = $AssemblyFixture
        TimeoutSeconds = $TimeoutSeconds
    } (Join-Path $evidenceDir 'Runtime-Export-Dependency.log')

    if ($runtimePass) { Reset-InventorAfterRuntime }

    $ribbonPass = Invoke-Verifier 'RIBBON_RUNTIME' $ribbonScript @{
        Repo = $repoPath
        OutputRoot = $OutputRoot
        InventorExe = $InventorExe
        PartFixture = $PartFixture
        AssemblyFixture = $AssemblyFixture
        DrawingFixture = $DrawingFixture
        TimeoutSeconds = $TimeoutSeconds
    } (Join-Path $evidenceDir 'Ribbon-Runtime.log')

    $summary = [ordered]@{
        timestampUtc = (Get-Date).ToUniversalTime().ToString('o')
        repository = $repoPath
        inventorYear = $ExpectedYear
        framework = $Framework
        inventorExecutable = $InventorExe
        pluginRoot = $PluginRoot
        expectedVaultState = $ExpectedVaultState
        runtimeExportAndDependency = if ($runtimePass) { 'PASS' } else { 'FAIL' }
        ribbonRuntime = if ($ribbonPass) { 'PASS' } else { 'FAIL' }
        result = if ($failed) { 'FAIL' } else { 'PASS' }
        evidenceDirectory = $evidenceDir
    }
    [IO.File]::WriteAllText((Join-Path $evidenceDir 'Summary.json'), ($summary | ConvertTo-Json -Depth 4), [Text.UTF8Encoding]::new($false))
}
catch {
    $failed = $true
    Add-Line ('ERROR=' + $_.Exception.ToString())
}
finally {
    Add-Line ''
    Add-Line ('RESULT=' + $(if ($failed) { 'FAIL' } else { 'PASS' }))
    if ($evidenceDir) { Add-Line ('EVIDENCE=' + $evidenceDir) }
    Add-Line ('UTC=' + (Get-Date).ToUniversalTime().ToString('o'))
    if ([string]::IsNullOrWhiteSpace($reportPath)) {
        New-Item -ItemType Directory -Path $OutputRoot -Force | Out-Null
        $reportPath = Join-Path $OutputRoot ('ExpertExport-CompatibilityGate-Report-' + (Get-Date -Format 'yyyyMMdd_HHmmss') + '.txt')
    }
    $lines | Set-Content -LiteralPath $reportPath -Encoding utf8
    if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) { ($lines -join [Environment]::NewLine) | Set-Clipboard }
    Write-Host ('REPORT: ' + $reportPath)
    Write-Host 'CLIPBOARD: updated when Set-Clipboard is available.'
}

if ($failed) { throw 'Inventor compatibility gate failed.' }
