#requires -Version 7.0
[CmdletBinding()]
param(
    [string]$Thumbprint = '',
    [switch]$WhatIfOnly
)

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
$result = 'FAIL'

function Add-Report([string]$Message) {
    [void]$report.Add($Message)
    Write-Output $Message
}

try {
    $metadataPath = Join-Path (Split-Path -Parent $MyInvocation.MyCommand.Path) 'ExpertExport-Signing.json'
    if ([string]::IsNullOrWhiteSpace($Thumbprint) -and (Test-Path -LiteralPath $metadataPath -PathType Leaf)) {
        $metadata = Get-Content -LiteralPath $metadataPath -Raw | ConvertFrom-Json
        $Thumbprint = $metadata.thumbprint
    }
    if ([string]::IsNullOrWhiteSpace($Thumbprint)) {
        throw 'Thumbprint was not supplied and certificate metadata was not found.'
    }

    $cert = Get-Item -LiteralPath "Cert:\CurrentUser\My\$Thumbprint" -ErrorAction Stop
    if ($WhatIfOnly) {
        Add-Report "WOULD_TRUST=$($cert.Subject)"
        Add-Report "THUMBPRINT=$($cert.Thumbprint)"
        $result = 'PASS'
        exit 0
    }

    $root = Cert:\CurrentUser\Root
    if (-not (Test-Path -LiteralPath "$root\$($cert.Thumbprint)")) {
        Import-Certificate -Cert $cert -CertStoreLocation $root | Out-Null
    }
    Add-Report "DEVELOPMENT_CERTIFICATE_TRUSTED=PASS | $($cert.Subject)"
    Add-Report "THUMBPRINT=$($cert.Thumbprint)"
    Add-Report 'SCOPE=CurrentUser development machine only.'
    $result = 'PASS'
}
catch {
    Add-Report ("ERROR=" + $_.Exception.Message)
    Write-Error ($_.Exception.Message)
}
finally {
    Add-Report "RESULT=$result"
    if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) {
        try { $report -join [Environment]::NewLine | Set-Clipboard -ErrorAction Stop } catch {}
    }
}
if ($result -ne 'PASS') { exit 1 }
exit 0
