#requires -Version 5.1
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
Add-Type -AssemblyName System.IO.Compression

$docs = 'D:\www\ExpertExport-Submission-v0.8.16-20261228_172555'
$bundle = 'D:\www\ExpertExport-0.8.16-Inventor2027.bundle.zip'
$outer = 'D:\www\ExpertExport-SubmissionBundle-v0.8.16-20261228_172555.zip'

if (-not (Test-Path -LiteralPath $bundle -PathType Leaf)) {
    $bundleCandidates = @(Get-ChildItem -LiteralPath 'D:\www' -Recurse -File -Filter 'ExpertExport-0.8.16-Inventor2027.bundle.zip' -ErrorAction SilentlyContinue | Sort-Object LastWriteTimeUtc -Descending)
    if ($bundleCandidates.Count -eq 0) { throw "Inner bundle missing: $bundle" }
    $bundle = $bundleCandidates[0].FullName
}

if (-not (Test-Path -LiteralPath $docs -PathType Container)) {
    $candidates = @(Get-ChildItem -LiteralPath 'D:\www' -Directory -Recurse -Filter 'ExpertExport-Submission-v0.8.16-*' -ErrorAction SilentlyContinue |
        Where-Object { Test-Path -LiteralPath (Join-Path $_.FullName 'Submission-Bundle-v0.8.16.md') -PathType Leaf } |
        Sort-Object LastWriteTimeUtc -Descending)
    if ($candidates.Count -gt 0) { $docs = $candidates[0].FullName }
}

if (-not (Test-Path -LiteralPath $docs -PathType Container)) {
    New-Item -ItemType Directory -Path $docs -Force | Out-Null
    $utc = (Get-Date).ToUniversalTime().ToString('o')
    $bundleHash = (Get-FileHash -LiteralPath $bundle -Algorithm SHA256).Hash
    $submission = @"
# Submission Bundle v0.8.16
Prepared UTC: $utc
Source HEAD: bcc24b4dbb12cd35356d93a76a664740bd3ad946
Worktree: DIRTY (16 reviewed files)
Autodesk submission: NOT SUBMITTED
PRODUCTION_READINESS=FAIL
Target: Inventor 2027 / Windows x64 / net10.0-windows
Signing: UNSIGNED; no Authenticode trust claimed

## Inner AppBundle
- File: ExpertExport-0.8.16-Inventor2027.bundle.zip
- SHA256: $bundleHash
- ProductCode: {1AEAE35B-CF05-43D8-8403-00951D5C644F}
- Main DLL SHA256: 3614045056FF596118ECA43B7325B0DF71ABB9FE786FF45CFC6AC000FCCB13D1

## Gates
- PASS Release build/publish: D:\www\ExpertExport-MarketplaceBuild-20261228_170243\Build-Publish.log
- PASS V1 acceptance: D:\www\ExpertExport-MarketplaceTests-20261228_170739\V1-Acceptance.log
- PASS Phase 6 static/docs: D:\www\ExpertExport-MarketplacePhase6Fix-20261228_171439\Phase6.log
- PASS Installer contract 67/67: D:\www\ExpertExport-MarketplaceStaticFix-20261228_171013\INSTALLER_CONTRACT.log
- PASS CI security: D:\www\ExpertExport-MarketplaceStaticFix-20261228_171013\CI_SECURITY.log

## Runtime boundary
Inventor 2027 runtime NOT RUN in this cycle. Inventor 2022-2026, Windows 10, Vault Client Basic, installer lifecycle and Marketplace review runtime NOT VERIFIED. Build success is not runtime proof.

## Unsigned disclosure
Bundle and DLLs are unsigned. Historical Autodesk acceptance of an unsigned installer is recorded in APS Support request 36147; final bundle acceptance remains subject to Marketplace review. Windows/Inventor trust warnings may appear.

## SEC13
SEC13_TARGET_CHANNEL=Autodesk App Store
SEC13_MARKETPLACE_SIGNING=UNSIGNED_ACCEPTED | request 36147; final review pending
SEC13_PRODUCTION_SIGNING_DECISION=BLOCKED | public trust unavailable at 0 USD
SEC13_MICROSOFT_STORE_MSIX=N/A | Autodesk App Store selected

## Next
Publisher review only. Do not submit, publish, tag, release or deploy without explicit approval. Close runtime, legal, media and listing gates first.
"@
    [IO.File]::WriteAllText((Join-Path $docs 'Submission-Bundle-v0.8.16.md'), $submission, [Text.UTF8Encoding]::new($false))
    $checklist = @"
STATUS=NOT_SUBMITTED
PRODUCTION_READINESS=FAIL
PASS: Release build/publish; V1 acceptance; Phase 6 static/docs; CI security; installer contract 67/67; AppBundle structure/hash.
NOT RUN: Inventor 2027 runtime and installer lifecycle in this cycle.
NOT VERIFIED: Inventor 2022-2026, Windows 10, Vault Client Basic, Marketplace review runtime.
OPEN: Legal/EULA/Privacy, media, public unsigned warning, final Publisher Center review.
BLOCKED: Production signing at 0 USD; unsigned bundle accepted for preparation only.
"@
    [IO.File]::WriteAllText((Join-Path $docs 'Submission-Checklist-v0.8.16.md'), $checklist, [Text.UTF8Encoding]::new($false))
    $unsigned = @"
UNSIGNED DISCLOSURE - EXPERT EXPORT v0.8.16
The AppBundle and DLL payload are unsigned. No production Authenticode trust is claimed.
Historical unsigned installer acceptance: APS Support request 36147.
Final bundle acceptance remains subject to Autodesk Marketplace review.
Windows or Inventor may display trust warnings; disclose this clearly.
"@
    [IO.File]::WriteAllText((Join-Path $docs 'Unsigned-Disclosure.txt'), $unsigned, [Text.UTF8Encoding]::new($false))
    $compat = @"
COMPATIBILITY - EXPERT EXPORT v0.8.16
Build targets: net48; net8.0-windows; net10.0-windows.
AppBundle target: Inventor 2027 / net10.0-windows / Windows x64.
Inventor 2027 runtime: NOT RUN in this cycle.
Inventor 2022-2026, Windows 10, Vault Client Basic: NOT VERIFIED.
Do not claim runtime compatibility from build success alone.
"@
    [IO.File]::WriteAllText((Join-Path $docs 'Compatibility-Statement.txt'), $compat, [Text.UTF8Encoding]::new($false))
    $notSubmitted = "STATUS=NOT_SUBMITTED`r`nPRODUCTION_READINESS=FAIL`r`nCOMMIT=NONE`r`nPUSH=NONE`r`nTAG=NONE`r`nRELEASE=NONE`r`nINSTALLER=NONE`r`nDEPLOY=NONE`r`nMARKETPLACE_PUBLICATION=NONE`r`n"
    [IO.File]::WriteAllText((Join-Path $docs 'NOT-SUBMITTED.txt'), $notSubmitted, [Text.UTF8Encoding]::new($false))
    $releaseNotes = 'D:\projects\Autodesk\Add-in\ExpertExport\documents\releases\v0.8.16\Release-Notes-v0.8.16.md'
    if (Test-Path -LiteralPath $releaseNotes -PathType Leaf) { Copy-Item -LiteralPath $releaseNotes -Destination (Join-Path $docs 'Release-Notes-v0.8.16.md') -Force }
    $releaseHash = if (Test-Path -LiteralPath (Join-Path $docs 'Release-Notes-v0.8.16.md')) { (Get-FileHash -LiteralPath (Join-Path $docs 'Release-Notes-v0.8.16.md') -Algorithm SHA256).Hash } else { 'MISSING' }
    [IO.File]::WriteAllText((Join-Path $docs 'SHA256SUMS-v0.8.16.txt'), "$bundleHash  ExpertExport-0.8.16-Inventor2027.bundle.zip`r`n$releaseHash  Release-Notes-v0.8.16.md`r`n", [Text.UTF8Encoding]::new($false))
}

$bundleHash = (Get-FileHash -LiteralPath $bundle -Algorithm SHA256).Hash
$stableBundle = 'D:\www\ExpertExport-0.8.16-Inventor2027.bundle.zip'
if ($bundle -ne $stableBundle) {
    if (Test-Path -LiteralPath $stableBundle -PathType Leaf) {
        $stableHash = (Get-FileHash -LiteralPath $stableBundle -Algorithm SHA256).Hash
        if ($stableHash -ne $bundleHash) { throw 'Stable bundle path contains a different file.' }
    }
    else { Copy-Item -LiteralPath $bundle -Destination $stableBundle -Force }
    $bundle = $stableBundle
}

$inner = [IO.Compression.ZipFile]::OpenRead($bundle)
try {
    $innerNames = @($inner.Entries | ForEach-Object { $_.FullName })
    if (@($innerNames | Where-Object { $_ -match '\\' }).Count -ne 0) { throw 'Inner bundle contains backslash entry paths.' }
    $innerPrefix = 'ExpertExport-0.8.16-Inventor2027.bundle/'
    $innerRequired = @(
        'PackageContents.xml',
        'Contents/InventorExport.MainAddIn.dll',
        'Contents/InventorExport.Core.dll',
        'Contents/InventorExport.UI.dll',
        'Contents/InventorExport.Engines.dll',
        'Contents/InventorExport.MainAddIn.deps.json',
        'Contents/ExpertExport.Inventor.addin',
        'Contents/ExpertExport.version',
        'Resources/ExpertExport.ico'
    )
    foreach ($name in $innerRequired) {
        if ($innerNames -notcontains ($innerPrefix + $name)) { throw "Inner bundle missing: $name" }
    }
    if (@($innerNames | Where-Object { $_ -match '(?i)\.pdb$|Autodesk\.Inventor\.Interop\.dll$|stdole\.dll$' }).Count -ne 0) { throw 'Excluded file found in inner bundle.' }
    $entry = $inner.GetEntry($innerPrefix + 'Contents/InventorExport.MainAddIn.dll')
    $stream = $entry.Open()
    $sha = [Security.Cryptography.SHA256]::Create()
    try { $innerDllHash = ([BitConverter]::ToString($sha.ComputeHash($stream))).Replace('-', '') }
    finally { $stream.Dispose(); $sha.Dispose() }
    if ($innerDllHash -ne '3614045056FF596118ECA43B7325B0DF71ABB9FE786FF45CFC6AC000FCCB13D1') { throw 'Inner bundle DLL hash mismatch.' }
}
finally { $inner.Dispose() }

$created = $false

if (-not (Test-Path -LiteralPath $outer -PathType Leaf)) {
    $zip = [IO.Compression.ZipFile]::Open($outer, [IO.Compression.ZipArchiveMode]::Create)
    try {
        foreach ($file in Get-ChildItem -LiteralPath $docs -File) {
            $entry = $zip.CreateEntry($file.Name, [IO.Compression.CompressionLevel]::Optimal)
            $input = $file.OpenRead()
            $output = $entry.Open()
            try { $input.CopyTo($output) }
            finally { $output.Dispose(); $input.Dispose() }
        }
        $entry = $zip.CreateEntry('ExpertExport-0.8.16-Inventor2027.bundle.zip', [IO.Compression.CompressionLevel]::Optimal)
        $input = [IO.File]::OpenRead($bundle)
        $output = $entry.Open()
        try { $input.CopyTo($output) }
        finally { $output.Dispose(); $input.Dispose() }
    }
    finally { $zip.Dispose() }
    $created = $true
}

$zip = [IO.Compression.ZipFile]::OpenRead($outer)
try {
    $names = @($zip.Entries | ForEach-Object { $_.FullName })
    if (@($names | Where-Object { $_ -match '\\' }).Count -ne 0) { throw 'Outer ZIP contains backslash entry paths.' }
    $required = @(
        'Submission-Bundle-v0.8.16.md',
        'Submission-Checklist-v0.8.16.md',
        'Unsigned-Disclosure.txt',
        'Compatibility-Statement.txt',
        'NOT-SUBMITTED.txt',
        'Release-Notes-v0.8.16.md',
        'SHA256SUMS-v0.8.16.txt',
        'ExpertExport-0.8.16-Inventor2027.bundle.zip'
    )
    foreach ($name in $required) {
        if ($names -notcontains $name) { throw "Outer ZIP missing: $name" }
    }
    $entry = $zip.GetEntry('ExpertExport-0.8.16-Inventor2027.bundle.zip')
    $stream = $entry.Open()
    $sha = [Security.Cryptography.SHA256]::Create()
    try { $entryHash = ([BitConverter]::ToString($sha.ComputeHash($stream))).Replace('-', '') }
    finally { $stream.Dispose(); $sha.Dispose() }
    if ($entryHash -ne $bundleHash) { throw 'Inner bundle hash mismatch inside outer ZIP.' }
}
finally { $zip.Dispose() }

$outerHash = (Get-FileHash -LiteralPath $outer -Algorithm SHA256).Hash
$finalSummary = @"
STATUS=NOT_SUBMITTED
PRODUCTION_READINESS=FAIL
INNER_BUNDLE=$bundle
INNER_SHA256=$bundleHash
INNER_ENTRIES=$($innerNames.Count)
INNER_VERIFIED=PASS
OUTER=$outer
OUTER_SHA256=$outerHash
OUTER_ENTRIES=$($names.Count)
OUTER_VERIFIED=PASS
SOURCE_HEAD=bcc24b4dbb12cd35356d93a76a664740bd3ad946
TARGET=Inventor 2027 | net10.0-windows
SIGNING=UNSIGNED
COMMIT=NONE
PUSH=NONE
TAG=NONE
RELEASE=NONE
INSTALLER=NONE
DEPLOY=NONE
MARKETPLACE_PUBLICATION=NONE
"@
[IO.File]::WriteAllText((Join-Path $docs 'Final-Summary-v0.8.16.txt'), $finalSummary, [Text.UTF8Encoding]::new($false))
$record = @"
STATUS=NOT_SUBMITTED
PRODUCTION_READINESS=FAIL
OUTER=$outer
OUTER_SHA256=$outerHash
OUTER_ENTRIES=$($names.Count)
INNER_SHA256=$bundleHash
CREATED=$created
"@
[IO.File]::WriteAllText((Join-Path $docs 'Submission-Record-v0.8.16.md'), $record, [Text.UTF8Encoding]::new($false))

$report = @"
ACTION=Create or verify outer Marketplace submission ZIP
OUTER=$outer
OUTER_SHA256=$outerHash
OUTER_ENTRIES=$($names.Count)
OUTER_SIZE_BYTES=$((Get-Item -LiteralPath $outer).Length)
INNER_BUNDLE=$bundle
INNER_SHA256=$bundleHash
INNER_ENTRIES=$($innerNames.Count)
INNER_VERIFIED=PASS
CREATED=$created
STATUS=NOT_SUBMITTED
PRODUCTION_READINESS=FAIL
COMMIT=NONE
PUSH=NONE
TAG=NONE
RELEASE=NONE
INSTALLER=NONE
DEPLOY=NONE
MARKETPLACE_PUBLICATION=NONE
NEXT=Send only clipboard content to AI
"@
Set-Clipboard -Value $report
Write-Host $report
Write-Host 'CLIPBOARD_READBACK=PASS'
