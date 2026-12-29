#requires -Version 5.1
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
Add-Type -AssemblyName System.IO.Compression

$pluginDir = 'C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2027'
$backupCandidates = @(
    'D:\www\ExpertExport-Plugin-Backup-20261228_164247.zip',
    'D:\www\---\ExpertExport-Plugin-Backup-20261228_164247.zip'
)
$backup = $backupCandidates | Where-Object { Test-Path -LiteralPath $_ -PathType Leaf } | Select-Object -First 1
if (-not $backup) {
    $backup = Get-ChildItem -LiteralPath 'D:\www\---' -File -Filter 'ExpertExport-Plugin-Backup-*.zip' -ErrorAction SilentlyContinue |
        Sort-Object LastWriteTimeUtc -Descending | Select-Object -First 1 -ExpandProperty FullName
}
if (-not $backup) { throw 'Plugin backup ZIP not found.' }
if (@(Get-Process -Name Inventor -ErrorAction SilentlyContinue).Count -ne 0) { throw 'Inventor is still running. Close Inventor completely, then run recovery again.' }

$stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
$safetyBackup = "D:\www\---\ExpertExport-Plugin-PreRecovery-$stamp.zip"
$report = "D:\www\---\ExpertExport-Plugin-Recovery-$stamp.txt"

if (Test-Path -LiteralPath $pluginDir -PathType Container) {
    Compress-Archive -Path (Join-Path $pluginDir '*') -DestinationPath $safetyBackup -CompressionLevel Optimal
    for ($attempt = 1; $attempt -le 10; $attempt++) {
        try { Remove-Item -LiteralPath $pluginDir -Recurse -Force; break }
        catch { if ($attempt -eq 10) { throw }; Start-Sleep -Milliseconds 500 }
    }
}
New-Item -ItemType Directory -Path $pluginDir -Force | Out-Null
Expand-Archive -LiteralPath $backup -DestinationPath $pluginDir -Force

$restoredDll = Join-Path $pluginDir 'InventorExport.MainAddIn.dll'
if (-not (Test-Path -LiteralPath $restoredDll -PathType Leaf)) { throw 'Restored plugin folder does not contain InventorExport.MainAddIn.dll.' }
$restoredHash = (Get-FileHash -LiteralPath $restoredDll -Algorithm SHA256).Hash

$zip = [IO.Compression.ZipFile]::OpenRead($backup)
try {
    $entry = $zip.Entries | Where-Object { $_.FullName -match '(^|/)InventorExport\.MainAddIn\.dll$' } | Select-Object -First 1
    if (-not $entry) { throw 'Backup ZIP does not contain InventorExport.MainAddIn.dll.' }
    $stream = $entry.Open()
    $sha = [Security.Cryptography.SHA256]::Create()
    try { $backupHash = ([BitConverter]::ToString($sha.ComputeHash($stream))).Replace('-', '') }
    finally { $stream.Dispose(); $sha.Dispose() }
}
finally { $zip.Dispose() }
if ($restoredHash -ne $backupHash) { throw 'Restored DLL hash does not match the backup.' }

$text = @"
ACTION=Recover Inventor 2027 plugin folder after aborted runtime test
RESULT=PASS
BACKUP=$backup
SAFETY_BACKUP=$safetyBackup
PLUGIN_DIR=$pluginDir
RESTORED_MAINADDIN_SHA256=$restoredHash
BACKUP_MAINADDIN_SHA256=$backupHash
INVENTOR_PROCESS=NONE
COMMIT=NONE
PUSH=NONE
TAG=NONE
RELEASE=NONE
INSTALLER=NONE
DEPLOY=NONE
MARKETPLACE_PUBLICATION=NONE
NEXT=Run the Inventor 2027 bundle runtime smoke again and do not close the window
"@
[IO.File]::WriteAllText($report, $text, [Text.UTF8Encoding]::new($false))
Set-Clipboard -Value $text
Write-Host $text
Write-Host 'CLIPBOARD_READBACK=PASS'
