#requires -Version 7.0
[CmdletBinding()]
param(
    [string]$Repo = 'D:\projects\Autodesk\Add-in\ExpertExport',
    [string]$OutputRoot = 'D:\www',
    [string]$AssetsDirectory = 'artifacts/release',
    [switch]$AllowDirty,
    [switch]$AllowPendingTag
)

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
$failed = $false
$openGates = [System.Collections.Generic.List[string]]::new()
$evidenceDir = $null

function Add-Line([string]$Text) { $report.Add($Text); Write-Host $Text }
function Check([string]$Name, [bool]$Passed, [string]$Detail = '') {
    $status = if ($Passed) { 'PASS' } else { 'FAIL' }
    if (-not $Passed) { $script:failed = $true }
    $line = "$Name=$status"
    if ($Detail) { $line += " | $Detail" }
    Add-Line $line
}
function Read-Text([string]$Path) {
    if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) { return '' }
    return [IO.File]::ReadAllText($Path)
}

try {
    $repo = (Resolve-Path -LiteralPath $Repo).ProviderPath
    $stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
    $evidenceDir = Join-Path $OutputRoot "ExpertExport-ReleaseConsistency-$stamp"
    [IO.Directory]::CreateDirectory($evidenceDir) | Out-Null

    Add-Line 'EXPERT EXPORT - RELEASE CONSISTENCY VERIFIER'
    Add-Line ('TIMESTAMP_LOCAL=' + (Get-Date -Format 'yyyy-MM-ddTHH:mm:sszzz'))
    Add-Line ('REPOSITORY=' + $repo)

    . (Join-Path $repo 'installer/_version.ps1')
    $version = Assert-ExpertExportVersionConsistency -Root $repo
    $tag = 'v' + $version
    $releaseUrl = 'https://github.com/iddj27510/Expert-Export/releases/tag/' + $tag
    Check 'VERSION_CONSISTENCY' ($version -match '^\d+\.\d+\.\d+$') $version

    $head = ((& git -C $repo rev-parse HEAD 2>&1 | Out-String) | Out-String).Trim()
    Check 'GIT_HEAD_FORMAT' ($head -match '^[0-9a-f]{40}$') $head

    $status = @(& git -C $repo status --porcelain -uall 2>&1)
    if ($status.Count -gt 0 -and -not $AllowDirty) {
        Check 'WORKTREE_CLEAN' $false (($status -join '; '))
    }
    else {
        Check 'WORKTREE_STATE' $true $(if ($status.Count -eq 0) { 'CLEAN' } else { 'DIRTY_ALLOWED' })
    }

    $tagCommit = ((& git -C $repo rev-parse --verify "$tag^{}" 2>&1 | Out-String) | Out-String).Trim()
    $tagPresent = $tagCommit -match '^[0-9a-f]{40}$'
    if ($tagPresent) { Check 'TAG_PRESENT' $true $tag }
    elseif ($AllowPendingTag) { Add-Line ("TAG_PRESENT=PENDING | $tag will be created after pre-release gates pass.") }
    else { Check 'TAG_PRESENT' $false $tag }
    if ($tagPresent) {
        & git -C $repo merge-base --is-ancestor $tagCommit $head 2>$null
        $ancestorExit = $LASTEXITCODE
        Check 'TAG_IS_ANCESTOR_OF_HEAD' ($ancestorExit -eq 0) "tagCommit=$tagCommit head=$head"
    }

    $currentPath = Join-Path $repo 'documents/CURRENT.md'
    $current = Read-Text $currentPath
    foreach ($needle in @($version, $tag, $releaseUrl, "ExpertExport-Release-$version.zip", "ExpertExport-Setup-$version.exe", "ExpertExport-Setup-$version.msi", 'Security-Audit')) {
        Check ('CURRENT_CONTAINS_' + ($needle -replace '[^A-Za-z0-9]+', '_')) $current.Contains($needle) $needle
    }
    $documentedHeads = @([regex]::Matches($current, '(?im)(?:Current source HEAD|Current head|Head)\s*[:=]\s*`?([0-9a-fA-F]{40})') | ForEach-Object { $_.Groups[1].Value })
    if ($documentedHeads.Count -eq 0) { $documentedHeads = @([regex]::Matches($current, '\b[0-9a-fA-F]{40}\b') | ForEach-Object { $_.Value }) }
    $headAncestryOk = $false
    foreach ($documentedHead in ($documentedHeads | Select-Object -Unique)) {
        $valid = & git -C $repo cat-file -e ($documentedHead + '^{commit}') 2>$null; $validExit = $LASTEXITCODE
        $isAncestor = & git -C $repo merge-base --is-ancestor $documentedHead $head 2>$null; $ancestorExit = $LASTEXITCODE
        if ($validExit -eq 0 -and $ancestorExit -eq 0) { $headAncestryOk = $true }
    }
    Check 'CURRENT_DOCUMENTS_HEAD' $headAncestryOk "head=$head documented=$($documentedHeads -join ',')"
    if ($tagPresent) { Check 'CURRENT_DOCUMENTS_RELEASE_COMMIT' $current.Contains($tagCommit) $tagCommit }

    $index = Read-Text (Join-Path $repo 'documents/INDEX.md')
    Check 'INDEX_CONTAINS_RELEASE_URL' $index.Contains($releaseUrl) $releaseUrl
    Check 'INDEX_LINKS_SECURITY_AUDIT' $index.Contains("releases/v$version/Security-Audit-20261224.md") "releases/v$version/Security-Audit-20261224.md"

    $releaseInfoPath = Join-Path $repo 'documents/Release-Info.txt'
    $releaseInfo = Read-Text $releaseInfoPath

    $assetsRoot = Join-Path $repo $AssetsDirectory
    $requiredAssets = @(
        "ExpertExport-Release-$version.zip",
        "ExpertExport-Setup-$version.exe",
        "ExpertExport-Setup-$version.msi",
        'SHA256SUMS.txt'
    )
    foreach ($name in $requiredAssets) {
        Check ('ASSET_' + $name) (Test-Path -LiteralPath (Join-Path $assetsRoot $name) -PathType Leaf) (Join-Path $assetsRoot $name)
    }

    foreach ($name in @("ExpertExport-Release-$version.zip", "ExpertExport-Setup-$version.exe", "ExpertExport-Setup-$version.msi")) {
        $path = Join-Path $assetsRoot $name
        if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { continue }
        $actual = (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash.ToUpperInvariant()
        $documented = $releaseInfo -match [regex]::Escape($actual)
        Check ('SHA256_' + $name) $documented "actual=$actual documented_in_Release-Info=$documented"
    }

    $sumsPath = Join-Path $assetsRoot 'SHA256SUMS.txt'
    if (Test-Path -LiteralPath $sumsPath -PathType Leaf) {
        foreach ($line in Get-Content -LiteralPath $sumsPath) {
            if ($line -notmatch '^([0-9A-Fa-f]{64})\s+\*?(.+)$') { continue }
            $expected = $Matches[1].ToUpperInvariant()
            $name = $Matches[2].Trim()
            $path = Join-Path $assetsRoot $name
            if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { continue }
            $actual = (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash.ToUpperInvariant()
            Check ('SHA256SUMS_' + $name) ($actual -eq $expected) "expected=$expected actual=$actual"
        }
    }

    $signingDoc = Read-Text (Join-Path $repo 'documents/operations/Code-Signing.txt')
    Check 'SIGNING_DOC_DEVELOPMENT_SELF_SIGNED' ($signingDoc -match '(?i)development self-signed') 'documents/operations/Code-Signing.txt'
    Check 'SIGNING_DOC_PRODUCTION_GATE_OPEN' ($signingDoc -match '(?i)production signing' -and $signingDoc -match '(?i)OPEN|NOT COMPLETE|NOT CONFIGURED') 'production signing remains open'

    $exePath = Join-Path $assetsRoot "ExpertExport-Setup-$version.exe"
    $msiPath = Join-Path $assetsRoot "ExpertExport-Setup-$version.msi"
    $signatures = @()
    foreach ($path in @($exePath, $msiPath)) {
        if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { continue }
        $signature = Get-AuthenticodeSignature -LiteralPath $path
        $signatures += [pscustomobject]@{
            Path = $path
            Status = [string]$signature.Status
            Subject = [string]$signature.SignerCertificate.Subject
            Thumbprint = [string]$signature.SignerCertificate.Thumbprint
        }
        Add-Line ("SIGNATURE=" + (Split-Path -Leaf $path) + " | STATUS=" + $signature.Status + " | SUBJECT=" + $signature.SignerCertificate.Subject)
    }
    $developmentSigned = $signatures.Count -eq 2 -and @($signatures | Where-Object {
        $_.Status -in @('NotTrusted', 'UnknownError') -or $_.Subject -match '(?i)Development \(Self-Signed\)'
    }).Count -eq 2
    if ($developmentSigned) {
        Add-Line 'SIGNING_STATE=DEVELOPMENT_SELF_SIGNED'
        Check 'SIGNING_STATE_MATCHES_DOC' ($signingDoc -match '(?i)development self-signed') 'DEVELOPMENT_SELF_SIGNED'
        Add-Line 'PRODUCTION_SIGNING=OPEN'
        $openGates.Add('PRODUCTION_SIGNING')
    }
    elseif ($signatures.Count -eq 2) {
        Add-Line 'SIGNING_STATE=TRUSTED_OR_PRODUCTION'
        Check 'SIGNING_STATE_MATCHES_DOC' ($signingDoc -notmatch '(?i)development self-signed') 'TRUSTED_OR_PRODUCTION'
        Add-Line 'PRODUCTION_SIGNING=REVIEW_REQUIRED'
    }
    else {
        Check 'SIGNING_ARTIFACTS_AVAILABLE' $false 'EXE/MSI signatures were not both inspected.'
    }

    $securityDoc = Read-Text (Join-Path $repo "documents/releases/v$version/Security-Audit-20261224.md")
    Check 'SECURITY_AUDIT_PASS_LOCAL' $securityDoc.Contains('PASS_LOCAL') "documents/releases/v$version/Security-Audit-20261224.md"
    $virusTotalOpen = $securityDoc -match '(?i)VirusTotal' -and $securityDoc -match '(?i)OPEN'
    Check 'VIRUSTOTAL_GATE_OPEN' $virusTotalOpen 'VirusTotal remains open without valid API evidence.'
    if ($virusTotalOpen) { $openGates.Add('VIRUSTOTAL') }

    $smartScreenOpen = $securityDoc -match '(?i)SmartScreen' -and $securityDoc -match '(?i)OPEN'
    Check 'SMARTSCREEN_GATE_OPEN' $smartScreenOpen 'SmartScreen remains open without clean-Windows evidence.'
    if ($smartScreenOpen) { $openGates.Add('SMARTSCREEN') }

    if (-not $securityDoc.Contains('PASS_LOCAL')) { $openGates.Add('SECURITY_AUDIT') }

    $inventorMatrixState = $current -match '(?i)Inventor 2022-2026 runtime \| \*\*SUPPORTED_TARGET_RUNTIME_NOT_RUN\*\*'
    Check 'INVENTOR_2022_2026_RUNTIME_STATE' $inventorMatrixState 'SUPPORTED_TARGET_RUNTIME_NOT_RUN'
    if ($inventorMatrixState) { $openGates.Add('INVENTOR_2022_2026_RUNTIME_NOT_RUN') }

    Check 'WINDOWS_10_OUT_OF_TARGET' ($current -match '(?i)Windows 10 runtime \| \*\*OUT_OF_TARGET\*\*') 'OUT_OF_TARGET'

    $apprenticeBoundaryOk = ($current -match '(?i)Apprentice V1 boundary[^\r\n]*PASS') -and ($current -match '(?i)Apprentice COM remains disabled')
    Check 'APPRENTICE_V1_DISABLED_BOUNDARY' $apprenticeBoundaryOk 'PASS / Apprentice COM disabled'

    Check 'VAULT_CLIENT_BASIC_BOUNDARY' ($current -match '(?i)Vault Client Basic[^\r\n]*SUPPORTED_DETECTION_TARGET') 'SUPPORTED_DETECTION_TARGET'

    if ($openGates.Count -gt 0) {
        $uniqueOpenGates = @($openGates | Select-Object -Unique)
        Add-Line ('OPEN_GATES=' + ($uniqueOpenGates -join ','))
        Check 'RELEASE_OPEN_GATES' $false ('open=' + ($uniqueOpenGates -join ','))
    }
    else {
        Add-Line 'OPEN_GATES=NONE'
        Check 'RELEASE_OPEN_GATES' $true 'none'
    }

    $result = if ($failed) { 'FAIL' } else { 'PASS' }
    Add-Line ('RESULT=' + $result)
}
catch {
    $script:failed = $true
    Add-Line ('ERROR=' + $_.Exception.ToString())
    Add-Line 'RESULT=FAIL'
}
finally {
    if ($evidenceDir) {
        $summary = [ordered]@{
            timestampUtc = (Get-Date).ToUniversalTime().ToString('o')
            repository = $Repo
            result = $(if ($script:failed) { 'FAIL' } else { 'PASS' })
            evidenceDirectory = $evidenceDir
        }
        [IO.File]::WriteAllText((Join-Path $evidenceDir 'Summary.json'), ($summary | ConvertTo-Json -Depth 4), [Text.UTF8Encoding]::new($false))
        $reportPath = Join-Path $evidenceDir 'Release-Consistency-Report.txt'
        Add-Line ('REPORT=' + $reportPath)
        Add-Line ('UTC=' + (Get-Date).ToUniversalTime().ToString('o'))
        [IO.File]::WriteAllText($reportPath, ($report -join [Environment]::NewLine), [Text.UTF8Encoding]::new($false))
    }
    Write-Host ($report -join [Environment]::NewLine)
    try { Set-Clipboard -Value ($report -join [Environment]::NewLine); Write-Host 'CLIPBOARD=PASS' }
    catch { Write-Host 'CLIPBOARD=UNAVAILABLE' }
}

if ($script:failed) { throw 'Release consistency verification failed.' }
