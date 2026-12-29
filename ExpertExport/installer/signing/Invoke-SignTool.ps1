#requires -Version 7.0
# Minimal signtool-compatible signer used when Windows SDK signtool.exe is unavailable.
# Inno Setup passes: sign /f <pfx> /p <password> /fd sha256 /tr <timestamp> /td sha256 <file>
[CmdletBinding()]
param(
    [Parameter(ValueFromRemainingArguments = $true)]
    [string[]]$Arguments
)

$ErrorActionPreference = 'Stop'
$productionSigning = ($env:EXPERTEXPORT_SIGNING_MODE -eq 'Production')
$report = [System.Collections.Generic.List[string]]::new()
$result = 'FAIL'
$logPath = if ($env:EXPERTEXPORT_SIGNTOOL_LOG) { $env:EXPERTEXPORT_SIGNTOOL_LOG } else { Join-Path $env:TEMP 'ExpertExport-SignTool.log' }

function Write-SignToolLog([string]$Message) {
    $line = $(Get-Date -Format 'o') + ' | ' + $Message
    Add-Content -LiteralPath $logPath -Value $line -Encoding utf8
    [void]$report.Add($line)
    Write-Host $Message
}

try {
    Write-SignToolLog ('START | argc=' + @($Arguments).Count)
    if ($null -eq $Arguments -or $Arguments.Count -eq 0 -or $Arguments[0] -ne 'sign') {
        throw 'Expected the signtool-compatible sign command.'
    }

    $certificatePath = $null
    $certificatePassword = $null
    $hashAlgorithm = 'SHA256'
    $timestampServer = $null
    $filePath = $null

    for ($index = 1; $index -lt $Arguments.Count; $index++) {
        switch ($Arguments[$index].ToLowerInvariant()) {
            '/f' { $certificatePath = $Arguments[++$index] }
            '/p' { $certificatePassword = $Arguments[++$index] }
            '/fd' { $hashAlgorithm = $Arguments[++$index] }
            '/tr' { $timestampServer = $Arguments[++$index] }
            '/td' { $index++ }
            default {
                if ($Arguments[$index] -notmatch '^/' -and [string]::IsNullOrWhiteSpace($filePath)) {
                    $filePath = $Arguments[$index]
                }
            }
        }
    }

    Write-SignToolLog ('ARGS | certificate=' + $certificatePath + ' | file=' + $filePath + ' | hash=' + $hashAlgorithm + ' | timestamp=' + $timestampServer)
    if ([string]::IsNullOrWhiteSpace($certificatePath)) { throw 'Missing /f certificate path.' }
    if ([string]::IsNullOrWhiteSpace($filePath)) { throw 'Missing file to sign.' }
    if (-not (Test-Path -LiteralPath $certificatePath -PathType Leaf)) { throw "Certificate not found: $certificatePath" }
    if (-not (Test-Path -LiteralPath $filePath -PathType Leaf)) { throw "File to sign not found: $filePath" }

    $certificate = $null
    try {
        $certificate = [System.Security.Cryptography.X509Certificates.X509Certificate2]::new(
            $certificatePath,
            $certificatePassword,
            [System.Security.Cryptography.X509Certificates.X509KeyStorageFlags]::EphemeralKeySet
        )
    }
    catch {
        Write-SignToolLog ('CERT_EPHEMERAL_FALLBACK | ' + $_.Exception.Message)
        $certificate = [System.Security.Cryptography.X509Certificates.X509Certificate2]::new(
            $certificatePath,
            $certificatePassword,
            [System.Security.Cryptography.X509Certificates.X509KeyStorageFlags]::PersistKeySet
        )
    }

    try {
        if ($null -eq $certificate -or -not $certificate.HasPrivateKey) { throw 'The signing certificate has no private key.' }
        Write-SignToolLog ('CERT | subject=' + $certificate.Subject + ' | thumbprint=' + $certificate.Thumbprint + ' | hasPrivateKey=' + $certificate.HasPrivateKey)
        if ($productionSigning) {
            if ([string]::IsNullOrWhiteSpace($timestampServer)) { throw 'Production signing requires /tr timestamp server.' }
            if ($certificate.Subject -eq $certificate.Issuer) { throw 'Production signing certificate is self-signed.' }
            if ($certificate.NotAfter -lt (Get-Date)) { throw 'Production signing certificate has expired.' }
            $chain = New-Object System.Security.Cryptography.X509Certificates.X509Chain
            $chain.ChainPolicy.RevocationMode = [System.Security.Cryptography.X509Certificates.X509RevocationMode]::NoCheck
            if (-not $chain.Build($certificate)) { throw 'Production signing certificate chain is not trusted.' }
            Write-SignToolLog 'SIGNING_MODE: Production'
        }
        else {
            Write-SignToolLog 'SIGNING_MODE: Development'
        }

        $parameters = @{
            FilePath = $filePath
            Certificate = $certificate
            HashAlgorithm = $hashAlgorithm
        }
        $timestampSkipped = $false
        $signature = $null
        if ($productionSigning) {
            $signature = Set-AuthenticodeSignature @parameters -TimestampServer $timestampServer -ErrorAction Stop
        }
        elseif (-not [string]::IsNullOrWhiteSpace($timestampServer)) {
            try {
                $signature = Set-AuthenticodeSignature @parameters -TimestampServer $timestampServer -ErrorAction Stop
            }
            catch {
                Write-SignToolLog ('TIMESTAMP_FAILED | ' + $_.Exception.ToString())
                Write-SignToolLog 'RETRY_WITHOUT_TIMESTAMP'
                $timestampSkipped = $true
                $signature = Set-AuthenticodeSignature @parameters -ErrorAction Stop
            }
        }
        else {
            $signature = Set-AuthenticodeSignature @parameters -ErrorAction Stop
        }

        if ($null -eq $signature.SignerCertificate) { throw 'Signing did not produce a signer certificate.' }
        if ($productionSigning) {
            if ($signature.Status -ne 'Valid') {
                throw "Unacceptable production Authenticode status: $($signature.Status) | $($signature.StatusMessage)"
            }
        }
        else {
            $acceptableStatuses = @('Valid', 'NotTrusted')
            if ($signature.SignerCertificate.Subject -eq 'CN=Expert Export Development (Self-Signed)') {
                $acceptableStatuses += 'UnknownError'
            }
            if ($signature.Status -notin $acceptableStatuses) {
                throw "Unacceptable Authenticode status: $($signature.Status) | $($signature.StatusMessage)"
            }
        }

        $timestampState = if ($timestampSkipped) { 'SKIPPED' } else { 'REQUESTED' }
        Write-SignToolLog ('SIGNED | {0} | {1} | timestamp={2} | {3} | statusMessage={4}' -f $filePath, $signature.Status, $timestampState, $signature.SignerCertificate.Subject, $signature.StatusMessage)
        $result = 'PASS'
        exit 0
    }
    finally {
        $certificate.Dispose()
    }
}
catch {
    Write-SignToolLog ('ERROR | ' + $_.Exception.ToString())
    Write-Error ($_.Exception.Message)
    exit 1
}
finally {
    [void]$report.Add("RESULT=$result")
    if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) {
        try { $report -join [Environment]::NewLine | Set-Clipboard -ErrorAction Stop } catch {}
    }
}
