[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][string]$Version,
    [string]$Root = (Get-Location).Path,
    [string]$OutputDirectory = 'artifacts/release'
)

function Test-IsTestArtifactPath([string]$Path) {
    $normalized = $Path.Replace('\', '/')
    return $normalized -match '(^|/)(tests?|testresults)(/|$)' -or
           $normalized -match '\.tests\.(dll|exe|pdb|json)$' -or
           $normalized -match '(^|/)(xunit|coverlet|microsoft\.net\.test\.sdk|testhost)[^/]*\.dll$'
}

$ErrorActionPreference = 'Stop'
$moved = $false
$stage = $null
try {
if ($Version -notmatch '^\d+\.\d+\.\d+$') { throw "Invalid version: $Version" }
if (-not $PSBoundParameters.ContainsKey('OutputDirectory') -or [string]::IsNullOrWhiteSpace($OutputDirectory)) {
    throw 'An explicit OutputDirectory is required. Refusing to guess or recursively delete a release path.'
}

$root = [System.IO.Path]::GetFullPath((Resolve-Path -LiteralPath $Root).ProviderPath).TrimEnd('\')
Set-Location $root
$requestedOutput = [System.IO.Path]::GetFullPath((Join-Path $root $OutputDirectory))
$rootPrefix = $root + '\'
if ($requestedOutput -eq $root -or
    $requestedOutput -eq (Get-Location).Path -or
    $requestedOutput -eq [System.IO.Path]::GetPathRoot($requestedOutput) -or
    -not $requestedOutput.StartsWith($rootPrefix, [System.StringComparison]::OrdinalIgnoreCase)) {
    throw "Unsafe release output path: $requestedOutput. Choose a dedicated path below the repository root."
}
if (Test-Path -LiteralPath $requestedOutput) {
    throw "Release output already exists: $requestedOutput. Choose a new explicit path; existing release data is never deleted."
}
$finalOutput = $requestedOutput
$output = Join-Path $root ('artifacts/release-stage-' + $Version + '-' + [guid]::NewGuid().ToString('N'))
[System.IO.Directory]::CreateDirectory((Split-Path $output -Parent)) | Out-Null
[System.IO.Directory]::CreateDirectory($output) | Out-Null

$versionFiles = @(
    'src/MainAddIn/AddInDefinition.cs',
    'installer/ExpertExport.iss',
    'installer/wix/ExpertExport.wxs',
    'src/Common/UI/MainWindow.xaml'
)
foreach ($relative in $versionFiles) {
    $path = Join-Path $root $relative
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Version file missing: $relative" }
    $text = [System.IO.File]::ReadAllText($path)
    if ($text -notmatch [regex]::Escape($Version)) { throw "Version $Version not found in $relative" }
}

$project = Join-Path $root 'src/MainAddIn/InventorExport.MainAddIn.csproj'
$projectText = [System.IO.File]::ReadAllText($project)
if ($projectText -match '(?i)<(ProjectReference|PackageReference)\b[^>]*(?:\.Tests\b|xunit|nunit|mstest|Microsoft\.NET\.Test\.Sdk|coverlet)[^>]*>') {
    throw 'The add-in project must not reference test infrastructure.'
}
$tfms = @('net48', 'net8.0-windows', 'net10.0-windows')
foreach ($tfm in $tfms) {
    $publishDir = Join-Path $root ("artifacts/publish/" + $tfm)
    & dotnet publish $project -c Release -f $tfm -o $publishDir --verbosity minimal
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed: $tfm" }

    $required = @(
        'InventorExport.MainAddIn.dll',
        'InventorExport.Core.dll',
        'InventorExport.UI.dll',
        'InventorExport.Engines.dll',
        'ExpertExport.Inventor.addin'
    )
    if ($tfm -ne 'net48') { $required += 'InventorExport.MainAddIn.deps.json' }
    foreach ($name in $required) {
        if (-not (Test-Path -LiteralPath (Join-Path $publishDir $name) -PathType Leaf)) {
            throw "Missing publish file: $tfm/$name"
        }
    }
    $testArtifacts = @(Get-ChildItem -LiteralPath $publishDir -Recurse -File | Where-Object {
        Test-IsTestArtifactPath $_.FullName
    })
    if ($testArtifacts.Count -gt 0) {
        throw "Publish output contains test artifacts: $tfm/$($testArtifacts[0].FullName)"
    }
}

$exeOutput = & pwsh -NoProfile -ExecutionPolicy Bypass -File (Join-Path $root 'installer/build_installer.ps1') 2>&1
$exeExit = $LASTEXITCODE
$exeText = $exeOutput | Out-String
if ($exeExit -ne 0 -or $exeText -notmatch 'RESULT:\s*PASS') { throw "EXE installer build failed:`n$exeText" }

$msiOutput = & pwsh -NoProfile -ExecutionPolicy Bypass -File (Join-Path $root 'installer/wix/build_msi.ps1') 2>&1
$msiExit = $LASTEXITCODE
$msiText = $msiOutput | Out-String
if ($msiExit -ne 0 -or $msiText -notmatch 'RESULT:\s*PASS') { throw "MSI installer build failed:`n$msiText" }

$stage = Join-Path $root ('artifacts/release-content-' + $Version + '-' + [guid]::NewGuid().ToString('N'))
[System.IO.Directory]::CreateDirectory($stage) | Out-Null

$copyItems = @('README.md', 'installer/manifests', 'artifacts/publish')
foreach ($relative in $copyItems) {
    $source = Join-Path $root $relative
    if (Test-Path -LiteralPath $source) { Copy-Item -LiteralPath $source -Destination $stage -Recurse -Force }
}

$documentsSource = Join-Path $root 'documents'
$documentsStage = Join-Path $stage 'documents'
[System.IO.Directory]::CreateDirectory($documentsStage) | Out-Null
Get-ChildItem -LiteralPath $documentsSource -Recurse -File | Where-Object {
    $_.FullName -notmatch '\\_archive(?:\\|$)' -and
    $_.Extension -notin @('.xlsx','.xls','.dll','.exe','.msi','.pdb','.zip')
} | ForEach-Object {
    $relative = $_.FullName.Substring($documentsSource.Length).TrimStart('\')
    $destination = Join-Path $documentsStage $relative
    [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($destination)) | Out-Null
    Copy-Item -LiteralPath $_.FullName -Destination $destination -Force
}

$startHere = @(
    "EXPERT EXPORT v$Version",
    "",
    "Use the EXE or MSI installer.",
    "Runtime-verified: Inventor 2027.",
    "Inventor 2022-2026 packages are included but are not runtime-verified.",
    "",
    "Verify SHA256SUMS.txt before installation."
) -join [Environment]::NewLine
[System.IO.File]::WriteAllText((Join-Path $stage 'START-HERE.txt'), $startHere, [System.Text.UTF8Encoding]::new($false))

Get-ChildItem -LiteralPath $stage -Recurse -File | Where-Object {
    $_.Extension -eq '.pdb' -or $_.Name -in @('Autodesk.Inventor.Interop.dll', 'stdole.dll')
} | ForEach-Object { Remove-Item -LiteralPath $_.FullName -Force }

$zipPath = Join-Path $output "ExpertExport-Release-$Version.zip"
Compress-Archive -Path (Join-Path $stage '*') -DestinationPath $zipPath -Force

$exePath = Join-Path $output "ExpertExport-Setup-$Version.exe"
$msiPath = Join-Path $output "ExpertExport-Setup-$Version.msi"
Copy-Item -LiteralPath (Join-Path $root "releases/ExpertExport-Setup-$Version.exe") -Destination $exePath -Force
Copy-Item -LiteralPath (Join-Path $root "releases/ExpertExport-Setup-$Version.msi") -Destination $msiPath -Force

$assets = @($zipPath, $exePath, $msiPath)
$hashLines = foreach ($asset in $assets) {
    "$((Get-FileHash -LiteralPath $asset -Algorithm SHA256).Hash)  $([System.IO.Path]::GetFileName($asset))"
}
[System.IO.File]::WriteAllLines((Join-Path $output 'SHA256SUMS.txt'), [string[]]$hashLines, [System.Text.UTF8Encoding]::new($false))

$targetHashes = [ordered]@{}
foreach ($name in @(
    'InventorExport.MainAddIn.dll',
    'InventorExport.Core.dll',
    'InventorExport.UI.dll',
    'InventorExport.Engines.dll',
    'InventorExport.MainAddIn.deps.json'
)) {
    $targetHashes[$name] = (Get-FileHash -LiteralPath (Join-Path $root ("artifacts/publish/net10.0-windows/" + $name)) -Algorithm SHA256).Hash
}

$expected = [ordered]@{
    TargetVersion = $Version
    TargetHashes = $targetHashes
    TargetInstallerHashes = [ordered]@{
        '.exe' = (Get-FileHash -LiteralPath $exePath -Algorithm SHA256).Hash
        '.msi' = (Get-FileHash -LiteralPath $msiPath -Algorithm SHA256).Hash
    }
}
[System.IO.File]::WriteAllText(
    (Join-Path $output "ExpertExport-$Version-EXPECTED.json"),
    ($expected | ConvertTo-Json -Depth 6),
    [System.Text.UTF8Encoding]::new($false)
)

$notesSource = Join-Path $root ("documents/releases/v$Version/Release-Notes-v$Version.md")
if (Test-Path -LiteralPath $notesSource -PathType Leaf) {
    $notes = [System.IO.File]::ReadAllText($notesSource)
} else {
    $notes = @(
        "# Expert Export v$Version",
        "",
        "- Automated CI build, test, security and package validation.",
        "- Release ZIP, EXE and MSI installers.",
        "- SHA256 checksums and expected hashes included."
    ) -join [Environment]::NewLine
}
[System.IO.File]::WriteAllText(
    (Join-Path $output "ExpertExport-$Version-Release-Notes.md"),
    $notes,
    [System.Text.UTF8Encoding]::new($false)
)

Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = [System.IO.Compression.ZipFile]::OpenRead($zipPath)
try {
    $bad = @($zip.Entries | Where-Object {
        $lower = $_.FullName.ToLowerInvariant()
        $lower.EndsWith('.pdb') -or
        $lower -match '\.interop(\..+)?$' -or
        $lower.EndsWith('/stdole.dll') -or
        $lower.EndsWith('\stdole.dll') -or
        (Test-IsTestArtifactPath $_.FullName) -or
        $lower.Contains('_archive/') -or
        $lower.Contains('_archive\')
    })
    if ($bad.Count -gt 0) { throw "Release ZIP contains forbidden files: $($bad.FullName -join '; ')" }
}
finally { $zip.Dispose() }

[System.IO.Directory]::CreateDirectory((Split-Path $finalOutput -Parent)) | Out-Null
Move-Item -LiteralPath $output -Destination $finalOutput
$moved = $true
Write-Output "CI RELEASE PACKAGE: PASS | version=$Version | output=$finalOutput"
}
catch {
    Write-Error $_.Exception.Message -ErrorAction Continue
    throw
}
finally {
    if (-not $moved -and (Test-Path -LiteralPath $output)) {
        Remove-Item -LiteralPath $output -Recurse -Force
    }
    if ($null -ne $stage -and (Test-Path -LiteralPath $stage)) {
        Remove-Item -LiteralPath $stage -Recurse -Force
    }
}
