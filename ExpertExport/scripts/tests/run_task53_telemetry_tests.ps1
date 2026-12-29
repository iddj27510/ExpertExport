#requires -Version 7.0
[CmdletBinding()]
param(
    [string]$Repo = 'D:\projects\Autodesk\Add-in\ExpertExport',
    [string]$EvidenceDir = ''
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$failed = $false
$script:report = [System.Collections.Generic.List[string]]::new()
$scriptHash = (Get-FileHash -Algorithm SHA256 -LiteralPath $PSCommandPath).Hash

function Write-Line([string]$Text) {
    $script:report.Add($Text)
    Write-Host $Text
}

function Assert-True([bool]$Condition, [string]$Name, [string]$Detail = '') {
    if ($Condition) {
        Write-Line "$Name=PASS$(if ($Detail) { " | $Detail" })"
    }
    else {
        $script:failed = $true
        Write-Line "$Name=FAIL$(if ($Detail) { " | $Detail" })"
    }
}

function Invoke-Logged([string]$Name, [string]$LogPath, [scriptblock]$Action) {
    Write-Line "STEP=$Name"
    try {
        & $Action *> $LogPath
        $code = $LASTEXITCODE
        Assert-True ($code -eq 0) $Name "exit=$code log=$LogPath"
    }
    catch {
        Assert-True $false $Name $_.Exception.Message
    }
}

try {
    if ([string]::IsNullOrWhiteSpace($EvidenceDir)) {
        $stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
        $EvidenceDir = "D:\www\---\ExpertExport-Task53-Gates-$stamp"
    }
    New-Item -ItemType Directory -Force -Path $EvidenceDir | Out-Null
    $Repo = (Resolve-Path -LiteralPath $Repo).Path

    Write-Line 'EXPERT EXPORT - TASK 53 TELEMETRY GATES'
    Write-Line "REPOSITORY=$Repo"
    Write-Line "EVIDENCE=$EvidenceDir"
    Write-Line "SCRIPT_SHA256=$scriptHash"
    Write-Line 'APPROVAL=build and test only; no commit, tag, release, installer or network delivery'

    $required = @(
        'ExpertExport.sln',
        'src\Common\Core\Telemetry\TelemetryService.cs',
        'src\Common\Core\Telemetry\TelemetryPrivacyFilter.cs',
        'src\Common\Core\Telemetry\NullTelemetryTransport.cs',
        'src\Common\UI\GlobalExceptionHandler.cs',
        'src\Common\UI\TelemetryCrashCategoryMapper.cs',
        'src\Common\UI\TelemetryControl.xaml',
        'src\MainAddIn\AddInRuntime.cs',
        'tests\InventorExport.Engines.Tests\TelemetryServiceTests.cs',
        'tests\InventorExport.UI.Tests\GlobalExceptionHandlerTests.cs',
        'tests\InventorExport.UI.Tests\TelemetryCrashCategoryMapperTests.cs'
    )
    foreach ($relative in $required) {
        Assert-True (Test-Path -LiteralPath (Join-Path $Repo $relative)) 'REQUIRED_FILE' $relative
    }
    if ($failed) { throw 'Task 53 required files are missing.' }

    $handler = Get-Content -Raw -LiteralPath (Join-Path $Repo 'src\Common\UI\GlobalExceptionHandler.cs')
    $runtime = Get-Content -Raw -LiteralPath (Join-Path $Repo 'src\MainAddIn\AddInRuntime.cs')
    $service = Get-Content -Raw -LiteralPath (Join-Path $Repo 'src\Common\Core\Telemetry\TelemetryService.cs')
    $nullTransport = Get-Content -Raw -LiteralPath (Join-Path $Repo 'src\Common\Core\Telemetry\NullTelemetryTransport.cs')
    Assert-True ($handler.Contains('SafeRecordCrashTelemetry(')) 'CRASH_TELEMETRY_HOOK'
    Assert-True ($handler.Contains('TelemetryCrashCategoryMapper.Create(')) 'CRASH_CATEGORY_MAPPER'
    Assert-True ($runtime.Contains('_telemetry.RecordCrash')) 'SHARED_TELEMETRY_SINK'
    Assert-True ($runtime.Contains('telemetry: _telemetry')) 'SHARED_TELEMETRY_VIEWMODEL'
    Assert-True ($service.Contains('transport ?? new NullTelemetryTransport()')) 'DEFAULT_NULL_TRANSPORT'
    Assert-True ($nullTransport.Contains('TelemetryTransportResult.NotConfigured')) 'NULL_TRANSPORT_DISABLED'

    $networkPattern = 'HttpClient|WebClient|WebRequest|Socket|TcpClient|UdpClient|https?://|File\.|Directory\.|StreamWriter'
    $networkMatches = Get-ChildItem -LiteralPath (Join-Path $Repo 'src\Common\Core\Telemetry') -Filter '*.cs' |
        Select-String -Pattern $networkPattern
    Assert-True ($null -eq $networkMatches) 'NO_NETWORK_OR_DISK_TELEMETRY_CODE'

    Push-Location $Repo
    try {
        Invoke-Logged 'BUILD' (Join-Path $EvidenceDir 'build.log') {
            dotnet build ExpertExport.sln -c Release --nologo
        }
        Invoke-Logged 'ENGINE_TELEMETRY_TESTS' (Join-Path $EvidenceDir 'engine-telemetry-tests.log') {
            dotnet test tests\InventorExport.Engines.Tests\InventorExport.Engines.Tests.csproj -c Release --no-build --filter 'FullyQualifiedName~Telemetry' --logger 'trx;LogFileName=engine-telemetry.trx' --results-directory (Join-Path $EvidenceDir 'trx')
        }
        Invoke-Logged 'ENGINE_TESTS' (Join-Path $EvidenceDir 'engine-tests.log') {
            dotnet test tests\InventorExport.Engines.Tests\InventorExport.Engines.Tests.csproj -c Release --no-build --logger 'trx;LogFileName=engine.trx' --results-directory (Join-Path $EvidenceDir 'trx')
        }
        Invoke-Logged 'UI_TESTS' (Join-Path $EvidenceDir 'ui-tests.log') {
            dotnet test tests\InventorExport.UI.Tests\InventorExport.UI.Tests.csproj -c Release --no-build --logger 'trx;LogFileName=ui.trx' --results-directory (Join-Path $EvidenceDir 'trx')
        }
    }
    finally {
        Pop-Location
    }

    Write-Line 'LEGAL_LEVEL1_APPROVAL=PENDING'
    Write-Line 'FREE_ANONYMOUS_RECEIVER=PENDING'
    Write-Line 'NETWORK_DELIVERY=DISABLED'
    Write-Line 'PASS No commit, tag, release, installer or network delivery was created'
    Write-Line ('RESULT=' + $(if ($failed) { 'FAIL' } else { 'PASS' }))
}
catch {
    $failed = $true
    Write-Line 'RESULT=FAIL'
    Write-Line "ERROR=$($_.Exception.Message)"
}
finally {
    $clipboard = 'UNAVAILABLE'
    try {
        Set-Clipboard -Value ($script:report -join [Environment]::NewLine) -ErrorAction Stop
        $clipboard = 'PASS'
    }
    catch { }
    Write-Line "CLIPBOARD=$clipboard"
    Write-Line "EVIDENCE=$EvidenceDir"
    try {
        Set-Clipboard -Value ($script:report -join [Environment]::NewLine) -ErrorAction Stop
    }
    catch { }
}

if ($failed) { exit 1 }