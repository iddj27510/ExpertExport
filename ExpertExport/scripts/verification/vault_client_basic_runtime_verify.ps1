#requires -Version 7.0
#requires -PSEdition Core
[CmdletBinding()]
param(
    [string]$Repo = 'D:\projects\Autodesk\Add-in\ExpertExport',
    [string]$OutputRoot = 'D:\www',
    [ValidateRange(2022, 2027)][int]$ExpectedYear = 2027,
    [string]$InventorExe = '',
    [string]$PluginRoot = '',
    [string]$Framework = '',
    [int]$TimeoutSeconds = 300
)

# Run with PowerShell 7. The script is non-interactive and writes the final report to the clipboard.
# Example:
# pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File .\vault_client_basic_runtime_verify.ps1 -Repo . -OutputRoot D:\www

$ErrorActionPreference = 'Stop'
$lines = [System.Collections.Generic.List[string]]::new()
$failed = $false
$pending = $false
$evidenceDir = $null
$gateLog = $null
$repoPath = ''
$vaultInstalled = $false
$clipboardOk = $false
$clipboardFailure = $null

function Add-Line([string]$Text) {
    $lines.Add($Text)
    Write-Host $Text
}

function Check([string]$Name, [bool]$Passed, [string]$Detail = '') {
    $script:failed = $script:failed -or (-not $Passed)
    $status = if ($Passed) { 'PASS' } else { 'FAIL' }
    $line = "$Name=$status"
    if ($Detail) { $line += " | $Detail" }
    Add-Line $line
}

try {
    $repoPath = (Resolve-Path -LiteralPath $Repo).ProviderPath
    $stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
    $evidenceDir = Join-Path $OutputRoot ("ExpertExport-VaultClientBasicRuntime-" + $ExpectedYear + "-" + $stamp)
    [System.IO.Directory]::CreateDirectory($evidenceDir) | Out-Null
    $gateLog = Join-Path $evidenceDir 'Compatibility-Gate.log'

    Add-Line 'EXPERT EXPORT - VAULT CLIENT BASIC RUNTIME'
    Add-Line ('TIMESTAMP_UTC=' + (Get-Date).ToUniversalTime().ToString('o'))
    Add-Line ('REPOSITORY=' + $repoPath)
    Add-Line ('EXPECTED_YEAR=' + $ExpectedYear)
    Add-Line ('EVIDENCE=' + $evidenceDir)
    Add-Line ('SCRIPT_SHA256=' + (Get-FileHash -LiteralPath $PSCommandPath -Algorithm SHA256).Hash)
    Add-Line 'VAULT_INTEGRATION_SCOPE=LATER_PREMIUM | this gate verifies Vault detection and core Inventor runtime only'

    $uninstallRoots = @(
        'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall',
        'HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall',
        'HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall'
    )
    $vaultEntries = @()
    foreach ($root in $uninstallRoots) {
        if (Test-Path -LiteralPath $root) {
            $vaultEntries += @(Get-ChildItem -LiteralPath $root -ErrorAction SilentlyContinue | ForEach-Object {
                $p = Get-ItemProperty -LiteralPath $_.PSPath -ErrorAction SilentlyContinue
                if ($p -and $p.PSObject.Properties['DisplayName'] -and $p.DisplayName -match '(?i)Vault Client Basic') {
                    [pscustomobject]@{ Name = $p.DisplayName; Version = $p.DisplayVersion; Location = $p.InstallLocation }
                }
            })
        }
    }

    $vaultDirs = @()
    $autodeskRoot = 'C:\Program Files\Autodesk'
    if (Test-Path -LiteralPath $autodeskRoot -PathType Container) {
        $vaultDirs = @(Get-ChildItem -LiteralPath $autodeskRoot -Directory -ErrorAction SilentlyContinue | Where-Object { $_.Name -match '(?i)Vault Client Basic' })
    }

    $vaultRegistry = @()
    foreach ($key in @('HKLM:\SOFTWARE\Autodesk\Vault Client Basic', 'HKLM:\SOFTWARE\WOW6432Node\Autodesk\Vault Client Basic')) {
        if (Test-Path -LiteralPath $key) { $vaultRegistry += $key }
    }

    Add-Line ('VAULT_UNINSTALL_ENTRIES=' + $vaultEntries.Count)
    foreach ($entry in $vaultEntries) { Add-Line ('VAULT_ENTRY=' + $entry.Name + ' | version=' + $entry.Version + ' | path=' + $entry.Location) }
    Add-Line ('VAULT_DIRECTORIES=' + $vaultDirs.Count)
    foreach ($dir in $vaultDirs) { Add-Line ('VAULT_DIR=' + $dir.FullName) }
    Add-Line ('VAULT_REGISTRY_KEYS=' + ($vaultRegistry -join ','))

    $vaultInstalled = ($vaultEntries.Count -gt 0) -or ($vaultDirs.Count -gt 0) -or ($vaultRegistry.Count -gt 0)
    if (-not $vaultInstalled) {
        $pending = $true
        Add-Line 'VAULT_CLIENT_BASIC_INSTALLED=PENDING | Vault Client Basic not detected'
        Add-Line 'VAULT_RUNTIME=PENDING | run this harness on a Windows host with Autodesk Vault Client Basic and Inventor installed'
    }
    else {
        Check 'VAULT_CLIENT_BASIC_INSTALLED' $true 'Vault Client Basic detected'
        $pwsh = Get-Command pwsh -ErrorAction SilentlyContinue
        if ($null -eq $pwsh) {
            $pending = $true
            Add-Line 'POWERSHELL_7=PENDING | pwsh is required by inventor_compatibility_gate.ps1'
            Add-Line 'VAULT_RUNTIME=PENDING | PowerShell 7 is required on the Vault host'
        }
        else {
            Check 'POWERSHELL_7' $true $pwsh.Source
            if ([string]::IsNullOrWhiteSpace($InventorExe)) { $InventorExe = "C:\Program Files\Autodesk\Inventor $ExpectedYear\Bin\Inventor.exe" }
            if ([string]::IsNullOrWhiteSpace($PluginRoot)) { $PluginRoot = "C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-$ExpectedYear" }
            if ([string]::IsNullOrWhiteSpace($Framework)) {
                $Framework = if ($ExpectedYear -le 2024) { 'net48' } elseif ($ExpectedYear -le 2026) { 'net8.0-windows' } else { 'net10.0-windows' }
            }

            $inventorPresent = Test-Path -LiteralPath $InventorExe -PathType Leaf
            Check 'INVENTOR_EXECUTABLE' $inventorPresent $InventorExe
            if (-not $inventorPresent) {
                $pending = $true
                Add-Line 'VAULT_RUNTIME=PENDING | Inventor executable not found for the selected year'
            }
            else {
                $gate = Join-Path $repoPath 'scripts\verification\inventor_compatibility_gate.ps1'
                $gatePresent = Test-Path -LiteralPath $gate -PathType Leaf
                Check 'COMPATIBILITY_GATE_PRESENT' $gatePresent $gate
                if (-not $gatePresent) { throw 'Inventor compatibility gate is missing.' }

                $gateOutputRoot = Join-Path $evidenceDir 'compatibility'
                [System.IO.Directory]::CreateDirectory($gateOutputRoot) | Out-Null
                Add-Line ('STEP=INVENTOR_COMPATIBILITY_GATE | ExpectedVaultState=INSTALLED')
                $oldPreference = $ErrorActionPreference
                $ErrorActionPreference = 'Continue'
                try {
                    $gateOutput = @(& $pwsh.Source -STA -NoProfile -ExecutionPolicy Bypass -File $gate -Repo $repoPath -OutputRoot $gateOutputRoot -ExpectedYear $ExpectedYear -InventorExe $InventorExe -PluginRoot $PluginRoot -Framework $Framework -ExpectedVaultState INSTALLED -TimeoutSeconds $TimeoutSeconds *>&1)
                    $gateExit = $LASTEXITCODE
                }
                finally {
                    $ErrorActionPreference = $oldPreference
                }

                $gateText = (@($gateOutput | ForEach-Object { [string]$_ }) -join [Environment]::NewLine)
                [System.IO.File]::WriteAllText($gateLog, $gateText, [System.Text.UTF8Encoding]::new($false))
                Check 'COMPATIBILITY_GATE_EXIT' ($gateExit -eq 0) "exit=$gateExit log=$gateLog"
                Check 'VAULT_DETECTED' ($gateText -match '(?m)^VAULT_DETECTED=INSTALLED\r?$') 'activation log must report Vault=INSTALLED'
                Check 'VAULT_STATE' ($gateText -match '(?m)^VAULT_STATE=PASS \| expected=INSTALLED actual=INSTALLED\r?$') 'expected=INSTALLED actual=INSTALLED'
                Check 'SOURCE_BUILD' ($gateText -match '(?m)^SOURCE_BUILD=PASS\r?$') 'Release build'
                Check 'RUNTIME_EXPORT_AND_DEPENDENCY' ($gateText -match '(?m)^RUNTIME_EXPORT_AND_DEPENDENCY=PASS\r?$') 'DXF STEP PDF and missing-reference safety'
                Check 'RIBBON_RUNTIME' ($gateText -match '(?m)^RIBBON_RUNTIME=PASS\r?$') 'ribbon runtime'
                Check 'COMPATIBILITY_GATE_RESULT' ($gateText -match '(?m)^RESULT=PASS\r?$') 'compatibility gate result'
                if ($failed) { Add-Line 'VAULT_RUNTIME=FAIL' } else { Add-Line 'VAULT_RUNTIME=PASS' }
            }
        }
    }
}
catch {
    $failed = $true
    Add-Line ('ERROR=' + $_.Exception.ToString())
    if (-not $pending) { Add-Line 'VAULT_RUNTIME=FAIL' }
}
finally {
    $result = if ($pending) { 'PENDING' } elseif ($failed) { 'FAIL' } else { 'PASS' }
    Add-Line ('RESULT=' + $result)
    if ($evidenceDir) { Add-Line ('EVIDENCE=' + $evidenceDir) }
    Add-Line ('UTC=' + (Get-Date).ToUniversalTime().ToString('o'))
    Add-Line 'INVENTOR_2022_2026_RUNTIME=PENDING'
    Add-Line 'SEC13_CUSTODY_EVIDENCE=PENDING'
    Add-Line 'PRODUCTION_SIGNING=BLOCKED'
    Add-Line 'COMMIT=NONE'
    Add-Line 'PUSH=NONE'
    Add-Line 'TAG=NONE'
    Add-Line 'RELEASE=NONE'
    Add-Line 'BACKUP=NONE'
    Add-Line 'NEXT=Send only clipboard content to AI'
    Add-Line 'CLIPBOARD_READBACK=PENDING'

    $clipboardText = $lines -join [Environment]::NewLine
    try {
        Set-Clipboard -Value $clipboardText
        $readback = (Get-Clipboard -Raw).TrimEnd([char[]]@([char]13, [char]10))
        if ($readback -ne $clipboardText.TrimEnd([char[]]@([char]13, [char]10))) { throw 'Clipboard readback mismatch.' }

        $finalText = $clipboardText.Replace('CLIPBOARD_READBACK=PENDING', 'CLIPBOARD_READBACK=PASS')
        Set-Clipboard -Value $finalText
        $finalReadback = (Get-Clipboard -Raw).TrimEnd([char[]]@([char]13, [char]10))
        if ($finalReadback -ne $finalText.TrimEnd([char[]]@([char]13, [char]10))) { throw 'Final clipboard readback mismatch.' }
        $clipboardOk = $true
    }
    catch {
        $clipboardFailure = $_.Exception.Message
        $failureText = $clipboardText.Replace('CLIPBOARD_READBACK=PENDING', ('CLIPBOARD_READBACK=FAIL | ' + $clipboardFailure))
        if ($result -eq 'PASS') { $failureText = $failureText.Replace('RESULT=PASS', 'RESULT=FAIL') }
        try {
            Set-Clipboard -Value $failureText
            $failureReadback = (Get-Clipboard -Raw).TrimEnd([char[]]@([char]13, [char]10))
            if ($failureReadback -ne $failureText.TrimEnd([char[]]@([char]13, [char]10))) { throw 'Failure clipboard readback mismatch.' }
        }
        catch { Write-Host ('CLIPBOARD_FAILURE_READBACK=FAIL | ' + $_.Exception.Message) }
    }

    $markerIndex = $lines.IndexOf('CLIPBOARD_READBACK=PENDING')
    if ($markerIndex -ge 0) {
        $lines[$markerIndex] = if ($clipboardOk) { 'CLIPBOARD_READBACK=PASS' } else { 'CLIPBOARD_READBACK=FAIL | ' + $clipboardFailure }
    }
    if ($clipboardOk) { Write-Host ('CLIPBOARD_READBACK=PASS | evidence=' + $evidenceDir) }
    else { Write-Host ('CLIPBOARD_READBACK=FAIL | ' + $clipboardFailure) }
}

if ($pending) { exit 2 }
if ($failed -or -not $clipboardOk) { exit 1 }
exit 0
