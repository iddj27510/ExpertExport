[CmdletBinding()]
param(
    [string]$Repo = 'D:\projects\Autodesk\Add-in\ExpertExport',
    [string]$Version = '',
    [Parameter(Mandatory = $true)][string]$Thumbprint,
    [ValidateSet('CurrentUser', 'LocalMachine')][string]$StoreLocation = 'CurrentUser',
    [string]$TimestampUrl = 'http://timestamp.sectigo.com',
    [string]$SignToolPath = '',
    [switch]$AllowUntrustedForTest
)

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()

function Find-SignTool {
    if ($SignToolPath) {
        if (-not (Test-Path -LiteralPath $SignToolPath -PathType Leaf)) { throw "signtool.exe not found: $SignToolPath" }
        return $SignToolPath
    }
    $roots = @(
        'C:\Program Files (x86)\Windows Kits\10\bin',
        'C:\Program Files\Windows Kits\10\bin'
    )
    $candidates = @()
    foreach ($root in $roots) {
        if (-not (Test-Path -LiteralPath $root)) { continue }
        $candidates += Get-ChildItem -LiteralPath $root -Recurse -File -Filter 'signtool.exe' -ErrorAction SilentlyContinue |
            Where-Object { $_.FullName -match '\\x64\\' }
    }
    $tool = $candidates | Sort-Object FullName -Descending | Select-Object -First 1
    if (-not $tool) { return $null }
    return $tool.FullName
}

try {
    $Repo = (Resolve-Path -LiteralPath $Repo).ProviderPath
    if ([string]::IsNullOrWhiteSpace($Version)) {
        . (Join-Path $Repo 'installer/_version.ps1')
        $Version = Assert-ExpertExportVersionConsistency -Root $Repo
    }
    if ($Version -notmatch '^\d+\.\d+\.\d+$') { throw "Invalid version: $Version" }
    Write-Host '[1/7] Checking certificate'
    $store = Join-Path "Cert:\$StoreLocation" 'My'
    $cert = Get-ChildItem -LiteralPath $store | Where-Object { $_.Thumbprint -eq $Thumbprint } | Select-Object -First 1
    if (-not $cert) { throw "Certificate not found in $store with thumbprint $Thumbprint" }
    if (-not $cert.HasPrivateKey) { throw 'Certificate does not contain a private key.' }
    if ($cert.NotAfter -lt (Get-Date)) { throw 'Certificate has expired.' }
    if ([string]::IsNullOrWhiteSpace($TimestampUrl)) { throw 'Timestamp URL is required.' }
    $signingMode = if ($AllowUntrustedForTest) { 'Test' } else { 'Production' }
    if (-not $AllowUntrustedForTest) {
        if ($cert.Subject -eq $cert.Issuer) { throw 'Production signing certificate is self-signed.' }
        $chain = New-Object System.Security.Cryptography.X509Certificates.X509Chain
        $chain.ChainPolicy.RevocationMode = [System.Security.Cryptography.X509Certificates.X509RevocationMode]::NoCheck
        if (-not $chain.Build($cert)) { throw 'Production signing certificate chain is not trusted.' }
    }
    $report.Add("SIGNING_MODE=$signingMode")
    $report.Add("CERT_SUBJECT=$($cert.Subject)")
    $report.Add("CERT_THUMBPRINT=$($cert.Thumbprint)")
    $report.Add("CERT_NOT_AFTER=$($cert.NotAfter.ToString('o'))")

    Write-Host '[2/7] Locating signtool'
    $signtool = Find-SignTool
    if (-not $AllowUntrustedForTest -and -not $signtool) { throw 'Production signing requires signtool.exe.' }
    $report.Add("SIGNTOOL=$signtool")

    Write-Host '[3/7] Preparing signed output'
    $source = Join-Path $Repo "artifacts/release"
    $output = Join-Path $Repo "artifacts/release-signed-$Version"
    if (-not (Test-Path -LiteralPath $source)) { throw "Release directory not found: $source" }
    if (Test-Path -LiteralPath $output) { Remove-Item -LiteralPath $output -Recurse -Force }
    [IO.Directory]::CreateDirectory($output) | Out-Null
    $files = @(
        "ExpertExport-Setup-$Version.exe",
        "ExpertExport-Setup-$Version.msi"
    )
    foreach ($name in $files) {
        $path = Join-Path $source $name
        if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Unsigned artifact not found: $path" }
        Copy-Item -LiteralPath $path -Destination (Join-Path $output $name) -Force
    }

    Write-Host '[4/7] Signing artifacts'
    foreach ($name in $files) {
        $path = Join-Path $output $name
        if ($signtool) {
            $arguments = @(
                'sign', '/fd', 'SHA256', '/a', '/s', 'My', '/sha1', $Thumbprint,
                '/tr', $TimestampUrl, '/td', 'SHA256', $path
            )
            if ($StoreLocation -eq 'LocalMachine') { $arguments = @('sign','/fd','SHA256','/a','/s','My','/sm','/sha1',$Thumbprint,'/tr',$TimestampUrl,'/td','SHA256',$path) }
            $outputLines = & $signtool @arguments 2>&1
            if ($LASTEXITCODE -ne 0) { throw "signtool sign failed for $name : $($outputLines -join ' | ')" }
            $mode = 'SIGNTOOL'
        }
        else {
            $signed = Set-AuthenticodeSignature -LiteralPath $path -Certificate $cert -HashAlgorithm SHA256 -TimestampServer $TimestampUrl
            if ($null -eq $signed.SignerCertificate) { throw "PowerShell signing failed for $name : $($signed.Status)" }
            $mode = 'POWERSHELL'
        }
        $report.Add("SIGNED=$name|MODE=$mode")
    }

    Write-Host '[5/7] Verifying signatures'
    foreach ($name in $files) {
        $path = Join-Path $output $name
        if ($signtool) {
            $verify = & $signtool verify /pa /v $path 2>&1
            if ($LASTEXITCODE -ne 0 -and -not $AllowUntrustedForTest) { throw "signtool verify failed for $name : $($verify -join ' | ')" }
        }
        $signature = Get-AuthenticodeSignature -LiteralPath $path
        if ($signature.Status -ne 'Valid') {
            if ($AllowUntrustedForTest -and $signature.Status -in @('NotTrusted','UnknownError')) {
                $report.Add("WARNING=$name|STATUS=$($signature.Status)|ALLOWED_FOR_TEST=YES")
            }
            else {
                throw "Invalid Authenticode status for $name : $($signature.Status)"
            }
        }
        $report.Add("VERIFIED=$name|STATUS=$($signature.Status)|SIGNER=$($signature.SignerCertificate.Subject)")
    }

    Write-Host '[6/7] Writing signed checksums'
    $hashLines = foreach ($name in $files) {
        "$((Get-FileHash -LiteralPath (Join-Path $output $name) -Algorithm SHA256).Hash)  $name"
    }
    [IO.File]::WriteAllLines((Join-Path $output "SHA256SUMS-SIGNED-$Version.txt"), [string[]]$hashLines, (New-Object Text.UTF8Encoding($false)))

    Write-Host '[7/7] Done'
    $report.Add("OUTPUT=$output")
    $report.Add("TIMESTAMP_URL=$TimestampUrl")
    $report.Add('RESULT=PASS')
}
catch {
    $report.Add('RESULT=FAIL')
    $report.Add("ERROR=$($_.Exception.Message)")
}

Set-Clipboard -Value ($report -join "`n")
Write-Output ($report -join "`n")
