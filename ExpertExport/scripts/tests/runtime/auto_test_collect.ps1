param(
    [string]$InventorExe = 'C:\Program Files\Autodesk\Inventor 2027\Bin\Inventor.exe',
    [string]$SamplePath = '',
    [bool]$RequireCandidate = $false,
    [int]$TimeoutSec = 90
)

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
function Add-Line([string]$Text) { $report.Add($Text) }
function Set-Progress([int]$Percent, [string]$Status) {
    Write-Progress -Activity 'Expert Export automated Collect test' -Status $Status -PercentComplete $Percent
    Add-Line "[$Percent%] $Status"
}
function Get-VisibleInventorProcess {
    Get-Process -ErrorAction SilentlyContinue |
        Where-Object { $_.ProcessName -like 'Inventor*' -and $_.MainWindowTitle -like 'Autodesk Inventor*' } |
        Sort-Object StartTime | Select-Object -First 1
}

try {
    Add-Line 'EXPERT EXPORT - AUTOMATED COLLECT TEST'
    Add-Line "Timestamp: $((Get-Date).ToString('o'))"
    Add-Line ''

    Set-Progress 5 'Osiguravanje jedne vidljive Inventor instance'
    $process = Get-VisibleInventorProcess
    if ($null -eq $process) {
        $existing = @(Get-Process -ErrorAction SilentlyContinue | Where-Object { $_.ProcessName -like 'Inventor*' })
        if ($existing.Count -gt 0) {
            foreach ($item in $existing) {
                Add-Line "  STOP STALE PID=$($item.Id)"
                Stop-Process -Id $item.Id -Force -ErrorAction SilentlyContinue
            }
            Start-Sleep -Seconds 1
        }
        $started = Start-Process -FilePath $InventorExe -PassThru
        Add-Line "  STARTED PID=$($started.Id)"
        $deadline = (Get-Date).AddSeconds($TimeoutSec)
        do {
            $process = Get-VisibleInventorProcess
            if ($null -ne $process) { break }
            Start-Sleep -Milliseconds 500
        } while ((Get-Date) -lt $deadline)
    }
    if ($null -eq $process) { throw 'Inventor main window nije dostupan.' }
    Add-Line "INVENTOR PID: $($process.Id)"

    if (-not [string]::IsNullOrWhiteSpace($SamplePath)) {
        Set-Progress 20 'Otvaranje sample dokumenta u postojećoj instanci'
        if (-not (Test-Path -LiteralPath $SamplePath)) { throw "Sample fajl ne postoji: $SamplePath" }
        $helper = Join-Path ([System.IO.Path]::GetTempPath()) ('ExpertExport_OpenDocument_' + [guid]::NewGuid().ToString('N') + '.ps1')
        $helperContent = @'
param([Parameter(Mandatory=$true)][string]$Path)
$ErrorActionPreference = 'Stop'
try {
    $inventor = [System.Runtime.InteropServices.Marshal]::GetActiveObject('Inventor.Application')
    if ($null -eq $inventor) { throw 'Nema aktivne Inventor COM instance.' }
    $inventor.Visible = $true
    $document = $inventor.Documents.Open($Path, $true)
    Write-Output "OPENED: $($document.FullFileName)"
    exit 0
}
catch {
    Write-Output "ERROR: $($_.Exception.Message)"
    exit 1
}
'@
        [System.IO.File]::WriteAllText($helper, $helperContent, [System.Text.UTF8Encoding]::new($true))
        try {
            $openOutput = @(& powershell.exe -NoProfile -ExecutionPolicy Bypass -File $helper -Path $SamplePath 2>&1 | Tee-Object -Variable openStream)
            $openOutput = @($openStream)
            if ($LASTEXITCODE -ne 0 -or ($openOutput -join "`n") -match 'ERROR:') {
                throw "Otvaranje dokumenta nije uspelo: $($openOutput -join '; ')"
            }
            Add-Line "SAMPLE: $SamplePath"
        }
        finally {
            Remove-Item -LiteralPath $helper -Force -ErrorAction SilentlyContinue
        }
    }

    Add-Type -AssemblyName UIAutomationClient
    Add-Type -AssemblyName UIAutomationTypes
    $root = [System.Windows.Automation.AutomationElement]::RootElement
    $process = Get-VisibleInventorProcess
    if ($null -eq $process) { throw 'Inventor proces je nestao.' }
    $pidCondition = New-Object System.Windows.Automation.PropertyCondition(
        [System.Windows.Automation.AutomationElement]::ProcessIdProperty, $process.Id)
    $mainWindow = $root.FindAll([System.Windows.Automation.TreeScope]::Children, $pidCondition) |
        Where-Object { $_.Current.Name -like 'Autodesk Inventor*' } | Select-Object -First 1
    if ($null -eq $mainWindow) { throw 'Inventor UI Automation window nije pronadjen.' }

    $logPath = Join-Path ([System.IO.Path]::GetTempPath()) 'ExpertExport_Collect.log'
    if (Test-Path -LiteralPath $logPath) { Remove-Item -LiteralPath $logPath -Force }

    Set-Progress 40 'Klik na Expert Export ribbon tab'
    $tabCondition = New-Object System.Windows.Automation.PropertyCondition(
        [System.Windows.Automation.AutomationElement]::AutomationIdProperty, 'ExpertExportTab')
    $tab = $mainWindow.FindFirst([System.Windows.Automation.TreeScope]::Descendants, $tabCondition)
    if ($null -eq $tab) { throw 'ExpertExportTab nije pronadjen.' }
    $tab.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()
    Start-Sleep -Milliseconds 750

    Set-Progress 55 'Klik na Expert Export run dugme'
    $runCondition = New-Object System.Windows.Automation.PropertyCondition(
        [System.Windows.Automation.AutomationElement]::AutomationIdProperty, 'ExpertExport_RunBtn')
    $runButton = $mainWindow.FindFirst([System.Windows.Automation.TreeScope]::Descendants, $runCondition)
    if ($null -eq $runButton) { throw 'ExpertExport_RunBtn nije pronadjen.' }
    $runButton.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()

    $windowCondition = New-Object System.Windows.Automation.PropertyCondition(
        [System.Windows.Automation.AutomationElement]::ControlTypeProperty,
        [System.Windows.Automation.ControlType]::Window)
    $addinWindow = $null
    $deadline = (Get-Date).AddSeconds(20)
    while ((Get-Date) -lt $deadline) {
        $addinWindow = $mainWindow.FindAll([System.Windows.Automation.TreeScope]::Descendants, $windowCondition) |
            Where-Object { $_.Current.Name -like 'Expert Export*' } | Select-Object -First 1
        if ($null -ne $addinWindow) { break }
        Start-Sleep -Milliseconds 300
    }
    if ($null -eq $addinWindow) { throw 'Expert Export prozor nije otvoren.' }
    Add-Line "ADDIN WINDOW: $($addinWindow.Current.Name)"

    Set-Progress 70 'Cekanje automatskog Collect rezultata (bez ručnog klika)'
    $resultLine = $null
    $deadline = (Get-Date).AddSeconds(45)
    while ((Get-Date) -lt $deadline) {
        if (Test-Path -LiteralPath $logPath) {
            $resultLine = Get-Content -LiteralPath $logPath |
                Where-Object { $_ -match 'RESULT=PASS \| candidates=' } | Select-Object -Last 1
            if ($null -ne $resultLine) { break }
        }
        Start-Sleep -Milliseconds 300
    }
    if ($null -eq $resultLine) { throw 'Auto Collect nije proizveo RESULT=PASS.' }

    Add-Line ''
    Add-Line 'COLLECT LOG:'
    Get-Content -LiteralPath $logPath | ForEach-Object { Add-Line "  $_" }

    if ($RequireCandidate -and $resultLine -notmatch 'candidates=[1-9][0-9]*') {
        throw "Test zahteva kandidata, ali je rezultat: $resultLine"
    }

    Set-Progress 100 'Zavrseno'
    Add-Line ''
    Add-Line 'RESULT: PASS'
    Add-Line 'NEXT: Auto Collect je potvrdjen.'
}
catch {
    Add-Line ''
    Add-Line 'RESULT: FAIL'
    Add-Line "ERROR: $($_.Exception.Message)"
}
finally {
    Write-Progress -Activity 'Expert Export automated Collect test' -Completed
}

$text = $report -join [Environment]::NewLine
Write-Output $text
if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) { Set-Clipboard -Value $text }
else { Write-Warning 'Set-Clipboard nije dostupan.' }
