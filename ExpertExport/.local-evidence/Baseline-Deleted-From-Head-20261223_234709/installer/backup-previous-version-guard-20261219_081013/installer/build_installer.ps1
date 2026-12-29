[CmdletBinding()]
param(
    [string]$CertificatePath = '',
    [string]$CertificatePassword = '',
    [string]$TimestampUrl = 'http://timestamp.digicert.com',
    [string]$AppId = '',
    [string]$OutputSuffix = '',
    [switch]$CreateDevCertificate,
    [switch]$TrustDevCertificate,
    [switch]$Unsigned
)

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
function Add-Line([string]$Text) { $report.Add($Text) }

function Get-ProjectRoot {
    $candidate = Split-Path $PSScriptRoot -Parent
    if (Test-Path -LiteralPath (Join-Path $candidate 'ExpertExport.sln') -PathType Leaf) { return $candidate }
    $knownRoot = 'D:\Projects\Autodesk\Add-in\ExpertExport'
    if (Test-Path -LiteralPath (Join-Path $knownRoot 'ExpertExport.sln') -PathType Leaf) { return $knownRoot }
    if (Test-Path -LiteralPath (Join-Path (Get-Location).Path 'ExpertExport.sln') -PathType Leaf) { return (Get-Location).Path }
    throw 'ExpertExport.sln was not found.'
}

function Find-Iscc {
    $candidates = @(
        'C:\Program Files (x86)\Inno Setup 6\ISCC.exe',
        'C:\Program Files\Inno Setup 6\ISCC.exe',
        (Join-Path $env:LOCALAPPDATA 'Programs\Inno Setup 6\ISCC.exe')
    )
    return $candidates | Where-Object { Test-Path -LiteralPath $_ -PathType Leaf } | Select-Object -First 1
}

function Find-SignTool {
    $command = Get-Command signtool.exe -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($null -ne $command -and $command.Source) { return $command.Source }

    $roots = @(
        (Join-Path ${env:ProgramFiles(x86)} 'Windows Kits\10\Bin'),
        (Join-Path $env:ProgramFiles 'Windows Kits\10\Bin'),
        (Join-Path ${env:ProgramFiles(x86)} 'Microsoft SDKs\Windows'),
        (Join-Path $env:ProgramFiles 'Microsoft SDKs\Windows')
    ) | Where-Object { -not [string]::IsNullOrWhiteSpace($_) -and (Test-Path -LiteralPath $_ -PathType Container) }

    foreach ($root in $roots) {
        $candidate = Get-ChildItem -LiteralPath $root -Recurse -File -Filter 'signtool.exe' -ErrorAction SilentlyContinue |
            Sort-Object FullName -Descending | Select-Object -First 1
        if ($null -ne $candidate) { return $candidate.FullName }
    }
    return $null
}

try {
    Add-Line 'EXPERT EXPORT - SMART SIGNED INSTALLER BUILD'
    Add-Line "Timestamp: $((Get-Date).ToString('o'))"
    Add-Line ''

    $root = Get-ProjectRoot
    $iss = Join-Path $root 'installer\ExpertExport.iss'
    . (Join-Path $PSScriptRoot '_version.ps1')
    $version = Assert-ExpertExportVersionConsistency -Root $root
    Add-Line "VERSION: $version (consistency PASS)"

    $iscc = Find-Iscc
    if ($null -eq $iscc) { throw 'Inno Setup 6 was not found.' }
    Add-Line "INNO_SETUP: $iscc"

    $tempIss = $null
    if ($Unsigned) {
        $tempIss = Join-Path $PSScriptRoot ('ExpertExport.Unsigned.' + (Get-Date -Format 'yyyyMMddHHmmssfff') + '.iss')
        $issText = [System.IO.File]::ReadAllText($iss)
        $issText = [regex]::Replace($issText, '(?m)^\s*SignTool=.*\r?\n', '')
        $issText = [regex]::Replace($issText, '(?m)^(\s*SignedUninstaller\s*=\s*)yes\s*$', '${1}no')
        if ($issText -match '(?m)^\s*SignTool=') { throw 'Could not remove SignTool from temporary unsigned ISS.' }
        if ($issText -notmatch '(?m)^\s*SignedUninstaller\s*=\s*no\s*$') { throw 'Could not disable SignedUninstaller in temporary unsigned ISS.' }
        [System.IO.File]::WriteAllText($tempIss, $issText, [Text.UTF8Encoding]::new($false))
        Add-Line 'SIGNTOOL_MODE: unsigned'
    }
    else {
        $signTool = Find-SignTool
        $signToolName = 'ExpertExportSigner'
        if ($null -eq $signTool) {
            $fallbackSigner = Join-Path $PSScriptRoot 'signing\Invoke-SignTool.ps1'
            if (-not (Test-Path -LiteralPath $fallbackSigner -PathType Leaf)) { throw 'Windows SDK signtool.exe and the PowerShell fallback signer are both unavailable.' }
            $signToolDefinition = '/S{0}=pwsh.exe -NoProfile -ExecutionPolicy Bypass -File $q{1}$q sign $p' -f $signToolName, $fallbackSigner
            Add-Line 'SIGNTOOL_MODE: PowerShell fallback'
            Add-Line "SIGNTOOL_FALLBACK: $fallbackSigner"
        }
        else {
            $signToolDefinition = '/S{0}=$q{1}$q sign $p' -f $signToolName, $signTool
            Add-Line "SIGNTOOL: $signTool"
            Add-Line 'SIGNTOOL_MODE: Windows SDK native'
            $env:PATH = (Split-Path -Parent $signTool) + ';' + $env:PATH
        }

        $signingDir = Join-Path $root 'installer\signing'
        [System.IO.Directory]::CreateDirectory($signingDir) | Out-Null
        $stagedPfx = Join-Path $signingDir 'ExpertExport-Signing.pfx'

        if ([string]::IsNullOrWhiteSpace($CertificatePath)) {
            if ([string]::IsNullOrWhiteSpace($CertificatePassword)) { $CertificatePassword = $env:EXPERTEXPORT_SIGNING_PASSWORD }
            if ([string]::IsNullOrWhiteSpace($CertificatePassword)) { throw 'A development PFX password must be supplied with -Password or EXPERTEXPORT_SIGNING_PASSWORD.' }
            if ($CreateDevCertificate -or -not (Test-Path -LiteralPath $stagedPfx -PathType Leaf)) {
                $certificateScript = Join-Path $signingDir 'New-DevCertificate.ps1'
                & $certificateScript -OutputPath $stagedPfx -Password $CertificatePassword | ForEach-Object { Add-Line "  $_" }
                if (-not $?) { throw 'Development certificate creation failed.' }
            }
            $CertificatePath = $stagedPfx
            if ($TrustDevCertificate) {
                $trustScript = Join-Path $signingDir 'Trust-DevCertificate.ps1'
                & $trustScript | ForEach-Object { Add-Line "  $_" }
            }
        }
        else {
            if (-not (Test-Path -LiteralPath $CertificatePath -PathType Leaf)) { throw "Certificate PFX was not found: $CertificatePath" }
            if ([string]::IsNullOrWhiteSpace($CertificatePassword)) { $CertificatePassword = $env:EXPERTEXPORT_SIGNING_PASSWORD }
            if ([string]::IsNullOrWhiteSpace($CertificatePassword)) { throw 'Certificate password was not supplied. Set EXPERTEXPORT_SIGNING_PASSWORD.' }
            Copy-Item -LiteralPath $CertificatePath -Destination $stagedPfx -Force
            $CertificatePath = $stagedPfx
        }

        if (-not (Test-Path -LiteralPath $CertificatePath -PathType Leaf)) { throw "Signing PFX was not found: $CertificatePath" }
        Add-Line "CERTIFICATE: $CertificatePath"
        Add-Line "TIMESTAMP_URL: $TimestampUrl"
    }

    $baseName = "ExpertExport-Setup-$version"
    if (-not [string]::IsNullOrWhiteSpace($OutputSuffix)) { $baseName += "-$OutputSuffix" }
    $output = Join-Path $root "releases\$baseName.exe"

    if ($Unsigned) {
        $arguments = @('/Q', ('/DMyAppOutputBaseFilename=' + $baseName))
    }
    else {
        $arguments = @(
            '/Q',
            $signToolDefinition,
            ('/DMyAppCertificatePath=' + $CertificatePath),
            ('/DMyAppCertificatePassword=' + $CertificatePassword),
            ('/DMyAppTimestampUrl=' + $TimestampUrl),
            ('/DMyAppOutputBaseFilename=' + $baseName)
        )
    }
    if (-not [string]::IsNullOrWhiteSpace($AppId)) {
        if ($AppId -notmatch '^[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}$') {
            throw "Invalid AppId override: $AppId"
        }
        $arguments += ('/DMyAppId=' + $AppId)
        Add-Line "APP_ID_OVERRIDE: $AppId (isolated test build)"
    }
    $arguments += $(if ($Unsigned) { $tempIss } else { $iss })

    if (Test-Path -LiteralPath $output -PathType Leaf) { Remove-Item -LiteralPath $output -Force }
    $env:EXPERTEXPORT_SIGNTOOL_LOG = Join-Path $env:TEMP 'ExpertExport-SignTool.log'
    if (Test-Path -LiteralPath $env:EXPERTEXPORT_SIGNTOOL_LOG -PathType Leaf) { Remove-Item -LiteralPath $env:EXPERTEXPORT_SIGNTOOL_LOG -Force }
    Push-Location (Split-Path -Parent $iss)
    try {
        $log = @(& $iscc @arguments 2>&1)
        $exitCode = $LASTEXITCODE
    }
    finally {
        Pop-Location
    }
    $log | ForEach-Object { Add-Line "  $_" }
    if ($exitCode -ne 0) {
        if (Test-Path -LiteralPath $env:EXPERTEXPORT_SIGNTOOL_LOG -PathType Leaf) {
            Get-Content -LiteralPath $env:EXPERTEXPORT_SIGNTOOL_LOG | ForEach-Object { Add-Line ('  SIGNTOOL | ' + $_) }
        }
        throw "ISCC failed: exit $exitCode"
    }
    if (-not (Test-Path -LiteralPath $output -PathType Leaf)) { throw "Installer EXE was not created: $output" }

    $signature = Get-AuthenticodeSignature -FilePath $output
    if ($Unsigned) {
        if ($signature.Status -ne 'NotSigned') { throw "Expected unsigned installer, got status=$($signature.Status)" }
    }
    else {
        if ($null -eq $signature.SignerCertificate) { throw 'Installer has no Authenticode signer certificate.' }
        $acceptableStatuses = @('Valid', 'NotTrusted')
        if ($signature.SignerCertificate.Subject -eq 'CN=Expert Export Development (Self-Signed)') {
            $acceptableStatuses += 'UnknownError'
        }
        if ($signature.Status -notin $acceptableStatuses) {
            throw "Installer signature status is not acceptable: $($signature.Status) | $($signature.StatusMessage)"
        }
    }

    $hash = (Get-FileHash -LiteralPath $output -Algorithm SHA256).Hash
    Add-Line ''
    Add-Line "INSTALLER: $output"
    Add-Line "SIZE_MB: $([Math]::Round((Get-Item -LiteralPath $output).Length / 1MB, 2))"
    Add-Line "SHA256: $hash"
    Add-Line "SIGNATURE: $($signature.Status)"
    if (-not $Unsigned) {
        Add-Line "SIGNER: $($signature.SignerCertificate.Subject)"
        Add-Line "SIGNER_THUMBPRINT: $($signature.SignerCertificate.Thumbprint)"
    }
    if ($Unsigned -and $tempIss -and (Test-Path -LiteralPath $tempIss -PathType Leaf)) { Remove-Item -LiteralPath $tempIss -Force }
    Add-Line 'SMART_DETECTION: registry + version marker + DLL file version'
    Add-Line 'SCOPES: per-user and per-machine'
    Add-Line 'SILENT: /VERYSILENT, /CURRENTUSER, /ALLUSERS, /ALLOWDOWNGRADE'
    Add-Line 'RESULT: PASS'
    Add-Line 'NEXT: Run installer_contract_tests.ps1 and the isolated installer_smoke_test.ps1.'
}
catch {
    Add-Line ''
    Add-Line 'RESULT: FAIL'
    Add-Line "ERROR: $($_.Exception.Message)"
}

$text = $report -join [Environment]::NewLine
Write-Output $text
if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) { Set-Clipboard -Value $text }
else { Write-Warning 'Set-Clipboard is not available.' }
if ($report -contains 'RESULT: FAIL') { exit 1 }
exit 0
