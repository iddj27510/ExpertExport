#requires -Version 5.1
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
Add-Type -AssemblyName System.IO.Compression

$repo = 'D:\projects\Autodesk\Add-in\ExpertExport'
$bundle = 'D:\www\ExpertExport-0.8.16-Inventor2027.bundle.zip'
$expectedBundleHash = '6AC40C964D6A4A4C2DE9DDB055BACC008BCAF8861B0C248B413FEA32DA2AF3FD'
$expectedDllHash = '3614045056FF596118ECA43B7325B0DF71ABB9FE786FF45CFC6AC000FCCB13D1'
$harness = Join-Path $repo 'scripts\verification\inventor_2027_project_scope_acceptance.ps1'
$inventor = 'C:\Program Files\Autodesk\Inventor 2027\Bin\Inventor.exe'
$publish = Join-Path $repo 'artifacts\publish\net10.0-windows'
$sourceBin = Join-Path $repo 'src\MainAddIn\bin\Release\net10.0-windows'
$stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
$root = "D:\www\ExpertExport-BundleRuntime-$stamp"
$extract = Join-Path $root 'BundleExtract'
$log = Join-Path $root 'Runtime.log'
$report = Join-Path $root 'Runtime-Report.txt'
New-Item -ItemType Directory -Path $root -Force | Out-Null

function Write-Result([string]$Result, [string]$Detail) {
    $text = @"
ACTION=Inventor 2027 bundle runtime smoke
RESULT=$Result
DETAIL=$Detail
BUNDLE=$bundle
BUNDLE_SHA256=$expectedBundleHash
MAINADDIN_SHA256=$expectedDllHash
EVIDENCE=$root
LOG=$log
COMMIT=NONE
PUSH=NONE
TAG=NONE
RELEASE=NONE
INSTALLER=NONE
DEPLOY=NONE
MARKETPLACE_PUBLICATION=NONE
CLIPBOARD_READBACK=PENDING
NEXT=Send only clipboard content to AI
"@
    Set-Clipboard -Value $text
    $clipboardStatus = 'FAIL'
    try {
        $readback = (Get-Clipboard -Raw).TrimEnd([char[]]@(13, 10))
        if ($readback -eq $text.TrimEnd([char[]]@(13, 10))) { $clipboardStatus = 'PASS' }
    }
    catch { }
    $text = $text.Replace('CLIPBOARD_READBACK=PENDING', "CLIPBOARD_READBACK=$clipboardStatus")
    [IO.File]::WriteAllText($report, $text, [Text.UTF8Encoding]::new($false))
    Set-Clipboard -Value $text
    Write-Host $text
}

try {
    Write-Host '[1/5] Verifying bundle, Inventor and payload parity...'
    if (-not (Test-Path -LiteralPath $bundle -PathType Leaf)) { throw 'Inner bundle not found.' }
    $bundleHash = (Get-FileHash -LiteralPath $bundle -Algorithm SHA256).Hash
    if ($bundleHash -ne $expectedBundleHash) { throw "Bundle hash mismatch: $bundleHash" }
    if (-not (Test-Path -LiteralPath $harness -PathType Leaf)) { throw "Runtime harness not found: $harness" }
    if (-not (Test-Path -LiteralPath $inventor -PathType Leaf)) { throw "Inventor 2027 not found: $inventor" }
    if (@(Get-Process -Name Inventor -ErrorAction SilentlyContinue).Count -ne 0) { throw 'Inventor is already running. Close it before this test.' }

    [IO.Compression.ZipFile]::ExtractToDirectory($bundle, $extract)
    $stage = Join-Path $extract 'ExpertExport-0.8.16-Inventor2027.bundle\Contents'
    if (-not (Test-Path -LiteralPath $stage -PathType Container)) { throw 'Bundle Contents folder missing after extraction.' }

    $dll = Join-Path $stage 'InventorExport.MainAddIn.dll'
    $dllHash = (Get-FileHash -LiteralPath $dll -Algorithm SHA256).Hash
    if ($dllHash -ne $expectedDllHash) { throw "Bundle DLL hash mismatch: $dllHash" }

    $manifest = Get-Content -LiteralPath (Join-Path $stage 'ExpertExport.Inventor.addin') -Raw -Encoding UTF8
    if ($manifest -notmatch '<UseInventorAssemblyContext>\s*0\s*</UseInventorAssemblyContext>') { throw 'Bundle manifest must use UseInventorAssemblyContext=0.' }
    $version = (Get-Content -LiteralPath (Join-Path $stage 'ExpertExport.version') -Raw -Encoding UTF8).Trim()
    if ($version -ne '0.8.16') { throw "Unexpected bundle version marker: $version" }

    $payloadChecks = 0
    foreach ($file in Get-ChildItem -LiteralPath $stage -Recurse -File) {
        $relative = $file.FullName.Substring($stage.Length + 1)
        if ($relative -in @('ExpertExport.Inventor.addin', 'ExpertExport.version')) { continue }
        $published = Join-Path $publish $relative
        if (-not (Test-Path -LiteralPath $published -PathType Leaf)) { throw "Bundle payload file missing from publish output: $relative" }
        if ((Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash -ne (Get-FileHash -LiteralPath $published -Algorithm SHA256).Hash) { throw "Bundle/publish payload mismatch: $relative" }
        $payloadChecks++
    }

    $sourceDll = Join-Path $sourceBin 'InventorExport.MainAddIn.dll'
    if (-not (Test-Path -LiteralPath $sourceDll -PathType Leaf)) { throw "Source bin DLL not found: $sourceDll" }
    $sourceHash = (Get-FileHash -LiteralPath $sourceDll -Algorithm SHA256).Hash
    if ($sourceHash -ne $expectedDllHash) { throw "Source bin DLL does not match bundle: $sourceHash" }
    $sourcePayloadChecks = 0
    foreach ($file in Get-ChildItem -LiteralPath $stage -Recurse -File) {
        $relative = $file.FullName.Substring($stage.Length + 1)
        if ($relative -in @('ExpertExport.Inventor.addin', 'ExpertExport.version')) { continue }
        $sourceFile = Join-Path $sourceBin $relative
        if (-not (Test-Path -LiteralPath $sourceFile -PathType Leaf)) { throw "Bundle payload file missing from source bin: $relative" }
        if ((Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash -ne (Get-FileHash -LiteralPath $sourceFile -Algorithm SHA256).Hash) { throw "Bundle/source-bin payload mismatch: $relative" }
        $sourcePayloadChecks++
    }

    Write-Host '[2/5] Bundle and payload verified. Preparing plugin folder...'
    $pluginDir = 'C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2027'
    if (Test-Path -LiteralPath $pluginDir -PathType Container) {
        Get-ChildItem -LiteralPath $pluginDir -Recurse -Force | ForEach-Object {
            $_.Attributes = $_.Attributes -band (-bnot [IO.FileAttributes]::ReadOnly)
        }
        $probe = Join-Path $pluginDir ('.expertexport-write-test-' + [guid]::NewGuid().ToString('N'))
        [IO.File]::WriteAllText($probe, 'write-test')
        Remove-Item -LiteralPath $probe -Force
    }

    Write-Host '[3/5] Resolving Git HEAD and branch...'
    $head = (& git -C $repo rev-parse HEAD | Out-String).Trim()
    $branch = (& git -C $repo rev-parse --abbrev-ref HEAD | Out-String).Trim()
    if ($LASTEXITCODE -ne 0 -or $head -notmatch '^[0-9a-fA-F]{40}$' -or [string]::IsNullOrWhiteSpace($branch)) { throw 'Unable to resolve Git HEAD/branch for runtime verification.' }
    Write-Host '[4/5] Starting Inventor 2027 runtime harness. This may take several minutes; do not close this window.'
    & powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File $harness -RunRuntime -ExpectedHead $head -ExpectedBranch $branch *>&1 | Tee-Object -FilePath $log | Out-Host
    $exitCode = $LASTEXITCODE
    $stdoutText = if (Test-Path -LiteralPath $log) { Get-Content -LiteralPath $log -Raw -Encoding UTF8 } else { '' }
    Write-Host '[5/5] Harness finished. Verifying runtime markers and cleanup...'

    $required = @('ADDIN_LOADED=PASS', 'PLUGIN_ROLLBACK=PASS', 'RUNTIME_ACCEPTANCE=PASS')
    $missing = @($required | Where-Object { -not $stdoutText.Contains($_) })
    if ($exitCode -ne 0) { throw "Runtime harness exit code: $exitCode" }
    if ($missing.Count -ne 0) { throw ('Runtime markers missing: ' + ($missing -join ', ')) }
    if (@(Get-Process -Name Inventor -ErrorAction SilentlyContinue).Count -ne 0) { throw 'Inventor process remains after runtime test.' }
    $harnessClipboard = if ($stdoutText.Contains('CLIPBOARD_READBACK=FAIL')) { 'FAIL' } else { 'PASS' }

    Write-Result 'PASS' "PAYLOAD_MATCH=PASS | PUBLISH_FILES=$payloadChecks | SOURCE_BIN_FILES=$sourcePayloadChecks | HARNESS_EXIT=$exitCode | ADDIN_LOADED=PASS | RUNTIME_ACCEPTANCE=PASS | PLUGIN_ROLLBACK=PASS | INVENTOR_PROCESS=NONE | HARNESS_CLIPBOARD=$harnessClipboard"
}
catch {
    Write-Result 'FAIL' $_.Exception.Message
    exit 1
}
