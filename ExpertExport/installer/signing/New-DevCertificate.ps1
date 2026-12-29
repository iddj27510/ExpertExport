#requires -Version 7.0
[CmdletBinding()]
param(
    [string]$OutputPath = '',
    [string]$Password = '',
    [switch]$ReplaceExisting
)

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
$result = 'FAIL'

function Add-Report([string]$Message) {
    [void]$report.Add($Message)
    Write-Output $Message
}

try {
    if ([string]::IsNullOrWhiteSpace($Password)) { throw 'A development PFX password must be supplied with -Password.' }
    $signingDir = Split-Path -Parent $MyInvocation.MyCommand.Path
    if ([string]::IsNullOrWhiteSpace($OutputPath)) {
        $OutputPath = Join-Path $signingDir 'ExpertExport-Signing.pfx'
    }
    $metadataPath = Join-Path $signingDir 'ExpertExport-Signing.json'

    $existingCert = Get-ChildItem -LiteralPath 'Cert:\CurrentUser\My' -CodeSigningCert |
        Where-Object { $_.Subject -eq 'CN=Expert Export Development (Self-Signed)' -and $_.NotAfter -gt (Get-Date).AddDays(30) } |
        Sort-Object NotAfter -Descending |
        Select-Object -First 1

    if ($null -ne $existingCert -and (Test-Path -LiteralPath $OutputPath -PathType Leaf) -and -not $ReplaceExisting) {
        Add-Report "DEVELOPMENT_CERTIFICATE=PASS | $OutputPath"
        Add-Report "THUMBPRINT=$($existingCert.Thumbprint)"
        if (Test-Path -LiteralPath $metadataPath -PathType Leaf) {
            Add-Report "CERTIFICATE_METADATA=$metadataPath"
        }
        $result = 'PASS'
        exit 0
    }

    if (Test-Path -LiteralPath $OutputPath -PathType Leaf) {
        if (-not $ReplaceExisting) { throw "PFX already exists: $OutputPath. Use -ReplaceExisting to rotate it." }
        Remove-Item -LiteralPath $OutputPath -Force
    }

    $cert = New-SelfSignedCertificate `
        -Type CodeSigningCert `
        -Subject 'CN=Expert Export Development (Self-Signed)' `
        -FriendlyName 'Expert Export Development Code Signing' `
        -KeyExportPolicy Exportable `
        -KeyAlgorithm RSA `
        -KeyLength 2048 `
        -HashAlgorithm SHA256 `
        -KeyUsage DigitalSignature `
        -NotAfter (Get-Date).AddYears(2) `
        -CertStoreLocation 'Cert:\CurrentUser\My'

    $securePassword = ConvertTo-SecureString -String $Password -AsPlainText -Force
    Export-PfxCertificate -Cert $cert -FilePath $OutputPath -Password $securePassword | Out-Null

    $metadata = [ordered]@{
        subject = $cert.Subject
        thumbprint = $cert.Thumbprint
        notBefore = $cert.NotBefore.ToString('o')
        notAfter = $cert.NotAfter.ToString('o')
        pfx = $OutputPath
        purpose = 'development-only-self-signed-code-signing'
    } | ConvertTo-Json
    [System.IO.File]::WriteAllText($metadataPath, $metadata, [System.Text.UTF8Encoding]::new($true))

    Add-Report "DEVELOPMENT_CERTIFICATE=PASS | $OutputPath"
    Add-Report "THUMBPRINT=$($cert.Thumbprint)"
    Add-Report "CERTIFICATE_METADATA=$metadataPath"
    Add-Report 'NEXT: Build the installer. Trust the certificate only on this development machine if desired.'
    $result = 'PASS'
}
catch {
    Add-Report ("ERROR=" + $_.Exception.Message)
    Write-Error ($_.Exception.Message)
    $exitCode = 1
}
finally {
    Add-Report "RESULT=$result"
    if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) {
        try { $report -join [Environment]::NewLine | Set-Clipboard -ErrorAction Stop } catch {}
    }
}
if ($result -ne 'PASS') { exit 1 }
exit 0
