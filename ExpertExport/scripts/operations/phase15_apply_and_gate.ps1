#requires -Version 7.0
[CmdletBinding()]
param(
    [string]$PackagePath = '',
    [string]$MsiPath = '',
    [string]$Repo = 'D:\Projects\Autodesk\Add-in\ExpertExport',
    [string]$OutputRoot = 'D:\www',
    [string]$InventorExe = 'C:\Program Files\Autodesk\Inventor 2027\Bin\Inventor.exe',
    [switch]$SkipInstallerBuild
)

# ACTION: Pravi backup, primenjuje Phase 15 paket i pokrece sve obavezne gateove.
# VERIFY: source/build/test/package/install/deploy/runtime moraju biti PASS pre commit-a.
# FEEDBACK: Ceo izvestaj se snima u D:\www i kopira u clipboard.
# RULE: Ne zatvara Inventor, ne traži unos, ne koristi Read-Host, pause ili exit.

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
$failed = $false
$blocked = $false
$evidenceDir = $null
$tempRoot = $null

function Add-Line([string]$Text) { $report.Add($Text) }
function Check([string]$Name, [string]$Status, [string]$Detail = '') {
    if ($Status -notin @('PASS', 'FAIL', 'BLOCKED', 'SKIPPED')) { throw "Invalid gate status: $Status" }
    if ($Status -eq 'FAIL') { $script:failed = $true }
    if ($Status -eq 'BLOCKED') { $script:blocked = $true }
    $line = "$Name=$Status"
    if ($Detail) { $line += " | $Detail" }
    Add-Line $line
    Write-Host $line
}
function Invoke-Gate([string]$Name, [string]$LogName, [scriptblock]$Action) {
    Add-Line ''
    Add-Line "STEP: $Name"
    $previous = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    $global:LASTEXITCODE = 0
    try {
        $output = & $Action *>&1
        $code = $LASTEXITCODE
    }
    catch {
        $output = @($_.Exception.Message)
        $code = 1
    }
    finally {
        $ErrorActionPreference = $previous
    }
    $text = (@($output | ForEach-Object { [string]$_ }) -join [Environment]::NewLine)
    [IO.File]::WriteAllText((Join-Path $evidenceDir $LogName), $text, [Text.UTF8Encoding]::new($false))
    $tail = ($text -split '\r?\n' | Where-Object { $_ -notmatch '^\s*$' } | Select-Object -Last 80) -join [Environment]::NewLine
    Add-Line $tail
    $passed = ($code -eq 0) -and ($text -match 'RESULT:\s*PASS' -or $text -match 'Build succeeded' -or $text -match 'Passed!\s+- Passed:')
    Check $Name $(if ($passed) { 'PASS' } else { 'FAIL' }) "exit=$code"
}
function Add-FileToZip([System.IO.Compression.ZipArchive]$Archive, [string]$Root, [string]$Path) {
    $separator = if ($Root.Contains('\')) { '\' } else { '/' }
    $prefix = $Root.TrimEnd([char[]]@('\', '/')) + $separator
    $relative = $Path.Substring($prefix.Length).Replace('\', '/')
    $entry = $Archive.CreateEntry($relative, [IO.Compression.CompressionLevel]::Optimal)
    $stream = $entry.Open()
    try {
        $input = [IO.File]::OpenRead($Path)
        try { $input.CopyTo($stream) } finally { $input.Dispose() }
    }
    finally { $stream.Dispose() }
}

try {
    if ([string]::IsNullOrWhiteSpace($PackagePath)) {
        $PackagePath = Get-ChildItem -LiteralPath $PSScriptRoot -Filter 'ExpertExport-Phase15-Implementation-*.zip' -File |
            Sort-Object LastWriteTimeUtc -Descending | Select-Object -First 1 -ExpandProperty FullName
    }
    if ([string]::IsNullOrWhiteSpace($PackagePath) -or -not (Test-Path -LiteralPath $PackagePath -PathType Leaf)) {
        throw 'Phase 15 implementation package was not found next to this script.'
    }

    $repoPath = (Resolve-Path -LiteralPath $Repo).ProviderPath
    $stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
    $evidenceDir = Join-Path $OutputRoot "ExpertExport-Phase15-ApplyAndGate-$stamp"
    [IO.Directory]::CreateDirectory($evidenceDir) | Out-Null
    Add-Line 'EXPERT EXPORT - PHASE 15 APPLY AND GATE'
    Add-Line "Timestamp: $((Get-Date).ToUniversalTime().ToString('o'))"
    Add-Line "Repository: $repoPath"
    Add-Line "Package: $PackagePath"
    Add-Line "Evidence: $evidenceDir"

    $backupPath = Join-Path $OutputRoot "ExpertExport-Phase15-RepoBackup-$stamp.zip"
    Add-Type -AssemblyName System.IO.Compression
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $backupStream = [IO.File]::Open($backupPath, [IO.FileMode]::CreateNew)
    $backupZip = [IO.Compression.ZipArchive]::new($backupStream, [IO.Compression.ZipArchiveMode]::Create)
    try {
        $backupRoots = @('src', 'tests', 'scripts', 'installer', 'documents')
        foreach ($root in $backupRoots) {
            $fullRoot = Join-Path $repoPath $root
            if (-not (Test-Path -LiteralPath $fullRoot -PathType Container)) { continue }
            foreach ($file in Get-ChildItem -LiteralPath $fullRoot -Recurse -File | Where-Object {
                $_.FullName -notmatch '\\(bin|obj|artifacts|releases|evidence)\\' -and $_.Extension -ne '.zip'
            }) { Add-FileToZip $backupZip $repoPath $file.FullName }
        }
        foreach ($file in Get-ChildItem -LiteralPath $repoPath -File | Where-Object { $_.Extension -in @('.sln', '.props', '.targets', '.md', '.addin', '.json') }) {
            Add-FileToZip $backupZip $repoPath $file.FullName
        }
    }
    finally {
        $backupZip.Dispose()
        $backupStream.Dispose()
    }
    Check 'BACKUP' 'PASS' $backupPath

    $tempRoot = Join-Path $env:TEMP "ExpertExport-Phase15-$stamp"
    [IO.Directory]::CreateDirectory($tempRoot) | Out-Null
    Expand-Archive -LiteralPath $PackagePath -DestinationPath $tempRoot -Force
    $packageSource = Join-Path $tempRoot 'source'
    if (-not (Test-Path -LiteralPath (Join-Path $packageSource 'ExpertExport.sln') -PathType Leaf)) {
        throw 'Package does not contain source/ExpertExport.sln.'
    }

    $packagePrefix = $packageSource.TrimEnd([char[]]@('\', '/')) + [IO.Path]::DirectorySeparatorChar
    foreach ($file in Get-ChildItem -LiteralPath $packageSource -Recurse -File | Where-Object {
        $_.FullName -notmatch '\\(bin|obj|artifacts|releases|evidence)\\' -and $_.Extension -ne '.zip'
    }) {
        $relative = $file.FullName.Substring($packagePrefix.Length)
        $destination = Join-Path $repoPath $relative
        [IO.Directory]::CreateDirectory((Split-Path -Parent $destination)) | Out-Null
        Copy-Item -LiteralPath $file.FullName -Destination $destination -Force
    }
    Check 'APPLY_SOURCE' 'PASS' 'Phase 15 source copied after backup.'

    Invoke-Gate 'SOURCE_BUILD_TEST' 'Source-Build-Test.log' {
        & (Join-Path $repoPath 'scripts/verification/phase6_source_verify.ps1') -Repo $repoPath -OutputRoot $evidenceDir
    }
    Invoke-Gate 'BUILD_ALL' 'Build-All.log' {
        & (Join-Path $repoPath 'scripts/build/build_all.ps1')
    }
    Invoke-Gate 'PACKAGE_PUBLISH' 'Package-Publish.log' {
        & (Join-Path $repoPath 'scripts/build/publish.ps1')
    }
    Invoke-Gate 'PACKAGE_SMOKE' 'Package-Smoke.log' {
        & (Join-Path $repoPath 'scripts/installer/smoke_test.ps1')
    }

    if (-not $SkipInstallerBuild) {
        Invoke-Gate 'PACKAGE_INSTALLER_EXE' 'Installer-EXE.log' {
            & (Join-Path $repoPath 'installer/build_installer.ps1')
        }
        Invoke-Gate 'PACKAGE_INSTALLER_MSI' 'Installer-MSI.log' {
            & (Join-Path $repoPath 'installer/wix/build_msi.ps1')
        }
    }
    else { Check 'PACKAGE_INSTALLER' 'SKIPPED' 'SkipInstallerBuild was supplied.' }

    $runningInventor = @(Get-Process -Name Inventor -ErrorAction SilentlyContinue)
    if ($runningInventor.Count -gt 0) {
        Check 'INSTALL_PRECHECK' 'BLOCKED' 'Inventor is running; it was not closed. Run install/deploy again after closing Inventor manually.'
    }
    else {
        if ([string]::IsNullOrWhiteSpace($MsiPath)) {
            . (Join-Path $repoPath 'installer/_version.ps1')
            $version = Assert-ExpertExportVersionConsistency -Root $repoPath
            $MsiPath = @(
                (Join-Path $repoPath "artifacts/release/ExpertExport-Setup-$version.msi"),
                (Join-Path $repoPath "releases/ExpertExport-Setup-$version.msi")
            ) | Where-Object { Test-Path -LiteralPath $_ -PathType Leaf } | Select-Object -First 1
        }
        $msi = $MsiPath
        if (-not [string]::IsNullOrWhiteSpace($msi) -and (Test-Path -LiteralPath $msi -PathType Leaf)) {
            $installLog = Join-Path $evidenceDir 'MSI-Install.log'
            $installArguments = @('/i', $msi, '/qn', '/norestart', 'REINSTALL=ALL', 'REINSTALLMODE=vomus', '/l*v', $installLog)
            $installOutput = & msiexec.exe @installArguments 2>&1
            $installExit = $LASTEXITCODE
            [IO.File]::WriteAllText((Join-Path $evidenceDir 'MSI-Install-Output.log'), ($installOutput -join [Environment]::NewLine), [Text.UTF8Encoding]::new($false))
            Check 'INSTALL_MSI' $(if ($installExit -eq 0) { 'PASS' } else { 'FAIL' }) "exit=$installExit"
        }
        else { Check 'INSTALL_MSI' 'BLOCKED' 'MSI was not produced.' }
    }

    $publishRoot = Join-Path $repoPath 'artifacts/publish'
    $pluginRoot = 'C:\ProgramData\Autodesk\ApplicationPlugins'
    $tfmByYear = @{ 2022 = 'net48'; 2023 = 'net48'; 2024 = 'net48'; 2025 = 'net8.0-windows'; 2026 = 'net8.0-windows'; 2027 = 'net10.0-windows' }
    foreach ($year in 2022..2027) {
        $exe = Join-Path 'C:\Program Files\Autodesk' ("Inventor $year\Bin\Inventor.exe")
        if (-not (Test-Path -LiteralPath $exe -PathType Leaf)) { continue }
        $source = Join-Path $publishRoot $tfmByYear[$year]
        $target = Join-Path $pluginRoot "ExpertExport-$year"
        $sourceHash = (Get-FileHash -LiteralPath (Join-Path $source 'InventorExport.MainAddIn.dll') -Algorithm SHA256).Hash
        $targetHash = (Get-FileHash -LiteralPath (Join-Path $target 'InventorExport.MainAddIn.dll') -Algorithm SHA256).Hash
        Check "DEPLOY_$year" $(if ($sourceHash -eq $targetHash) { 'PASS' } else { 'FAIL' }) "sha256=$targetHash"
    }

    Invoke-Gate 'RUNTIME_RIBBON' 'Runtime-Ribbon.log' {
        & (Join-Path $repoPath 'scripts/verification/phase15_ribbon_runtime_verify.ps1') -Repo $repoPath -OutputRoot $evidenceDir -InventorExe $InventorExe
    }

    $ribbonFiles = @(
        (Join-Path $repoPath 'src/MainAddIn/RibbonBuilder.cs'),
        (Join-Path $repoPath 'src/MainAddIn/BitmapPictureDisp.cs'),
        (Join-Path $repoPath 'src/Common/Core/Platform/RibbonCommandCatalog.cs')
    )
    $hardColor = @($ribbonFiles | Select-String -Pattern '#[0-9A-Fa-f]{6,8}|Color\.FromRgb|Brushes\.(White|Black)')
    Check 'NO_HARDCODED_UI_COLORS' $(if ($hardColor.Count -eq 0) { 'PASS' } else { 'FAIL' }) (($hardColor | ForEach-Object { "$($_.Path):$($_.LineNumber)" }) -join '; ')
}
catch {
    $failed = $true
    Add-Line "ERROR: $($_.Exception.Message)"
}
finally {
    $result = if ($blocked) { 'BLOCKED' } elseif ($failed) { 'FAIL' } else { 'PASS' }
    Add-Line ''
    Add-Line ("RESULT: " + $result)
    if ($evidenceDir) { Add-Line "EVIDENCE: $evidenceDir" }
    Add-Line "UTC: $((Get-Date).ToUniversalTime().ToString('o'))"
    $output = $report -join [Environment]::NewLine
    if ($evidenceDir) {
        [IO.File]::WriteAllText((Join-Path $evidenceDir 'Report.txt'), $output, [Text.UTF8Encoding]::new($false))
        [IO.File]::WriteAllText((Join-Path $evidenceDir 'Summary.json'), ([ordered]@{
            timestampUtc = (Get-Date).ToUniversalTime().ToString('o')
            repository = $Repo
            result = $result
            evidenceDirectory = $evidenceDir
        } | ConvertTo-Json -Depth 4), [Text.UTF8Encoding]::new($false))
    }
    Write-Host $output
    try { Set-Clipboard -Value $output -ErrorAction Stop; Write-Host 'CLIPBOARD: PASS' }
    catch { Write-Host 'CLIPBOARD: UNAVAILABLE' }
    if ($tempRoot -and (Test-Path -LiteralPath $tempRoot)) { Remove-Item -LiteralPath $tempRoot -Recurse -Force -ErrorAction SilentlyContinue }
}
if ($failed -or $blocked) { throw "Phase 15 apply and gate is $result." }
