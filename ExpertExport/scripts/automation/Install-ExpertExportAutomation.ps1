[CmdletBinding()]
param(
    [string]$InstallRoot = 'D:\www\ExpertExport-Automation',
    [switch]$SkipBuild
)

$ErrorActionPreference = 'Stop'
. (Join-Path (Split-Path -Parent $PSScriptRoot) '_common.ps1')
Start-Report 'EXPERT EXPORT - AUTOMATION INSTALL'
try {
$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$cliProject = Join-Path $repoRoot 'src\Automation\ExpertExport.Automation.Cli\ExpertExport.Automation.Cli.csproj'
$moduleSource = Join-Path $PSScriptRoot 'ExpertExport.Automation.psm1'
$manifestSource = Join-Path $PSScriptRoot 'ExpertExport.Automation.psd1'
$examplesSource = Join-Path $PSScriptRoot 'examples'
$docsSource = Join-Path $repoRoot 'documents\automation'

if (-not (Test-Path -LiteralPath $cliProject -PathType Leaf)) { throw "CLI project not found: $cliProject" }
if (-not (Test-Path -LiteralPath $moduleSource -PathType Leaf)) { throw "PowerShell module not found: $moduleSource" }
if (-not (Test-Path -LiteralPath $manifestSource -PathType Leaf)) { throw "PowerShell manifest not found: $manifestSource" }
$dotnet = (Get-Command dotnet.exe -ErrorAction Stop | Select-Object -First 1).Source

$stamp = Get-Date -Format 'yyyyMMdd-HHmmss-fff'
$staging = Join-Path $env:TEMP "ExpertExport-Automation-Install-$stamp"
$stagingCli = Join-Path $staging 'cli'
New-Item -ItemType Directory -Path $stagingCli -Force | Out-Null

    if (-not $SkipBuild) {
        $publishLog = Join-Path $staging 'publish.log'
        & $dotnet publish $cliProject -c Release --no-self-contained -o $stagingCli --verbosity minimal 2>&1 |
            Tee-Object -FilePath $publishLog | Out-Host
        if ($LASTEXITCODE -ne 0) { throw "CLI publish failed: exit $LASTEXITCODE" }
        if (Select-String -LiteralPath $publishLog -Pattern '\bwarning [A-Z]+[0-9]+' -Quiet) {
            throw "CLI publish produced warnings. Inspect $publishLog"
        }
    }
    else {
        $buildOutput = Join-Path $repoRoot 'src\Automation\ExpertExport.Automation.Cli\bin\Release\net8.0'
        if (-not (Test-Path -LiteralPath (Join-Path $buildOutput 'ExpertExport.Automation.Cli.dll') -PathType Leaf)) {
            throw "Built CLI not found: $buildOutput"
        }
        Copy-Item -Path (Join-Path $buildOutput '*') -Destination $stagingCli -Recurse -Force
    }

    $installParent = Split-Path -Parent $InstallRoot
    New-Item -ItemType Directory -Path $installParent -Force | Out-Null
    if (Test-Path -LiteralPath $InstallRoot) {
        $backup = "$InstallRoot.bak-$stamp"
        Move-Item -LiteralPath $InstallRoot -Destination $backup
        Write-Host "BACKUP=$backup"
    }

    New-Item -ItemType Directory -Path $InstallRoot -Force | Out-Null
    Copy-Item -Path (Join-Path $stagingCli '*') -Destination (Join-Path $InstallRoot 'cli') -Recurse -Force

    # Some publish layouts place native SQLite under win-x64\native instead of the standard
    # runtimes\win-x64\native probe path. Normalize it using the DLL already in the package.
    $nativeSource = Join-Path $InstallRoot 'cli\win-x64\native\e_sqlite3.dll'
    if (Test-Path -LiteralPath $nativeSource -PathType Leaf) {
        Copy-Item -LiteralPath $nativeSource -Destination (Join-Path $InstallRoot 'cli\e_sqlite3.dll') -Force
        $runtimeNative = Join-Path $InstallRoot 'cli\runtimes\win-x64\native'
        New-Item -ItemType Directory -Path $runtimeNative -Force | Out-Null
        Copy-Item -LiteralPath $nativeSource -Destination (Join-Path $runtimeNative 'e_sqlite3.dll') -Force
    }

    Copy-Item -LiteralPath $moduleSource -Destination (Join-Path $InstallRoot 'ExpertExport.Automation.psm1') -Force
    Copy-Item -LiteralPath $manifestSource -Destination (Join-Path $InstallRoot 'ExpertExport.Automation.psd1') -Force
    if (Test-Path -LiteralPath $examplesSource) {
        Copy-Item -Path $examplesSource -Destination (Join-Path $InstallRoot 'examples') -Recurse -Force
    }
    if (Test-Path -LiteralPath $docsSource) {
        Copy-Item -Path $docsSource -Destination (Join-Path $InstallRoot 'docs') -Recurse -Force
    }

    $cliPath = Join-Path $InstallRoot 'cli\ExpertExport.Automation.Cli.dll'
    $help = & $dotnet $cliPath --help 2>&1
    if ($LASTEXITCODE -ne 0) { throw "Installed CLI verification failed: exit $LASTEXITCODE" }
    $sha = (Get-FileHash -LiteralPath $cliPath -Algorithm SHA256).Hash
    $info = [ordered]@{
        installedUtc = (Get-Date).ToUniversalTime().ToString('o')
        installRoot = $InstallRoot
        cliPath = $cliPath
        cliSha256 = $sha
        modulePath = (Join-Path $InstallRoot 'ExpertExport.Automation.psm1')
    }
    $info | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $InstallRoot 'install-info.json') -Encoding UTF8

    [pscustomobject]@{
        InstallRoot = $InstallRoot
        CliPath = $cliPath
        CliSha256 = $sha
        ModulePath = (Join-Path $InstallRoot 'ExpertExport.Automation.psm1')
        ExamplesPath = (Join-Path $InstallRoot 'examples')
    }
    Complete-Report -Success $true -Next 'Run test_module_contract.ps1.'
}
catch {
    Complete-Report -Success $false -Error $_.Exception.Message
    throw
}
finally {
    if (Test-Path -LiteralPath $staging) {
        Remove-Item -LiteralPath $staging -Recurse -Force -ErrorAction SilentlyContinue
    }
}
