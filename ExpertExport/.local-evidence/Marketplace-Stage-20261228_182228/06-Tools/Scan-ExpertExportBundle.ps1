[CmdletBinding()]
param(
    [string]$BundlePath = 'D:\www\ExpertExport-0.8.16-Inventor2027.bundle.zip',
    [string]$ExpectedSha256 = '6AC40C964D6A4A4C2DE9DDB055BACC008BCAF8861B0C248B413FEA32DA2AF3FD',
    [string]$OutputRoot = 'D:\www'
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem | Out-Null

if (-not (Test-Path -LiteralPath $BundlePath -PathType Leaf)) {
    throw "Bundle not found: $BundlePath"
}

$actualSha256 = (Get-FileHash -LiteralPath $BundlePath -Algorithm SHA256).Hash
if ($actualSha256 -ne $ExpectedSha256) {
    throw "Bundle hash mismatch. Expected $ExpectedSha256, found $actualSha256. Scan aborted."
}

$stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
$evidence = Join-Path $OutputRoot ("ExpertExport-BundleBinaryScan-" + $stamp)
$extract = Join-Path $evidence 'Extract'
New-Item -ItemType Directory -Path $extract -Force | Out-Null

$report = New-Object System.Collections.Generic.List[string]
function Log {
    param([string]$Text)
    $report.Add($Text)
    Write-Output $Text
}

Log "ACTION=ExpertExport AppBundle binary scan"
Log ("UTC=" + [DateTime]::UtcNow.ToString('o'))
Log ("BUNDLE=" + $BundlePath)
Log ("BUNDLE_SHA256=" + $actualSha256)
Log ("EVIDENCE=" + $evidence)

try {
    [System.IO.Compression.ZipFile]::ExtractToDirectory($BundlePath, $extract)
    Log "EXTRACT=PASS"
} catch {
    Log ("EXTRACT=FAIL | " + $_.Exception.Message)
    throw
}

$allFiles = @(Get-ChildItem -LiteralPath $extract -Recurse -File | Sort-Object FullName)
$binaryExtensions = @('.dll', '.exe', '.winmd', '.so', '.dylib', '.node')
$binaries = @($allFiles | Where-Object { $binaryExtensions -contains $_.Extension.ToLowerInvariant() })

Log ("FILES_TOTAL=" + $allFiles.Count)
Log ("BINARIES_TOTAL=" + $binaries.Count)

$hashRows = @()
$signatureRows = @()
foreach ($file in $binaries) {
    $hash = (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash
    $hashRows += [PSCustomObject]@{
        Path = $file.FullName.Substring($extract.Length).TrimStart('\')
        Length = $file.Length
        SHA256 = $hash
    }

    $signature = Get-AuthenticodeSignature -LiteralPath $file.FullName
    $signatureRows += [PSCustomObject]@{
        Path = $file.FullName.Substring($extract.Length).TrimStart('\')
        Status = $signature.Status.ToString()
        Signer = $(if ($signature.SignerCertificate) { $signature.SignerCertificate.Subject } else { '' })
        SHA256 = $hash
    }
}

$hashCsv = Join-Path $evidence 'Binary-Hashes.csv'
$signatureCsv = Join-Path $evidence 'Authenticode-Signatures.csv'
$hashRows | Export-Csv -LiteralPath $hashCsv -NoTypeInformation -Encoding UTF8
$signatureRows | Export-Csv -LiteralPath $signatureCsv -NoTypeInformation -Encoding UTF8
Log ("HASH_REPORT=" + $hashCsv)
Log ("SIGNATURE_REPORT=" + $signatureCsv)

$mpCandidates = @(
    (Join-Path $env:ProgramData 'Microsoft\Windows Defender\Platform'),
    'C:\Program Files\Windows Defender',
    'C:\Program Files\Windows Security'
)
$mpCmd = $null
foreach ($candidate in $mpCandidates) {
    if (Test-Path -LiteralPath $candidate) {
        $found = Get-ChildItem -LiteralPath $candidate -Recurse -File -Filter 'MpCmdRun.exe' -ErrorAction SilentlyContinue |
            Sort-Object FullName -Descending |
            Select-Object -First 1
        if ($found) {
            $mpCmd = $found.FullName
            break
        }
    }
}

$defenderResult = 'BLOCKED'
$defenderExit = -1
$defenderLog = Join-Path $evidence 'Windows-Defender.log'

if (-not $mpCmd) {
    Log "WINDOWS_DEFENDER=BLOCKED | MpCmdRun.exe not found"
} else {
    Log ("WINDOWS_DEFENDER_TOOL=" + $mpCmd)
    try {
        $defenderOutput = @(& $mpCmd -Scan -ScanType 3 -File $extract -DisableRemediation 2>&1)
        $defenderExit = $LASTEXITCODE
        $defenderOutput | Out-File -LiteralPath $defenderLog -Encoding utf8
        $defenderOutput | ForEach-Object { Log ("DEFENDER=" + $_.ToString()) }
        if ($defenderExit -eq 0) {
            $defenderResult = 'PASS'
        } else {
            $defenderResult = 'FAIL'
        }
    } catch {
        Log ("WINDOWS_DEFENDER=FAIL | " + $_.Exception.Message)
        $defenderResult = 'FAIL'
    }
}

Log ("WINDOWS_DEFENDER_RESULT=" + $defenderResult + " | exit=" + $defenderExit)
Log ("DEFENDER_LOG=" + $defenderLog)

$unsigned = @($signatureRows | Where-Object { $_.Status -ne 'Valid' })
Log ("AUTHENTICODE_NON_VALID=" + $unsigned.Count)
Log "SIGNING_POLICY=UNSIGNED_PUBLIC"

$result = $(if ($defenderResult -eq 'PASS') { 'PASS' } elseif ($defenderResult -eq 'FAIL') { 'FAIL' } else { 'BLOCKED' })
Log ("RESULT=" + $result)
Log "NOTE=Windows Defender scan is supporting evidence; formal Marketplace security review may still require additional scanning."
Log "COMMIT=NONE"
Log "PUSH=NONE"
Log "TAG=NONE"
Log "RELEASE=NONE"
Log "INSTALLER=NONE"
Log "DEPLOY=NONE"
Log "MARKETPLACE_PUBLICATION=NONE"
Log "NEXT=Review scan report, then run real AppBundle installer smoke test"

$reportPath = Join-Path $evidence 'Scan-Report.txt'
[System.IO.File]::WriteAllText($reportPath, ($report -join [Environment]::NewLine), (New-Object System.Text.UTF8Encoding($false)))
if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) {
    Set-Clipboard -Value ($report -join [Environment]::NewLine)
    Log "CLIPBOARD=PASS"
} else {
    Log "CLIPBOARD=UNAVAILABLE"
}
Write-Output ("REPORT=" + $reportPath)

if ($result -ne 'PASS') {
    exit 1
}
