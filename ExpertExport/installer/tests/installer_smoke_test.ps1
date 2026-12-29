[CmdletBinding()]
param(
    [switch]$IncludePerMachine,
    [string]$EvidenceRoot = 'D:\www'
)

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
$script:passed = 0
$script:failed = 0

function Add-Line([string]$Text) { $report.Add($Text) }
function Check([string]$Name, [bool]$Condition, [string]$Detail = '') {
    if ($Condition) {
        $script:passed++
        Add-Line "$Name=PASS$(if ($Detail) { " | $Detail" })"
    }
    else {
        $script:failed++
        Add-Line "$Name=FAIL$(if ($Detail) { " | $Detail" })"
    }
}

function Get-ProjectRoot {
    $candidate = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
    if (Test-Path -LiteralPath (Join-Path $candidate 'ExpertExport.sln') -PathType Leaf) { return $candidate }
    $knownRoot = 'D:\Projects\Autodesk\Add-in\ExpertExport'
    if (Test-Path -LiteralPath (Join-Path $knownRoot 'ExpertExport.sln') -PathType Leaf) { return $knownRoot }
    throw 'ExpertExport.sln was not found.'
}

function Invoke-Installer([string]$Installer, [string[]]$Arguments, [string]$LogPath) {
    $process = Start-Process -FilePath $Installer -ArgumentList $Arguments -Wait -PassThru
    return $process.ExitCode
}

function Get-UninstallExe([string]$TestAppId, [string]$Scope) {
    $key = "Software\Microsoft\Windows\CurrentVersion\Uninstall\${TestAppId}_is1"
    if ($Scope -eq 'perMachine') {
        $item = Get-ItemProperty -LiteralPath "Registry::HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\${TestAppId}_is1" -ErrorAction SilentlyContinue
    }
    else {
        $item = Get-ItemProperty -LiteralPath "Registry::HKEY_CURRENT_USER\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\${TestAppId}_is1" -ErrorAction SilentlyContinue
    }
    if ($null -eq $item -or [string]::IsNullOrWhiteSpace($item.UninstallString)) { return $null }
    $value = $item.UninstallString.Trim()
    if ($value.StartsWith('"')) {
        $end = $value.IndexOf('"', 1)
        if ($end -gt 0) { return $value.Substring(1, $end - 1) }
    }
    return ($value -split '\s+')[0]
}

function Set-DetectedVersion([string]$TestAppId, [string]$Version, [string]$Scope) {
    $uninstallKey = "Software\Microsoft\Windows\CurrentVersion\Uninstall\${TestAppId}_is1"
    $customKey = "Software\ExpertExport\$TestAppId"
    if ($Scope -eq 'perMachine') {
        New-ItemProperty -LiteralPath "Registry::HKEY_LOCAL_MACHINE\$uninstallKey" -Name 'DisplayVersion' -Value $Version -PropertyType String -Force | Out-Null
        New-ItemProperty -LiteralPath "Registry::HKEY_LOCAL_MACHINE\$customKey" -Name 'InstalledVersion' -Value $Version -PropertyType String -Force | Out-Null
    }
    else {
        New-ItemProperty -LiteralPath "Registry::HKEY_CURRENT_USER\$uninstallKey" -Name 'DisplayVersion' -Value $Version -PropertyType String -Force | Out-Null
        New-ItemProperty -LiteralPath "Registry::HKEY_CURRENT_USER\$customKey" -Name 'InstalledVersion' -Value $Version -PropertyType String -Force | Out-Null
    }
}

try {
    Add-Line 'EXPERT EXPORT - SMART INSTALLER LIFECYCLE SMOKE TEST'
    Add-Line "Timestamp: $((Get-Date).ToString('o'))"
    Add-Line ''

    $root = Get-ProjectRoot
    $helper = Join-Path $root 'installer\ExpertExport-RemovePreviousVersions.ps1'
    $selfTestOutput = @(& pwsh -NoProfile -ExecutionPolicy Bypass -File $helper -SelfTest 2>&1)
    $selfTestExit = $LASTEXITCODE
    $selfTestOutput | ForEach-Object { Add-Line "  $_" }
    Check 'PREINSTALL_HELPER_SELFTEST' ($selfTestExit -eq 0 -and ($selfTestOutput -join "`n") -match 'RESULT=PASS') "exit=$selfTestExit"
    $stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
    $evidence = Join-Path $EvidenceRoot "ExpertExport-InstallerSmoke-$stamp"
    [System.IO.Directory]::CreateDirectory($evidence) | Out-Null
    Add-Line "EVIDENCE: $evidence"

    $testAppId = [guid]::NewGuid().ToString('D').ToUpperInvariant()
    $suffix = "Smoke-$stamp"
    $buildScript = Join-Path $root 'installer\build_installer.ps1'
    $devCertificatePassword = if ($env:EXPERTEXPORT_SIGNING_PASSWORD) { $env:EXPERTEXPORT_SIGNING_PASSWORD } else { 'ExpertExport-Dev-Only' }
    $buildOutput = @(& $buildScript -AppId $testAppId -OutputSuffix $suffix -CreateDevCertificate -CertificatePassword $devCertificatePassword 2>&1)
    $buildExit = $LASTEXITCODE
    $buildOutput | ForEach-Object { Add-Line "  $_" }
    Check 'TEST_INSTALLER_BUILD' ($buildExit -eq 0) "exit=$buildExit"

    . (Join-Path $root 'installer\_version.ps1')
    $version = Get-ExpertExportVersion -Root $root
    $installer = Join-Path $root "releases\ExpertExport-Setup-$version-$suffix.exe"
    Check 'TEST_INSTALLER_EXISTS' (Test-Path -LiteralPath $installer -PathType Leaf) $installer
    if (-not (Test-Path -LiteralPath $installer -PathType Leaf)) { throw 'Test installer was not created.' }

    $scope = 'perUser'
    $scopeArg = '/CURRENTUSER'
    $installRoot = Join-Path $evidence 'ApplicationPlugins'
    [System.IO.Directory]::CreateDirectory($installRoot) | Out-Null

    $freshArgs = @('/VERYSILENT', $scopeArg, "/DIR=$installRoot", '/EXPERTEXPORTTESTMODE', "/LOG=$evidence\fresh-install.log")
    $freshExit = Invoke-Installer $installer $freshArgs (Join-Path $evidence 'fresh-install.log')
    $folders = @(Get-ChildItem -LiteralPath $installRoot -Directory -Filter 'ExpertExport-20??' -ErrorAction SilentlyContinue)
    Check 'FRESH_INSTALL' ($freshExit -eq 0 -and $folders.Count -gt 0) "exit=$freshExit folders=$($folders.Count)"

    $dll = $folders | ForEach-Object { Join-Path $_.FullName 'InventorExport.MainAddIn.dll' } | Where-Object { Test-Path -LiteralPath $_ -PathType Leaf } | Select-Object -First 1
    $marker = $folders | ForEach-Object { Join-Path $_.FullName 'ExpertExport.version' } | Where-Object { Test-Path -LiteralPath $_ -PathType Leaf } | Select-Object -First 1
    Check 'INSTALLED_DLL_PRESENT' ($null -ne $dll) $dll
    Check 'VERSION_MARKER_PRESENT' ($null -ne $marker) $marker
    if ($null -eq $dll -or $null -eq $marker) { throw 'Installed payload is incomplete.' }

    $originalHash = (Get-FileHash -LiteralPath $dll -Algorithm SHA256).Hash
    [System.IO.File]::WriteAllText($dll, 'tampered-for-repair-test')
    $repairArgs = @('/VERYSILENT', $scopeArg, "/DIR=$installRoot", '/EXPERTEXPORTTESTMODE', "/LOG=$evidence\repair.log")
    $repairExit = Invoke-Installer $installer $repairArgs (Join-Path $evidence 'repair.log')
    $repairHash = (Get-FileHash -LiteralPath $dll -Algorithm SHA256).Hash
    Check 'SAME_VERSION_REPAIR' ($repairExit -eq 0 -and $repairHash -eq $originalHash) "exit=$repairExit hash=$repairHash"

    foreach ($folder in $folders) { Remove-Item -LiteralPath $folder.FullName -Recurse -Force }
    Set-DetectedVersion $testAppId '0.8.5' $scope
    $updateArgs = @('/VERYSILENT', $scopeArg, "/DIR=$installRoot", '/EXPERTEXPORTTESTMODE', "/LOG=$evidence\update.log")
    $updateExit = Invoke-Installer $installer $updateArgs (Join-Path $evidence 'update.log')
    $updatedFolders = @(Get-ChildItem -LiteralPath $installRoot -Directory -Filter 'ExpertExport-20??' -ErrorAction SilentlyContinue)
    Check 'UPDATE_FROM_OLDER_REGISTRY' ($updateExit -eq 0 -and $updatedFolders.Count -gt 0) "exit=$updateExit folders=$($updatedFolders.Count)"

    Set-DetectedVersion $testAppId '9.9.9' $scope
    $downgradeArgs = @('/VERYSILENT', $scopeArg, "/DIR=$installRoot", '/EXPERTEXPORTTESTMODE', "/LOG=$evidence\downgrade-blocked.log")
    $downgradeExit = Invoke-Installer $installer $downgradeArgs (Join-Path $evidence 'downgrade-blocked.log')
    Check 'DOWNGRADE_BLOCKED_SILENT' ($downgradeExit -ne 0) "exit=$downgradeExit"

    $downgradeOverrideArgs = @('/VERYSILENT', $scopeArg, "/DIR=$installRoot", '/EXPERTEXPORTTESTMODE', "/LOG=$evidence\downgrade-allowed.log", '/ALLOWDOWNGRADE')
    $downgradeOverrideExit = Invoke-Installer $installer $downgradeOverrideArgs (Join-Path $evidence 'downgrade-allowed.log')
    Check 'DOWNGRADE_ALLOWED_EXPLICIT' ($downgradeOverrideExit -eq 0) "exit=$downgradeOverrideExit"

    $uninstaller = Get-UninstallExe $testAppId $scope
    Check 'UNINSTALLER_REGISTERED' ($null -ne $uninstaller) $uninstaller
    if ($null -ne $uninstaller) {
        $uninstallExit = Invoke-Installer $uninstaller @('/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART') (Join-Path $evidence 'uninstall.log')
        $remainingFolders = @(Get-ChildItem -LiteralPath $installRoot -Directory -Filter 'ExpertExport-20??' -ErrorAction SilentlyContinue)
        $uninstallKey = "Registry::HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Uninstall\${testAppId}_is1"
        Check 'UNINSTALL_CLEAN' ($uninstallExit -eq 0 -and $remainingFolders.Count -eq 0 -and -not (Test-Path -LiteralPath $uninstallKey)) "exit=$uninstallExit folders=$($remainingFolders.Count)"
    }

    if ($IncludePerMachine) {
        $identity = [Security.Principal.WindowsIdentity]::GetCurrent()
        $principal = New-Object Security.Principal.WindowsPrincipal($identity)
        Check 'PER_MACHINE_ADMIN' ($principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) 'required for /ALLUSERS'
        if ($principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
            $scope = 'perMachine'
            $scopeArg = '/ALLUSERS'
            $machineRoot = Join-Path $evidence 'MachineApplicationPlugins'
            [System.IO.Directory]::CreateDirectory($machineRoot) | Out-Null
            $machineArgs = @('/VERYSILENT', $scopeArg, "/DIR=$machineRoot", '/EXPERTEXPORTTESTMODE', "/LOG=$evidence\machine-install.log")
            $machineExit = Invoke-Installer $installer $machineArgs (Join-Path $evidence 'machine-install.log')
            $machineFolders = @(Get-ChildItem -LiteralPath $machineRoot -Directory -Filter 'ExpertExport-20??' -ErrorAction SilentlyContinue)
            Check 'PER_MACHINE_INSTALL' ($machineExit -eq 0 -and $machineFolders.Count -gt 0) "exit=$machineExit folders=$($machineFolders.Count)"
            $machineUninstaller = Get-UninstallExe $testAppId $scope
            if ($null -ne $machineUninstaller) {
                $machineUninstallExit = Invoke-Installer $machineUninstaller @('/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART') (Join-Path $evidence 'machine-uninstall.log')
                $machineRemaining = @(Get-ChildItem -LiteralPath $machineRoot -Directory -Filter 'ExpertExport-20??' -ErrorAction SilentlyContinue)
                Check 'PER_MACHINE_UNINSTALL_CLEAN' ($machineUninstallExit -eq 0 -and $machineRemaining.Count -eq 0) "exit=$machineUninstallExit folders=$($machineRemaining.Count)"
            }
        }
    }

    Add-Line ''
    Add-Line "RESULT: $(if ($script:failed -eq 0) { 'PASS' } else { 'FAIL' })"
    Add-Line "PASSED: $script:passed"
    Add-Line "FAILED: $script:failed"
    Add-Line "TEST_APP_ID: $testAppId"
    Add-Line "EVIDENCE: $evidence"
}
catch {
    $script:failed++
    Add-Line ''
    Add-Line 'RESULT: FAIL'
    Add-Line "ERROR: $($_.Exception.Message)"
    if ($evidence) { Add-Line "EVIDENCE: $evidence" }
}

$text = $report -join [Environment]::NewLine
Write-Output $text
if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) { Set-Clipboard -Value $text }
else { Write-Warning 'Set-Clipboard is not available.' }
if ($script:failed -ne 0) { exit 1 }
