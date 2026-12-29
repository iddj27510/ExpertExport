param()

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
function Add-Line([string]$Text) { $report.Add($Text) }

try {
    Add-Line 'EXPERT EXPORT - RUNTIME CHECK V2'
    Add-Line "Timestamp: $((Get-Date).ToString('o'))"
    Add-Line ''

    $processes = @(Get-Process Inventor -ErrorAction SilentlyContinue)
    Add-Line "INVENTOR PROCESSES: $($processes.Count)"
    if ($processes.Count -eq 0) { throw 'Inventor nije pokrenut. Otvori Inventor pa ponovo pokreni proveru.' }

    $process = $processes | Sort-Object StartTime | Select-Object -First 1
    Add-Line "PID: $($process.Id)"
    Add-Line "START: $($process.StartTime)"
    Add-Line "WINDOW: $($process.MainWindowTitle)"
    Add-Line ''

    $logCandidates = @()
    $localLogRoot = Join-Path $env:LOCALAPPDATA 'ExpertExport\logs'
    if (Test-Path -LiteralPath $localLogRoot -PathType Container) {
        $logCandidates += @(Get-ChildItem -LiteralPath $localLogRoot -Filter 'ExpertExport-*.log' -File -ErrorAction SilentlyContinue)
    }
    $legacyLog = Join-Path $env:TEMP 'ExpertExport_Activate.log'
    if (Test-Path -LiteralPath $legacyLog -PathType Leaf) { $logCandidates += @(Get-Item -LiteralPath $legacyLog) }
    $logItem = $logCandidates | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if (-not $logItem) { throw 'Nema lokalnog diagnostic log-a. Uključi logging u Expert Export Settings i ponovi proveru.' }
    $log = $logItem.FullName
    Add-Line "ACTIVATION LOG: $log"
    $logInfo = Get-Item -LiteralPath $log
    Add-Line "  LAST WRITE: $($logInfo.LastWriteTime)"
    if ($logInfo.LastWriteTime -lt $process.StartTime.AddSeconds(-5)) {
        throw 'Activation log je stariji od trenutnog Inventor procesa. Klikni Expert Export ribbon dugme.'
    }

    $lines = @(Get-Content -LiteralPath $log)
    $recent = @($lines | Select-Object -Last 120)
    $recent | ForEach-Object { Add-Line "  $_" }
    Add-Line ''

    $activate = @($recent | Where-Object { $_ -match 'Activate:\s*PASS' } | Select-Object -Last 1)
    if ($activate.Count -eq 0) { throw 'Nema uspesne Activate linije za trenutni Inventor proces.' }

    $show = @($recent | Where-Object { $_ -match 'ShowMainWindow:\s*complete' } | Select-Object -Last 1)
    if ($show.Count -eq 0) { throw 'Nema ShowMainWindow: complete linije. Klikni Expert Export ribbon dugme.' }

    Add-Line "ACTIVATE: $($activate[0])"
    Add-Line "SHOW MAIN WINDOW: $($show[0])"
    Add-Line 'RESULT: PASS'
    Add-Line 'NEXT: Runtime putanja je potvrdjena za trenutni Inventor proces.'
}
catch {
    Add-Line ''
    Add-Line 'RESULT: FAIL'
    Add-Line "ERROR: $($_.Exception.Message)"
}

$text = $report -join [Environment]::NewLine
Write-Output $text
if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) { Set-Clipboard -Value $text }
else { Write-Warning 'Set-Clipboard nije dostupan.' }
