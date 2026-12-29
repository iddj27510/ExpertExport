param([Parameter(Mandatory)][string]$FilePath)

. (Join-Path (Split-Path -Parent $PSScriptRoot) "_common.ps1")

# ACTION: Pravi timestamped backup zadatog fajla.
# VERIFY: Backup postoji i hash se poklapa sa izvorom.
# FEEDBACK: Rezultat se kopira u clipboard.

Start-Report "EXPERT EXPORT - BACKUP FILE"
$backupFile = ""
try {
    if (-not (Test-Path -LiteralPath $FilePath -PathType Leaf)) { throw "Fajl ne postoji: $FilePath" }

    $root = Get-ProjectRoot
    $backupRoot = Backup-Path "backup" "manual"
    [IO.Directory]::CreateDirectory($backupRoot) | Out-Null
    $backupFile = Join-Path $backupRoot ([IO.Path]::GetFileName($FilePath))
    Copy-Item -LiteralPath $FilePath -Destination $backupFile -Force

    $sourceHash = (Get-FileHash -LiteralPath $FilePath -Algorithm SHA256).Hash
    $backupHash = (Get-FileHash -LiteralPath $backupFile -Algorithm SHA256).Hash
    if ($sourceHash -ne $backupHash) { throw "Backup hash mismatch." }

    Add-Report "SOURCE: $FilePath"
    Add-Report "SHA256: $backupHash"
    Complete-Report -Success $true -Backup $backupFile -Next "Nastavi izmenu."
}
catch {
    Complete-Report -Success $false -Backup $backupFile -Error $_.Exception.Message
}
