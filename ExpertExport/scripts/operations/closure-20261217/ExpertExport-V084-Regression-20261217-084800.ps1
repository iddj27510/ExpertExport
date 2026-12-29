[CmdletBinding()]
param(
    [string]$Repo='D:\projects\Autodesk\Add-in\ExpertExport',
    [string]$ReportRoot='D:\www',
    [string]$ExpectedMainAddInHash='',
    [string]$ExpectedInstalledVersion='0.8.4',
    [switch]$AllowSourceChanges
)
$ErrorActionPreference='Stop'
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss-fff'
$report="$ReportRoot\ExpertExport-V084-Regression-$stamp.txt"
$work="$ReportRoot\ExpertExport-V084-Regression-$stamp"
New-Item -ItemType Directory -Path $work -Force|Out-Null
$lines=[Collections.Generic.List[string]]::new()
$failed=$false
function Say([string]$s){$lines.Add($s);Write-Host $s}
function Check([string]$n,[bool]$ok,[string]$d=''){
    $status=if($ok){'PASS'}else{'FAIL'}
    $script:failed=$script:failed-or!$ok
    $l="$n=$status"
    if($d){$l+=" | $d"}
    Say $l
}
function Invoke-Dotnet([string[]]$Arguments,[string]$LogPath){
    $old=$ErrorActionPreference
    $ErrorActionPreference='Continue'
    try{
        $output=& dotnet @Arguments 2>&1
        $code=$LASTEXITCODE
    }finally{$ErrorActionPreference=$old}
    $text=(@($output|ForEach-Object{$_.ToString()}) -join [Environment]::NewLine)
    [IO.File]::WriteAllText($LogPath,$text,[Text.UTF8Encoding]::new($false))
    return [pscustomobject]@{ExitCode=$code;Output=$text}
}
function Wait-Job([string]$id,[int]$timeout=300){
    $sw=[Diagnostics.Stopwatch]::StartNew()
    do{
        $job=Get-ExpertExportJob -Id $id
        $procState=Get-Process Inventor -ErrorAction SilentlyContinue|Select-Object -First 1
        $responding=if($procState){[string]$procState.Responding}else{'NO_PROCESS'}
        $title=if($procState){[string]$procState.MainWindowTitle}else{''}
        Say "JOB_POLL id=$id status=$($job.status) error=$($job.lastError) inventor_responding=$responding title=$title elapsed=$([int]$sw.Elapsed.TotalSeconds)s"
        if($job.status -in @('Pending','Processing','CancelRequested')){Start-Sleep -Seconds 5}
    }while($job.status -in @('Pending','Processing','CancelRequested') -and $sw.Elapsed.TotalSeconds -lt $timeout)
    return $job
}
try{
    Say "REPO=$Repo"
    Say "WORK=$work"
    if([string]::IsNullOrWhiteSpace($ExpectedMainAddInHash)){throw 'Pass -ExpectedMainAddInHash from the v0.8.4 deploy report.'}
    $head=(& git -C $Repo rev-parse HEAD).Trim()
    $tag=(& git -C $Repo rev-parse 'v0.8.3^{}').Trim()
    Say "SOURCE_HEAD=$head"
    Say "V083_TAG_COMMIT=$tag"
    Check 'V083_BASELINE_TAG_PRESENT' ([bool]$tag)
    if(-not$AllowSourceChanges){Check 'SOURCE_AT_V083_TAG' ($head-eq$tag)}
    $status=@(& git -C $Repo status --short)
    if(-not$AllowSourceChanges){Check 'SOURCE_CLEAN' ($status.Count -eq 0)}

    $plugin='C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2027'
    $dll=Join-Path $plugin 'InventorExport.MainAddIn.dll'
    $manifest=Join-Path $plugin 'ExpertExport.Inventor.addin'
    Check 'DEPLOYED_FILES_PRESENT' ((Test-Path -LiteralPath $dll) -and (Test-Path -LiteralPath $manifest))
    $deployedHash=(Get-FileHash -LiteralPath $dll -Algorithm SHA256).Hash
    $deployedVersion=(Get-Item -LiteralPath $dll).VersionInfo.FileVersion
    Say "DEPLOYED_MAINADDIN_SHA256=$deployedHash"
    Say "DEPLOYED_VERSION=$deployedVersion"
    Check 'DEPLOYED_V084_HASH' ($deployedHash-eq$ExpectedMainAddInHash)
    Check 'DEPLOYED_VERSION_V084' ($deployedVersion-eq'0.8.4.0')

    $uninstallRoots=@(
        'HKLM:\Software\Microsoft\Windows\CurrentVersion\Uninstall',
        'HKLM:\Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall',
        'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall'
    )
    $uninstall=@(foreach($root in $uninstallRoots){if(Test-Path -LiteralPath $root){Get-ItemProperty (Join-Path $root '*') -ErrorAction SilentlyContinue}})
    $installedVersionPattern='^'+[regex]::Escape($ExpectedInstalledVersion)+'(\.|$)'
    $installed=@($uninstall|Where-Object{$_.DisplayName -like 'Expert Export*' -and [string]$_.DisplayVersion -match $installedVersionPattern})
    Check 'INSTALLED_ENTRY' ($installed.Count -ge 1) "expected=$ExpectedInstalledVersion | "+(($installed|ForEach-Object{"$($_.DisplayName)|$($_.DisplayVersion)|$($_.PSChildName)"}) -join '; ')

    . (Join-Path $Repo 'installer\_version.ps1')
    try{Assert-ExpertExportVersionConsistency -Root $Repo|Out-Null;Check 'VERSION_CONSISTENCY' $true '0.8.4'}catch{Check 'VERSION_CONSISTENCY' $false $_.Exception.Message}

    $collectorCode=[IO.File]::ReadAllText((Join-Path $Repo 'src\MainAddIn\InventorDocumentCollector.cs'))
    Check 'NO_SCREEN_UPDATING_SUPPRESSION' (-not $collectorCode.Contains('_application.ScreenUpdating'))
    $themeCode=[IO.File]::ReadAllText((Join-Path $Repo 'src\Common\UI\InventorThemeService.cs'))
    Check 'THEME_CACHE_PRESENT' ($themeCode.Contains('inventor-appearance.cache') -and $themeCode.Contains('RefreshIfNeeded'))
    $lifecycleCode=[IO.File]::ReadAllText((Join-Path $Repo 'src\Common\UI\MainViewModel.Lifecycle.cs'))
    Check 'SMART_HOME_AUTOCOLLECT_GUARD' ($lifecycleCode.Contains('status.HasActiveDocument') -and $lifecycleCode.Contains('Open a document to auto-collect'))
    $runtimeCode=[IO.File]::ReadAllText((Join-Path $Repo 'src\MainAddIn\AddInRuntime.cs'))
    Check 'NO_SYNC_THEME_ON_ACTIVATION' (-not $runtimeCode.Contains('InventorThemeService.Refresh();'))

    Say '[1/7] Unit tests'
    $testLog=Join-Path $work 'Unit-Tests.log'
    $testResult=Invoke-Dotnet @('test',(Join-Path $Repo 'tests\InventorExport.Engines.Tests\InventorExport.Engines.Tests.csproj'),'-c','Release','--no-restore','-v:minimal') $testLog
    $passedMatch=[regex]::Match($testResult.Output,'Passed:\s*(\d+)')
    $failedMatch=[regex]::Match($testResult.Output,'Failed:\s*(\d+)')
    $passedCount=if($passedMatch.Success){[int]$passedMatch.Groups[1].Value}else{0}
    $failedCount=if($failedMatch.Success){[int]$failedMatch.Groups[1].Value}else{-1}
    Check 'UNIT_TESTS' ($testResult.ExitCode -eq 0 -and $failedCount -eq 0 -and $passedCount -ge 451) "passed=$passedCount failed=$failedCount exit=$($testResult.ExitCode)"
    if($testResult.ExitCode -ne 0){Say ($testResult.Output -split [Environment]::NewLine | Select-Object -Last 40 | Out-String)}

    Say '[2/7] Inventor and automation doctor'
    Get-Process Inventor -ErrorAction SilentlyContinue|ForEach-Object{$_.CloseMainWindow()|Out-Null}
    Start-Sleep -Seconds 2
    Get-Process Inventor -ErrorAction SilentlyContinue|Stop-Process -Force
    Start-Sleep -Seconds 3
    $proc=Get-Process Inventor -ErrorAction SilentlyContinue|Where-Object{$_.MainWindowHandle -ne 0}|Select-Object -First 1
    if(-not$proc){
        $exe='C:\Program Files\Autodesk\Inventor 2027\Bin\Inventor.exe'
        if(-not(Test-Path -LiteralPath $exe)){throw "Inventor executable not found: $exe"}
        Start-Process -FilePath $exe|Out-Null
        $deadline=(Get-Date).AddSeconds(120)
        do{Start-Sleep -Seconds 2;$proc=Get-Process Inventor -ErrorAction SilentlyContinue|Where-Object{$_.MainWindowHandle -ne 0}|Select-Object -First 1}while(-not$proc -and (Get-Date) -lt $deadline)
        if(-not$proc){throw 'Inventor did not start.'}
    }
    Say "INVENTOR_PID=$($proc.Id)"
    Start-Sleep -Seconds 20
    $modulePath=Join-Path $Repo 'scripts\automation\ExpertExport.Automation.psd1'
    $env:EXPERTEXPORT_AUTOMATION_CLI=Join-Path $Repo 'src\Automation\ExpertExport.Automation.Cli\bin\Release\net8.0\ExpertExport.Automation.Cli.dll'
    Import-Module $modulePath -Force
    $doctor=Get-ExpertExportDoctor
    Check 'DOCTOR_READY' ([bool]$doctor.Ready) (($doctor.Warnings)-join'; ')

    $positive='D:\projects\Autodesk\- samples\Autodesk\inventor-sheet-metal-punchtool-new-ide-files\Metric\DimpleSimple_Metric.ipt'
    $negative='D:\projects\Autodesk\- samples\Autodesk\intr2024M03_data\Printer-Sheet-Metal\Motor Bracket_001.ipt'
    foreach($fixture in @($positive,$negative)){if(-not(Test-Path -LiteralPath $fixture)){throw "Fixture not found: $fixture"}}
    $logPath=Join-Path $env:TEMP 'ExpertExport_Activate.log'
    $logStart=if(Test-Path -LiteralPath $logPath){@(Get-Content -LiteralPath $logPath).Count}else{0}

    Say '[3/7] DXF positive control'
    $positiveOutput=Join-Path $work 'Positive'
    $positiveKey="v08x-positive-$stamp"
    $p=Start-ExpertExportJob -Source $positive -Output $positiveOutput -Format DXF -FileNameTemplate '{doc:Name}' -OutputLayout Flat -DisplayName 'v0.8.x Positive' -KeepFlatPattern $false -OuterProfileLayer 0 -InteriorProfilesLayer 0 -IdempotencyKey $positiveKey
    $p=Wait-Job $p.id 300
    Check 'DXF_POSITIVE_SUCCEEDED' ($p.status -eq 'Succeeded') "id=$($p.id) status=$($p.status) error=$($p.lastError)"
    if($p.status -ne 'Succeeded'){throw "DXF positive control did not succeed within 120 seconds."}
    if($p.status -eq 'Succeeded'){
        $v=Test-ExpertExportJob -Id $p.id
        Check 'DXF_POSITIVE_VERIFIED' ($v.verifyStatus -eq 'Passed') $v.message
    }
    $dxfFiles=@(Get-ChildItem -LiteralPath $positiveOutput -Recurse -File -Filter '*.dxf' -ErrorAction SilentlyContinue)
    Check 'DXF_POSITIVE_FILE' ($dxfFiles.Count -ge 1 -and ($dxfFiles|Measure-Object Length -Sum).Sum -gt 0) (($dxfFiles|ForEach-Object{"$($_.FullName)|$($_.Length)"}) -join '; ')

    Say '[4/7] DXF idempotency'
    $p2=Start-ExpertExportJob -Source $positive -Output $positiveOutput -Format DXF -FileNameTemplate '{doc:Name}' -OutputLayout Flat -DisplayName 'v0.8.x Positive Duplicate' -KeepFlatPattern $false -OuterProfileLayer 0 -InteriorProfilesLayer 0 -IdempotencyKey $positiveKey
    Check 'DXF_IDEMPOTENT_SAME_JOB' ($p2.id -eq $p.id) "first=$($p.id) second=$($p2.id)"

    Say '[5/7] DXF empty-fixture control'
    $negativeOutput=Join-Path $work 'Negative'
    $n=Start-ExpertExportJob -Source $negative -Output $negativeOutput -Format DXF -FileNameTemplate '{doc:Name}' -OutputLayout Flat -DisplayName 'v0.8.x Empty Fixture' -KeepFlatPattern $false -OuterProfileLayer 0 -InteriorProfilesLayer 0 -IdempotencyKey "v08x-negative-$stamp"
    $n=Wait-Job $n.id
    Check 'DXF_EMPTY_ERROR_CODE' ($n.status -eq 'Failed' -and [string]$n.lastError -match 'E_DXF_NO_GEOMETRY') $n.lastError
    $negativeDxf=@(Get-ChildItem -LiteralPath $negativeOutput -Recurse -File -Filter '*.dxf' -ErrorAction SilentlyContinue)
    Check 'DXF_EMPTY_NO_FILE' ($negativeDxf.Count -eq 0) "files=$($negativeDxf.Count)"

    Say '[6/7] STEP positive control'
    $stepOutput=Join-Path $work 'Step'
    $s=Start-ExpertExportJob -Source $positive -Output $stepOutput -Format STEP -FileNameTemplate '{doc:Name}' -OutputLayout Flat -DisplayName 'v0.8.x STEP Positive' -IdempotencyKey "v08x-step-$stamp"
    $s=Wait-Job $s.id
    Check 'STEP_POSITIVE_SUCCEEDED' ($s.status -eq 'Succeeded') "id=$($s.id) status=$($s.status) error=$($s.lastError)"
    if($s.status -eq 'Succeeded'){
        $sv=Test-ExpertExportJob -Id $s.id
        Check 'STEP_POSITIVE_VERIFIED' ($sv.verifyStatus -eq 'Passed') $sv.message
    }
    $stepFiles=@(Get-ChildItem -LiteralPath $stepOutput -Recurse -File -ErrorAction SilentlyContinue|Where-Object{$_.Extension -in @('.stp','.step')})
    Check 'STEP_POSITIVE_FILE' ($stepFiles.Count -ge 1 -and ($stepFiles|Measure-Object Length -Sum).Sum -gt 0) (($stepFiles|ForEach-Object{"$($_.FullName)|$($_.Length)"}) -join '; ')

    $newLog=if(Test-Path -LiteralPath $logPath){@(Get-Content -LiteralPath $logPath|Select-Object -Skip $logStart)}else{@()}
    $preflight=@($newLog|Where-Object{$_ -match 'DXF APPRENTICE PREFLIGHT'})
    Check 'APPRENTICE_PREFLIGHT_LOGGED' ($preflight.Count -ge 2) "lines=$($preflight.Count)"
    $preflight|ForEach-Object{Say "LOG=$_"}

    Say '[7/7] Apprentice/Sys/About/support harness'
    $harness=Join-Path $work 'Harness'
    New-Item -ItemType Directory -Path $harness -Force|Out-Null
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
    <ProjectReference Include="__REPO__\src\Common\Core\InventorExport.Core.csproj" />
  </ItemGroup>
</Project>
'@
    $csproj=$csproj.Replace('__REPO__',$Repo)
    [IO.File]::WriteAllText((Join-Path $harness 'Harness.csproj'),$csproj,[Text.UTF8Encoding]::new($false))
    $program=@'
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using InventorExport.UI;
using InventorExport.Engines;
using InventorExport.Core;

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

        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        var owner = new Window();
        owner.Show();
        var about = new AboutWindow(owner);
        var text = about.FindName("ApprenticeTextBlock") as TextBlock;
        Check("ABOUT_APPRENTICE_TEXT", text is not null && !string.IsNullOrWhiteSpace(text.Text), text?.Text ?? "MISSING");
        Console.WriteLine("ABOUT_APPRENTICE=" + (text?.Text ?? "MISSING"));
        about.Close();

        var help = new HelpWindow(owner, args[0], ZipCompressionMode.Optimal, "QuickStart");
        help.Show();
        Check("HELP_WINDOW_LOADED", help.IsLoaded, "loaded");
        Check("HELP_TABS", help.FindName("HelpTabs") is not null, "topics");
        Check("HELP_AUTOMATION_ID", System.Windows.Automation.AutomationProperties.GetAutomationId(help) == "ExpertExport_HelpWindow", "id");
        help.Close();

        var diagnostics = new DiagnosticsWindow(owner);
        diagnostics.Show();
        var diagnosticsText = diagnostics.FindName("ReportText") as TextBox;
        Check("DIAGNOSTICS_WINDOW_LOADED", diagnostics.IsLoaded, "loaded");
        Check("DIAGNOSTICS_REPORT", diagnosticsText is not null && diagnosticsText.Text.Length > 100, diagnosticsText?.Text.Length.ToString() ?? "MISSING");
        Check("DIAGNOSTICS_AUTOMATION_ID", System.Windows.Automation.AutomationProperties.GetAutomationId(diagnostics) == "ExpertExport_DiagnosticsWindow", "id");
        diagnostics.Close();

        var supportWindow = new ExpertExport.Common.UI.SupportBundleWindow(owner, ZipCompressionMode.Optimal);
        supportWindow.Show();
        Check("SUPPORT_WINDOW_LOADED", supportWindow.IsLoaded, "loaded");
        supportWindow.Close();

        var feedback = new ExpertExport.Common.UI.FeedbackWindow(owner, ZipCompressionMode.Optimal);
        feedback.Show();
        Check("FEEDBACK_WINDOW_LOADED", feedback.IsLoaded, "loaded");
        feedback.Close();

        Check("LOG_FOLDER_RESOLVES", !string.IsNullOrWhiteSpace(UiFolderLauncher.LogFolder), UiFolderLauncher.LogFolder);
        owner.Close();
        app.Shutdown();
        Console.WriteLine("HARNESS_RESULT=" + (failures == 0 ? "PASS" : "FAIL"));
        return failures == 0 ? 0 : 1;
    }
}
'@
    [IO.File]::WriteAllText((Join-Path $harness 'Program.cs'),$program,[Text.UTF8Encoding]::new($false))
    $harnessLog=Join-Path $work 'Harness.log'
    $harnessResult=Invoke-Dotnet @('run','--project',(Join-Path $harness 'Harness.csproj'),'-c','Release','--',$positive,$negative) $harnessLog
    Check 'HARNESS_EXIT' ($harnessResult.ExitCode -eq 0) "exit=$($harnessResult.ExitCode)"
    $harnessResult.Output -split [Environment]::NewLine|Where-Object{$_ -match '^(APPRENTICE_|SYS_|SUPPORT_|GUIDANCE_|ABOUT_|HELP_|DIAGNOSTICS_|FEEDBACK_|LOG_FOLDER_|STARTUP_|HARNESS_)'}|ForEach-Object{Say "HARNESS=$_"}
    Check 'HARNESS_RESULT' ($harnessResult.Output -match 'HARNESS_RESULT=PASS')
}catch{
    Check 'REGRESSION_ERROR' $false $_.Exception.Message
}
finally{
    Say "RESULT=$(if($failed){'FAIL'}else{'PASS'})"
    Say ('REPORT='+$report)
    [IO.File]::WriteAllText($report,($lines -join [Environment]::NewLine),[Text.UTF8Encoding]::new($false))
    try{Set-Clipboard -Value ($lines -join [Environment]::NewLine)}catch{}
}
if($failed){exit 1}
