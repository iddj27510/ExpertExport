#requires -Version 7.0
[CmdletBinding()]
param(
    [string]$Repo = 'D:\Projects\Autodesk\Add-in\ExpertExport',
    [string]$OutputRoot = 'D:\www',
    [string]$InventorExe = 'C:\Program Files\Autodesk\Inventor 2027\Bin\Inventor.exe',
    [string]$PartFixture = 'C:\Users\Public\Documents\Autodesk\Inventor 2027\Templates\en-US\Standard.ipt',
    [string]$AssemblyFixture = 'C:\Users\Public\Documents\Autodesk\Inventor 2027\Templates\en-US\Standard.iam',
    [string]$DrawingFixture = 'C:\Users\Public\Documents\Autodesk\Inventor 2027\Templates\en-US\Standard.idw',
    [int]$TimeoutSeconds = 300
)

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
$failed = $false
$evidenceDir = $null
$inventor = $null

function Add-Line([string]$Text) { $report.Add($Text) }
function Check([string]$Name, [bool]$Passed, [string]$Detail = '') {
    $status = if ($Passed) { 'PASS' } else { 'FAIL' }
    $script:failed = $script:failed -or (-not $Passed)
    $line = "$Name=$status"
    if ($Detail) { $line += " | $Detail" }
    Add-Line $line
    Write-Host $line
}
function Get-Ribbon([object]$Application, [string]$InternalName) {
    foreach ($ribbon in $Application.UserInterfaceManager.Ribbons) {
        if ([string]::Equals([string]$ribbon.InternalName, $InternalName, [StringComparison]::OrdinalIgnoreCase)) { return $ribbon }
    }
    return $null
}
function Get-Tab([object]$Ribbon, [string]$InternalName) {
    foreach ($tab in $Ribbon.RibbonTabs) {
        if ([string]::Equals([string]$tab.InternalName, $InternalName, [StringComparison]::OrdinalIgnoreCase)) { return $tab }
    }
    return $null
}
function Get-Panel([object]$Tab, [string]$InternalName) {
    foreach ($panel in $Tab.RibbonPanels) {
        if ([string]::Equals([string]$panel.InternalName, $InternalName, [StringComparison]::OrdinalIgnoreCase)) { return $panel }
    }
    return $null
}
function Get-Control([object]$Panel, [string]$InternalName) {
    foreach ($control in $Panel.CommandControls) {
        if ([string]::Equals([string]$control.InternalName, $InternalName, [StringComparison]::OrdinalIgnoreCase)) { return $control }
    }
    return $null
}
function Test-RibbonContext([object]$Application, [string]$RibbonName, [string]$ContextName, [bool]$ExpectQuickExport) {
    $ribbon = Get-Ribbon $Application $RibbonName
    Check "RIBBON_$ContextName" ($null -ne $ribbon) $RibbonName
    if ($null -eq $ribbon) { return }
    $tab = Get-Tab $ribbon 'ExpertExportTab'
    Check "TAB_$ContextName" ($null -ne $tab) 'ExpertExportTab'
    if ($null -eq $tab) { return }
    Check "TAB_STANDARD_$contextName" (-not [bool]$tab.Contextual) "Contextual=$($tab.Contextual)"
    Check "TAB_KEYTIP_$contextName" ([string]$tab.KeyTip -eq 'X') "KeyTip=$($tab.KeyTip)"

    foreach ($panelName in @('Export', 'Help', 'Feedback')) {
        $internal = "ExpertExport_${panelName}Panel_$ContextName"
        $panel = Get-Panel $tab $internal
        $actualPanels = @($tab.RibbonPanels | ForEach-Object { [string]$_.InternalName })
        Check "PANEL_${ContextName}_$panelName" ($null -ne $panel) "$internal | actual=$($actualPanels -join ',')"
    }

    $exportPanel = Get-Panel $tab "ExpertExport_ExportPanel_$ContextName"
    $quick = if ($null -ne $exportPanel) { Get-Control $exportPanel 'ExpertExport_QuickExportBtn' } else { $null }
    Check "QUICK_EXPORT_VISIBILITY_$contextName" (($null -ne $quick) -eq $ExpectQuickExport) "expected=$ExpectQuickExport"
    if ($null -ne $quick) {
        Check "QUICK_EXPORT_KEYTIP_$contextName" ([string]$quick.KeyTip -eq 'Q') "KeyTip=$($quick.KeyTip)"
        Check "QUICK_EXPORT_LARGE_ICON_$contextName" ([bool]$quick.UseLargeIcon) "UseLargeIcon=$($quick.UseLargeIcon)"
    }

    $expectedCommands = @('ExpertExport_RunBtn', 'ExpertExport_HelpBtn', 'ExpertExport_SupportBtn', 'ExpertExport_FeedbackBtn')
    if ($ExpectQuickExport) { $expectedCommands += 'ExpertExport_QuickExportBtn' }
    foreach ($commandName in $expectedCommands) {
        $definition = $Application.CommandManager.ControlDefinitions[$commandName]
        Check "DEFINITION_${ContextName}_$commandName" ($null -ne $definition) $commandName
        if ($null -eq $definition) { continue }
        $iconReadbackCount = @($script:IconAssignmentLines | Where-Object { $_ -match 'Ribbon icon assigned: (StandardIcon|LargeIcon);.*readback=True' }).Count
        $iconErrorCount = @($script:IconAssignmentLines | Where-Object { $_ -match 'Ribbon icon fallback|Ribbon property rejected: (StandardIcon|LargeIcon)' }).Count
        $iconPass = ($iconReadbackCount -ge 10) -and ($iconErrorCount -eq 0)
        Check "ICON_${ContextName}_$commandName" $iconPass "readbackPass=$iconReadbackCount errors=$iconErrorCount externalStandard=$($null -ne $definition.StandardIcon) externalLarge=$($null -ne $definition.LargeIcon)"
        $shortcut = [string]$definition.OverrideShortcut
        Check "SHORTCUT_${ContextName}_$commandName" (-not [string]::IsNullOrWhiteSpace($shortcut)) "OverrideShortcut=$shortcut"
        Check "TOOLTIP_${ContextName}_$commandName" (-not [string]::IsNullOrWhiteSpace([string]$definition.ToolTipText)) "ToolTipText=$($definition.ToolTipText)"
    }
}
function Find-UiaElement(
    [System.Windows.Automation.AutomationElement]$Root,
    [string]$AutomationId,
    [string]$Name,
    [switch]$ButtonOnly
) {
    $all = $Root.FindAll(
        [System.Windows.Automation.TreeScope]::Descendants,
        [System.Windows.Automation.PropertyCondition]::new(
            [System.Windows.Automation.AutomationElement]::IsControlElementProperty, $true))

    if (-not [string]::IsNullOrWhiteSpace($AutomationId)) {
        foreach ($found in $all) {
            if (-not $found.Current.IsOffscreen -and
                [string]::Equals([string]$found.Current.AutomationId, $AutomationId, [StringComparison]::OrdinalIgnoreCase)) {
                return $found
            }
        }
    }

    if (-not [string]::IsNullOrWhiteSpace($Name)) {
        foreach ($found in $all) {
            if ($found.Current.IsOffscreen) { continue }
            if ($ButtonOnly -and $found.Current.ControlType -ne [System.Windows.Automation.ControlType]::Button) { continue }
            if ([string]::Equals([string]$found.Current.Name, $Name, [StringComparison]::OrdinalIgnoreCase)) {
                return $found
            }
        }
    }

    # Inventor 2027 can append shortcut text or expose the caption on a child element.
    # Keep this fallback restricted to visible button-like controls so the tab caption
    # "Expert Export" cannot satisfy the Expert Export button check.
    foreach ($found in $all) {
        if ($found.Current.IsOffscreen) { continue }
        if ($found.Current.ControlType -eq [System.Windows.Automation.ControlType]::Tab) { continue }
        $idMatch = -not [string]::IsNullOrWhiteSpace($AutomationId) -and
            ([string]$found.Current.AutomationId).IndexOf($AutomationId, [StringComparison]::OrdinalIgnoreCase) -ge 0
        $nameMatch = -not [string]::IsNullOrWhiteSpace($Name) -and
            ([string]$found.Current.Name).IndexOf($Name, [StringComparison]::OrdinalIgnoreCase) -ge 0
        if ($idMatch -or $nameMatch) { return $found }
    }
    return $null
}
function Wait-UiaElement(
    [System.Windows.Automation.AutomationElement]$Root,
    [string]$AutomationId,
    [string]$Name,
    [int]$Timeout = 30,
    [switch]$ButtonOnly
) {
    $watch = [Diagnostics.Stopwatch]::StartNew()
    do {
        $found = Find-UiaElement $Root $AutomationId $Name -ButtonOnly:$ButtonOnly
        if ($null -ne $found) { return $found }
        Start-Sleep -Milliseconds 400
    } while ($watch.Elapsed.TotalSeconds -lt $Timeout)
    return $null
}
function Select-ExpertExportUiaWindow([object[]]$Processes) {
    $best = $null
    foreach ($candidateProcess in $Processes) {
        try {
            $candidatePidCondition = [System.Windows.Automation.PropertyCondition]::new(
                [System.Windows.Automation.AutomationElement]::ProcessIdProperty, [int]$candidateProcess.Id)
            $candidateWindows = [System.Windows.Automation.AutomationElement]::RootElement.FindAll(
                [System.Windows.Automation.TreeScope]::Children, $candidatePidCondition)
            foreach ($candidateWindow in $candidateWindows) {
                try {
                    $candidateTab = Find-UiaElement $candidateWindow 'ExpertExportTab' 'Expert Export'
                    if ($null -eq $candidateTab) { continue }

                    try {
                        $select = $candidateTab.GetCurrentPattern([System.Windows.Automation.SelectionItemPattern]::Pattern)
                        $select.Select()
                        Start-Sleep -Milliseconds 800
                    }
                    catch {
                        try {
                            $invoke = $candidateTab.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern)
                            $invoke.Invoke()
                            Start-Sleep -Milliseconds 1200
                        }
                        catch {}
                    }
                    Start-Sleep -Milliseconds 500

                    $candidateRun = Find-UiaElement $candidateWindow 'ExpertExport_RunBtn' 'Expert Export' -ButtonOnly
                    $candidateQuick = Find-UiaElement $candidateWindow 'ExpertExport_QuickExportBtn' 'Quick Export' -ButtonOnly
                    $score = 1
                    if ($null -ne $candidateRun) { $score += 2 }
                    if ($null -ne $candidateQuick) { $score += 4 }
                    if ([string]$candidateWindow.Current.Name -match '(?i)\.ipt(\.|$)|Standard\.ipt') { $score += 1 }
                    Add-Line ('UIA_CANDIDATE | pid=' + [int]$candidateProcess.Id +
                        ' | name=' + [string]$candidateWindow.Current.Name +
                        ' | score=' + $score +
                        ' | run=' + ($null -ne $candidateRun) +
                        ' | quickExport=' + ($null -ne $candidateQuick))

                    if ($null -eq $best -or $score -gt $best.Score) {
                        $best = [pscustomobject]@{
                            Window = $candidateWindow
                            ProcessId = [int]$candidateProcess.Id
                            WindowName = [string]$candidateWindow.Current.Name
                            Score = $score
                            HasRun = ($null -ne $candidateRun)
                            HasQuickExport = ($null -ne $candidateQuick)
                        }
                    }
                }
                catch {
                    Add-Line ('UIA_CANDIDATE_ERROR | pid=' + [int]$candidateProcess.Id + ' | ' + $_.Exception.Message)
                }
            }
        }
        catch {
            Add-Line ('UIA_PROCESS_ERROR | pid=' + [int]$candidateProcess.Id + ' | ' + $_.Exception.Message)
        }
    }
    return $best
}

try {
    $repoPath = [string](Get-Item -LiteralPath $Repo -ErrorAction Stop).FullName
    $stamp = Get-Date -Format 'yyyyMMdd-HHmmss-fff'
    $evidenceDir = Join-Path $OutputRoot "ExpertExport-Phase15-RibbonRuntime-$stamp"
    [IO.Directory]::CreateDirectory($evidenceDir) | Out-Null
    Add-Line 'EXPERT EXPORT - PHASE 15 INVENTOR RIBBON RUNTIME VERIFICATION'
    Add-Line "Timestamp: $((Get-Date).ToUniversalTime().ToString('o'))"
    Add-Line "Repository: $repoPath"
    Add-Line "Evidence: $evidenceDir"

    Add-Type -AssemblyName UIAutomationClient
    Add-Type -AssemblyName UIAutomationTypes
    if (-not (Test-Path -LiteralPath $InventorExe -PathType Leaf)) { throw "Inventor executable not found: $InventorExe" }
    $activationLog = Join-Path $env:LOCALAPPDATA 'Temp\ExpertExport_Activate.log'
    $activationStartLines = if (Test-Path -LiteralPath $activationLog -PathType Leaf) { @(Get-Content -LiteralPath $activationLog).Count } else { 0 }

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
    } while ($null -eq $inventor -and $watch.Elapsed.TotalSeconds -lt $TimeoutSeconds)
    if ($null -ne $inventor) { $inventor.Visible = $true }
    if ($null -eq $inventor) { throw 'Inventor COM application could not be started.' }

    $activationWatch = [Diagnostics.Stopwatch]::StartNew()
    do {
        $zeroDocRibbon = Get-Ribbon $inventor 'ZeroDoc'
        $zeroDocTab = if ($null -ne $zeroDocRibbon) { Get-Tab $zeroDocRibbon 'ExpertExportTab' } else { $null }
        if ($null -ne $zeroDocTab) { break }
        Start-Sleep -Seconds 1
    } while ($activationWatch.Elapsed.TotalSeconds -lt 60)

    $activationLinesNow = if (Test-Path -LiteralPath $activationLog -PathType Leaf) { @(Get-Content -LiteralPath $activationLog) } else { @() }
    $newActivationLines = if ($activationLinesNow.Count -gt $activationStartLines) { $activationLinesNow[$activationStartLines..($activationLinesNow.Count - 1)] } else { @() }
    $script:IconAssignmentLines = @($newActivationLines)

    Test-RibbonContext $inventor 'ZeroDoc' 'ZeroDoc' $false
    Test-RibbonContext $inventor 'Part' 'Part' $true
    Test-RibbonContext $inventor 'Assembly' 'Assembly' $true
    Test-RibbonContext $inventor 'Drawing' 'Drawing' $true

    foreach ($fixture in @($DrawingFixture, $AssemblyFixture, $PartFixture)) {
        if (-not (Test-Path -LiteralPath $fixture -PathType Leaf)) {
            Check "FIXTURE_$([IO.Path]::GetFileName($fixture))" $false $fixture
            continue
        }
        try {
            $null = $inventor.Documents.Open($fixture, $true)
            Start-Sleep -Seconds 3
            Check "OPEN_$([IO.Path]::GetFileName($fixture))" $true $fixture
        }
        catch {
            Check "OPEN_$([IO.Path]::GetFileName($fixture))" $false $_.Exception.Message
        }
    }

    $windowSelection = Select-ExpertExportUiaWindow @(Get-Process -Name Inventor -ErrorAction SilentlyContinue)
    if ($null -eq $windowSelection) { throw 'No Inventor UI Automation window containing ExpertExportTab was found.' }
    $mainWindow = $windowSelection.Window
    Add-Line ('UIA_WINDOW_SELECTED | pid=' + $windowSelection.ProcessId +
        ' | name=' + $windowSelection.WindowName +
        ' | score=' + $windowSelection.Score +
        ' | run=' + $windowSelection.HasRun +
        ' | quickExport=' + $windowSelection.HasQuickExport)
    Write-Host ('UIA_WINDOW_SELECTED | pid=' + $windowSelection.ProcessId +
        ' | name=' + $windowSelection.WindowName +
        ' | score=' + $windowSelection.Score +
        ' | run=' + $windowSelection.HasRun +
        ' | quickExport=' + $windowSelection.HasQuickExport)
    if (-not $windowSelection.HasQuickExport) {
        throw 'No visible Inventor UIA window containing both Expert Export and Quick Export was found. Review UIA_CANDIDATE lines.'
    }

    $tab = Wait-UiaElement $mainWindow 'ExpertExportTab' 'Expert Export' 30
    Check 'UIA_TAB_VISIBLE' ($null -ne $tab) 'ExpertExportTab'
    if ($null -ne $tab) {
        try {
            $select = $tab.GetCurrentPattern([System.Windows.Automation.SelectionItemPattern]::Pattern)
            $select.Select()
            Start-Sleep -Milliseconds 500
            Check 'UIA_TAB_INVOKE' $true
        }
        catch {
            try {
                $invoke = $tab.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern)
                $invoke.Invoke()
                Start-Sleep -Milliseconds 500
                Check 'UIA_TAB_INVOKE' $true
            }
            catch {
                Check 'UIA_TAB_INVOKE' $false $_.Exception.Message
            }
        }
    }

    foreach ($button in @(
        @{ Id = 'ExpertExport_QuickExportBtn'; Name = 'Quick Export' },
        @{ Id = 'ExpertExport_RunBtn'; Name = 'Expert Export' },
        @{ Id = 'ExpertExport_HelpBtn'; Name = 'Help' },
        @{ Id = 'ExpertExport_SupportBtn'; Name = 'Support' },
        @{ Id = 'ExpertExport_FeedbackBtn'; Name = 'Feedback' }
    )) {
        $element = Wait-UiaElement $mainWindow $button.Id $button.Name 30 -ButtonOnly
        $detail = if ($null -eq $element) {
            "not found | id=$($button.Id) | name=$($button.Name)"
        } else {
            "id=$($element.Current.AutomationId) | name=$($element.Current.Name) | type=$($element.Current.ControlType.ProgrammaticName) | offscreen=$($element.Current.IsOffscreen)"
        }
        Check "UIA_BUTTON_$($button.Id)" ($null -ne $element -and -not $element.Current.IsOffscreen) $detail
    }

    $activationLines = if (Test-Path -LiteralPath $activationLog -PathType Leaf) { @(Get-Content -LiteralPath $activationLog) } else { @() }
    $newActivationLines = if ($activationLines.Count -gt $activationStartLines) { $activationLines[$activationStartLines..($activationLines.Count - 1)] } else { @() }
    if ($evidenceDir) {
        [IO.File]::WriteAllLines((Join-Path $evidenceDir 'ExpertExport_Activate.log'), [string[]]$newActivationLines, [Text.UTF8Encoding]::new($false))
    }
    $activationPass = (@($newActivationLines | Where-Object { $_ -match 'Activate: PASS' }).Count -gt 0) -and
        (@($newActivationLines | Where-Object { $_ -match 'Activate: FAIL' }).Count -eq 0)
    Check 'ACTIVATE_LOG' $activationPass (($newActivationLines | Where-Object { $_ -match 'Activate: (PASS|FAIL)' } | Select-Object -Last 1))

    $summary = [ordered]@{
        timestampUtc = (Get-Date).ToUniversalTime().ToString('o')
        repository = $repoPath
        inventorVersion = [string]$inventor.SoftwareVersion
        result = if ($failed) { 'FAIL' } else { 'PASS' }
        evidenceDirectory = $evidenceDir
    }
    [IO.File]::WriteAllText((Join-Path $evidenceDir 'Summary.json'), ($summary | ConvertTo-Json -Depth 4), [Text.UTF8Encoding]::new($false))
}
catch {
    $failed = $true
    Add-Line "ERROR: $($_.Exception.Message)"
}
finally {
    Add-Line ''
    Add-Line ("RESULT: " + $(if ($failed) { 'FAIL' } else { 'PASS' }))
    if ($evidenceDir) { Add-Line "EVIDENCE: $evidenceDir" }
    Add-Line "UTC: $((Get-Date).ToUniversalTime().ToString('o'))"
    $output = $report -join [Environment]::NewLine
    if ($evidenceDir) {
        [IO.File]::WriteAllText((Join-Path $evidenceDir 'Report.txt'), $output, [Text.UTF8Encoding]::new($false))
        if (Test-Path -LiteralPath $activationLog -PathType Leaf) {
            Copy-Item -LiteralPath $activationLog -Destination (Join-Path $evidenceDir 'ExpertExport_Activate-Full.log') -Force
        }
    }
    Write-Host $output
    try { Set-Clipboard -Value $output -ErrorAction Stop; Write-Host 'CLIPBOARD: PASS' }
    catch { Write-Host 'CLIPBOARD: UNAVAILABLE' }
}
if ($failed) { throw 'Phase 15 ribbon runtime verification failed.' }
