[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
$script:passed = 0
$script:failed = 0

function Add-Line([string]$Text) { $report.Add($Text) }
function Check([string]$Name, [bool]$Condition, [string]$Detail = '') {
    if ($Condition) {
        $script:passed++
        Add-Line "$Name=PASS$(if ($Detail) { " | $Detail" })"
    }
    else {
        $script:failed++
        Add-Line "$Name=FAIL$(if ($Detail) { " | $Detail" })"
    }
}

function Get-ProjectRoot {
    $candidate = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
    if (Test-Path -LiteralPath (Join-Path $candidate 'ExpertExport.sln') -PathType Leaf) { return $candidate }
    $knownRoot = 'D:\Projects\Autodesk\Add-in\ExpertExport'
    if (Test-Path -LiteralPath (Join-Path $knownRoot 'ExpertExport.sln') -PathType Leaf) { return $knownRoot }
    throw 'ExpertExport.sln was not found.'
}

try {
    Add-Line 'EXPERT EXPORT - SMART INSTALLER CONTRACT TESTS'
    Add-Line "Timestamp: $((Get-Date).ToString('o'))"
    Add-Line ''

    $root = Get-ProjectRoot
    $issPath = Join-Path $root 'installer\ExpertExport.iss'
    $iss = Get-Content -LiteralPath $issPath -Raw
    $versionPath = Join-Path $root 'installer\ExpertExport.version'
    $version = (Get-Content -LiteralPath $versionPath -Raw).Trim()
    . (Join-Path $root 'installer\_version.ps1')
    $expectedVersion = Assert-ExpertExportVersionConsistency -Root $root

    Check 'VERSION_CONSISTENCY' ($version -eq $expectedVersion) "marker=$version expected=$expectedVersion"
    Check 'INNO_PER_USER_PER_MACHINE' ($iss -match 'PrivilegesRequiredOverridesAllowed=commandline dialog') 'commandline dialog'
    Check 'INNO_PREVIOUS_PRIVILEGES' ($iss -match '(?m)^UsePreviousPrivileges=yes\s*$') 'UsePreviousPrivileges=yes'
    Check 'INNO_PREVIOUS_APP_DIR' ($iss -match '(?m)^UsePreviousAppDir=yes\s*$') 'UsePreviousAppDir=yes'
    Check 'INNO_REGISTRY_DETECTION' (($iss -match 'ReadRegistryInstall\(HKLM64') -and ($iss -match 'ReadRegistryInstall\(HKCU64')) 'HKLM64 + HKCU64'
    Check 'INNO_FILE_DETECTION' (($iss -match 'ScanPluginRoot\(') -and ($iss -match 'ReadDllVersion\(') -and ($iss -match 'ReadVersionFile\(') -and ($iss -match 'GetVersionNumbers\(')) 'folder + marker + DLL'
    Check 'INNO_VERSION_COMPARE' ($iss -match 'function CompareVersions\(') 'numeric four-part comparison'
    Check 'INNO_UPDATE' ($iss -match 'actionUpdate') 'older -> update'
    Check 'INNO_REPAIR' ($iss -match 'actionRepair') 'same -> repair'
    Check 'INNO_DOWNGRADE_GUARD' (($iss -match 'actionDowngrade') -and ($iss -match '/ALLOWDOWNGRADE')) 'newer -> guarded downgrade'
    Check 'INNO_SILENT' ($iss -match 'WizardSilent') '/VERYSILENT behavior'
    Check 'INNO_SCOPE_MISMATCH' ($iss -match 'Installation scope mismatch') 'stops duplicate scope installs'
    Check 'INNO_BACKUP_OUTSIDE_SCAN_ROOT' ($iss -match 'ExpertExport\\Backups') 'backups outside ApplicationPlugins'
    Check 'INNO_ARP_ICON' ($iss -match 'UninstallDisplayIcon=\{app\}\\ExpertExport-installer\\ExpertExport.ico') 'Apps & Features icon'
    Check 'INNO_SIGNING' (($iss -match '(?m)^SignTool=ExpertExportSigner\b') -and ($iss -match '(?m)^SignedUninstaller=yes\s*$')) 'named sign tool + signed uninstaller'
    Check 'INNO_VERSION_MARKER_FILES' ([regex]::Matches($iss, 'Source: "ExpertExport.version"').Count -eq 6) 'one marker per Inventor year'
    Check 'INNO_APP_ID_ISOLATION' ($iss -match 'Software\\ExpertExport\\\{#MyAppId\}') 'custom registry key is AppId-specific'
    Check 'INNO_APPID_PREPROCESSOR_USAGE' (($iss -match '#define MyAppId "[^"]+"') -and ($iss -match '(?m)^AppId=\{#MyAppId\}\s*$') -and ($iss -match "'\{#MyAppId\}'") -and (-not ($iss -match '\{\{#'))) 'AppId uses the raw preprocessor value in Setup, Registry and Pascal code'
    $smokeTest = Get-Content -LiteralPath (Join-Path $root 'installer\tests\installer_smoke_test.ps1') -Raw
    Check 'INNO_RAW_UNINSTALL_KEY' ($iss.Contains('Uninstall\'' + ''{#MyAppId}'' + ''_is1''') -and $smokeTest.Contains('Uninstall\${TestAppId}_is1')) 'installer detection and smoke test use the raw AppId uninstall key'
    Check 'INNO_TEST_MODE' ($iss -match '/EXPERTEXPORTTESTMODE') 'isolated lifecycle testing'
    $preinstallHelper = Join-Path $root 'installer\ExpertExport-RemovePreviousVersions.ps1'
    Check 'INNO_PREINSTALL_HELPER_PRESENT' (Test-Path -LiteralPath $preinstallHelper -PathType Leaf) $preinstallHelper
    Check 'INNO_PREINSTALL_HELPER_EMBEDDED' ($iss -match 'ExpertExport-RemovePreviousVersions\.ps1') 'helper extracted to {tmp}'
    Check 'INNO_PREINSTALL_CLEANUP_MANDATORY' (($iss -match 'function RemovePreviousVersionsBeforeInstall') -and ($iss -match 'if not RemovePreviousVersionsBeforeInstall') -and ($iss -match 'Mandatory pre-install cleanup failed')) 'ssPreInstall aborts on failure'
    Check 'INNO_PREINSTALL_REMOVE_ALL' ($iss -match '-Execute -RemoveAll -NoClipboard -NonInteractive') 'production removes every previous installation'
    Check 'INNO_PREINSTALL_TEST_APPID_FILTER' ($iss -match '-AppId "\{#MyAppId\}"') 'test mode is isolated to the test AppId'
    if (Test-Path -LiteralPath $preinstallHelper -PathType Leaf) {
        $helper = Get-Content -LiteralPath $preinstallHelper -Raw
        Check 'INNO_PREINSTALL_HELPER_REGISTRY_VIEWS' (($helper -match 'Registry64') -and ($helper -match 'Registry32') -and ($helper -match 'HKEY_LOCAL_MACHINE|LocalMachine') -and ($helper -match 'CurrentUser')) 'HKLM/HKCU x64/x86'
        Check 'INNO_PREINSTALL_HELPER_VERSION_SELECTION' (($helper -match 'Select-NewestInstallation') -and ($helper -match 'Convert-ToVersionKey')) 'newest selected by numeric version'
        Check 'INNO_PREINSTALL_HELPER_VERIFY' (($helper -match 'Residuals') -and ($helper -match 'Get-ExpertExportInstallations')) 'post-uninstall verification and residual cleanup'
        Check 'INNO_PREINSTALL_HELPER_NO_INTERACTIVE' (($helper -notmatch 'Read-Host') -and ($helper -notmatch '(?i)\bpause\b')) 'no Read-Host or pause'
    }
    Check 'INNO_TEST_MODE_PAYLOAD' ([regex]::Matches($iss, 'Result := IsTestMode or IsInventorInstalled\(').Count -eq 6) 'test mode installs the complete 2022-2027 payload matrix'
    Check 'INNO_SILENT_SCOPE_DIRECTORY' (($iss -match 'WizardForm\.DirEdit\.Text := DefaultRoot') -and ($iss -match 'HasParamPrefix\(''/DIR=')) 'interactive default respects /DIR and silent scope uses Inno defaults'
    $innoCodeMatch = [regex]::Match($iss, '(?s)\[Code\](.*?)(?:\r?\n\[|$)')
    $innoCodeLines = @($innoCodeMatch.Groups[1].Value -split "\r?\n")
    Check 'INNO_NO_HASH_AT_CODE_LINE_START' (-not (@($innoCodeLines | Where-Object { $_ -match '^\s*#' }).Count -gt 0)) 'Pascal hash constants do not start a code line'
    Check 'INNO_PASCAL_PREPROCESSOR_VALUES' (-not (@($innoCodeLines | Where-Object { $_ -match '(?<!\{#)MyApp(?:Id|Version|Name|Publisher|URL)' }).Count -gt 0)) 'Pascal code uses ISPP string values instead of bare define identifiers'
    $detectStart = $iss.IndexOf('function DetectInstall')
    $detectEnd = $iss.IndexOf('function ScopeName', $detectStart)
    $detectCode = if ($detectStart -ge 0 -and $detectEnd -gt $detectStart) { $iss.Substring($detectStart, $detectEnd - $detectStart) } else { '' }
    Check 'INNO_NO_EARLY_APP_CONSTANT' (($detectCode -ne '') -and (-not $detectCode.Contains("ExpandConstant('{app}')"))) 'DetectInstall does not expand {app} before initialization'
    Check 'INNO_VERSION_FILE_ANSISTRING' (($iss -match 'Text: AnsiString;') -and ($iss -match 'Trim\(String\(Text\)\)')) 'LoadStringFromFile receives an AnsiString buffer'
    Check 'INNO_FINDFIRST_API' ((-not ($iss -match 'faDirectory')) -and ($iss -match 'FILE_ATTRIBUTE_DIRECTORY')) 'FindFirst uses the Inno 6 two-argument API and Windows directory attribute'

    $wixPath = Join-Path $root 'installer\wix\ExpertExport.wxs'
    [xml]$wix = Get-Content -LiteralPath $wixPath -Raw
    $ns = New-Object System.Xml.XmlNamespaceManager($wix.NameTable)
    $ns.AddNamespace('w', 'http://schemas.microsoft.com/wix/2006/wi')
    $majorUpgrade = $wix.SelectSingleNode('//w:MajorUpgrade', $ns)
    Check 'WIX_XML' ($null -ne $wix.DocumentElement) 'well-formed'
    Check 'WIX_SAME_VERSION_UPGRADE' ($null -ne $majorUpgrade -and $majorUpgrade.AllowSameVersionUpgrades -eq 'yes') 'AllowSameVersionUpgrades=yes'
    Check 'WIX_DOWNGRADE_GUARD' ($null -ne $majorUpgrade -and $majorUpgrade.DowngradeErrorMessage -ne '') 'DowngradeErrorMessage'
    Check 'WIX_ARP_ICON' ($null -ne $wix.SelectSingleNode('//w:Property[@Id="ARPPRODUCTICON"]', $ns)) 'ARPPRODUCTICON'

    $iconPath = Join-Path $root 'installer\assets\ExpertExport.ico'
    Check 'ICON_PRESENT' (Test-Path -LiteralPath $iconPath -PathType Leaf) $iconPath

    $buildInstaller = Get-Content -LiteralPath (Join-Path $root 'installer\build_installer.ps1') -Raw
    $buildMsi = Get-Content -LiteralPath (Join-Path $root 'installer\wix\build_msi.ps1') -Raw
    $packageRelease = Get-Content -LiteralPath (Join-Path $root 'scripts\installer\ci_package_release.ps1') -Raw
    $testIsolationPath = Join-Path $root 'scripts\tests\verify_test_isolation.ps1'
    $testIsolation = if (Test-Path -LiteralPath $testIsolationPath -PathType Leaf) { Get-Content -LiteralPath $testIsolationPath -Raw } else { '' }
    $mainAddInProject = Get-Content -LiteralPath (Join-Path $root 'src\MainAddIn\InventorExport.MainAddIn.csproj') -Raw
    $engineTestProject = Get-Content -LiteralPath (Join-Path $root 'tests\InventorExport.Engines.Tests\InventorExport.Engines.Tests.csproj') -Raw
    $uiTestProject = Get-Content -LiteralPath (Join-Path $root 'tests\InventorExport.UI.Tests\InventorExport.UI.Tests.csproj') -Raw
    Check 'TEST_ISOLATION_SCRIPT_PRESENT' ($testIsolation.Length -gt 0) $testIsolationPath
    Check 'TEST_ISOLATION_GUARDS' (($testIsolation -match 'IsPublishable') -and ($testIsolation -match 'SOURCE_NO_TEST_HOOKS') -and ($testIsolation -match 'PUBLISH_NO_TEST_ARTIFACTS')) 'publish, source hooks and artifacts'
    Check 'TEST_PROJECTS_NOT_PUBLISHABLE' (($engineTestProject -match '<IsPublishable>false</IsPublishable>') -and ($uiTestProject -match '<IsPublishable>false</IsPublishable>')) 'Engine and UI test projects'
    Check 'MAINADDIN_NO_TEST_REFERENCES' ($mainAddInProject -notmatch '(?i)<(ProjectReference|PackageReference)\b[^>]*(?:\.Tests\b|xunit|nunit|mstest|Microsoft\.NET\.Test\.Sdk|coverlet)') 'no test project or package references'
    Check 'RELEASE_NO_TEST_PROJECT_REFERENCES' ($packageRelease -match 'must not reference test infrastructure') 'packaging preflight'
    Check 'RELEASE_ZIP_REJECTS_TEST_ARTIFACTS' ($packageRelease -match 'Test-IsTestArtifactPath') 'publish and ZIP guards'
    $fallbackSigner = Join-Path $root 'installer\signing\Invoke-SignTool.ps1'
    Check 'EXE_BUILD_SIGNS' (($buildInstaller -match 'Get-AuthenticodeSignature') -and ($buildInstaller -match '/S\{0\}=' -or $buildInstaller -match 'signToolDefinition') -and ($buildInstaller -match 'sign \$p')) 'ISCC named sign tool forwards SignTool parameters via $p'
    Check 'EXE_BUILD_QUOTED_DEFINES' ($buildInstaller.Contains("('/DMyAppCertificatePath=' + `$CertificatePath)") -and $buildInstaller.Contains("('/DMyAppId=' + `$AppId)")) 'Inno /D values are raw strings'
    Check 'EXE_BUILD_DEV_CERT_PASSWORD' (($buildInstaller -match '-Password \$CertificatePassword') -and ($buildInstaller -match 'ExpertExport-Dev-Only')) 'development certificate password is forwarded'
    Check 'MSI_BUILD_SIGNS' (($buildMsi -match 'signtool sign') -and ($buildMsi -match 'Get-AuthenticodeSignature')) 'MSI signing + verification'
    Check 'REAL_CERT_INFRASTRUCTURE' (($buildInstaller -match 'EXPERTEXPORT_SIGNING_PASSWORD') -and ($buildMsi -match 'EXPERTEXPORT_SIGNING_PASSWORD')) 'environment password + PFX parameter'
    Check 'RELEASE_OUTPUT_EXPLICIT' ($packageRelease.Contains("PSBoundParameters.ContainsKey('OutputDirectory')")) 'explicit output path required'
    Check 'RELEASE_OUTPUT_ROOT_GUARD' (($packageRelease -match 'Unsafe release output path') -and ($packageRelease -match 'StartsWith\(\$rootPrefix')) 'repository root and drive root refused'
    Check 'RELEASE_OUTPUT_NO_DELETE' (($packageRelease -match 'Release output already exists') -and (-not ($packageRelease -match 'Remove-Item -LiteralPath \$requestedOutput'))) 'existing release output is never deleted'
    Check 'RELEASE_FRESH_STAGING' (($packageRelease -match 'release-stage-.*\[guid\]::NewGuid') -and ($packageRelease -match 'Move-Item -LiteralPath \$output -Destination \$finalOutput')) 'fresh staging plus atomic move'

    $gitignore = Get-Content -LiteralPath (Join-Path $root '.gitignore') -Raw
    Check 'SIGNING_SECRETS_IGNORED' (($gitignore -match '/installer/signing/\*\.pfx') -and ($gitignore -match '/installer/signing/\*\.json')) 'PFX and metadata ignored'

    $scripts = @(
        (Join-Path $root 'installer\build_installer.ps1'),
        (Join-Path $root 'installer\wix\build_msi.ps1'),
        (Join-Path $root 'scripts\installer\ci_package_release.ps1'),
        (Join-Path $root 'scripts\tests\verify_test_isolation.ps1'),
        (Join-Path $root 'installer\signing\New-DevCertificate.ps1'),
        (Join-Path $root 'installer\signing\Trust-DevCertificate.ps1'),
        (Join-Path $root 'installer\signing\Invoke-SignTool.ps1'),
        (Join-Path $root 'installer\tests\installer_contract_tests.ps1'),
        (Join-Path $root 'installer\tests\installer_smoke_test.ps1'),
        (Join-Path $root 'installer\ExpertExport-RemovePreviousVersions.ps1')
    )
    foreach ($scriptPath in $scripts) {
        $tokens = $null
        $errors = $null
        [void][System.Management.Automation.Language.Parser]::ParseFile($scriptPath, [ref]$tokens, [ref]$errors)
        Check "POWERSHELL_PARSE_$([System.IO.Path]::GetFileNameWithoutExtension($scriptPath))" ($errors.Count -eq 0) "$($errors.Count) syntax errors"
    }

    Add-Line ''
    Add-Line "RESULT: $(if ($script:failed -eq 0) { 'PASS' } else { 'FAIL' })"
    Add-Line "PASSED: $script:passed"
    Add-Line "FAILED: $script:failed"
}
catch {
    $script:failed++
    Add-Line ''
    Add-Line 'RESULT: FAIL'
    Add-Line "ERROR: $($_.Exception.Message)"
}

$text = $report -join [Environment]::NewLine
Write-Output $text
if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) { Set-Clipboard -Value $text }
else { Write-Warning 'Set-Clipboard is not available.' }
if ($script:failed -ne 0) { exit 1 }
