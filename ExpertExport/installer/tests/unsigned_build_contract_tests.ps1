#requires -Version 7.0
[CmdletBinding()]
param(
    [string]$Repo = 'D:\projects\Autodesk\Add-in\ExpertExport'
)

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
$failed = $false
function Add-Line([string]$Text) { $report.Add($Text); Write-Host $Text }
function Check([string]$Name, [bool]$Condition) {
    Add-Line ($Name + '=' + $(if ($Condition) { 'PASS' } else { 'FAIL' }))
    if (-not $Condition) { $script:failed = $true }
}

try {
    $iss = Get-Content -LiteralPath (Join-Path $Repo 'installer\ExpertExport.iss') -Raw
    $buildInstaller = Get-Content -LiteralPath (Join-Path $Repo 'installer\build_installer.ps1') -Raw
    $buildMsi = Get-Content -LiteralPath (Join-Path $Repo 'installer\wix\build_msi.ps1') -Raw

    Check 'INNO_UNSIGNED_GUARD' ($iss -match '#ifndef MyAppUnsigned')
    Check 'INNO_UNSIGNED_SIGNTOOL_GUARD' ($iss -match '(?s)#ifndef MyAppUnsigned\s+SignTool=ExpertExportSigner.*?#endif')
    Check 'INNO_UNSIGNED_UNINSTALLER_GUARD' ($iss -match '(?s)#ifndef MyAppUnsigned\s+SignedUninstaller=yes\s+#endif')

    Check 'INNO_UNSIGNED_SWITCH' ($buildInstaller -match '\[switch\]\$Unsigned')
    Check 'INNO_UNSIGNED_EXCLUSIVITY' ($buildInstaller -match 'Unsigned and ProductionSigning cannot be combined')
    Check 'INNO_UNSIGNED_DEFINE' ($buildInstaller -match '/DMyAppUnsigned=yes')
    Check 'INNO_UNSIGNED_STATUS' ($buildInstaller -match 'Unsigned installer has unexpected signature status')

    Check 'MSI_UNSIGNED_SWITCH' ($buildMsi -match '\[switch\]\$Unsigned')
    Check 'MSI_UNSIGNED_EXCLUSIVITY' ($buildMsi -match 'Unsigned and ProductionSigning cannot be combined')
    Check 'MSI_UNSIGNED_STATUS' ($buildMsi -match 'Unsigned MSI has unexpected signature status')
    Check 'MSI_UNSIGNED_REPORT' ($buildMsi -match 'NotSigned \(expected for UNSIGNED_PUBLIC\)')

    $scripts = @(
        'installer\build_installer.ps1',
        'installer\wix\build_msi.ps1',
        'installer\tests\unsigned_build_contract_tests.ps1'
    )
    foreach ($relative in $scripts) {
        $tokens = $null
        $errors = $null
        [void][System.Management.Automation.Language.Parser]::ParseFile((Join-Path $Repo $relative), [ref]$tokens, [ref]$errors)
        Check ('PARSE_' + ([IO.Path]::GetFileNameWithoutExtension($relative))) ($errors.Count -eq 0)
    }

    Add-Line ('UNSIGNED_BUILD_CONTRACT=' + $(if ($script:failed) { 'FAIL' } else { 'PASS' }))
}
catch {
    Add-Line ('UNSIGNED_BUILD_CONTRACT=FAIL | ' + $_.Exception.Message)
    $script:failed = $true
}

$text = $report -join [Environment]::NewLine
if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) { Set-Clipboard -Value $text }
Write-Host $text
if ($script:failed) { exit 1 }
exit 0