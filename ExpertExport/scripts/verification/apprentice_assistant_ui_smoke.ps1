#requires -Version 7.0
[CmdletBinding()]
param(
    [string]$OutputRoot = 'D:\www',
    [string]$InventorPath = '',
    [int]$TimeoutSeconds = 120
)

$ErrorActionPreference = 'Stop'
$ProgressPreference = 'Continue'

$stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
$evidenceRoot = Join-Path $OutputRoot "ExpertExport-ApprenticeAssistantUiSmoke-$stamp"
$steps = [System.Collections.Generic.List[string]]::new()
$failed = $false
$pending = $false
$assistantWindow = $null
$aboutWindow = $null
$inventorProcess = $null
$launchedInventor = $false
$shell = $null
$moduleBaseline = @()
$moduleDelta = @()
$moduleCheckStatus = 'PENDING'
$result = 'PENDING'
$launchedProcess = $null
$inventorProcessSnapshot = @()

function Add-Step([string]$Name, [string]$Status, [string]$Detail = '') {
    $line = "$Name=$Status"
    if ($Detail) { $line += " | $Detail" }
    $script:steps.Add($line)
    Write-Host $line
    if ($Status -eq 'FAIL') { $script:failed = $true }
    if ($Status -eq 'PENDING') { $script:pending = $true }
}

function Save-Json([string]$Path, [object]$Value) {
    [IO.File]::WriteAllText($Path, ($Value | ConvertTo-Json -Depth 8), [Text.UTF8Encoding]::new($false))
}

function Get-InventorExe {
    if (-not [string]::IsNullOrWhiteSpace($InventorPath)) {
        if (-not (Test-Path -LiteralPath $InventorPath -PathType Leaf)) { throw "InventorPath does not exist: $InventorPath" }
        return $InventorPath
    }
    $candidates = @(
        'C:\Program Files\Autodesk\Inventor 2027\Bin\Inventor.exe',
        'C:\Program Files (x86)\Autodesk\Inventor 2027\Bin\Inventor.exe'
    )
    foreach ($candidate in $candidates) {
        if (Test-Path -LiteralPath $candidate -PathType Leaf) { return $candidate }
    }
    throw 'Inventor 2027 was not found. Pass -InventorPath.'
}

function Get-ApprenticeModules([System.Diagnostics.Process]$Process) {
    $names = @()
    foreach ($module in $Process.Modules) {
        if ($module.ModuleName -match '(?i)apprentice') { $names += $module.ModuleName }
    }
    return @($names | Sort-Object -Unique)
}

function Get-InventorProcessSnapshot {
    $rows = @()
    foreach ($process in @(Get-Process -Name Inventor -ErrorAction SilentlyContinue)) {
        try {
            $process.Refresh()
            $rows += [pscustomobject]@{
                id = $process.Id
                path = $process.Path
                startTimeUtc = $(try { $process.StartTime.ToUniversalTime().ToString('O') } catch { 'UNKNOWN' })
                mainWindowHandle = $process.MainWindowHandle.ToInt64()
                mainWindowTitle = $process.MainWindowTitle
                responding = $process.Responding
            }
        }
        catch { }
    }
    return $rows
}

function Save-ProcessWindowDiagnostics {
    param(
        [int]$ProcessId,
        [string]$Path
    )

    $rows = @()
    foreach ($window in @(Get-ProcessWindows -ProcessId $ProcessId)) {
        try {
            $current = $window.Current
            $interesting = $current.AutomationId -like 'ExpertExport_*' -or
                $current.Name -match '(?i)Expert Export|Apprentice|error|warning' -or
                $current.ClassName -eq '#32770'
            $textValues = @()
            if ($interesting) {
                try {
                    foreach ($element in @(Find-AllUiaElements -Root $window)) {
                        try {
                            $value = Get-UiaText -Element $element
                            if (-not [string]::IsNullOrWhiteSpace($value)) { $textValues += $value }
                        }
                        catch { }
                    }
                }
                catch { }
            }
            $rows += [pscustomobject]@{
                name = $current.Name
                automation_id = $current.AutomationId
                class_name = $current.ClassName
                control_type = $current.ControlType.ProgrammaticName
                is_enabled = $current.IsEnabled
                is_offscreen = $current.IsOffscreen
                native_window_handle = $current.NativeWindowHandle
                text = (($textValues -join ' | ') -replace '\s+', ' ').Trim()
            }
        }
        catch { }
    }
    Save-Json -Path $Path -Value $rows
}

function Wait-ForInventorMainWindow {
    param([int]$TimeoutSeconds)

    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    do {
        $visible = @(Get-Process -Name Inventor -ErrorAction SilentlyContinue |
            Where-Object { $_.MainWindowHandle -ne 0 } |
            Select-Object -First 1)
        if ($visible.Count -gt 0) { return $visible[0] }
        Start-Sleep -Milliseconds 500
    } while ((Get-Date) -lt $deadline)
    return $null
}

try {
    Write-Host "START Apprentice assistant UI smoke | $stamp"
    if (-not [Environment]::OSVersion.Platform.Equals([PlatformID]::Win32NT)) {
        throw 'This smoke requires Windows.'
    }

    [IO.Directory]::CreateDirectory($evidenceRoot) | Out-Null
    Add-Step 'ENVIRONMENT' 'PASS' ("Windows=" + [Environment]::OSVersion.VersionString + "; PowerShell=" + $PSVersionTable.PSVersion.ToString())

    $modulePath = Join-Path $PSScriptRoot '..\lib\InventorUiAutomation.psm1'
    if (-not (Test-Path -LiteralPath $modulePath -PathType Leaf)) { throw "UIAutomation module was not found: $modulePath" }
    Import-Module -Name $modulePath -Force
    Add-Step 'UIAUTOMATION_MODULE' 'PASS' $modulePath

    $allInventor = @(Get-Process -Name Inventor -ErrorAction SilentlyContinue)
    $inventorProcess = $allInventor | Where-Object { $_.MainWindowHandle -ne 0 } | Select-Object -First 1

    if ($null -eq $inventorProcess) {
        $windowlessCount = @($allInventor | Where-Object { $_.MainWindowHandle -eq 0 }).Count
        $exe = Get-InventorExe
        $oldAuto = $env:EXPERTEXPORT_AUTO_SHOW_MAIN_WINDOW
        $oldBridge = $env:EXPERTEXPORT_ENABLE_LOCAL_AUTOMATION
        try {
            $env:EXPERTEXPORT_AUTO_SHOW_MAIN_WINDOW = '1'
            $env:EXPERTEXPORT_ENABLE_LOCAL_AUTOMATION = '1'
            Write-Host "Starting Inventor: $exe (existing_windowless=$windowlessCount)"
            $launchedProcess = Start-Process -FilePath $exe -WindowStyle Normal -PassThru
            $launchedInventor = $true
        }
        finally {
            $env:EXPERTEXPORT_AUTO_SHOW_MAIN_WINDOW = $oldAuto
            $env:EXPERTEXPORT_ENABLE_LOCAL_AUTOMATION = $oldBridge
        }
    }

    $inventorProcess = Wait-ForInventorMainWindow -TimeoutSeconds $TimeoutSeconds
    if ($null -eq $inventorProcess) {
        $inventorProcessSnapshot = @(Get-InventorProcessSnapshot)
        $snapshotPath = Join-Path $evidenceRoot 'InventorProcesses.json'
        try { Save-Json -Path $snapshotPath -Value $inventorProcessSnapshot } catch { }
        $detail = if ($inventorProcessSnapshot.Count -eq 0) {
            'No Inventor process found.'
        }
        else {
            ($inventorProcessSnapshot | ForEach-Object {
                "pid=$($_.id);hwnd=$($_.mainWindowHandle);title=$($_.mainWindowTitle);responding=$($_.responding);path=$($_.path)"
            }) -join '; '
        }
        throw "Inventor did not open its main window. $detail Close any stale Inventor process and rerun."
    }
    Add-Step 'INVENTOR_PROCESS' 'PASS' ("pid=" + $inventorProcess.Id + "; launched=" + $launchedInventor)

    try {
        $moduleBaseline = @(Get-ApprenticeModules -Process $inventorProcess)
        $moduleCheckStatus = 'PASS'
        Add-Step 'APPRENTICE_MODULE_BASELINE' 'PASS' ("count=" + $moduleBaseline.Count)
    }
    catch {
        $moduleCheckStatus = 'PENDING'
        Add-Step 'APPRENTICE_MODULE_BASELINE' 'PENDING' $_.Exception.Message
    }

    $mainWindow = $null
    try {
        $mainWindow = Wait-ProcessWindow -ProcessId $inventorProcess.Id -NameContains 'Expert Export' -TimeoutSeconds 10
        Add-Step 'EXPERT_EXPORT_WINDOW' 'PASS' $mainWindow.Current.Name
    }
    catch {
        Write-Host 'Opening Expert Export with Ctrl+Alt+Shift+O'
        $shell = New-Object -ComObject WScript.Shell
        [void]$shell.AppActivate($inventorProcess.Id)
        Start-Sleep -Seconds 1
        $shell.SendKeys('^%+o')
        $mainWindow = Wait-ProcessWindow -ProcessId $inventorProcess.Id -NameContains 'Expert Export' -TimeoutSeconds 60
        Add-Step 'EXPERT_EXPORT_WINDOW' 'PASS' $mainWindow.Current.Name
    }

    $aboutButton = Wait-UiaElement -Root $mainWindow -AutomationId 'ExpertExport_AboutBtn' -ControlType Button -TimeoutSeconds 30
    Invoke-UiaElement -Element $aboutButton
    $aboutWindow = Wait-ProcessWindow -ProcessId $inventorProcess.Id -NameContains 'About Expert Export' -TimeoutSeconds 30
    Add-Step 'ABOUT_WINDOW' 'PASS' $aboutWindow.Current.Name

    $apprenticeButton = Wait-UiaElement -Root $aboutWindow -AutomationId 'ExpertExport_ApprenticeServerInstallBtn' -ControlType Button -TimeoutSeconds 30
    Invoke-UiaElement -Element $apprenticeButton
    try {
        $assistantWindow = Wait-ProcessWindow -ProcessId $inventorProcess.Id -NameContains 'Apprentice Server installation assistant' -TimeoutSeconds 30
        Add-Step 'APPRENTICE_ASSISTANT_WINDOW' 'PASS' $assistantWindow.Current.Name
    }
    catch {
        $diagnosticPath = Join-Path $evidenceRoot 'AssistantOpenFailure-Windows.json'
        try { Save-ProcessWindowDiagnostics -ProcessId $inventorProcess.Id -Path $diagnosticPath } catch { }
        throw
    }

    $windowIdOk = $assistantWindow.Current.AutomationId -eq 'ExpertExport_ApprenticeServerInstallWindow'
    Add-Step 'APPRENTICE_ASSISTANT_AUTOMATION_ID' $(if ($windowIdOk) { 'PASS' } else { 'FAIL' }) $assistantWindow.Current.AutomationId

    $statusElement = Wait-UiaElement -Root $assistantWindow -AutomationId 'ExpertExport_ApprenticeStatus' -TimeoutSeconds 30
    $statusText = Get-UiaText -Element $statusElement
    $elements = @(Find-AllUiaElements -Root $assistantWindow)
    $textValues = @()
    foreach ($element in $elements) {
        try {
            $value = Get-UiaText -Element $element
            if (-not [string]::IsNullOrWhiteSpace($value)) { $textValues += $value }
        }
        catch { }
    }
    $allText = $textValues -join " | "
    $snapshotPath = Join-Path $evidenceRoot 'ApprenticeAssistant-Uia.json'
    Save-Json -Path $snapshotPath -Value @(Get-UiaSnapshot -Root $assistantWindow)

    $disabledOk = $allText -match '(?i)Version:\s*DISABLED' -and $allText -match '(?i)Apprentice COM is disabled'
    Add-Step 'APPRENTICE_PROBE_DISABLED' $(if ($disabledOk) { 'PASS' } else { 'FAIL' }) $statusText
    Add-Step 'APPRENTICE_VERSION_DISABLED' $(if ($allText -match '(?i)Version:\s*DISABLED') { 'PASS' } else { 'FAIL' }) 'Version text checked in UI Automation snapshot.'

    $installElement = Wait-UiaElement -Root $assistantWindow -AutomationId 'ExpertExport_ApprenticeInstallBtn' -ControlType Button -TimeoutSeconds 30
    $installDisabled = -not $installElement.Current.IsEnabled
    Add-Step 'APPRENTICE_INSTALL_DISABLED_BEFORE_VERIFY' $(if ($installDisabled) { 'PASS' } else { 'FAIL' }) ("IsEnabled=" + $installElement.Current.IsEnabled)

    try {
        $moduleAfter = @(Get-ApprenticeModules -Process $inventorProcess)
        $moduleDelta = @($moduleAfter | Where-Object { $_ -notin $moduleBaseline })
        if ($moduleDelta.Count -eq 0) {
            Add-Step 'APPRENTICE_COM_MODULE_DELTA' 'PASS' 'No new Apprentice module loaded.'
        }
        else {
            Add-Step 'APPRENTICE_COM_MODULE_DELTA' 'FAIL' ($moduleDelta -join ', ')
        }
    }
    catch {
        $moduleCheckStatus = 'PENDING'
        Add-Step 'APPRENTICE_COM_MODULE_DELTA' 'PENDING' $_.Exception.Message
    }

    $closeButton = Wait-UiaElement -Root $assistantWindow -AutomationId 'ExpertExport_ApprenticeCloseBtn' -ControlType Button -TimeoutSeconds 30
    Invoke-UiaElement -Element $closeButton
    Start-Sleep -Seconds 1
    $assistantWindow = $null
    $aboutClose = Wait-UiaElement -Root $aboutWindow -AutomationId 'ExpertExport_AboutCloseBtn' -ControlType Button -TimeoutSeconds 30
    Invoke-UiaElement -Element $aboutClose
    Start-Sleep -Seconds 1
    $aboutWindow = $null
    Add-Step 'UI_CLEANUP' 'PASS' 'Assistant and About closed; Inventor left open.'
}
catch {
    Add-Step 'RUNTIME_ERROR' 'FAIL' $_.Exception.Message
}
finally {
    if ($null -ne $assistantWindow) {
        try { Close-UiaWindow -Window $assistantWindow } catch { }
    }
    if ($null -ne $aboutWindow) {
        try { Close-UiaWindow -Window $aboutWindow } catch { }
    }
    if ($null -ne $shell) {
        try { [void][Runtime.InteropServices.Marshal]::FinalReleaseComObject($shell) } catch { }
    }

    $result = if ($failed) { 'FAIL' } elseif ($pending) { 'PENDING' } else { 'PASS' }
    $nextStep = if ($result -eq 'PASS') {
        'Update documents with PASS, then run UI tests, documentation verifier, release consistency and Apprentice V1 boundary gate.'
    }
    elseif ($steps -match 'Inventor did not open its main window') {
        'Close stale Inventor processes, then rerun on Windows with Inventor 2027.'
    }
    else {
        'Preserve evidence, inspect the failed or pending step, and rerun on Windows with Inventor 2027.'
    }
    $summaryPath = Join-Path $evidenceRoot 'Summary.json'
    Save-Json -Path $summaryPath -Value ([ordered]@{
        timestampUtc = [DateTimeOffset]::UtcNow.ToString('O')
        result = $result
        evidenceDirectory = $evidenceRoot
        inventorProcessId = $(if ($inventorProcess) { $inventorProcess.Id } elseif ($launchedProcess) { $launchedProcess.Id } else { $null })
        launchedInventor = $launchedInventor
        inventorProcesses = $inventorProcessSnapshot
        apprenticeModulesBefore = $moduleBaseline
        apprenticeModulesDelta = $moduleDelta
        moduleCheckStatus = $moduleCheckStatus
        steps = @($steps)
        nextStep = $nextStep
    })

    $reportLines = @("TIMESTAMP_UTC=$([DateTimeOffset]::UtcNow.ToString('O'))", "RESULT=$result")
    $reportLines += @($steps)
    $reportLines += @(
        "EVIDENCE=$evidenceRoot",
        'BACKUP=NONE',
        ("NEXT=$nextStep")
    )
    $report = $reportLines -join [Environment]::NewLine
    try {
        Set-Clipboard -Value $report -ErrorAction Stop
        $readback = Get-Clipboard -Raw
        if ($readback.TrimEnd([char[]]"`r`n") -eq $report.TrimEnd([char[]]"`r`n")) {
            $report += [Environment]::NewLine + 'CLIPBOARD_READBACK=PASS'
        }
        else {
            $report += [Environment]::NewLine + 'CLIPBOARD_READBACK=FAIL'
        }
        Set-Clipboard -Value $report -ErrorAction Stop
    }
    catch {
        $report += [Environment]::NewLine + 'CLIPBOARD_READBACK=UNAVAILABLE'
    }
    Write-Host "RESULT=$result"
    Write-Host "EVIDENCE=$evidenceRoot"
    Write-Host 'END Apprentice assistant UI smoke'
}

if ($failed) { exit 1 }
if ($pending) { exit 2 }
exit 0
