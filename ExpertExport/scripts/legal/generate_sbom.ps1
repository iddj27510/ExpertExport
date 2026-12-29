#requires -Version 7.0
[CmdletBinding()]
param(
    [string]$Repo = (Split-Path -Parent (Split-Path -Parent $PSScriptRoot)),
    [string]$OutputPath = (Join-Path $Repo 'documents/legal/SBOM-v1.0.0.cdx.json'),
    [string]$Version = '1.0.0'
)
$ErrorActionPreference = 'Stop'
. (Join-Path (Split-Path -Parent $PSScriptRoot) '_common.ps1')
Start-Report "EXPERT EXPORT - SBOM GENERATION"
try {

# Legacy .NET packages expose only licenseUrl. These reviewed mappings preserve the
# upstream MIT license already recorded in the v0.6.0 third-party notices.
$licenseOverrides = @{
    'microsoft.netframework.referenceassemblies' = 'MIT'
    'microsoft.netframework.referenceassemblies.net48' = 'MIT'
    'system.buffers' = 'MIT'
    'system.memory' = 'MIT'
    'system.numerics.vectors' = 'MIT'
    'system.runtime.compilerservices.unsafe' = 'MIT'
    'system.threading.tasks.extensions' = 'MIT'
    'system.reflection.metadata' = 'MIT'
    'xunit.abstractions' = 'Apache-2.0'
}
$expectedRuntime = @(
    'communitytoolkit.mvvm', 'newtonsoft.json', 'microsoft.data.sqlite',
    'microsoft.data.sqlite.core', 'sqlitepclraw.lib.e_sqlite3',
    'sqlitepclraw.bundle_e_sqlite3', 'sqlitepclraw.core',
    'sqlitepclraw.provider.e_sqlite3', 'sqlitepclraw.provider.dynamic_cdecl',
    'microsoft.bcl.asyncinterfaces', 'system.buffers',
    'system.componentmodel.annotations', 'system.memory',
    'system.numerics.vectors', 'system.runtime.compilerservices.unsafe',
    'system.threading.tasks.extensions'
)

$nugetRoot = if ($env:NUGET_PACKAGES) { $env:NUGET_PACKAGES } else { Join-Path $HOME '.nuget/packages' }
$trackedLockPaths = @()
if ((Test-Path -LiteralPath (Join-Path $Repo '.git')) -and (Get-Command git -ErrorAction SilentlyContinue)) {
    $trackedLockPaths = @(& git -C $Repo ls-files -- '*packages.lock.json' 2>$null)
}
if ($trackedLockPaths.Count) {
    $lockFiles = @($trackedLockPaths | ForEach-Object { Get-Item -LiteralPath (Join-Path $Repo $_) -ErrorAction Stop } | Sort-Object FullName)
}
else {
    $lockFiles = @(Get-ChildItem -LiteralPath $Repo -Recurse -Filter packages.lock.json | Where-Object {
        $_.FullName -notmatch '[\\/](\.git|\.local-backups|\.local-evidence|\.local-secrets|artifacts|backups|bin|obj|node_modules|\.wrangler)[\\/]'
    } | Sort-Object FullName)
}
if (-not $lockFiles.Count) { throw 'No packages.lock.json files found.' }

$components = @{}
foreach ($lockFile in $lockFiles) {
    $relativeLock = [IO.Path]::GetRelativePath($Repo, $lockFile.FullName).Replace('\', '/')
    $scope = if ($relativeLock.StartsWith('tests/')) { 'test' } else { 'runtime' }
    $lock = Get-Content -LiteralPath $lockFile.FullName -Raw | ConvertFrom-Json
    foreach ($frameworkProperty in $lock.dependencies.PSObject.Properties) {
        $framework = $frameworkProperty.Name
        foreach ($dependencyProperty in $frameworkProperty.Value.PSObject.Properties) {
            $name = $dependencyProperty.Name
            $info = $dependencyProperty.Value
            if ($info.type -eq 'Project') { continue }
            $packageVersion = $info.resolved
            if (-not $packageVersion) { throw "Missing resolved version: $relativeLock / $framework / $name" }
            $key = "$($name.ToLowerInvariant())@$packageVersion"
            if (-not $components.ContainsKey($key)) {
                $components[$key] = [ordered]@{
                    type = 'library'
                    name = $name
                    version = $packageVersion
                    purl = "pkg:nuget/$($name.ToLowerInvariant())@$packageVersion"
                    _sourceProjects = @()
                    _frameworks = @()
                    _dependencyTypes = @()
                    _scopes = @()
                    _contentHash = $info.contentHash
                }
            }
            $component = $components[$key]
            $component._sourceProjects += $relativeLock
            $component._frameworks += $framework
            $component._dependencyTypes += $info.type
            $component._scopes += $scope
        }
    }
}

$outputComponents = @()
foreach ($key in ($components.Keys | Sort-Object)) {
    $component = $components[$key]
    $id = $component.name.ToLowerInvariant()
    $versionPath = Join-Path $nugetRoot (Join-Path $id $component.version)
    $nuspecPath = Join-Path $versionPath ($component.name + '.nuspec')
    $nupkgPath = Join-Path $versionPath ($id + '.' + $component.version + '.nupkg')
    $license = $null
    $projectUrl = $null
    if (Test-Path -LiteralPath $nuspecPath) {
        [xml]$nuspec = Get-Content -LiteralPath $nuspecPath -Raw
        $licenseNode = $nuspec.SelectSingleNode('/*[local-name()="package"]/*[local-name()="metadata"]/*[local-name()="license"]')
        if ($licenseNode -and $licenseNode.InnerText.Trim()) { $license = $licenseNode.InnerText.Trim() }
        $projectNode = $nuspec.SelectSingleNode('/*[local-name()="package"]/*[local-name()="metadata"]/*[local-name()="projectUrl"]')
        if ($projectNode -and $projectNode.InnerText.Trim()) { $projectUrl = $projectNode.InnerText.Trim() }
        $licenseUrlNode = $nuspec.SelectSingleNode('/*[local-name()="package"]/*[local-name()="metadata"]/*[local-name()="licenseUrl"]')
        if (-not $license -and $licenseUrlNode -and $licenseUrlNode.InnerText.Trim() -match 'licenses\.nuget\.org/(MIT|Apache-2\.0)') {
            $license = $Matches[1]
        }
    }
    if (-not $license -and $licenseOverrides.ContainsKey($id)) { $license = $licenseOverrides[$id] }
    if (-not $license) { throw "License metadata missing for $($component.name) $($component.version). Restore packages or update the reviewed override map." }
    if (-not $component._contentHash) { throw "NuGet content hash missing for $($component.name) $($component.version)." }
    if (-not (Test-Path -LiteralPath $nupkgPath -PathType Leaf)) { throw "Package file missing for $($component.name) $($component.version): $nupkgPath" }

    $sourceProjects = @($component._sourceProjects | Sort-Object -Unique)
    $frameworks = @($component._frameworks | Sort-Object -Unique)
    $dependencyTypes = @($component._dependencyTypes | Sort-Object -Unique)
    $scopes = @($component._scopes | Sort-Object -Unique)
    # NuGet lock contentHash is not the raw nupkg SHA-512. CycloneDX uses the raw file hash.
    $hashHex = [Convert]::ToHexString([Security.Cryptography.SHA512]::HashData([IO.File]::ReadAllBytes($nupkgPath))).ToUpperInvariant()
    $nugetContentHashHex = [Convert]::ToHexString([Convert]::FromBase64String($component._contentHash)).ToUpperInvariant()

    $item = [ordered]@{
        type = $component.type
        name = $component.name
        version = $component.version
        purl = $component.purl
        licenses = @(@{ expression = $license })
        hashes = @(@{ alg = 'SHA-512'; content = $hashHex })
        properties = @(
            @{ name = 'expert-export:scopes'; value = ($scopes -join ',') },
            @{ name = 'expert-export:source-projects'; value = ($sourceProjects -join ',') },
            @{ name = 'expert-export:target-frameworks'; value = ($frameworks -join ',') },
            @{ name = 'expert-export:dependency-types'; value = ($dependencyTypes -join ',') },
            @{ name = 'expert-export:hash-source'; value = 'raw-nupkg-sha512' },
            @{ name = 'expert-export:nuget-content-hash'; value = $nugetContentHashHex }
        )
    }
    if ($projectUrl) { $item.externalReferences = @(@{ type = 'website'; url = $projectUrl }) }
    $outputComponents += $item
}

$runtimeNames = @($outputComponents | Where-Object {
    $scopeProperty = @($_.properties | Where-Object { $_.name -eq 'expert-export:scopes' })
    $scopeProperty[0].value -match '(^|,)runtime(,|$)'
} | ForEach-Object { $_.name.ToLowerInvariant() } | Sort-Object -Unique)
foreach ($name in $expectedRuntime) {
    if ($name -notin $runtimeNames) { throw "Expected runtime component missing from SBOM: $name" }
}

$bom = [ordered]@{
    bomFormat = 'CycloneDX'
    specVersion = '1.5'
    serialNumber = 'urn:uuid:' + [guid]::NewGuid().ToString()
    version = 1
    metadata = [ordered]@{
        timestamp = [DateTime]::UtcNow.ToString('o')
        tools = [ordered]@{
            components = @(@{ type = 'application'; name = 'Expert Export PowerShell SBOM generator'; version = '1.0.0' })
        }
        component = [ordered]@{
            type = 'application'
            name = 'Expert Export'
            version = $Version
            purl = "pkg:generic/expert-export@$Version"
        }
    }
    components = $outputComponents
}

$outputDirectory = Split-Path -Parent $OutputPath
if (-not (Test-Path -LiteralPath $outputDirectory)) { New-Item -ItemType Directory -Path $outputDirectory -Force | Out-Null }
$json = $bom | ConvertTo-Json -Depth 20
[IO.File]::WriteAllText($OutputPath, ($json + "`r`n"), [Text.UTF8Encoding]::new($false))
Write-Output "SBOM_COMPONENTS=$($outputComponents.Count)"
Write-Output "SBOM_RUNTIME_PACKAGE_NAMES=$($runtimeNames.Count)"
$runtimeComponentCount = @($outputComponents | Where-Object {
    $scopeProperty = @($_.properties | Where-Object { $_.name -eq 'expert-export:scopes' })
    $scopeProperty[0].value -match '(^|,)runtime(,|$)'
}).Count
Write-Output "SBOM_RUNTIME_COMPONENTS=$runtimeComponentCount"
Write-Output "SBOM_TEST_ONLY_COMPONENTS=$($outputComponents.Count - $runtimeNames.Count)"
Write-Output "SBOM_PATH=$OutputPath"
    Complete-Report -Success $true -Next 'Review the generated output.'
}
catch {
    Complete-Report -Success $false -Error $_.Exception.Message
}
