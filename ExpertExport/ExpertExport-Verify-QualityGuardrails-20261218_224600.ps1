#requires -Version 7.0
[CmdletBinding()]
param(
    [string]$Repo = 'D:\projects\Autodesk\Add-in\ExpertExport',
    [string]$OutputRoot = 'D:\www'
)
$ErrorActionPreference = 'Stop'
$result = 'FAIL'
$stage = 'START'
$report = [System.Collections.Generic.List[string]]::new()
$runDir = $null
function Log([string]$Message) {
    $line = (Get-Date -Format 'yyyy-MM-dd HH:mm:ss') + ' | ' + $Message
    [void]$report.Add($line)
    Write-Host $line
}
function Invoke-Logged([string]$Name, [string]$FilePath, [string[]]$Arguments, [string]$LogPath) {
    $output = @(& $FilePath @Arguments 2>&1)
    $code = $LASTEXITCODE
    $text = (@($output | ForEach-Object { [string]$_ }) -join [Environment]::NewLine)
    [IO.File]::WriteAllText($LogPath, $text, [Text.UTF8Encoding]::new($false))
    if ($code -ne 0) { throw "$Name failed with exit code $code. See $LogPath" }
    return $text
}
try {
    if (-not (Test-Path -LiteralPath $Repo -PathType Container)) { throw "Repository not found: $Repo" }
    if (-not (Test-Path -LiteralPath $OutputRoot -PathType Container)) { [IO.Directory]::CreateDirectory($OutputRoot) | Out-Null }
    $runDir = Join-Path $OutputRoot ('ExpertExport-Quality-Verification-' + (Get-Date -Format 'yyyyMMdd_HHmmss'))
    [IO.Directory]::CreateDirectory($runDir) | Out-Null
    Log "RUN_DIR=$runDir"

    $stage = 'RESTORE'
    $null = Invoke-Logged 'Restore' 'dotnet' @('restore', (Join-Path $Repo 'ExpertExport.sln'), '--locked-mode', '--verbosity', 'minimal') (Join-Path $runDir 'Restore.log')
    Log 'RESTORE=PASS'

    $stage = 'BUILD'
    $null = Invoke-Logged 'Build' 'dotnet' @('build', (Join-Path $Repo 'ExpertExport.sln'), '-c', 'Release', '--no-restore', '--verbosity', 'minimal', '-p:TreatWarningsAsErrors=true', '-p:NuGetAudit=false') (Join-Path $runDir 'Build.log')
    Log 'BUILD=PASS'

    $stage = 'ANALYZERS'
    $null = Invoke-Logged 'Analyzers' 'dotnet' @('format', 'analyzers', (Join-Path $Repo 'ExpertExport.sln'), '--verify-no-changes', '--no-restore', '--severity', 'warn', '--verbosity', 'minimal') (Join-Path $runDir 'Analyzers.log')
    Log 'ANALYZERS=PASS'

    $stage = 'ENGINE_TESTS'
    $null = Invoke-Logged 'Engine tests' 'dotnet' @('test', (Join-Path $Repo 'tests/InventorExport.Engines.Tests/InventorExport.Engines.Tests.csproj'), '-c', 'Release', '--no-build', '--no-restore', '--verbosity', 'minimal') (Join-Path $runDir 'Engine-Tests.log')
    Log 'ENGINE_TESTS=PASS'

    $stage = 'UI_TESTS'
    $null = Invoke-Logged 'UI tests' 'dotnet' @('test', (Join-Path $Repo 'tests/InventorExport.UI.Tests/InventorExport.UI.Tests.csproj'), '-c', 'Release', '--no-build', '--no-restore', '--verbosity', 'minimal') (Join-Path $runDir 'UI-Tests.log')
    Log 'UI_TESTS=PASS'

    $result = 'PASS'
}
catch {
    Log ('ERROR=' + $_.Exception.Message)
    Log ('FAILED_STAGE=' + $stage)
}
finally {
    Log "RESULT=$result"
    $reportPath = Join-Path $(if ($runDir) { $runDir } else { $OutputRoot }) ('Report-' + (Get-Date -Format 'yyyyMMdd_HHmmss') + '.txt')
    [IO.File]::WriteAllLines($reportPath, [string[]]$report, [Text.UTF8Encoding]::new($false))
    Write-Host "REPORT=$reportPath"
    if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) {
        try { Set-Clipboard -Value ($report -join [Environment]::NewLine) } catch {}
    }
}
if ($result -ne 'PASS') { exit 1 }
