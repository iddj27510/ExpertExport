[CmdletBinding()]
param(
    [string]$PublishRoot = '',
    [string]$CertificatePath = '',
    [string]$CertificatePassword = '',
    [string]$TimestampUrl = 'http://timestamp.sectigo.com',
    [switch]$ProductionSigning,
    [switch]$Unsigned,
    [switch]$CreateDevCertificate,
    [switch]$TestMode
)

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
function Add-Line([string]$Text) { $report.Add($Text) }

function Find-WixBin {
    $candidates = @(
        'C:\Program Files (x86)\WiX Toolset v3.14\bin',
        'C:\Program Files (x86)\WiX Toolset v3.11\bin',
        'C:\Program Files\WiX Toolset v3.14\bin',
        'C:\Program Files\WiX Toolset v3.11\bin',
        (Join-Path $env:LOCALAPPDATA 'Programs\WiX Toolset v3.14\bin')
    )
    foreach ($path in $candidates) {
        if ((Test-Path -LiteralPath (Join-Path $path 'candle.exe') -PathType Leaf) -and
            (Test-Path -LiteralPath (Join-Path $path 'light.exe') -PathType Leaf) -and
            (Test-Path -LiteralPath (Join-Path $path 'heat.exe') -PathType Leaf)) { return $path }
    }
    return $null
}

function Find-SignTool {
    $kitRoot = Join-Path ${env:ProgramFiles(x86)} 'Windows Kits\10\Bin'
    if (-not (Test-Path -LiteralPath $kitRoot -PathType Container)) { return $null }
    return Get-ChildItem -LiteralPath $kitRoot -Directory |
        Where-Object { $_.Name -match '^\d+\.\d+\.\d+\.\d+$' } |
        Sort-Object { [version]$_.Name } -Descending |
        ForEach-Object { Join-Path $_.FullName 'x64\signtool.exe' } |
        Where-Object { Test-Path -LiteralPath $_ -PathType Leaf } |
        Select-Object -First 1
}

try {
    if ($Unsigned -and $ProductionSigning) { throw 'Unsigned and ProductionSigning cannot be combined.' }
    Add-Line 'EXPERT EXPORT - BUILD MSI'
    Add-Line "Timestamp: $((Get-Date).ToString('o'))"

    $root = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
    . (Join-Path (Split-Path $PSScriptRoot -Parent) '_version.ps1')
    $version = Assert-ExpertExportVersionConsistency -Root $root
    Add-Line "VERSION: $version (from .csproj; consistency PASS)"

    $testId = $null
    $testUpgradeCode = $null
    $testInstallRoot = $null
    $testRegistryKey = $null
    $metadataPath = $null
    if ($TestMode) {
        $testId = [guid]::NewGuid().ToString('N')
        $testUpgradeCode = [guid]::NewGuid().ToString('B').ToUpperInvariant()
        $testInstallRoot = Join-Path $env:ProgramData ("ExpertExport-MsiTest-$testId")
        $testRegistryKey = "Software\ExpertExport\MSI-Test\$testId"
    }

    $wixDir = $PSScriptRoot
    $stageRoot = Join-Path $wixDir 'stage'
    $objDir = Join-Path $wixDir 'obj'
    $releaseDir = Join-Path $root 'releases'
    if ($TestMode) {
        $testDir = Join-Path $root ("artifacts\msi-test\$testId")
        [System.IO.Directory]::CreateDirectory($testDir) | Out-Null
        $output = Join-Path $testDir "ExpertExport-Setup-$version-MsiTest.msi"
        $stableOutput = $null
        Add-Line "TEST_MODE: $testId"
        Add-Line "TEST_INSTALL_ROOT: $testInstallRoot"
        Add-Line "TEST_REGISTRY_KEY: HKLM\$testRegistryKey"
        Add-Line "TEST_UPGRADE_CODE: $testUpgradeCode"
    }
    else {
        $output = Join-Path $releaseDir "ExpertExport-Setup-$version.msi"
        $stableOutput = Join-Path $releaseDir 'ExpertExport.msi'
    }
    $wixBin = Find-WixBin
    if ($null -eq $wixBin) { throw 'WiX Toolset 3.x was not found.' }

    $heat = Join-Path $wixBin 'heat.exe'
    $candle = Join-Path $wixBin 'candle.exe'
    $light = Join-Path $wixBin 'light.exe'
    Add-Line "WIX BIN: $wixBin"

    foreach ($dir in @($stageRoot, $objDir, $releaseDir)) {
        if ($dir -in @($stageRoot, $objDir) -and (Test-Path -LiteralPath $dir -PathType Container)) {
            Remove-Item -LiteralPath $dir -Recurse -Force
        }
        [System.IO.Directory]::CreateDirectory($dir) | Out-Null
    }

    $tfmByYear = @{
        2022 = 'net48'; 2023 = 'net48'; 2024 = 'net48'
        2025 = 'net8.0-windows'; 2026 = 'net8.0-windows'; 2027 = 'net10.0-windows'
    }
    $wxsFiles = @()
    $payloadFiles = 0
    foreach ($year in 2022..2027) {
        $tfm = $tfmByYear[$year]
        $source = if ([string]::IsNullOrWhiteSpace($PublishRoot)) {
            Join-Path $root ("artifacts\publish\" + $tfm)
        } else {
            Join-Path $PublishRoot $tfm
        }
        if (-not (Test-Path -LiteralPath $source -PathType Container)) { throw "Publish output not found: $source" }
        $stage = Join-Path $stageRoot ("ExpertExport-$year")
        [System.IO.Directory]::CreateDirectory($stage) | Out-Null
        $sourcePrefix = $source.TrimEnd('\') + '\'

        Get-ChildItem -LiteralPath $source -Recurse -File | ForEach-Object {
            if ($_.Name -in @('Autodesk.Inventor.Interop.dll', 'stdole.dll', 'ExpertExport.Inventor.addin') -or $_.Extension -eq '.pdb') { return }
            $relative = $_.FullName.Substring($sourcePrefix.Length)
            $destination = Join-Path $stage $relative
            [System.IO.Directory]::CreateDirectory((Split-Path -Parent $destination)) | Out-Null
            Copy-Item -LiteralPath $_.FullName -Destination $destination -Force
            $script:payloadFiles++
        }

        $manifest = Join-Path $root ("installer\manifests\ExpertExport-$year.addin")
        Copy-Item -LiteralPath $manifest -Destination (Join-Path $stage 'ExpertExport.Inventor.addin') -Force
        $script:payloadFiles++
        $versionMarker = Join-Path $root 'installer\ExpertExport.version'
        Copy-Item -LiteralPath $versionMarker -Destination (Join-Path $stage 'ExpertExport.version') -Force
        $script:payloadFiles++

        $fragment = Join-Path $wixDir ("year$year.wxs")
        $heatOutput = @(& $heat dir $stage -cg "ExpertExport$year" -dr "PLUGIN$year" -srd -sreg -srule -platform x64 -langid 1033 -out $fragment 2>&1)
        $heatExit = $LASTEXITCODE
        $heatOutput | ForEach-Object { Add-Line "  $_" }
        if ($heatExit -ne 0) { throw "heat failed for ${year}: exit $heatExit" }
        [xml]$fragmentXml = Get-Content -LiteralPath $fragment -Raw
        $ns = New-Object System.Xml.XmlNamespaceManager($fragmentXml.NameTable)
        $ns.AddNamespace('w', 'http://schemas.microsoft.com/wix/2006/wi')
        $directoryRef = $fragmentXml.SelectSingleNode('//w:DirectoryRef', $ns)
        if ($null -ne $directoryRef -and $directoryRef.Id -eq 'SourceDir') { $directoryRef.SetAttribute('Id', "PLUGIN$year") }
        foreach ($file in $fragmentXml.SelectNodes('//w:File', $ns)) {
            if ((Split-Path -Leaf $file.Source) -eq 'e_sqlite3.dll') { $file.SetAttribute('DefaultLanguage', '0') }
            $fileSource = $file.Source
            if ($fileSource.StartsWith('SourceDir\')) {
                $relative = $fileSource.Substring('SourceDir\'.Length)
                $file.SetAttribute('Source', (Join-Path $stage $relative))
            }
        }
        $components = $fragmentXml.SelectNodes('//w:Component', $ns)
        $md5 = [System.Security.Cryptography.MD5]::Create()
        try {
            foreach ($component in $components) {
                if ($component.Guid -eq 'PUT-GUID-HERE') {
                    $seed = "ExpertExport|$year|$($component.Id)"
                    $bytes = $md5.ComputeHash([System.Text.Encoding]::UTF8.GetBytes($seed))
                    $component.SetAttribute('Guid', ([Guid]::new($bytes)).ToString('B').ToUpperInvariant())
                }
            }
        }
        finally { $md5.Dispose() }
        $fragmentXml.Save($fragment)
        $wxsFiles += $fragment
    }

    $mainSource = Join-Path $wixDir 'ExpertExport.wxs'
    $main = Join-Path $objDir 'ExpertExport.generated.wxs'
    [xml]$mainXml = Get-Content -LiteralPath $mainSource -Raw
    $mainNs = New-Object System.Xml.XmlNamespaceManager($mainXml.NameTable)
    $mainNs.AddNamespace('w', 'http://schemas.microsoft.com/wix/2006/wi')
    $product = $mainXml.SelectSingleNode('//w:Product', $mainNs)
    if ($null -eq $product) { throw 'WiX Product element not found.' }
    $product.SetAttribute('Name', "Expert Export $version")
    $product.SetAttribute('Version', "$version.0")
    if ($TestMode) {
        $product.SetAttribute('Name', "Expert Export $version MSI Test $testId")
        $product.SetAttribute('UpgradeCode', $testUpgradeCode)
        $commonAppData = $mainXml.SelectSingleNode('//w:Directory[@Id="CommonAppDataFolder"]', $mainNs)
        if ($null -eq $commonAppData) { throw 'WiX CommonAppDataFolder directory not found.' }
        $wixNamespace = $mainNs.LookupNamespace('w')
        $testRoot = $mainXml.CreateElement('Directory', $wixNamespace)
        $testRoot.SetAttribute('Id', 'TESTROOT')
        $testRoot.SetAttribute('Name', "ExpertExport-MsiTest-$testId")
        foreach ($child in @($commonAppData.ChildNodes)) {
            [void]$testRoot.AppendChild($child)
        }
        [void]$commonAppData.AppendChild($testRoot)
        foreach ($registryValue in $mainXml.SelectNodes('//w:RegistryValue', $mainNs)) {
            $registryValue.SetAttribute('Root', 'HKLM')
            $registryValue.SetAttribute('Key', $testRegistryKey)
        }
        foreach ($condition in @($mainXml.SelectNodes('//w:Condition', $mainNs))) {
            [void]$condition.ParentNode.RemoveChild($condition)
        }
    }
    $licenseVariable = $mainXml.SelectSingleNode('//w:WixVariable[@Id="WixUILicenseRtf"]', $mainNs)
    if ($null -ne $licenseVariable) { $licenseVariable.SetAttribute('Value', (Join-Path $wixDir 'license.rtf')) }
    $icon = $mainXml.SelectSingleNode('//w:Icon', $mainNs)
    if ($null -ne $icon) { $icon.SetAttribute('SourceFile', (Join-Path $root 'installer\assets\ExpertExport.ico')) }
    $mainXml.Save($main)

    $wxsFiles = @($main) + $wxsFiles
    $wixobjs = @()
    foreach ($wxs in $wxsFiles) {
        $name = [System.IO.Path]::GetFileNameWithoutExtension($wxs)
        $obj = Join-Path $objDir ($name + '.wixobj')
        $candleOutput = @(& $candle -nologo -out $obj $wxs 2>&1)
        $candleExit = $LASTEXITCODE
        $candleOutput | ForEach-Object { Add-Line "  $_" }
        if ($candleExit -ne 0) { throw "candle failed for ${name}: exit $candleExit" }
        $wixobjs += $obj
    }

    foreach ($path in @($output, $stableOutput) | Where-Object { -not [string]::IsNullOrWhiteSpace($_) }) {
        if (Test-Path -LiteralPath $path -PathType Leaf) { Remove-Item -LiteralPath $path -Force }
    }
    $lightOutput = @(& $light -nologo -sw1101 -out $output -ext WixUIExtension $wixobjs 2>&1)
    $lightExit = $LASTEXITCODE
    $lightOutput | ForEach-Object { Add-Line "  $_" }
    if ($lightExit -ne 0) { throw "light failed: exit $lightExit" }
    if (-not (Test-Path -LiteralPath $output -PathType Leaf)) { throw "MSI was not created: $output" }

    if ($Unsigned) {
        $signature = Get-AuthenticodeSignature -FilePath $output
        if ($signature.Status -ne 'NotSigned') {
            throw "Unsigned MSI has unexpected signature status: $($signature.Status)"
        }
        $env:EXPERTEXPORT_SIGNING_MODE = 'Unsigned'
        Add-Line 'SIGNING_MODE: Unsigned'
        Add-Line 'SIGNATURE: NotSigned (expected for UNSIGNED_PUBLIC)'
    }
    else {
    $signTool = Find-SignTool
    if ($ProductionSigning -and $null -eq $signTool) { throw 'Production signing requires signtool.exe.' }
    $signingMode = if ($ProductionSigning) { 'Production' } else { 'Development' }
    $env:EXPERTEXPORT_SIGNING_MODE = $signingMode
    Add-Line "SIGNING_MODE: $signingMode"
    $fallbackSigner = Join-Path $root 'installer\signing\Invoke-SignTool.ps1'
    if ($null -eq $signTool -and -not (Test-Path -LiteralPath $fallbackSigner -PathType Leaf)) { throw 'Windows SDK signtool.exe and the PowerShell fallback signer are both unavailable.' }
    $signingDir = Join-Path $root 'installer\signing'
    [System.IO.Directory]::CreateDirectory($signingDir) | Out-Null
    $stagedPfx = Join-Path $signingDir 'ExpertExport-Signing.pfx'
    if ($ProductionSigning) {
        if ([string]::IsNullOrWhiteSpace($CertificatePath)) { throw 'Production signing requires -CertificatePath.' }
        if ([string]::IsNullOrWhiteSpace($CertificatePassword)) { $CertificatePassword = $env:EXPERTEXPORT_SIGNING_PASSWORD }
        if ([string]::IsNullOrWhiteSpace($CertificatePassword)) { throw 'Production signing requires -CertificatePassword or EXPERTEXPORT_SIGNING_PASSWORD.' }
        if ([string]::IsNullOrWhiteSpace($TimestampUrl)) { throw 'Production signing requires -TimestampUrl.' }
        if (-not (Test-Path -LiteralPath $CertificatePath -PathType Leaf)) { throw "Certificate PFX was not found: $CertificatePath" }
        $productionCert = [System.Security.Cryptography.X509Certificates.X509Certificate2]::new(
            $CertificatePath,
            $CertificatePassword,
            [System.Security.Cryptography.X509Certificates.X509KeyStorageFlags]::EphemeralKeySet
        )
        try {
            if (-not $productionCert.HasPrivateKey) { throw 'Production signing certificate has no private key.' }
            if ($productionCert.Subject -eq $productionCert.Issuer) { throw 'Production signing certificate is self-signed.' }
            if ($productionCert.NotAfter -lt (Get-Date)) { throw 'Production signing certificate has expired.' }
            $chain = New-Object System.Security.Cryptography.X509Certificates.X509Chain
            $chain.ChainPolicy.RevocationMode = [System.Security.Cryptography.X509Certificates.X509RevocationMode]::NoCheck
            if (-not $chain.Build($productionCert)) { throw 'Production signing certificate chain is not trusted.' }
            Add-Line "PRODUCTION_CERT_SUBJECT: $($productionCert.Subject)"
            Add-Line "PRODUCTION_CERT_THUMBPRINT: $($productionCert.Thumbprint)"
        }
        finally { $productionCert.Dispose() }
    }
    else {
        if ([string]::IsNullOrWhiteSpace($CertificatePath)) {
            if ([string]::IsNullOrWhiteSpace($CertificatePassword)) {
                $CertificatePassword = if ($env:EXPERTEXPORT_SIGNING_PASSWORD) { $env:EXPERTEXPORT_SIGNING_PASSWORD } else { 'ExpertExport-Dev-Only' }
            }
            if ($CreateDevCertificate -or -not (Test-Path -LiteralPath $stagedPfx -PathType Leaf)) {
                $certificateScript = Join-Path $signingDir 'New-DevCertificate.ps1'
                & $certificateScript -OutputPath $stagedPfx -Password $CertificatePassword | ForEach-Object { Add-Line "  $_" }
                if (-not $?) { throw 'Development certificate creation failed.' }
            }
            $CertificatePath = $stagedPfx
        }
        else {
            if (-not (Test-Path -LiteralPath $CertificatePath -PathType Leaf)) { throw "Certificate PFX was not found: $CertificatePath" }
            if ([string]::IsNullOrWhiteSpace($CertificatePassword)) { $CertificatePassword = $env:EXPERTEXPORT_SIGNING_PASSWORD }
            if ([string]::IsNullOrWhiteSpace($CertificatePassword)) { throw 'Certificate password was not supplied. Set EXPERTEXPORT_SIGNING_PASSWORD.' }
            Copy-Item -LiteralPath $CertificatePath -Destination $stagedPfx -Force
            $CertificatePath = $stagedPfx
        }
    }

    $signArguments = @('sign', '/f', $CertificatePath, '/p', $CertificatePassword, '/fd', 'sha256', '/tr', $TimestampUrl, '/td', 'sha256', $output)
    if ($null -eq $signTool) {
        $signOutput = @(& pwsh -NoProfile -ExecutionPolicy Bypass -File $fallbackSigner @signArguments 2>&1)
    } else {
        $signOutput = @(& $signTool @signArguments 2>&1)
    }
    $signExit = $LASTEXITCODE
    $signOutput | ForEach-Object { Add-Line "  $_" }
    if ($signExit -ne 0) { throw "signtool sign failed: exit $signExit" }
    if (-not $TestMode) { Copy-Item -LiteralPath $output -Destination $stableOutput -Force }
    $signature = Get-AuthenticodeSignature -FilePath $output
    if ($null -eq $signature.SignerCertificate) { throw 'MSI has no Authenticode signer certificate.' }
    if ($ProductionSigning) {
        if ($signature.Status -ne 'Valid') { throw "Production MSI signature status is not valid: $($signature.Status)" }
    }
    else {
        $acceptableStatuses = @('Valid', 'NotTrusted')
        if ($signature.SignerCertificate.Subject -eq 'CN=Expert Export Development (Self-Signed)') { $acceptableStatuses += 'UnknownError' }
        if ($signature.Status -notin $acceptableStatuses) { throw "MSI signature status is not acceptable: $($signature.Status)" }
    }
    Add-Line "SIGNTOOL: $(if ($null -eq $signTool) { 'PowerShell fallback' } else { $signTool })"
    Add-Line "SIGNATURE: $($signature.Status)"
    Add-Line "SIGNER: $($signature.SignerCertificate.Subject)"
    Add-Line "SIGNER_THUMBPRINT: $($signature.SignerCertificate.Thumbprint)"
    }

    if ($TestMode) {
        $installer = New-Object -ComObject WindowsInstaller.Installer
        $database = $null
        $view = $null
        $record = $null
        try {
            $database = $installer.OpenDatabase($output, 0)
            $view = $database.OpenView('SELECT `Value` FROM `Property` WHERE `Property` = ''ProductCode''')
            $view.Execute()
            $record = $view.Fetch()
            if ($null -eq $record) { throw 'ProductCode was not found in the test MSI.' }
            $productCode = $record.StringData(1)
        }
        finally {
            if ($null -ne $view) { [void]$view.Close() }

            if ($null -ne $installer) { [void][Runtime.InteropServices.Marshal]::ReleaseComObject($installer) }
        }
        $metadata = [ordered]@{
            timestampUtc = (Get-Date).ToUniversalTime().ToString('o')
            version = $version
            testId = $testId
            msiPath = $output
            productCode = $productCode
            upgradeCode = $testUpgradeCode
            installRoot = $testInstallRoot
            registryKey = $testRegistryKey
            sha256 = (Get-FileHash -LiteralPath $output -Algorithm SHA256).Hash
            payloadFiles = $payloadFiles
        }
        $metadataPath = Join-Path $testDir 'metadata.json'
        [IO.File]::WriteAllText($metadataPath, ($metadata | ConvertTo-Json -Depth 4), [Text.UTF8Encoding]::new($false))
        Add-Line "TEST_PRODUCT_CODE: $productCode"
        Add-Line "TEST_METADATA: $metadataPath"
    }

    Add-Line ''
    Add-Line "PAYLOAD FILES: $payloadFiles"
    Add-Line "MSI: $output"
    if (-not $TestMode) { Add-Line "STABLE MSI: $stableOutput" }
    Add-Line "SIZE MB: $([Math]::Round((Get-Item -LiteralPath $output).Length / 1MB, 2))"
    Add-Line "SHA256: $((Get-FileHash -LiteralPath $output -Algorithm SHA256).Hash)"
    Add-Line ('SIGNATURE: ' + $(if ($Unsigned) { 'NotSigned (expected for UNSIGNED_PUBLIC)' } else { 'Authenticode signed; see status above.' }))
    Add-Line 'RESULT: PASS'
    Add-Line 'NEXT: Run install, repair, upgrade and uninstall validation before release.'
}
catch {
    Add-Line ''
    Add-Line 'RESULT: FAIL'
    Add-Line "ERROR: $($_.Exception.Message)"
    Add-Line "STACK: $($_.ScriptStackTrace)"
}

$text = $report -join [Environment]::NewLine
Write-Output $text
if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) { Set-Clipboard -Value $text }
else { Write-Warning 'Set-Clipboard is not available.' }
if ($report -contains 'RESULT: FAIL') { exit 1 }
exit 0