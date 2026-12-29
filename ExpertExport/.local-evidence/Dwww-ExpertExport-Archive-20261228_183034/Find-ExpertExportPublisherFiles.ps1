$ErrorActionPreference = 'SilentlyContinue'

$roots = @(
    'D:\projects\Autodesk\Add-in\ExpertExport',
    'D:\www\---',
    'D:\www'
) | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -Unique

$namePattern = '(?i)(EULA|Privacy|Listing|Media|Quick.?Start|Publisher|Marketplace|Third.?Party|NOTICE|Licen[cs]e|screenshot|icon|video|help)'

$files = foreach ($root in $roots) {
    Get-ChildItem -LiteralPath $root -Recurse -File |
        Where-Object { $_.Name -match $namePattern }
}

$files = $files | Sort-Object FullName -Unique

Write-Output '===== EXPORT PUBLISHER / LEGAL / MEDIA FILES ====='
foreach ($root in $roots) {
    Write-Output ("ROOT=" + $root)
}

if (-not $files) {
    Write-Output 'RESULT=NO_MATCHES'
    exit 0
}

foreach ($file in $files) {
    Write-Output ("FILE=" + $file.FullName)
    Write-Output ("SIZE=" + $file.Length)
    Write-Output ("MODIFIED=" + $file.LastWriteTime.ToString('yyyy-MM-dd HH:mm:ss'))
    Write-Output '---'
}

$paths = ($files | ForEach-Object { $_.FullName }) -join [Environment]::NewLine
if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) {
    Set-Clipboard -Value $paths
    Write-Output 'CLIPBOARD=PASS'
} else {
    Write-Output 'CLIPBOARD=UNAVAILABLE'
}

Write-Output ("COUNT=" + @($files).Count)
Write-Output 'RESULT=PASS'
