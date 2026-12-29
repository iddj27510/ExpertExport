#requires -Version 7.0
[CmdletBinding()]
param(
    [string]$Repo = 'D:\projects\Autodesk\Add-in\ExpertExport',
    [string]$OutputRoot = 'D:\www',
    [switch]$SkipUnitTests
)

$ErrorActionPreference = 'Stop'
$lines = [System.Collections.Generic.List[string]]::new()
$stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
$evidenceRoot = Join-Path $OutputRoot ("ExpertExport-Apprentice-V1-Boundary-$stamp")
[IO.Directory]::CreateDirectory($evidenceRoot) | Out-Null
$failed = $false

function Add-Line([string]$Text) { $lines.Add($Text); Write-Host $Text }
function Check([string]$Name, [bool]$Ok, [string]$Detail = '') {
    $status = if ($Ok) { 'PASS' } else { 'FAIL' }
    $script:failed = $script:failed -or (-not $Ok)
    $line = "$Name=$status"
    if ($Detail) { $line += " | $Detail" }
    Add-Line $line
}
function Save-Output([string]$Name, [string]$Text) {
    [IO.File]::WriteAllText((Join-Path $evidenceRoot $Name), $Text, [Text.UTF8Encoding]::new($false))
}

try {
    Add-Line 'EXPERT EXPORT - APPRENTICE V1 BOUNDARY GATE'
    Add-Line ('TIMESTAMP_LOCAL=' + (Get-Date -Format 'yyyy-MM-ddTHH:mm:sszzz'))
    $repo = (Resolve-Path -LiteralPath $Repo).ProviderPath
    Add-Line ('REPOSITORY=' + $repo)

    if (-not $SkipUnitTests) {
        $testProject = Join-Path $repo 'tests/InventorExport.UI.Tests/InventorExport.UI.Tests.csproj'
        $testOutput = @(& dotnet test $testProject --configuration Release --filter 'FullyQualifiedName~ApprenticeServerServiceTests' --logger 'console;verbosity=normal' 2>&1 | Out-String)
        $testExit = $LASTEXITCODE
        Save-Output 'ApprenticeServerServiceTests.txt' $testOutput
        Check 'APPRENTICE_SERVICE_UNIT_TEST' ($testExit -eq 0) "exit=$testExit"
        if ($testExit -ne 0) { Add-Line ('TEST_OUTPUT=' + $testOutput.Trim()) }
    }
    else {
        Add-Line 'APPRENTICE_SERVICE_UNIT_TEST=SKIPPED'
    }

    $harness = Join-Path $evidenceRoot 'Harness'
    [IO.Directory]::CreateDirectory($harness) | Out-Null
    $csproj = @'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <UseWPF>true</UseWPF>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="__REPO__\src\Common\UI\InventorExport.UI.csproj" />
  </ItemGroup>
</Project>
'@
    $csproj = $csproj.Replace('__REPO__', $repo)
    [IO.File]::WriteAllText((Join-Path $harness 'Harness.csproj'), $csproj, [Text.UTF8Encoding]::new($false))

    $program = @'
using InventorExport.UI;

var failures = 0;
void Check(string name, bool ok, string detail)
{
    Console.WriteLine(name + "=" + (ok ? "PASS" : "FAIL") + " | " + detail);
    if (!ok) failures++;
}

var status = ApprenticeServerService.GetStatus();
var inspect = ApprenticeServerService.Inspect(@"C:\does-not-exist.ipt");
var report = ApprenticeServerService.GetReportLines();
var guidance = ApprenticeServerService.BuildGuidance();

Console.WriteLine("APPRENTICE_REGISTERED=" + status.IsRegistered);
Console.WriteLine("APPRENTICE_STATUS=" + status.StatusText);
Console.WriteLine("APPRENTICE_VERSION=" + status.Version);
Console.WriteLine("APPRENTICE_PROBE=" + inspect.ProbeStatus);
Console.WriteLine("APPRENTICE_ERROR=" + status.Error);
Console.WriteLine("APPRENTICE_GUIDANCE=" + guidance.Replace(Environment.NewLine, " | "));

Check("APPRENTICE_COM_NOT_AVAILABLE", !status.IsAvailable, status.StatusText);
Check("APPRENTICE_PROBE_DISABLED", inspect.ProbeStatus == "DISABLED", inspect.ProbeStatus);
Check("APPRENTICE_VERSION_DISABLED", status.Version == "DISABLED", status.Version);
Check("APPRENTICE_ERROR_EXPLICIT", status.Error.Contains("disabled", StringComparison.OrdinalIgnoreCase), status.Error);
Check("APPRENTICE_GUIDANCE_V1", guidance.Contains("not used by Expert Export V1", StringComparison.OrdinalIgnoreCase) && guidance.Contains("No Apprentice COM", StringComparison.OrdinalIgnoreCase), guidance);
Check("APPRENTICE_REPORT_DISABLED", report.Any(line => line.StartsWith("ApprenticeServerProbe=DISABLED", StringComparison.OrdinalIgnoreCase)), string.Join(" | ", report));
Check("APPRENTICE_NO_FEATURE_COUNTS", inspect.FeatureCount is null && inspect.SurfaceBodyCount is null, $"features={inspect.FeatureCount?.ToString() ?? "UNKNOWN"} bodies={inspect.SurfaceBodyCount?.ToString() ?? "UNKNOWN"}");
Console.WriteLine("HARNESS_RESULT=" + (failures == 0 ? "PASS" : "FAIL"));
return failures == 0 ? 0 : 1;
'@
    [IO.File]::WriteAllText((Join-Path $harness 'Program.cs'), $program, [Text.UTF8Encoding]::new($false))

    $harnessOutput = @(& dotnet run --project (Join-Path $harness 'Harness.csproj') -c Release 2>&1 | Out-String)
    $harnessExit = $LASTEXITCODE
    Save-Output 'Harness.log' $harnessOutput
    Check 'APPRENTICE_HARNESS_EXIT' ($harnessExit -eq 0) "exit=$harnessExit"
    foreach ($line in ($harnessOutput -split '\r?\n')) {
        if ($line -match '^(APPRENTICE_|HARNESS_)') { Add-Line ('HARNESS=' + $line.Trim()) }
        if ($line -match '^APPRENTICE_(?:COM_NOT_AVAILABLE|PROBE_DISABLED|VERSION_DISABLED|ERROR_EXPLICIT|GUIDANCE_V1|REPORT_DISABLED|NO_FEATURE_COUNTS)=FAIL') {
            $script:failed = $true
        }
    }

    Add-Line 'APPRENTICE_INSTALLED_BRANCH=NOT_RUN'
    Add-Line 'APPRENTICE_INSTALLED_BRANCH_REASON=Expert Export V1 intentionally disables Apprentice COM; this gate verifies the disabled boundary only.'
    Add-Line ('RESULT=' + $(if ($failed) { 'FAIL' } else { 'PASS_V1_DISABLED_BOUNDARY' }))
}
catch {
    Check 'RUNTIME_ERROR' $false $_.Exception.Message
    Add-Line 'APPRENTICE_INSTALLED_BRANCH=NOT_RUN'
    Add-Line 'RESULT=FAIL'
}
finally {
    $reportPath = Join-Path $evidenceRoot 'Apprentice-V1-Boundary-Report.txt'
    Add-Line ('REPORT=' + $reportPath)
    Add-Line ('UTC=' + (Get-Date).ToUniversalTime().ToString('o'))
    [IO.File]::WriteAllText($reportPath, ($lines -join [Environment]::NewLine), [Text.UTF8Encoding]::new($false))
    Write-Host ($lines -join [Environment]::NewLine)
    try { Set-Clipboard -Value ($lines -join [Environment]::NewLine); Write-Host 'CLIPBOARD=PASS' } catch { Write-Host 'CLIPBOARD=UNAVAILABLE' }
}

if ($failed) { exit 1 }
