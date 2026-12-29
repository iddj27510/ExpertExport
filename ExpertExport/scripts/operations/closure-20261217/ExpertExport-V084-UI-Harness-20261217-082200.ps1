[CmdletBinding()]
param(
    [string]$Repo='D:\projects\Autodesk\Add-in\ExpertExport',
    [string]$ReportRoot='D:\www'
)
$ErrorActionPreference='Stop'
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss-fff'
$report="$ReportRoot\ExpertExport-V084-UI-Harness-$stamp.txt"
$lines=[Collections.Generic.List[string]]::new()
$failed=$false
$windows=[Collections.Generic.List[object]]::new()
function Say([string]$s){$lines.Add($s);Write-Host $s}
function Check([string]$n,[bool]$ok,[string]$d=''){if(!$ok){$script:failed=$true};$l="$n=$(if($ok){'PASS'}else{'FAIL'})";if($d){$l+=" | $d"};Say $l}
function Unwrap-Arg($value){
    if($null -eq $value){return $null}
    return $value.PSObject.BaseObject
}
function Get-XmlIds([string]$path){
    [xml]$doc=Get-Content -LiteralPath $path -Raw
    return @($doc.SelectNodes("//*[@AutomationProperties.AutomationId]") | ForEach-Object { $_.GetAttribute('AutomationProperties.AutomationId') })
}
try{
    if([Threading.Thread]::CurrentThread.ApartmentState -ne [Threading.ApartmentState]::STA){throw 'Run this script with powershell.exe -STA or pwsh -STA.'}
    Add-Type -AssemblyName PresentationFramework
    Add-Type -AssemblyName WindowsBase
    Add-Type -AssemblyName System.Xaml
    $out=Join-Path $Repo 'src\Common\UI\bin\Release\net48'
    foreach($dll in @('InventorExport.Core.dll','InventorExport.Engines.dll','InventorExport.UI.dll')){
        $p=Join-Path $out $dll
        if(-not(Test-Path -LiteralPath $p)){throw "Missing built UI dependency: $p"}
        [Reflection.Assembly]::LoadFrom($p)|Out-Null
        Check "LOAD_$dll" $true
    }
    $app=New-Object System.Windows.Application
    $app.ShutdownMode=[System.Windows.ShutdownMode]::OnExplicitShutdown
    $ui=[Reflection.Assembly]::LoadFrom((Join-Path $out 'InventorExport.UI.dll'))
    $engines=[Reflection.Assembly]::LoadFrom((Join-Path $out 'InventorExport.Engines.dll'))
    $windowType=[System.Windows.Window]
    $zipType=$engines.GetType('InventorExport.Engines.ZipCompressionMode',$true)
    $optimal=[Enum]::Parse($zipType,'Optimal')
    $tempOut=Join-Path ([IO.Path]::GetTempPath()) ('ExpertExport-UI-Harness-'+$stamp)
    New-Item -ItemType Directory -Path $tempOut -Force|Out-Null

    $helpType=$ui.GetType('InventorExport.UI.HelpWindow',$true)
    $helpCtor=$helpType.GetConstructor([type[]]@($windowType,[string],$zipType,[string]))
    Check 'HELP_CTOR' ($null-ne$helpCtor)
    $helpArgs=[object[]]@((Unwrap-Arg $null),(Unwrap-Arg $tempOut),(Unwrap-Arg $optimal),(Unwrap-Arg 'QuickStart'))
    $help=$helpCtor.Invoke($helpArgs)
    $windows.Add($help)
    $help.Show();[Windows.Threading.Dispatcher]::CurrentDispatcher.Invoke([Action]{},[Windows.Threading.DispatcherPriority]::ApplicationIdle)
    Check 'HELP_WINDOW_SHOWN' $help.IsLoaded
    Check 'HELP_TABS_PRESENT' ($null-ne$help.FindName('HelpTabs'))
    Check 'HELP_QUICK_START_PRESENT' ($null-ne$help.FindName('QuickStartTab'))
    Check 'HELP_SHORTCUTS_PRESENT' ($null-ne$help.FindName('ShortcutsTab'))
    Check 'HELP_TROUBLESHOOTING_PRESENT' ($null-ne$help.FindName('TroubleshootingTab'))
    Check 'HELP_AUTOMATION_ID' ([Windows.Automation.AutomationProperties]::GetAutomationId($help) -eq 'ExpertExport_HelpWindow')
    $help.Close()

    $diagType=$ui.GetType('InventorExport.UI.DiagnosticsWindow',$true)
    $diagCtor=$diagType.GetConstructor([type[]]@($windowType))
    Check 'DIAGNOSTICS_CTOR' ($null-ne$diagCtor)
    $diagArgs=[object[]]@((Unwrap-Arg $null))
    $diag=$diagCtor.Invoke($diagArgs)
    $windows.Add($diag)
    $diag.Show();[Windows.Threading.Dispatcher]::CurrentDispatcher.Invoke([Action]{},[Windows.Threading.DispatcherPriority]::ApplicationIdle)
    $reportText=$diag.FindName('ReportText')
    Check 'DIAGNOSTICS_WINDOW_SHOWN' $diag.IsLoaded
    Check 'DIAGNOSTICS_REPORT_PRESENT' ($null-ne$reportText)
    Check 'DIAGNOSTICS_REPORT_NONEMPTY' ($reportText.Text.Length -gt 100) "chars=$($reportText.Text.Length)"
    Check 'DIAGNOSTICS_AUTOMATION_ID' ([Windows.Automation.AutomationProperties]::GetAutomationId($diag) -eq 'ExpertExport_DiagnosticsWindow')
    $diag.Close()

    foreach($typeName in @('ExpertExport.Common.UI.SupportBundleWindow','ExpertExport.Common.UI.FeedbackWindow')){
        $t=$ui.GetType($typeName,$true)
        $ctor=$t.GetConstructor([type[]]@($windowType,$zipType))
        Check "CTOR_$typeName" ($null-ne$ctor)
        $windowArgs=[object[]]@((Unwrap-Arg $null),(Unwrap-Arg $optimal))
        $w=$ctor.Invoke($windowArgs)
        $windows.Add($w)
        $w.Show();[Windows.Threading.Dispatcher]::CurrentDispatcher.Invoke([Action]{},[Windows.Threading.DispatcherPriority]::ApplicationIdle)
        Check "SHOWN_$typeName" $w.IsLoaded
        $w.Close()
    }

    $launcher=$ui.GetType('InventorExport.UI.UiFolderLauncher',$true)
    $logFolder=$launcher.GetProperty('LogFolder').GetValue($null)
    Check 'LOG_FOLDER_RESOLVES' (-not [string]::IsNullOrWhiteSpace($logFolder)) $logFolder

    $mainIds=@(Get-XmlIds (Join-Path $Repo 'src\Common\UI\MainWindow.xaml'))
    foreach($id in @('ExpertExport_HelpMenuBtn','ExpertExport_SupportMenuBtn','ExpertExport_HelpQuickStartItem','ExpertExport_HelpShortcutsItem','ExpertExport_HelpTroubleshootingItem','ExpertExport_HelpOpenOutputItem','ExpertExport_HelpOpenLogsItem','ExpertExport_HelpDiagnosticsItem','ExpertExport_SupportBundleItem','ExpertExport_SupportFeedbackItem')){
        Check "MAIN_XML_ID_$id" ($mainIds -contains $id)
    }
    $helpIds=@(Get-XmlIds (Join-Path $Repo 'src\Common\UI\HelpWindow.xaml'))
    foreach($id in @('ExpertExport_HelpWindow','ExpertExport_HelpTabs','ExpertExport_HelpOpenOutputBtn','ExpertExport_HelpOpenLogsBtn','ExpertExport_HelpDiagnosticsBtn','ExpertExport_HelpSupportBtn','ExpertExport_HelpCloseBtn')){
        Check "HELP_XML_ID_$id" ($helpIds -contains $id)
    }
    $diagIds=@(Get-XmlIds (Join-Path $Repo 'src\Common\UI\DiagnosticsWindow.xaml'))
    foreach($id in @('ExpertExport_DiagnosticsWindow','ExpertExport_DiagnosticsReport','ExpertExport_DiagnosticsRefreshBtn','ExpertExport_DiagnosticsCopyBtn','ExpertExport_DiagnosticsSaveBtn','ExpertExport_DiagnosticsOpenLogsBtn','ExpertExport_DiagnosticsCloseBtn')){
        Check "DIAG_XML_ID_$id" ($diagIds -contains $id)
    }
    $mainCode=[IO.File]::ReadAllText((Join-Path $Repo 'src\Common\UI\MainWindow.xaml.cs'))
    foreach($handler in @('OnHelpMenuRequested','OnSupportMenuRequested','OnHelpRequested','OnDiagnosticsRequested','OnSupportRequested','OnFeedbackRequested','OnOpenOutputFolderRequested','OnOpenLogsFolderRequested')){
        Check "HANDLER_$handler" $mainCode.Contains($handler)
    }
    $mainXaml=[IO.File]::ReadAllText((Join-Path $Repo 'src\Common\UI\MainWindow.xaml'))
    Check 'NO_CHECK_FOR_UPDATES_YET' (-not $mainXaml.Contains('Check for Updates'))
    Check 'NO_STANDALONE_FEEDBACK_BUTTON' (-not $mainXaml.Contains('ExpertExport_FeedbackBtn'))

    $collectorCode=[IO.File]::ReadAllText((Join-Path $Repo 'src\MainAddIn\InventorDocumentCollector.cs'))
    Check 'NO_SCREEN_UPDATING_SUPPRESSION' (-not $collectorCode.Contains('_application.ScreenUpdating'))
    $themeCode=[IO.File]::ReadAllText((Join-Path $Repo 'src\Common\UI\InventorThemeService.cs'))
    Check 'THEME_CACHE_PRESENT' ($themeCode.Contains('inventor-appearance.cache') -and $themeCode.Contains('RefreshIfNeeded'))
    $lifecycleCode=[IO.File]::ReadAllText((Join-Path $Repo 'src\Common\UI\MainViewModel.Lifecycle.cs'))
    Check 'SMART_HOME_AUTOCOLLECT_GUARD' ($lifecycleCode.Contains('status.HasActiveDocument') -and $lifecycleCode.Contains('Open a document to auto-collect'))
    $runtimeCode=[IO.File]::ReadAllText((Join-Path $Repo 'src\MainAddIn\AddInRuntime.cs'))
    Check 'NO_SYNC_THEME_ON_ACTIVATION' (-not $runtimeCode.Contains('InventorThemeService.Refresh();'))
    $app.Shutdown()
}catch{Check 'ERROR' $false $_.Exception.Message}
finally{
    foreach($w in $windows){try{if($w.IsLoaded){$w.Close()}}catch{}}
    Say "RESULT=$(if($failed){'FAIL'}else{'PASS'})"
    Say ('REPORT='+$report)
    [IO.File]::WriteAllText($report,($lines -join [Environment]::NewLine),[Text.UTF8Encoding]::new($false))
    try{Set-Clipboard -Value ($lines -join [Environment]::NewLine)}catch{}
}
if($failed){exit 1}
