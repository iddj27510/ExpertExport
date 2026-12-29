#requires -Version 7.0
#requires -RunAsAdministrator
[CmdletBinding()]
param(
    [string]$Repo = 'D:\projects\Autodesk\Add-in\ExpertExport',
    [string]$InventorExe = 'C:\Program Files\Autodesk\Inventor 2027\Bin\Inventor.exe',
    [string]$PluginRoot = 'C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2027',
    [string]$PayloadRoot = '',
    [string]$OutputRoot = 'D:\www\---',
    [string]$SettingsPath = '',
    [string]$Framework = 'net10.0-windows',
    [int]$TimeoutSeconds = 180,
    [switch]$SkipBuild,
    [switch]$SkipDeploy,
    [switch]$KeepDeployedPlugin
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$lines = [System.Collections.Generic.List[string]]::new()
$failed = $false
$evidenceDir = $null
$reportPath = $null
$settingsExisted = $false
$settingsBackup = $null
$pluginBackupZip = $null
$pluginDeployed = $false
$inventorStartedByScript = $false
$originalAutomation = $env:EXPERTEXPORT_ENABLE_LOCAL_AUTOMATION
$originalAutoShow = $env:EXPERTEXPORT_AUTO_SHOW_MAIN_WINDOW

function Add-Line([string]$Text) {
    $lines.Add($Text)
    Write-Host $Text
}
function Check([string]$Name, [bool]$Passed, [string]$Detail = '') {
    if (-not $Passed) { $script:failed = $true }
    $line = "$Name=$(if ($Passed) { 'PASS' } else { 'FAIL' })"
    if ($Detail) { $line += " | $Detail" }
    Add-Line $line
}
function Save-Text([string]$Path, [string]$Text) {
    $parent = [IO.Path]::GetDirectoryName($Path)
    if (-not [string]::IsNullOrWhiteSpace($parent)) { [IO.Directory]::CreateDirectory($parent) | Out-Null }
    [IO.File]::WriteAllText($Path, $Text, [Text.UTF8Encoding]::new($false))
}
function Get-InventorProcesses {
    return @(Get-Process -Name Inventor -ErrorAction SilentlyContinue)
}
function Stop-AllTestInventor {
    $watch = [Diagnostics.Stopwatch]::StartNew()
    do {
        foreach ($p in @(Get-InventorProcesses)) {
            try { Stop-Process -Id $p.Id -Force -ErrorAction SilentlyContinue } catch {}
        }
        Start-Sleep -Seconds 1
    } while (@(Get-InventorProcesses).Count -gt 0 -and $watch.Elapsed.TotalSeconds -lt 15)
}
function Get-VisibleWindows {
    return [ExpertExportRuntimeWindowProbe53]::GetVisibleWindows()
}
function Wait-ExpertExportWindow([int]$TimeoutSeconds = 180) {
    $watch = [Diagnostics.Stopwatch]::StartNew()
    $lastLog = -1
    while ($watch.Elapsed.TotalSeconds -lt $TimeoutSeconds) {
        $processes = @(Get-InventorProcesses)
        $ids = @($processes | ForEach-Object Id)
        foreach ($row in @(Get-VisibleWindows)) {
            $parts = $row -split '\|', 3
            if ($parts.Count -ne 3) { continue }
            if (($ids -contains [int]$parts[0]) -and ($parts[2] -like 'Expert Export*')) { return $row }
        }
        $seconds = [int][Math]::Floor($watch.Elapsed.TotalSeconds)
        if ($seconds -ge ($lastLog + 10)) {
            Add-Line "WAIT_MAIN_WINDOW seconds=$seconds processes=$($processes.Count)"
            $lastLog = $seconds
        }
        Start-Sleep -Milliseconds 500
    }
    throw "Expert Export window not found within $TimeoutSeconds seconds."
}
function Wait-WindowGone([IntPtr]$Handle, [int]$TimeoutSeconds = 30) {
    $watch = [Diagnostics.Stopwatch]::StartNew()
    while ($watch.Elapsed.TotalSeconds -lt $TimeoutSeconds) {
        if (-not [ExpertExportRuntimeWindowProbe53]::IsVisible($Handle)) { return $true }
        Start-Sleep -Milliseconds 250
    }
    return $false
}
function Find-CrashWindow([int]$MainPid, [int]$TimeoutSeconds = 30) {
    $watch = [Diagnostics.Stopwatch]::StartNew()
    $condition = [System.Windows.Automation.PropertyCondition]::new(
        [System.Windows.Automation.AutomationElement]::AutomationIdProperty, 'ExpertExport_CrashReportText')
    while ($watch.Elapsed.TotalSeconds -lt $TimeoutSeconds) {
        $fallback = $null
        foreach ($row in @(Get-VisibleWindows)) {
            $parts = $row -split '\|', 3
            if ($parts.Count -ne 3) { continue }
            if ([int]$parts[0] -ne $MainPid) { continue }
            if ($parts[2] -match 'Autodesk Inventor') { continue }
            $handle = [IntPtr]([long]$parts[1])
            try {
                $window = [System.Windows.Automation.AutomationElement]::FromHandle($handle)
                $element = $window.FindFirst([System.Windows.Automation.TreeScope]::Descendants, $condition)
                if ($null -ne $element) {
                    $candidate = [pscustomobject]@{ Window = $window; Element = $element; Handle = $handle; Title = $parts[2] }
                    if ($parts[2] -match 'Crash / Error Report') { return $candidate }
                    if ($null -eq $fallback) { $fallback = $candidate }
                }
            } catch {}
        }
        if ($null -ne $fallback) { return $fallback }
        Start-Sleep -Milliseconds 250
    }
    throw "Crash report window not found for Inventor PID $MainPid."
}
function Wait-UiaById($Scope, [string]$AutomationId, [int]$TimeoutSeconds = 30) {
    $watch = [Diagnostics.Stopwatch]::StartNew()
    $condition = [System.Windows.Automation.PropertyCondition]::new(
        [System.Windows.Automation.AutomationElement]::AutomationIdProperty, $AutomationId)
    while ($watch.Elapsed.TotalSeconds -lt $TimeoutSeconds) {
        $element = $Scope.FindFirst([System.Windows.Automation.TreeScope]::Descendants, $condition)
        if ($null -ne $element) { return $element }
        Start-Sleep -Milliseconds 250
    }
    throw "UI Automation element not found: $AutomationId"
}
function Wait-UiaGone($Scope, [string]$AutomationId, [int]$TimeoutSeconds = 30) {
    $watch = [Diagnostics.Stopwatch]::StartNew()
    $condition = [System.Windows.Automation.PropertyCondition]::new(
        [System.Windows.Automation.AutomationElement]::AutomationIdProperty, $AutomationId)
    while ($watch.Elapsed.TotalSeconds -lt $TimeoutSeconds) {
        $element = $Scope.FindFirst([System.Windows.Automation.TreeScope]::Descendants, $condition)
        if ($null -eq $element) { return $true }
        Start-Sleep -Milliseconds 250
    }
    return $false
}
function Get-UiaText($Element) {
    try {
        $pattern = $Element.GetCurrentPattern([System.Windows.Automation.TextPattern]::Pattern)
        return $pattern.DocumentRange.GetText(-1)
    } catch {}
    try {
        $pattern = $Element.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern)
        return $pattern.Current.Value
    } catch {}
    return [string]$Element.Current.Name
}
function Invoke-Uia($Element) {
    $pattern = $Element.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern)
    $pattern.Invoke()
}
function Send-AutomationCommand([string]$Command) {
    $pipe = [IO.Pipes.NamedPipeClientStream]::new(
        '.', 'ExpertExport.LocalUiAutomation.v1', [IO.Pipes.PipeDirection]::InOut)
    try {
        $pipe.Connect(10000)
        $writer = [IO.StreamWriter]::new($pipe)
        $writer.AutoFlush = $true
        $writer.WriteLine($Command)
        $reader = [IO.StreamReader]::new($pipe)
        $response = $reader.ReadLine()
        if ($response -ne 'OK') { throw "Local automation bridge response: $response" }
    } finally {
        if ($null -ne $pipe) { $pipe.Dispose() }
    }
}
function Expand-Telemetry($Window) {
    $expander = Wait-UiaById $Window 'ExpertExport_TelemetryExpander' 15
    $pattern = $expander.GetCurrentPattern([System.Windows.Automation.ExpandCollapsePattern]::Pattern)
    if ($pattern.Current.ExpandCollapseState -eq [System.Windows.Automation.ExpandCollapseState]::Collapsed) {
        $pattern.Expand()
    }
    Start-Sleep -Milliseconds 500
}
function Wait-TelemetrySummary($Window, [string]$RequiredText, [int]$TimeoutSeconds = 30) {
    $watch = [Diagnostics.Stopwatch]::StartNew()
    $last = ''
    while ($watch.Elapsed.TotalSeconds -lt $TimeoutSeconds) {
        try {
            $element = Wait-UiaById $Window 'ExpertExport_TelemetrySummary' 2
            $last = Get-UiaText $element
            $normalized = [regex]::Replace($last, '\s+', ' ')
            if ($normalized.Contains($RequiredText)) { return $last }
        } catch {}
        Start-Sleep -Milliseconds 250
    }
    throw "Telemetry summary did not contain '$RequiredText'. Last summary: $last"
}
function Assert-TelemetryPrivacySafe([string]$Text, [string]$Scenario) {
    $normalized = [regex]::Replace($Text, '\s+', ' ')
    $checks = [ordered]@{
        EssentialLevel = $normalized.Contains('Level: EssentialAnonymous')
        NetworkNotConfigured = $normalized.Contains('Network delivery: not configured')
        NoDrivePath = ($Text -notmatch '[A-Za-z]:\\')
        NoExceptionText = ($Text -notmatch 'runtime smoke|InvalidOperationException')
        NoStackTrace = ($Text -notmatch 'Stack Trace|System\.')
        NoUserName = (-not $Text.Contains([Environment]::UserName))
    }
    foreach ($entry in $checks.GetEnumerator()) {
        Check ($Scenario + '_' + $entry.Key) ([bool]$entry.Value)
    }
}
function Set-TestTelemetryLevel([string]$Level) {
    if ([string]::IsNullOrWhiteSpace($SettingsPath)) {
        $script:SettingsPath = Join-Path $env:APPDATA 'ExpertExport\settings.json'
    }
    $script:settingsExisted = Test-Path -LiteralPath $SettingsPath -PathType Leaf
    if ($script:settingsExisted) {
        $script:settingsBackup = Join-Path $evidenceDir 'settings.before.json'
        Copy-Item -LiteralPath $SettingsPath -Destination $script:settingsBackup -Force
        $root = Get-Content -Raw -LiteralPath $SettingsPath | ConvertFrom-Json
    } else {
        $root = [pscustomobject]@{
            SchemaVersion = 1
            ProjectId = 'default'
            Machine = [pscustomobject]@{}
            User = [pscustomobject]@{}
            Project = [pscustomobject]@{}
        }
    }
    if ($null -eq $root.User) { $root | Add-Member -NotePropertyName User -NotePropertyValue ([pscustomobject]@{}) }
    $root.User | Add-Member -NotePropertyName TelemetryLevel -NotePropertyValue $Level -Force
    $parent = [IO.Path]::GetDirectoryName($SettingsPath)
    if (-not [string]::IsNullOrWhiteSpace($parent)) { [IO.Directory]::CreateDirectory($parent) | Out-Null }
    $json = $root | ConvertTo-Json -Depth 100
    [IO.File]::WriteAllText($SettingsPath, $json, [Text.UTF8Encoding]::new($false))
    Add-Line "SETTINGS_PATH=$SettingsPath"
    Add-Line "SETTINGS_BACKUP=$(if ($script:settingsExisted) { $script:settingsBackup } else { 'NONE' })"
    Add-Line "TELEMETRY_LEVEL_FORCED=$Level"
}
function Restore-TestSettings {
    if ([string]::IsNullOrWhiteSpace($script:SettingsPath)) { return }
    try {
        if ($script:settingsExisted -and $script:settingsBackup -and (Test-Path -LiteralPath $script:settingsBackup)) {
            Copy-Item -LiteralPath $script:settingsBackup -Destination $script:SettingsPath -Force
            Add-Line 'SETTINGS_RESTORED=PASS'
        } elseif (-not $script:settingsExisted -and (Test-Path -LiteralPath $script:SettingsPath)) {
            Remove-Item -LiteralPath $script:SettingsPath -Force
            Add-Line 'SETTINGS_RESTORED=PASS | created test settings removed'
        } else {
            Add-Line 'SETTINGS_RESTORED=NOT_REQUIRED'
        }
    } catch {
        $script:failed = $true
        Add-Line ('SETTINGS_RESTORED=FAIL | ' + $_.Exception.Message)
    }
}

try {
    Add-Type -AssemblyName UIAutomationClient
    Add-Type -AssemblyName UIAutomationTypes
    Add-Type -TypeDefinition @'
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
public static class ExpertExportRuntimeWindowProbe53
{
    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
    [DllImport("user32.dll")] private static extern bool EnumWindows(EnumWindowsProc callback, IntPtr lParam);
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hWnd);
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int maxCount);
    public static string[] GetVisibleWindows()
    {
        var rows = new List<string>();
        EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
        {
            if (!IsWindowVisible(hWnd)) return true;
            uint pid;
            GetWindowThreadProcessId(hWnd, out pid);
            var text = new StringBuilder(1024);
            GetWindowText(hWnd, text, text.Capacity);
            if (text.Length > 0) rows.Add(pid + "|" + hWnd.ToInt64() + "|" + text.ToString());
            return true;
        }, IntPtr.Zero);
        return rows.ToArray();
    }
    public static bool IsVisible(IntPtr hWnd) { return IsWindowVisible(hWnd); }
}
public static class ExpertExportInventorSta53
{
    public static string SetVisible()
    {
        string result = "";
        var thread = new Thread(() =>
        {
            object app = null;
            try
            {
                Type type = Type.GetTypeFromProgID("Inventor.Application");
                if (type == null) { result = "ERROR=Inventor.Application is not registered"; return; }
                app = Activator.CreateInstance(type);
                string before = Convert.ToString(type.InvokeMember("Visible", BindingFlags.GetProperty, null, app, null));
                type.InvokeMember("Visible", BindingFlags.SetProperty, null, app, new object[] { true });
                string after = Convert.ToString(type.InvokeMember("Visible", BindingFlags.GetProperty, null, app, null));
                result = "OK|activeObject=False|visibleBefore=" + before + "|visibleAfter=" + after;
            }
            catch (Exception ex) { result = "ERROR=" + ex; }
            finally
            {
                if (app != null) { try { Marshal.FinalReleaseComObject(app); } catch {} }
            }
        });
        thread.IsBackground = true;
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        if (!thread.Join(30000)) return "ERROR=STA COM timeout";
        return result;
    }
}
'@

    $repoItem = Get-Item -LiteralPath $Repo -ErrorAction Stop
    $repoPath = [string]$repoItem.FullName
    $stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
    $evidenceDir = Join-Path $OutputRoot "ExpertExport-Task53-TelemetryRuntime-$stamp"
    [IO.Directory]::CreateDirectory($evidenceDir) | Out-Null
    $reportPath = Join-Path $evidenceDir 'Report.txt'

    Add-Line 'EXPERT EXPORT - TASK 53 TELEMETRY RUNTIME SMOKE'
    Add-Line "REPOSITORY=$repoPath"
    Add-Line "INVENTOR_EXE=$InventorExe"
    Add-Line "PLUGIN_ROOT=$PluginRoot"
    Add-Line "EVIDENCE=$evidenceDir"
    Add-Line ('SCRIPT_SHA256=' + (Get-FileHash -LiteralPath $PSCommandPath -Algorithm SHA256).Hash)
    Add-Line 'APPROVAL=isolated Inventor runtime smoke; no commit, tag, release, installer or network delivery'

    $running = @(Get-InventorProcesses)
    Check 'INVENTOR_NOT_RUNNING' ($running.Count -eq 0) "processes=$($running.Count)"
    if ($running.Count -gt 0) { throw 'Close Inventor before running this gate. No test process was stopped.' }
    Check 'INVENTOR_EXECUTABLE' (Test-Path -LiteralPath $InventorExe -PathType Leaf) $InventorExe
    if (-not (Test-Path -LiteralPath $InventorExe -PathType Leaf)) { throw "Inventor executable not found: $InventorExe" }

    $handler = Get-Content -Raw -LiteralPath (Join-Path $repoPath 'src\Common\UI\GlobalExceptionHandler.cs')
    $runtime = Get-Content -Raw -LiteralPath (Join-Path $repoPath 'src\MainAddIn\AddInRuntime.cs')
    $service = Get-Content -Raw -LiteralPath (Join-Path $repoPath 'src\Common\Core\Telemetry\TelemetryService.cs')
    $mainWindow = Get-Content -Raw -LiteralPath (Join-Path $repoPath 'src\Common\UI\MainWindow.xaml.cs')
    $server = Get-Content -Raw -LiteralPath (Join-Path $repoPath 'src\MainAddIn\StandardAddInServer.cs')
    Check 'CRASH_TELEMETRY_HOOK' ($handler.Contains('SafeRecordCrashTelemetry('))
    Check 'SHARED_TELEMETRY_SINK' ($runtime.Contains('_telemetry.RecordCrash'))
    Check 'CHANGED_NOTIFICATION' ($service.Contains('public event EventHandler? Changed;'))
    Check 'CRASH_SMOKE_COMMAND' ($mainWindow.Contains('CrashReportSmoke'))
    Check 'AUTO_SHOW_HOOK' ($server.Contains('EXPERTEXPORT_AUTO_SHOW_MAIN_WINDOW'))
    $networkMatches = Get-ChildItem -LiteralPath (Join-Path $repoPath 'src\Common\Core\Telemetry') -Filter '*.cs' |
        Select-String -Pattern 'HttpClient|WebClient|WebRequest|Socket|TcpClient|UdpClient|https?://|File\.|Directory\.|StreamWriter'
    Check 'NO_NETWORK_OR_DISK_TELEMETRY_CODE' ($null -eq $networkMatches)

    if ([string]::IsNullOrWhiteSpace($PayloadRoot)) {
        $PayloadRoot = Join-Path $repoPath "src\MainAddIn\bin\Release\$Framework"
    }
    Check 'PAYLOAD_ROOT' (Test-Path -LiteralPath (Join-Path $PayloadRoot 'InventorExport.MainAddIn.dll') -PathType Leaf) $PayloadRoot
    if (-not (Test-Path -LiteralPath (Join-Path $PayloadRoot 'InventorExport.MainAddIn.dll') -PathType Leaf)) {
        throw "Built payload not found: $PayloadRoot"
    }

    if (-not $SkipBuild) {
        Add-Line 'STEP=BUILD'
        $solution = Join-Path $repoPath 'ExpertExport.sln'
        $buildOutput = @(& dotnet build $solution -c Release -t:Rebuild --nologo -v:minimal -p:EnableWindowsTargeting=true -p:TreatWarningsAsErrors=true -p:NuGetAudit=false 2>&1)
        $buildExit = $LASTEXITCODE
        $buildText = (@($buildOutput | ForEach-Object { [string]$_ }) -join [Environment]::NewLine)
        $buildLog = Join-Path $evidenceDir 'dotnet-build.log'
        Save-Text $buildLog $buildText
        Check 'RELEASE_BUILD' ($buildExit -eq 0) "exit=$buildExit log=$buildLog"
        if ($buildExit -ne 0) { throw 'Release build failed before deployment.' }
    } else {
        Add-Line 'RELEASE_BUILD=SKIPPED_BY_REQUEST'
    }

    if (-not $SkipDeploy) {
        Add-Line 'STEP=DEPLOY'
        if (Test-Path -LiteralPath $PluginRoot -PathType Container) {
            $pluginBackupZip = Join-Path $evidenceDir 'PluginBackup.zip'
            Compress-Archive -Path (Join-Path $PluginRoot '*') -DestinationPath $pluginBackupZip -CompressionLevel Optimal
            Add-Line "PLUGIN_BACKUP=$pluginBackupZip"
        }
        if (Test-Path -LiteralPath $PluginRoot -PathType Container) {
            Remove-Item -LiteralPath $PluginRoot -Recurse -Force
        }
        [IO.Directory]::CreateDirectory($PluginRoot) | Out-Null
        Get-ChildItem -LiteralPath $PayloadRoot -File | Copy-Item -Destination $PluginRoot -Force
        $payloadHash = (Get-FileHash -LiteralPath (Join-Path $PayloadRoot 'InventorExport.MainAddIn.dll') -Algorithm SHA256).Hash
        $deployedHash = (Get-FileHash -LiteralPath (Join-Path $PluginRoot 'InventorExport.MainAddIn.dll') -Algorithm SHA256).Hash
        Check 'DEPLOYED_MAINADDIN_HASH' ($payloadHash -eq $deployedHash) $deployedHash
        if ($payloadHash -ne $deployedHash) { throw 'Deployed MainAddIn hash mismatch.' }
        $pluginDeployed = $true
    } else {
        Add-Line 'DEPLOY=SKIPPED_BY_REQUEST'
    }

    Set-TestTelemetryLevel 'EssentialAnonymous'
    $env:EXPERTEXPORT_ENABLE_LOCAL_AUTOMATION = '1'
    $env:EXPERTEXPORT_AUTO_SHOW_MAIN_WINDOW = '1'

    Add-Line 'STEP=START_INVENTOR'
    $start = Start-Process -FilePath $InventorExe -PassThru
    $inventorStartedByScript = $true
    Add-Line "INVENTOR_STARTED_PID=$($start.Id)"

    $mainRow = $null
    $earlyWatch = [Diagnostics.Stopwatch]::StartNew()
    while ($earlyWatch.Elapsed.TotalSeconds -lt 10) {
        try { $mainRow = Wait-ExpertExportWindow 1; break } catch {}
        Start-Sleep -Milliseconds 500
    }
    if ($null -eq $mainRow) {
        Add-Line 'STEP=STA_COM_VISIBLE'
        $comResult = [ExpertExportInventorSta53]::SetVisible()
        Add-Line "STA_COM_RESULT=$comResult"
        if ($comResult -notlike 'OK*') { throw "STA COM visibility failed: $comResult" }
        $mainRow = Wait-ExpertExportWindow $TimeoutSeconds
    }

    $mainParts = $mainRow -split '\|', 3
    $mainPid = [int]$mainParts[0]
    $mainHandle = [IntPtr]([long]$mainParts[1])
    Add-Line "MAIN_WINDOW pid=$mainPid handle=$mainHandle title=$($mainParts[2])"
    Check 'MAIN_WINDOW' $true $mainParts[2]
    $mainWindow = [System.Windows.Automation.AutomationElement]::FromHandle($mainHandle)

    Add-Line 'STEP=TELEMETRY_BEFORE'
    Expand-Telemetry $mainWindow
    $beforeSummary = Wait-TelemetrySummary $mainWindow 'Crashes: 0' 30
    Save-Text (Join-Path $evidenceDir 'telemetry-before.txt') $beforeSummary
    Add-Line 'TELEMETRY_BEFORE=PASS | Crashes: 0'
    Assert-TelemetryPrivacySafe $beforeSummary 'BEFORE'

    Add-Line 'STEP=TRIGGER_CRASH'
    Send-AutomationCommand 'CrashReportSmoke'
    $crash = Find-CrashWindow $mainPid 30
    Add-Line "CRASH_WINDOW pid=$mainPid handle=$($crash.Handle) title=$($crash.Title)"
    $crashText = Get-UiaText $crash.Element
    Save-Text (Join-Path $evidenceDir 'crash-report.txt') $crashText
    Check 'CRASH_DIALOG' ($crashText.Contains('Schema=expert-export-crash-v1')) 'Schema=expert-export-crash-v1'
    Check 'CRASH_NETWORK_DISABLED' ($crashText.Contains('NetworkDelivery=Disabled')) 'NetworkDelivery=Disabled'

    Add-Line 'STEP=CONTINUE'
    Invoke-Uia (Wait-UiaById $crash.Window 'ExpertExport_CrashContinue' 5)
    $gone = $false
    if ($crash.Handle -ne $mainHandle) { $gone = Wait-WindowGone $crash.Handle 30 }
    if (-not $gone) { $gone = Wait-UiaGone $crash.Window 'ExpertExport_CrashReportText' 30 }
    Check 'CRASH_DIALOG_CLOSED' $gone
    $mainAfter = Wait-ExpertExportWindow 15
    Check 'INVENTOR_ALIVE' ($null -ne $mainAfter) $mainAfter

    Add-Line 'STEP=TELEMETRY_AFTER'
    $mainWindowAfter = [System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]([long]$mainParts[1]))
    Expand-Telemetry $mainWindowAfter
    $afterSummary = Wait-TelemetrySummary $mainWindowAfter 'Crashes: 1' 30
    Save-Text (Join-Path $evidenceDir 'telemetry-after.txt') $afterSummary
    Add-Line 'TELEMETRY_AFTER=PASS | Crashes: 1'
    Assert-TelemetryPrivacySafe $afterSummary 'AFTER'
    Check 'CRASH_COUNT_INCREMENTED' (([regex]::Replace($beforeSummary, '\s+', ' ').Contains('Crashes: 0')) -and ([regex]::Replace($afterSummary, '\s+', ' ').Contains('Crashes: 1'))) '0 -> 1'

    Add-Line 'LEGAL_LEVEL1_APPROVAL=PENDING'
    Add-Line 'FREE_ANONYMOUS_RECEIVER=PENDING'
    Add-Line 'NETWORK_DELIVERY=DISABLED'
    Add-Line 'PASS No commit, tag, release, installer or network delivery was created'
}
catch {
    $failed = $true
    Add-Line ('ERROR=' + $_.Exception.Message)
}
finally {
    if ($inventorStartedByScript) { Stop-AllTestInventor }
    Restore-TestSettings
    if ($pluginDeployed -and -not $KeepDeployedPlugin) {
        try {
            if (Test-Path -LiteralPath $PluginRoot -PathType Container) {
                Remove-Item -LiteralPath $PluginRoot -Recurse -Force
            }
            if ($pluginBackupZip -and (Test-Path -LiteralPath $pluginBackupZip)) {
                [IO.Directory]::CreateDirectory($PluginRoot) | Out-Null
                Expand-Archive -LiteralPath $pluginBackupZip -DestinationPath $PluginRoot -Force
            }
            Add-Line 'PLUGIN_RESTORED=PASS'
        } catch {
            $failed = $true
            Add-Line ('PLUGIN_RESTORED=FAIL | ' + $_.Exception.Message)
        }
    } elseif ($pluginDeployed -and $KeepDeployedPlugin) {
        Add-Line 'PLUGIN_RESTORED=SKIPPED_BY_REQUEST'
    }
    $env:EXPERTEXPORT_ENABLE_LOCAL_AUTOMATION = $originalAutomation
    $env:EXPERTEXPORT_AUTO_SHOW_MAIN_WINDOW = $originalAutoShow
    Add-Line ''
    Add-Line ('RESULT=' + $(if ($failed) { 'FAIL' } else { 'PASS' }))
    if ($evidenceDir) { Add-Line ('EVIDENCE=' + $evidenceDir) }
    if ([string]::IsNullOrWhiteSpace($reportPath)) {
        [IO.Directory]::CreateDirectory($OutputRoot) | Out-Null
        $reportPath = Join-Path $OutputRoot ('ExpertExport-Task53-TelemetryRuntime-Report-' + (Get-Date -Format 'yyyyMMdd_HHmmss') + '.txt')
    }
    $text = $lines -join [Environment]::NewLine
    Save-Text $reportPath $text
    if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) { Set-Clipboard -Value $text }
    Write-Output $text
}

if ($failed) { throw 'Task 53 telemetry runtime smoke failed.' }
