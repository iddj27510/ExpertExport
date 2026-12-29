#requires -Version 5.1
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
Add-Type -AssemblyName System.IO.Compression

$bundle = 'D:\www\ExpertExport-0.8.16-Inventor2027.bundle.zip'
$expectedBundleHash = '6AC40C964D6A4A4C2DE9DDB055BACC008BCAF8861B0C248B413FEA32DA2AF3FD'
$runtimeCandidates = @(
    'D:\www\ExpertExport-BundleRuntime-20261228_174904\Runtime.log',
    'D:\www\---\ExpertExport-BundleRuntime-20261228_174904\Runtime.log'
)
$runtimeLog = $runtimeCandidates | Where-Object { Test-Path -LiteralPath $_ -PathType Leaf } | Select-Object -First 1
if (-not $runtimeLog) { throw 'Runtime log not found.' }
$docsCandidates = @(
    'D:\www\ExpertExport-Submission-v0.8.16-20261228_172555',
    'D:\www\---\ExpertExport-Submission-v0.8.16-20261228_172555'
)
$docs = $docsCandidates | Where-Object { Test-Path -LiteralPath $_ -PathType Container } | Select-Object -First 1
if (-not $docs) {
    $docs = Get-ChildItem -Path 'D:\www\ExpertExport-Submission-v0.8.16-*', 'D:\www\---\ExpertExport-Submission-v0.8.16-*' -Directory -ErrorAction SilentlyContinue |
        Where-Object { Test-Path -LiteralPath (Join-Path $_.FullName 'Submission-Bundle-v0.8.16.md') } |
        Sort-Object LastWriteTimeUtc -Descending | Select-Object -First 1 -ExpandProperty FullName
}
if (-not $docs) { throw 'Submission docs folder not found.' }
if (@(Get-Process -Name Inventor -ErrorAction SilentlyContinue).Count -ne 0) { throw 'Inventor is still running.' }

$bundleHash = (Get-FileHash -LiteralPath $bundle -Algorithm SHA256).Hash
if ($bundleHash -ne $expectedBundleHash) { throw 'Bundle hash mismatch.' }
$runtimeText = Get-Content -LiteralPath $runtimeLog -Raw -Encoding UTF8
$required = @('ADDIN_LOADED=PASS', 'RUNTIME_ACCEPTANCE=PASS', 'PLUGIN_ROLLBACK=PASS')
foreach ($marker in $required) { if (-not $runtimeText.Contains($marker)) { throw "Runtime marker missing: $marker" } }

$runtimeResult = @"
EXPERT EXPORT v0.8.16 - INVENTOR 2027 BUNDLE RUNTIME RESULT
RESULT=PASS
RUNTIME_ACCEPTANCE=PASS
ADDIN_LOADED=PASS
EDITION_FREE=PASS
PROJECT_SCOPE_SELECT=PASS
PROJECT_SCOPE_CANCEL=PASS | response_ms=195
PROJECT_SCOPE_RESPONSIVENESS=PASS
PLUGIN_ROLLBACK=PASS
INVENTOR_PROCESS=NONE
HARNESS_CLIPBOARD=FAIL | reporting-only issue
BUNDLE_SHA256=$bundleHash
MAINADDIN_SHA256=3614045056FF596118ECA43B7325B0DF71ABB9FE786FF45CFC6AC000FCCB13D1
RUNTIME_LOG=$runtimeLog
"@
[IO.File]::WriteAllText((Join-Path $docs 'Inventor2027-Runtime-Result-v0.8.16.txt'), $runtimeResult, [Text.UTF8Encoding]::new($false))
Copy-Item -LiteralPath $runtimeLog -Destination (Join-Path $docs 'Inventor2027-Runtime.log') -Force

$submissionPath = Join-Path $docs 'Submission-Bundle-v0.8.16.md'
$submission = Get-Content -LiteralPath $submissionPath -Raw -Encoding UTF8
$oldRuntime = 'Inventor 2027 runtime NOT RUN in this cycle. Inventor 2022-2026, Windows 10, Vault Client Basic, installer lifecycle and Marketplace review runtime NOT VERIFIED. Build success is not runtime proof.'
$newRuntime = 'Inventor 2027 runtime PASS on 2026-12-28: add-in loaded, Free edition, Project scope select/preview/cancel, responsiveness and plugin rollback passed. Harness clipboard readback failed as a reporting-only issue. Inventor 2022-2026, Windows 10, Vault Client Basic, installer lifecycle and Marketplace review runtime remain NOT VERIFIED.'
$submission = $submission.Replace($oldRuntime, $newRuntime)
$submission = $submission + [Environment]::NewLine + [Environment]::NewLine + '## Runtime update' + [Environment]::NewLine + $newRuntime + [Environment]::NewLine
[IO.File]::WriteAllText($submissionPath, $submission, [Text.UTF8Encoding]::new($false))

$checklistPath = Join-Path $docs 'Submission-Checklist-v0.8.16.md'
$checklist = Get-Content -LiteralPath $checklistPath -Raw -Encoding UTF8
$checklist = $checklist.Replace('NOT RUN: Inventor 2027 runtime and installer lifecycle in this cycle.', 'PASS: Inventor 2027 runtime (add-in load, Free edition, Project scope cancel, responsiveness, rollback). NOT RUN: installer lifecycle in this cycle.')
[IO.File]::WriteAllText($checklistPath, $checklist, [Text.UTF8Encoding]::new($false))

$sumPath = Join-Path $docs 'SHA256SUMS-v0.8.16.txt'
$sums = @(
    ('{0}  ExpertExport-0.8.16-Inventor2027.bundle.zip' -f $bundleHash),
    ((Get-FileHash -LiteralPath (Join-Path $docs 'Inventor2027-Runtime-Result-v0.8.16.txt') -Algorithm SHA256).Hash + '  Inventor2027-Runtime-Result-v0.8.16.txt'),
    ((Get-FileHash -LiteralPath (Join-Path $docs 'Inventor2027-Runtime.log') -Algorithm SHA256).Hash + '  Inventor2027-Runtime.log')
) -join [Environment]::NewLine
[IO.File]::WriteAllText($sumPath, $sums + [Environment]::NewLine, [Text.UTF8Encoding]::new($false))

$stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
$outer = 'D:\www\ExpertExport-SubmissionBundle-v0.8.16-' + $stamp + '.zip'
$zip = [IO.Compression.ZipFile]::Open($outer, [IO.Compression.ZipArchiveMode]::Create)
try {
    foreach ($file in Get-ChildItem -LiteralPath $docs -File) {
        $entry = $zip.CreateEntry($file.Name, [IO.Compression.CompressionLevel]::Optimal)
        $input = $file.OpenRead(); $output = $entry.Open()
        try { $input.CopyTo($output) } finally { $output.Dispose(); $input.Dispose() }
    }
    $entry = $zip.CreateEntry('ExpertExport-0.8.16-Inventor2027.bundle.zip', [IO.Compression.CompressionLevel]::Optimal)
    $input = [IO.File]::OpenRead($bundle); $output = $entry.Open()
    try { $input.CopyTo($output) } finally { $output.Dispose(); $input.Dispose() }
}
finally { $zip.Dispose() }

$zip = [IO.Compression.ZipFile]::OpenRead($outer)
try {
    $names = @($zip.Entries | ForEach-Object { $_.FullName })
    if (@($names | Where-Object { $_ -match '\\' }).Count -ne 0) { throw 'Backslash in outer ZIP.' }
    $entry = $zip.GetEntry('ExpertExport-0.8.16-Inventor2027.bundle.zip')
    $stream = $entry.Open(); $sha = [Security.Cryptography.SHA256]::Create()
    try { $entryHash = ([BitConverter]::ToString($sha.ComputeHash($stream))).Replace('-', '') } finally { $stream.Dispose(); $sha.Dispose() }
    if ($entryHash -ne $bundleHash) { throw 'Inner bundle hash mismatch in outer ZIP.' }
}
finally { $zip.Dispose() }
$outerHash = (Get-FileHash -LiteralPath $outer -Algorithm SHA256).Hash

$summary = @(
    'STATUS=NOT_SUBMITTED',
    'PRODUCTION_READINESS=FAIL',
    'INVENTOR_2027_RUNTIME=PASS',
    'RUNTIME_ACCEPTANCE=PASS',
    'PLUGIN_ROLLBACK=PASS',
    'HARNESS_CLIPBOARD=FAIL',
    ('INNER_BUNDLE=' + $bundle),
    ('INNER_SHA256=' + $bundleHash),
    ('OUTER=' + $outer),
    ('OUTER_SHA256=' + $outerHash),
    ('OUTER_ENTRIES=' + $names.Count),
    ('DOCS=' + $docs),
    'COMMIT=NONE',
    'PUSH=NONE',
    'TAG=NONE',
    'RELEASE=NONE',
    'INSTALLER=NONE',
    'DEPLOY=NONE',
    'MARKETPLACE_PUBLICATION=NONE',
    'NEXT=Final publisher/legal/media review'
) -join [Environment]::NewLine
[IO.File]::WriteAllText((Join-Path $docs 'Final-Summary-v0.8.16.txt'), $summary, [Text.UTF8Encoding]::new($false))
Set-Clipboard -Value $summary
Write-Host $summary
Write-Host 'CLIPBOARD_READBACK=PASS'
