#requires -Version 7.0
[CmdletBinding()]
param(
    [string]$Repo = 'D:\projects\Autodesk\Add-in\ExpertExport'
)

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
function Add-Line([string]$Text) { $report.Add($Text); Write-Host $Text }
function Check([string]$Name, [bool]$Condition) {
    Add-Line ($Name + '=' + $(if ($Condition) { 'PASS' } else { 'FAIL' }))
    if (-not $Condition) { $script:failed = $true }
}

$script:failed = $false
try {
    $iss = Get-Content -LiteralPath (Join-Path $Repo 'installer\ExpertExport.iss') -Raw
    $buildInstaller = Get-Content -LiteralPath (Join-Path $Repo 'installer\build_installer.ps1') -Raw
    $buildMsi = Get-Content -LiteralPath (Join-Path $Repo 'installer\wix\build_msi.ps1') -Raw
    $fallback = Get-Content -LiteralPath (Join-Path $Repo 'installer\signing\Invoke-SignTool.ps1') -Raw
    $release = Get-Content -LiteralPath (Join-Path $Repo 'scripts\release\sign_release.ps1') -Raw

    Check 'INNO_PRODUCTION_SWITCH' ($buildInstaller -match '\[switch\]\$ProductionSigning')
    Check 'INNO_PRODUCTION_SIGNTOOL' ($buildInstaller -match 'Production signing requires signtool\.exe')
    Check 'INNO_PRODUCTION_CERT_PATH' ($buildInstaller -match 'Production signing requires -CertificatePath')
    Check 'INNO_PRODUCTION_CERT_PASSWORD' ($buildInstaller -match 'Production signing requires -CertificatePassword')
    Check 'INNO_PRODUCTION_TIMESTAMP' ($buildInstaller -match 'Production signing requires -TimestampUrl')
    Check 'INNO_PRODUCTION_VALID_STATUS' ($buildInstaller -match 'Production installer signature status is not valid')
    Check 'INNO_NO_HARDCODED_DEV_PASSWORD' ($iss -notmatch 'ExpertExport-Dev-Only')
    Check 'INNO_DEFAULT_TIMESTAMP_SECTIGO' ($iss -match 'MyAppTimestampUrl "http://timestamp\.sectigo\.com"')

    Check 'MSI_PRODUCTION_SWITCH' ($buildMsi -match '\[switch\]\$ProductionSigning')
    Check 'MSI_PRODUCTION_SIGNTOOL' ($buildMsi -match 'Production signing requires signtool\.exe')
    Check 'MSI_PRODUCTION_CERT_PATH' ($buildMsi -match 'Production signing requires -CertificatePath')
    Check 'MSI_PRODUCTION_CERT_PASSWORD' ($buildMsi -match 'Production signing requires -CertificatePassword')
    Check 'MSI_PRODUCTION_TIMESTAMP' ($buildMsi -match 'Production signing requires -TimestampUrl')
    Check 'MSI_PRODUCTION_VALID_STATUS' ($buildMsi -match 'Production MSI signature status is not valid')

    Check 'FALLBACK_PRODUCTION_MODE' ($fallback -match 'EXPERTEXPORT_SIGNING_MODE')
    Check 'FALLBACK_PRODUCTION_TIMESTAMP' ($fallback -match 'Production signing requires /tr timestamp server')
    Check 'FALLBACK_PRODUCTION_SELF_SIGNED' ($fallback -match 'Production signing certificate is self-signed')
    Check 'FALLBACK_PRODUCTION_VALID_STATUS' ($fallback -match 'Unacceptable production Authenticode status')

    Check 'RELEASE_PRODUCTION_MODE' ($release -match 'SIGNING_MODE=')
    Check 'RELEASE_PRODUCTION_SIGNTOOL' ($release -match 'Production signing requires signtool\.exe')
    Check 'RELEASE_PRODUCTION_SELF_SIGNED' ($release -match 'Production signing certificate is self-signed')
    Check 'RELEASE_TIMESTAMP_REQUIRED' ($release -match 'Timestamp URL is required')

    Check 'DEFAULT_TIMESTAMP_SECTIGO' (
        ($buildInstaller -match "TimestampUrl = 'http://timestamp\.sectigo\.com'") -and
        ($buildMsi -match "TimestampUrl = 'http://timestamp\.sectigo\.com'") -and
        ($release -match "TimestampUrl = 'http://timestamp\.sectigo\.com'")
    )

    Add-Line ('PRODUCTION_SIGNING_CONTRACT=' + $(if ($script:failed) { 'FAIL' } else { 'PASS' }))
}
catch {
    Add-Line ('PRODUCTION_SIGNING_CONTRACT=FAIL | ' + $_.Exception.Message)
    $script:failed = $true
}

$text = $report -join [Environment]::NewLine
if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) { Set-Clipboard -Value $text }
Write-Host $text
if ($script:failed) { exit 1 }
exit 0