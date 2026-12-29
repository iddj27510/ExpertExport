#requires -Version 5.1
# Generic Phase 16 deployment/runtime verifier for one clean Inventor VM.
# Select the Inventor year, matching target framework, executable, plugin root and fixtures.
# The script builds, deploys, verifies positive DXF/STEP/PDF exports and missing-reference safety,
# preserves Inventor UI state and writes timestamped evidence. It never prompts or pauses.
[CmdletBinding()]
param(
    [string]$Repo = 'D:\projects\Autodesk\Add-in\ExpertExport',
    [string]$OutputRoot = 'D:\www',
    [string]$InventorExe = 'C:\Program Files\Autodesk\Inventor 2027\Bin\Inventor.exe',
    [string]$PluginRoot = 'C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2027',
    [ValidateRange(2022, 2027)][int]$ExpectedYear = 2027,
    [ValidateSet('net48', 'net8.0-windows', 'net10.0-windows')][string]$Framework = 'net10.0-windows',
    [string]$RuntimeTag = 'Inventor2027',
    [ValidateSet('', 'INSTALLED', 'NOT_INSTALLED')][string]$ExpectedVaultState = '',
    [string]$PositiveFixture = 'D:\projects\Autodesk\- samples\Autodesk\inventor-sheet-metal-punchtool-new-ide-files\Metric\DimpleSimple_Metric.ipt',
    [string]$AssemblyTemplate = 'C:\Users\Public\Documents\Autodesk\Inventor 2027\Templates\en-US\Standard.iam',
    [int]$TimeoutSeconds = 300
)

$ErrorActionPreference = 'Stop'
$lines = [System.Collections.Generic.List[string]]::new()
$failed = $false
$evidenceDir = $null
$reportPath = $null
$publishRoot = $null
$inventor = $null
$originalSilentOperation = $null
$originalScreenUpdating = $null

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
function Invoke-Dotnet([string[]]$Arguments, [string]$LogPath) {
    $oldPreference = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    try {
        $output = & dotnet @Arguments 2>&1
        $code = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = $oldPreference
    }
    $text = (@($output | ForEach-Object { $_.ToString() }) -join [Environment]::NewLine)
    [IO.File]::WriteAllText($LogPath, $text, [Text.UTF8Encoding]::new($false))
    return [pscustomobject]@{ ExitCode = $code; Output = $text }
}
function Wait-Job([string]$Id, [int]$Timeout = 300) {
    $watch = [Diagnostics.Stopwatch]::StartNew()
    do {
        $job = Get-ExpertExportJob -Id $Id
        Add-Line "JOB_POLL id=$Id status=$($job.status) error=$($job.lastError) elapsed=$([int]$watch.Elapsed.TotalSeconds)s"
        if ($job.status -in @('Pending', 'Processing', 'CancelRequested')) { Start-Sleep -Seconds 2 }
    } while ($job.status -in @('Pending', 'Processing', 'CancelRequested') -and $watch.Elapsed.TotalSeconds -lt $Timeout)
    return $job
}
function New-AssemblyFixture([string]$Path, [string]$PartPath) {
    $document = $null
    try {
        Copy-Item -LiteralPath $AssemblyTemplate -Destination $Path -Force
        $document = $inventor.Documents.Open($Path, $true)
        if ($null -eq $document) { throw 'Inventor returned no assembly document.' }
        $definition = $document.ComponentDefinition
        if ($null -eq $definition) { throw 'Assembly ComponentDefinition is null.' }
        $occurrences = $definition.Occurrences
        if ($null -eq $occurrences) { throw 'Assembly Occurrences collection is null.' }
        $matrix = $inventor.TransientGeometry.CreateMatrix()
        $occurrence = $occurrences.Add($PartPath, $matrix)
        if ($null -eq $occurrence) { throw 'Inventor returned no occurrence.' }
        $document.Save()
    }
    finally {
        if ($null -ne $document) {
            try { $document.Close($true) } catch { Add-Line ('FIXTURE_CLOSE_WARNING=' + $_.Exception.Message) }
        }
    }
}
function Close-EvidenceDocuments {
    foreach ($document in @($inventor.Documents)) {
        try {
            $path = [string]$document.FullFileName
            if ($path.StartsWith($evidenceDir, [StringComparison]::OrdinalIgnoreCase) -or
                [string]::Equals($path, $PositiveFixture, [StringComparison]::OrdinalIgnoreCase)) {
                $document.Close($true)
                Add-Line ('INVENTOR_TEST_DOCUMENT_CLOSED=' + $path)
            }
        }
        catch { Add-Line ('EVIDENCE_DOCUMENT_CLOSE_WARNING=' + $_.Exception.Message) }
    }
}
function Stop-InventorForDeployment {
    $processes = @(Get-Process -Name Inventor -ErrorAction SilentlyContinue)
    if ($processes.Count -eq 0) { return }
    Add-Line ("INVENTOR_STOP_REQUESTED processes=" + $processes.Count)

    $app = $null
    try { $app = New-Object -ComObject Inventor.Application } catch { }
    if ($null -eq $app) { throw 'Inventor is running but COM attachment failed; close Inventor manually and rerun.' }

    $blocked = [System.Collections.Generic.List[string]]::new()
    foreach ($document in @($app.Documents)) {
        try {
            $path = [string]$document.FullFileName
            $allowed = $path.StartsWith($OutputRoot, [StringComparison]::OrdinalIgnoreCase) -or
                [string]::Equals($path, $PositiveFixture, [StringComparison]::OrdinalIgnoreCase)
            if ($allowed) {
                $document.Close($true)
                Add-Line ('INVENTOR_TEST_DOCUMENT_CLOSED=' + $path)
            }
            else {
                $blocked.Add($path)
            }
        }
        catch { Add-Line ('INVENTOR_DOCUMENT_CHECK_WARNING=' + $_.Exception.Message) }
    }
    if ($blocked.Count -gt 0) {
        throw ('Inventor has non-test documents open; close them manually and rerun: ' + ($blocked -join '; '))
    }

    $app.Quit()
    $watch = [Diagnostics.Stopwatch]::StartNew()
    do {
        Start-Sleep -Seconds 2
        $processes = @(Get-Process -Name Inventor -ErrorAction SilentlyContinue)
    } while ($processes.Count -gt 0 -and $watch.Elapsed.TotalSeconds -lt 30)
    if ($processes.Count -gt 0) {
        Add-Line ("INVENTOR_QUIT_TIMEOUT=" + (($processes | ForEach-Object { $_.Id }) -join ','))
        Add-Line 'INVENTOR_FORCE_STOP_REQUESTED=only test documents were open'
        $processes | Stop-Process -Force -ErrorAction Stop
        $watch.Restart()
        do {
            Start-Sleep -Seconds 1
            $processes = @(Get-Process -Name Inventor -ErrorAction SilentlyContinue)
        } while ($processes.Count -gt 0 -and $watch.Elapsed.TotalSeconds -lt 15)
    }
    if ($processes.Count -gt 0) {
        throw ('Inventor did not exit after Quit and force-stop; remaining PIDs: ' + (($processes | ForEach-Object { $_.Id }) -join ','))
    }
    Add-Line 'INVENTOR_STOPPED_FOR_DEPLOY=PASS'
}
# EXPERTEXPORT_R0_LOG_FILTER_V1
function Get-ActivationLinesSince {
    param([string]$Path, [DateTimeOffset]$Since)
    if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) { return @() }
    $result = [System.Collections.Generic.List[string]]::new()
    foreach ($line in [IO.File]::ReadAllLines($Path)) {
        $match = [regex]::Match($line, '^(\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(?:\.\d+)?(?:Z|[+-]\d{2}:\d{2}))')
        if (-not $match.Success) { continue }
        $timestamp = [DateTimeOffset]::MinValue
        if ([DateTimeOffset]::TryParse($match.Groups[1].Value, [Globalization.CultureInfo]::InvariantCulture, [Globalization.DateTimeStyles]::None, [ref]$timestamp) -and $timestamp -ge $Since) {
            $result.Add($line)
        }
    }
    return $result.ToArray()
}
function Write-FinalReport {
    if ([string]::IsNullOrWhiteSpace($reportPath)) { return }
    $lines | Set-Content -LiteralPath $reportPath -Encoding utf8
    if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) {
        ($lines -join [Environment]::NewLine) | Set-Clipboard
    }
    Write-Host ('REPORT: ' + $reportPath)
    Write-Host 'CLIPBOARD: updated when Set-Clipboard is available.'
}

try {
    $repoPath = (Resolve-Path -LiteralPath $Repo).ProviderPath
    New-Item -ItemType Directory -Path $OutputRoot -Force | Out-Null
    $stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
    $evidenceDir = Join-Path $OutputRoot ('ExpertExport-Phase16-Runtime-' + $RuntimeTag + '-' + $stamp)
    $publishRoot = Join-Path $OutputRoot ('ExpertExport-Phase16-Publish-' + $RuntimeTag + '-' + $stamp)
    $reportPath = Join-Path $OutputRoot ('ExpertExport-Phase16-Runtime-Report-' + $RuntimeTag + '-' + $stamp + '.txt')
    New-Item -ItemType Directory -Path $evidenceDir -Force | Out-Null

    $currentScriptName = [IO.Path]::GetFileName($PSCommandPath)
    Get-ChildItem -LiteralPath $OutputRoot -Filter 'ExpertExport-Phase16-Runtime-*.ps1' -File |
        Where-Object { $_.Name -ne $currentScriptName } |
        Remove-Item -Force

    Add-Line ('EXPERT EXPORT - PHASE 16 DEPLOY AND INVENTOR ' + $ExpectedYear + ' RUNTIME VERIFICATION')
    Add-Line ('TIMESTAMP_UTC=' + (Get-Date).ToUniversalTime().ToString('o'))
    Add-Line ('EXPECTED_FRAMEWORK=' + $Framework)
    Add-Line ('REPOSITORY=' + $repoPath)
    Add-Line ('EVIDENCE=' + $evidenceDir)
    Add-Line ('SCRIPT_SHA256=' + (Get-FileHash -LiteralPath $PSCommandPath -Algorithm SHA256).Hash)
    $expectedFramework = if ($ExpectedYear -le 2024) { 'net48' } elseif ($ExpectedYear -le 2026) { 'net8.0-windows' } else { 'net10.0-windows' }
    Check 'FRAMEWORK_YEAR_MAPPING' ($Framework -eq $expectedFramework) "year=$ExpectedYear framework=$Framework expected=$expectedFramework"
    if ($Framework -ne $expectedFramework) { throw 'The selected framework does not match the Inventor year compatibility mapping.' }

    Check 'POSITIVE_FIXTURE' (Test-Path -LiteralPath $PositiveFixture -PathType Leaf) $PositiveFixture
    Check 'ASSEMBLY_TEMPLATE' (Test-Path -LiteralPath $AssemblyTemplate -PathType Leaf) $AssemblyTemplate
    Check 'INVENTOR_EXECUTABLE' (Test-Path -LiteralPath $InventorExe -PathType Leaf) $InventorExe
    if (-not (Test-Path -LiteralPath $PositiveFixture -PathType Leaf)) { throw "Positive fixture not found: $PositiveFixture" }
    if (-not (Test-Path -LiteralPath $AssemblyTemplate -PathType Leaf)) { throw "Assembly template not found: $AssemblyTemplate" }
    if (-not (Test-Path -LiteralPath $InventorExe -PathType Leaf)) { throw "Inventor executable not found: $InventorExe" }

    $runningInventor = @(Get-Process -Name Inventor -ErrorAction SilentlyContinue)
    Add-Line ("INVENTOR_PROCESSES=" + $runningInventor.Count)

    $publishLog = Join-Path $evidenceDir 'Publish.log'
    $publish = Invoke-Dotnet @(
        'publish', (Join-Path $repoPath 'src\MainAddIn\InventorExport.MainAddIn.csproj'),
        '--configuration', 'Release', '--framework', $Framework, '--no-restore',
        '--output', $publishRoot, '--nologo', '--verbosity', 'minimal',
        '-p:TreatWarningsAsErrors=true', '-p:NuGetAudit=false'
    ) $publishLog
    Check 'PUBLISH' ($publish.ExitCode -eq 0) "exit=$($publish.ExitCode) log=$publishLog"
    if ($publish.ExitCode -ne 0) { throw 'Publish failed.' }

    $required = @(
        'InventorExport.MainAddIn.dll', 'InventorExport.Core.dll', 'InventorExport.UI.dll',
        'InventorExport.Engines.dll', 'InventorExport.MainAddIn.deps.json', 'ExpertExport.Inventor.addin'
    )
    foreach ($name in $required) {
        Check ('PUBLISH_FILE_' + $name) (Test-Path -LiteralPath (Join-Path $publishRoot $name) -PathType Leaf) $name
    }

    $builtHash = (Get-FileHash -LiteralPath (Join-Path $publishRoot 'InventorExport.MainAddIn.dll') -Algorithm SHA256).Hash
    $deployedDll = Join-Path $PluginRoot 'InventorExport.MainAddIn.dll'
    $deployedHash = if (Test-Path -LiteralPath $deployedDll -PathType Leaf) { (Get-FileHash -LiteralPath $deployedDll -Algorithm SHA256).Hash } else { 'MISSING' }
    $missingDeployed = @($required | Where-Object { -not (Test-Path -LiteralPath (Join-Path $PluginRoot $_) -PathType Leaf) })
    $hashMismatches = [System.Collections.Generic.List[string]]::new()
    foreach ($name in $required) {
        $sourceFile = Join-Path $publishRoot $name
        $deployedFile = Join-Path $PluginRoot $name
        if (-not (Test-Path -LiteralPath $deployedFile -PathType Leaf)) { continue }
        $sourceHash = (Get-FileHash -LiteralPath $sourceFile -Algorithm SHA256).Hash
        $targetHash = (Get-FileHash -LiteralPath $deployedFile -Algorithm SHA256).Hash
        if ($sourceHash -ne $targetHash) {
            $hashMismatches.Add($name + ' | built=' + $sourceHash + ' | deployed=' + $targetHash)
        }
    }
    $deploymentCurrent = ($deployedHash -eq $builtHash) -and ($missingDeployed.Count -eq 0) -and ($hashMismatches.Count -eq 0)
    Add-Line ('BUILT_MAINADDIN_SHA256=' + $builtHash)
    Add-Line ('DEPLOYED_MAINADDIN_SHA256=' + $deployedHash)
    Add-Line ('MISSING_DEPLOYED_FILES=' + ($missingDeployed -join ','))
    Add-Line ('DEPLOYED_HASH_MISMATCHES=' + $hashMismatches.Count)
    foreach ($mismatch in $hashMismatches) { Add-Line ('DEPLOYED_HASH_MISMATCH=' + $mismatch) }

    if ($runningInventor.Count -gt 0) {
        Stop-InventorForDeployment
        $runningInventor = @(Get-Process -Name Inventor -ErrorAction SilentlyContinue)
        Check 'INVENTOR_CLOSED_BEFORE_RUNTIME' ($runningInventor.Count -eq 0) ("running=$($runningInventor.Count)")
        if ($runningInventor.Count -gt 0) { throw 'Inventor is still running before runtime verification.' }
    }

    if ($deploymentCurrent) {
        Check 'DEPLOYMENT_REUSED' $true 'all required deployed files match the new build'
    }
    else {
        Stop-InventorForDeployment
        $runningInventor = @(Get-Process -Name Inventor -ErrorAction SilentlyContinue)
        Check 'INVENTOR_CLOSED_BEFORE_DEPLOY' ($runningInventor.Count -eq 0) ("running=$($runningInventor.Count)")
        if ($runningInventor.Count -gt 0) { throw 'Inventor is still running after the safe stop attempt; no process was force-closed.' }

        $backupZip = Join-Path $OutputRoot ('ExpertExport-Phase16-PluginBackup-' + $RuntimeTag + '-' + $stamp + '.zip')
        if (Test-Path -LiteralPath $PluginRoot -PathType Container) {
            Compress-Archive -Path (Join-Path $PluginRoot '*') -DestinationPath $backupZip -CompressionLevel Optimal
            Check 'PLUGIN_BACKUP' (Test-Path -LiteralPath $backupZip -PathType Leaf) $backupZip
        }
        else {
            Add-Line 'PLUGIN_BACKUP=NO_EXISTING_DEPLOYMENT'
        }

        if (Test-Path -LiteralPath $PluginRoot -PathType Container) { Remove-Item -LiteralPath $PluginRoot -Recurse -Force }
        New-Item -ItemType Directory -Path $PluginRoot -Force | Out-Null
        Get-ChildItem -LiteralPath $publishRoot | Copy-Item -Destination $PluginRoot -Recurse -Force
        foreach ($name in $required) {
            Check ('DEPLOY_FILE_' + $name) (Test-Path -LiteralPath (Join-Path $PluginRoot $name) -PathType Leaf) $name
            $sourceHash = (Get-FileHash -LiteralPath (Join-Path $publishRoot $name) -Algorithm SHA256).Hash
            $targetHash = (Get-FileHash -LiteralPath (Join-Path $PluginRoot $name) -Algorithm SHA256).Hash
            Check ('DEPLOYED_HASH_' + $name) ($sourceHash -eq $targetHash) "built=$sourceHash deployed=$targetHash"
        }
        $deployedHash = (Get-FileHash -LiteralPath $deployedDll -Algorithm SHA256).Hash
        Add-Line ('DEPLOYED_MAINADDIN_SHA256=' + $deployedHash)
        Check 'DEPLOYED_HASH_MATCHES_BUILD' ($builtHash -eq $deployedHash)
    }

    $cli = Join-Path $repoPath 'src\Automation\ExpertExport.Automation.Cli\bin\Release\net8.0\ExpertExport.Automation.Cli.dll'
    Check 'AUTOMATION_CLI' (Test-Path -LiteralPath $cli -PathType Leaf) $cli
    if (-not (Test-Path -LiteralPath $cli -PathType Leaf)) { throw "Automation CLI not found: $cli" }
    $env:EXPERTEXPORT_AUTOMATION_CLI = $cli
    Import-Module (Join-Path $repoPath 'scripts\automation\ExpertExport.Automation.psd1') -Force

    $activationLogDirectory = Join-Path $env:LOCALAPPDATA 'ExpertExport\logs'
    $activationLog = Join-Path $activationLogDirectory ('ExpertExport-' + (Get-Date -Format 'yyyy-MM-dd') + '.log')
    Add-Line ('ACTIVATION_LOG_PATH=' + $activationLog)
    $activationStartUtc = [DateTimeOffset]::UtcNow.AddSeconds(-5)
    $activationStartLines = if (Test-Path -LiteralPath $activationLog -PathType Leaf) { @(Get-Content -LiteralPath $activationLog).Count } else { 0 }
    Add-Line ('ACTIVATION_LOG_START_UTC=' + $activationStartUtc.ToString('o'))

    $existingInventorProcesses = @(Get-Process -Name Inventor -ErrorAction SilentlyContinue)
    if ($existingInventorProcesses.Count -eq 0) {
        Start-Process -FilePath $InventorExe | Out-Null
        Add-Line 'INVENTOR_STARTED_BY_SCRIPT=True'
    }
    else {
        Add-Line ('INVENTOR_STARTED_BY_SCRIPT=False | existing=' + $existingInventorProcesses.Count)
    }
    $watch = [Diagnostics.Stopwatch]::StartNew()
    do {
        Start-Sleep -Seconds 2
        try { $inventor = New-Object -ComObject Inventor.Application } catch { $inventor = $null }
    } while ($null -eq $inventor -and $watch.Elapsed.TotalSeconds -lt 120)
    if ($null -ne $inventor) { $inventor.Visible = $true }
    Check 'INVENTOR_COM_READY' ($null -ne $inventor) $(if ($inventor) { [string]$inventor.SoftwareVersion } else { 'not ready' })
    if ($null -eq $inventor) { throw 'Inventor COM application could not be started.' }

    $activationWatch = [Diagnostics.Stopwatch]::StartNew()
    do {
        $currentActivationLines = @(Get-ActivationLinesSince -Path $activationLog -Since $activationStartUtc)
        $activationText = $currentActivationLines -join [Environment]::NewLine
        if ($activationText -match 'SystemDetection:') { break }
        Start-Sleep -Seconds 2
    } while ($activationWatch.Elapsed.TotalSeconds -lt 60)
    $currentActivationLines = @(Get-ActivationLinesSince -Path $activationLog -Since $activationStartUtc)
    $activationText = $currentActivationLines -join [Environment]::NewLine
    $detectionMatches = [regex]::Matches($activationText, '(?m)^.*SystemDetection:.*$')
    $detectionLine = if ($detectionMatches.Count -gt 0) { $detectionMatches[$detectionMatches.Count - 1].Value.Trim() } else { '' }
    Check 'SYSTEM_DETECTION_LOG' (-not [string]::IsNullOrWhiteSpace($detectionLine)) $detectionLine
    $yearMatch = [regex]::Match($detectionLine, 'Inventor=(\d{4})')
    $detectedYear = if ($yearMatch.Success) { [int]$yearMatch.Groups[1].Value } else { 0 }
    Check ('INVENTOR_' + $ExpectedYear + '_DETECTED') ($detectedYear -eq $ExpectedYear) "expected=$ExpectedYear year=$detectedYear"
    $vaultMatch = [regex]::Match($detectionLine, 'Vault=(INSTALLED|NOT_INSTALLED)')
    $detectedVaultState = if ($vaultMatch.Success) { $vaultMatch.Groups[1].Value } else { 'UNKNOWN' }
    Add-Line ('VAULT_DETECTED=' + $detectedVaultState)
    if (-not [string]::IsNullOrWhiteSpace($ExpectedVaultState)) {
        Check 'VAULT_STATE' ($detectedVaultState -eq $ExpectedVaultState) "expected=$ExpectedVaultState actual=$detectedVaultState"
    }

    $originalSilentOperation = [bool]$inventor.SilentOperation
    $originalScreenUpdating = [bool]$inventor.ScreenUpdating
    $inventor.SilentOperation = $true
    $inventor.ScreenUpdating = $false
    Check 'INVENTOR_SILENT_OPERATION' ([bool]$inventor.SilentOperation) "previous=$originalSilentOperation"

    $requiredCommands = @('Start-ExpertExportJob', 'Get-ExpertExportJob', 'Stop-ExpertExportJob')
    $missingCommands = @($requiredCommands | Where-Object { -not (Get-Command -Name $_ -ErrorAction SilentlyContinue) })
    Check 'AUTOMATION_V1_COMMANDS' ($missingCommands.Count -eq 0) ("missing=" + ($missingCommands -join ','))

    Add-Line 'POSITIVE_EXPORT_WARMUP=BEGIN | seconds=10'
    Start-Sleep -Seconds 10
    Add-Line 'POSITIVE_EXPORT_WARMUP=PASS'

    foreach ($format in @('DXF', 'STEP', 'PDF')) {
        $output = Join-Path $evidenceDir ('Positive-' + $format)
        $job = Start-ExpertExportJob -Source $PositiveFixture -Output $output -Format $format -FileNameTemplate '{doc:Name}' -OutputLayout Flat -DisplayName ('Phase 16 ' + $format + ' positive') -IdempotencyKey ("phase16-$format-$stamp")
        $job = Wait-Job $job.id $TimeoutSeconds
        if ($job.status -eq 'Failed' -and [string]$job.lastError -match 'E_MISSING_REFERENCES') {
            Add-Line ('POSITIVE_' + $format + '_RETRY=transient_missing_references | first_id=' + $job.id)
            Start-Sleep -Seconds 10
            $job = Start-ExpertExportJob -Source $PositiveFixture -Output $output -Format $format -FileNameTemplate '{doc:Name}' -OutputLayout Flat -DisplayName ('Phase 16 ' + $format + ' positive retry') -IdempotencyKey ("phase16-$format-retry1-$stamp")
            $job = Wait-Job $job.id $TimeoutSeconds
        }
        Check ('POSITIVE_' + $format) ($job.status -eq 'Succeeded') "id=$($job.id) status=$($job.status) error=$($job.lastError)"
        $filter = switch ($format) { 'DXF' { '*.dxf' } 'STEP' { '*.step' } 'PDF' { '*.pdf' } }
        $files = @(Get-ChildItem -LiteralPath $output -Recurse -File -Filter $filter -ErrorAction SilentlyContinue)
        Check ('POSITIVE_' + $format + '_FILE') ($files.Count -ge 1 -and (($files | Measure-Object Length -Sum).Sum -gt 0)) "files=$($files.Count)"
    }

    $fixtureRoot = Join-Path $evidenceDir 'Fixtures'
    New-Item -ItemType Directory -Path $fixtureRoot -Force | Out-Null
    foreach ($format in @('PDF', 'STEP')) {
        $missingPart = Join-Path $fixtureRoot ($format + '-MissingPart.ipt')
        $missingAssembly = Join-Path $fixtureRoot ($format + '-MissingRoot.iam')
        Copy-Item -LiteralPath $PositiveFixture -Destination $missingPart -Force
        New-AssemblyFixture $missingAssembly $missingPart
        Move-Item -LiteralPath $missingPart -Destination ($missingPart + '.offline') -Force
        Close-EvidenceDocuments
        Start-Sleep -Seconds 2
        Check ('MISSING_' + $format + '_REFERENCE_FILE_ABSENT') (-not (Test-Path -LiteralPath $missingPart)) $missingPart

        $output = Join-Path $evidenceDir ('Missing-' + $format)
        $job = Start-ExpertExportJob -Source $missingAssembly -Output $output -Format $format -FileNameTemplate '{doc:Name}' -OutputLayout Flat -DisplayName ('Phase 16 ' + $format + ' missing reference') -IdempotencyKey ("phase16-missing-$format-$stamp")
        $job = Wait-Job $job.id $TimeoutSeconds
        Check ('MISSING_' + $format + '_BLOCKED') ($job.status -eq 'Failed' -and [string]$job.lastError -match 'E_MISSING_REFERENCES') "id=$($job.id) status=$($job.status) error=$($job.lastError)"
        $files = @(Get-ChildItem -LiteralPath $output -Recurse -File -ErrorAction SilentlyContinue)
        Check ('MISSING_' + $format + '_NO_OUTPUT') ($files.Count -eq 0) "files=$($files.Count)"
        Close-EvidenceDocuments
    }

    $newActivationLines = @(Get-ActivationLinesSince -Path $activationLog -Since $activationStartUtc)
    Add-Line ('ACTIVATION_NEW_LINE_COUNT=' + $newActivationLines.Count)
    foreach ($format in @('DXF', 'STEP', 'PDF')) {
        $formatLines = @($newActivationLines | Where-Object { $_ -match "DEPENDENCIES \| format=$format \|" })
        $lastLine = $formatLines | Select-Object -Last 1
        Add-Line ("DEPENDENCY_LAST_$format=" + [string]$lastLine)
        $positiveLine = @($formatLines | Where-Object { $_ -match 'missing=False' }) | Select-Object -Last 1
        Check ('DEPENDENCY_LOG_' + $format + '_POSITIVE') ($null -ne $positiveLine) ([string]$positiveLine)
    }
    foreach ($format in @('STEP', 'PDF')) {
        $formatLines = @($newActivationLines | Where-Object { $_ -match "DEPENDENCIES \| format=$format \|" })
        $lastLine = $formatLines | Select-Object -Last 1
        $missingLine = @($formatLines | Where-Object { $_ -match 'missing=True' }) | Select-Object -Last 1
        $failClosedLine = @($formatLines | Where-Object {
            $_ -match 'missingKnown=False' -and
            $_ -match 'recursiveApi=False' -and
            $_ -match 'descriptorApi=False' -and
            $_ -match 'documentDescriptorsApi=False'
        }) | Select-Object -Last 1
        $safetyLine = if ($null -ne $missingLine) { $missingLine } else { $failClosedLine }
        Check ('DEPENDENCY_LOG_' + $format + '_MISSING') ($null -ne $safetyLine) ([string]$safetyLine)
        Check ('DEPENDENCY_SAFETY_' + $format) ($null -ne $safetyLine) ([string]$safetyLine)
        if ($null -ne $missingLine) {
            Check ('DEPENDENCY_RECURSIVE_API_' + $format) ($missingLine -match 'recursiveApi=True') ([string]$missingLine)
        }
        elseif ($null -ne $failClosedLine) {
            Add-Line ("DEPENDENCY_FAIL_CLOSED_$format=True")
        }
    }

    [IO.File]::WriteAllText((Join-Path $evidenceDir 'Activation-New-Lines.txt'), ($newActivationLines -join [Environment]::NewLine), [Text.UTF8Encoding]::new($false))
    Add-Line ('NEXT: review evidence for Inventor ' + $ExpectedYear + ' and continue the compatibility matrix.')
}
catch {
    $failed = $true
    Add-Line ('ERROR=' + $_.Exception.ToString())
    Add-Line ('SCRIPT_STACK=' + $_.ScriptStackTrace)
    Add-Line ('POSITION=' + $_.InvocationInfo.PositionMessage)
}
finally {
    if ($null -ne $inventor -and $null -ne $originalSilentOperation) {
        try {
            $inventor.SilentOperation = $originalSilentOperation
            $inventor.ScreenUpdating = $originalScreenUpdating
            Add-Line ("INVENTOR_UI_STATE_RESTORED=Pass | SilentOperation=$originalSilentOperation; ScreenUpdating=$originalScreenUpdating")
        }
        catch {
            Add-Line ("INVENTOR_UI_STATE_RESTORE_WARNING=" + $_.Exception.Message)
        }
    }
    Add-Line ''
    Add-Line ('RESULT=' + $(if ($failed) { 'FAIL' } else { 'PASS' }))
    if ($evidenceDir) { Add-Line ('EVIDENCE=' + $evidenceDir) }
    Add-Line ('UTC=' + (Get-Date).ToUniversalTime().ToString('o'))
    if ([string]::IsNullOrWhiteSpace($reportPath)) {
        New-Item -ItemType Directory -Path $OutputRoot -Force | Out-Null
        $reportPath = Join-Path $OutputRoot ('ExpertExport-Phase16-Runtime-Report-' + $RuntimeTag + '-' + (Get-Date -Format 'yyyyMMdd_HHmmss') + '.txt')
    }
    Write-FinalReport
}

if ($failed) { throw ('Phase 16 Inventor ' + $ExpectedYear + ' runtime verification failed.') }
