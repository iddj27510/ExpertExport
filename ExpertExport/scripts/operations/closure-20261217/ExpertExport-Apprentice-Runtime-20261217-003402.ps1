[CmdletBinding()]
param([string]$Repo='D:\projects\Autodesk\Add-in\ExpertExport',[string]$ReportRoot='D:\www')
$ErrorActionPreference='Stop'
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss-fff'
$report="$ReportRoot\ExpertExport-Apprentice-Runtime-$stamp.txt"
$work="$ReportRoot\ExpertExport-Apprentice-Runtime-$stamp"
$lines=[Collections.Generic.List[string]]::new()
$failed=$false
function Say([string]$s){$lines.Add($s);Write-Host $s}
function Check([string]$n,[bool]$ok,[string]$d=''){$status=if($ok){'PASS'}else{'FAIL'};$script:failed=$script:failed-or!$ok;$l="$n=$status";if($d){$l+=" | $d"};Say $l}
function Wait-Job([string]$id,[int]$timeout=300){$sw=[Diagnostics.Stopwatch]::StartNew();do{$job=Get-ExpertExportJob -Id $id;if($job.status-in @('Pending','Processing','CancelRequested')){Start-Sleep -Seconds 1}}while($job.status-in @('Pending','Processing','CancelRequested') -and $sw.Elapsed.TotalSeconds-lt$timeout);$job}
try{
 New-Item -ItemType Directory -Path $work -Force|Out-Null
 $modulePath="$Repo\scripts\automation\ExpertExport.Automation.psd1";$env:EXPERTEXPORT_AUTOMATION_CLI="$Repo\src\Automation\ExpertExport.Automation.Cli\bin\Release\net8.0\ExpertExport.Automation.Cli.dll"
 $positive='D:\projects\Autodesk\- samples\Autodesk\inventor-sheet-metal-punchtool-new-ide-files\Metric\DimpleSimple_Metric.ipt'
 $negative='D:\projects\Autodesk\- samples\Autodesk\intr2024M03_data\Printer-Sheet-Metal\Motor Bracket_001.ipt'
 $proc=Get-Process Inventor -ErrorAction SilentlyContinue|Where-Object{$_.MainWindowHandle-ne0}|Select-Object -First 1
 if(-not$proc){$exe='C:\Program Files\Autodesk\Inventor 2027\Bin\Inventor.exe';Start-Process -FilePath $exe|Out-Null;$deadline=(Get-Date).AddSeconds(120);do{Start-Sleep -Seconds 2;$proc=Get-Process Inventor -ErrorAction SilentlyContinue|Where-Object{$_.MainWindowHandle-ne0}|Select-Object -First 1}while(-not$proc -and (Get-Date)-lt$deadline);if(-not$proc){throw 'Inventor did not start.'}}
 Say "INVENTOR_PID=$($proc.Id)";Start-Sleep -Seconds 20
 Import-Module $modulePath -Force
 $doctor=Get-ExpertExportDoctor;Check 'DOCTOR_READY' ([bool]$doctor.Ready) (($doctor.Warnings)-join'; ');if(-not$doctor.Ready){throw 'Automation doctor not ready.'}
 $logPath=Join-Path $env:TEMP 'ExpertExport_Activate.log';$logStart=if(Test-Path -LiteralPath $logPath){@(Get-Content -LiteralPath $logPath).Count}else{0}
 Say '[1/3] DXF runtime controls'
 $p=Submit-ExpertExportJob -Source $positive -Output (Join-Path $work 'Positive') -Format DXF -FileNameTemplate '{doc:Name}' -OutputLayout Flat -DisplayName 'Apprentice Positive' -KeepFlatPattern $false -OuterProfileLayer 0 -InteriorProfilesLayer 0 -IdempotencyKey ("apprentice-positive-$stamp")
 $p=Wait-Job $p.id;Check 'POSITIVE_SUCCEEDED' ($p.status-eq'Succeeded') "status=$($p.status) error=$($p.lastError)";if($p.status-eq'Succeeded'){$v=Verify-ExpertExportJob -Id $p.id;Check 'POSITIVE_VERIFIED' ($v.verifyStatus-eq'Passed') $v.message}
 $n=Submit-ExpertExportJob -Source $negative -Output (Join-Path $work 'Negative') -Format DXF -FileNameTemplate '{doc:Name}' -OutputLayout Flat -DisplayName 'Apprentice Negative' -KeepFlatPattern $false -OuterProfileLayer 0 -InteriorProfilesLayer 0 -IdempotencyKey ("apprentice-negative-$stamp")
 $n=Wait-Job $n.id;Check 'NEGATIVE_ERROR_CODE' ($n.status-eq'Failed' -and [string]$n.lastError-match'E_DXF_NO_GEOMETRY') $n.lastError
 $newLog=if(Test-Path -LiteralPath $logPath){@(Get-Content -LiteralPath $logPath|Select-Object -Skip $logStart)}else{@()};$preflight=@($newLog|Where-Object{$_-match'DXF APPRENTICE PREFLIGHT'});Check 'APPRENTICE_PREFLIGHT_LOGGED' ($preflight.Count-ge2) "lines=$($preflight.Count)";$preflight|ForEach-Object{Say "LOG=$_"}
 Say '[2/3] Apprentice/Sys/About harness'
 $harness=Join-Path $work 'Harness';New-Item -ItemType Directory -Path $harness -Force|Out-Null
 $csproj=@'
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
 $csproj=$csproj.Replace('__REPO__',$Repo);[IO.File]::WriteAllText((Join-Path $harness 'Harness.csproj'),$csproj,[Text.UTF8Encoding]::new($false))
 $program=@'
using System.Windows;
using System.Windows.Controls;
using InventorExport.UI;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        var failures = 0;
        void Check(string name, bool ok, string detail)
        {
            Console.WriteLine(name + "=" + (ok ? "PASS" : "FAIL") + " | " + detail);
            if (!ok) failures++;
        }

        var status = ApprenticeServerService.GetStatus();
        var positive = ApprenticeServerService.Inspect(args[0]);
        var negative = ApprenticeServerService.Inspect(args[1]);
        Console.WriteLine("APPRENTICE_STATUS=" + status.StatusText);
        Console.WriteLine("APPRENTICE_POSITIVE_PROBE=" + positive.ProbeStatus);
        Console.WriteLine("APPRENTICE_POSITIVE_FEATURES=" + (positive.FeatureCount?.ToString() ?? "UNKNOWN"));
        Console.WriteLine("APPRENTICE_POSITIVE_BODIES=" + (positive.SurfaceBodyCount?.ToString() ?? "UNKNOWN"));
        Console.WriteLine("APPRENTICE_NEGATIVE_PROBE=" + negative.ProbeStatus);
        Console.WriteLine("APPRENTICE_NEGATIVE_FEATURES=" + (negative.FeatureCount?.ToString() ?? "UNKNOWN"));
        Console.WriteLine("APPRENTICE_NEGATIVE_BODIES=" + (negative.SurfaceBodyCount?.ToString() ?? "UNKNOWN"));
        Check("APPRENTICE_STATUS_VALID", status.StatusText is "AVAILABLE" or "REGISTERED_BUT_UNAVAILABLE" or "NOT_INSTALLED", status.StatusText);
        if (status.StatusText == "AVAILABLE")
        {
            Check("APPRENTICE_POSITIVE_GEOMETRY", positive.ProbeStatus == "OK" && positive.SurfaceBodyCount > 0, positive.ProbeStatus);
            Check("APPRENTICE_NEGATIVE_EMPTY", negative.ProbeStatus == "OK" && negative.SurfaceBodyCount == 0, negative.ProbeStatus);
        }

        var sys = SystemInventoryService.BuildReport();
        Check("SYS_APPRENTICE_SECTION", sys.Contains("APPRENTICE SERVER (OPTIONAL)"), "section");
        Check("SYS_APPRENTICE_STATUS", sys.Contains("Status: " + status.StatusText), status.StatusText);
        Check("SYS_APPRENTICE_GUIDANCE", sys.Contains("Installation:") && sys.Contains("Autodesk Access"), "guidance");
        var support = ApprenticeServerService.GetReportLines();
        Check("SUPPORT_APPRENTICE_STATUS", support.Any(line => line.StartsWith("ApprenticeServer=")), string.Join(" | ", support));
        Check("GUIDANCE_DIAGRAM_TEXT", ApprenticeServerService.BuildGuidance().Contains("read-only"), "guidance");

        var app = new Application();
        var owner = new Window();
        owner.Show();
        var about = new AboutWindow(owner);
        var text = about.FindName("ApprenticeTextBlock") as TextBlock;
        Check("ABOUT_APPRENTICE_TEXT", text is not null && !string.IsNullOrWhiteSpace(text.Text), text?.Text ?? "MISSING");
        Console.WriteLine("ABOUT_APPRENTICE=" + (text?.Text ?? "MISSING"));
        about.Close();
        owner.Close();
        app.Shutdown();
        Console.WriteLine("HARNESS_RESULT=" + (failures == 0 ? "PASS" : "FAIL"));
        return failures == 0 ? 0 : 1;
    }
}
'@
 [IO.File]::WriteAllText((Join-Path $harness 'Program.cs'),$program,[Text.UTF8Encoding]::new($false))
 $harnessLog=Join-Path $work 'Harness.log';& dotnet run --project (Join-Path $harness 'Harness.csproj') -c Release -- $positive $negative 2>&1|Tee-Object -FilePath $harnessLog|Out-Host;$harnessExit=$LASTEXITCODE
 $harnessText=if(Test-Path -LiteralPath $harnessLog){Get-Content -LiteralPath $harnessLog -Raw}else{''};Check 'HARNESS_EXIT' ($harnessExit-eq0) "exit=$harnessExit";$harnessText.Split([Environment]::NewLine)|Where-Object{$_-match'^(APPRENTICE_|SYS_|SUPPORT_|GUIDANCE_|ABOUT_|HARNESS_)'}|ForEach-Object{Say "HARNESS=$_"}
 Say '[3/3] Result'
}catch{Check 'RUNTIME_ERROR' $false $_.Exception.Message}
finally{Say "RESULT=$(if($failed){'FAIL'}else{'PASS'})";Say ('REPORT='+$report);[IO.File]::WriteAllText($report,($lines -join [Environment]::NewLine),[Text.UTF8Encoding]::new($false));try{Set-Clipboard -Value ($lines -join [Environment]::NewLine)}catch{}}
if($failed){exit 1}
