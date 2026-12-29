param()

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()

function Add-Line([string]$Text) { $report.Add($Text) }

function Get-InventorYear([string]$Path) {
    try {
        $version = [System.Reflection.AssemblyName]::GetAssemblyName($Path).Version
        switch ($version.Major) {
            26 { return 2022 }
            27 { return 2023 }
            28 { return 2024 }
            29 { return 2025 }
            30 { return 2026 }
            31 { return 2027 }
            default { return $null }
        }
    }
    catch { return $null }
}

try {
    Add-Line 'EXPERT EXPORT - ENSURE INTEROP ARCHIVE'
    Add-Line "Timestamp: $((Get-Date).ToString('o'))"
    Add-Line ''

    $base = 'D:\Projects\Autodesk\Add-in'
    if (-not (Test-Path -LiteralPath $base -PathType Container)) { throw "Root folder ne postoji: $base" }

    $archive = Join-Path $base 'InteropArchive'
    $project = Join-Path $base 'ExpertExport'
    $downloads = Join-Path $archive '_downloads'
    [System.IO.Directory]::CreateDirectory($archive) | Out-Null
    [System.IO.Directory]::CreateDirectory($downloads) | Out-Null
    $archiveScripts = Join-Path $archive 'scripts'
    [System.IO.Directory]::CreateDirectory($archiveScripts) | Out-Null
    foreach ($scriptName in @('ensure_interop_archive.ps1', 'fetch_legacy_interop.ps1', 'fetch_legacy_interop_v2.ps1')) {
        $sourceScript = Join-Path $PSScriptRoot $scriptName
        if (Test-Path -LiteralPath $sourceScript -PathType Leaf) {
            Copy-Item -LiteralPath $sourceScript -Destination (Join-Path $archiveScripts $scriptName) -Force
        }
    }
    Add-Line "ARCHIVE: $archive"

    $items = @(
        @{ Year = 2023; DllSha = '594C84050C7A4FB809C58B54C40E274095D6A4E4F74D34E00CC6C4E49F11072B'; DllUrl = 'https://raw.githubusercontent.com/bretleasure/Inventor.AddinTemplate/main/lib/Autodesk.Inventor.Interop.dll'; XmlUrl = 'https://raw.githubusercontent.com/bretleasure/Inventor.AddinTemplate/main/lib/Autodesk.Inventor.Interop.xml'; Source = 'https://github.com/bretleasure/Inventor.AddinTemplate' },
        @{ Year = 2025; DllSha = 'C1FAB7B4BD070AACFF11C6790CC72BFF3A60C3F77E24AFE561B9786EFE24AC72'; ZipUrl = 'https://damassets.autodesk.net/content/dam/autodesk/www/files/v29.0.zip'; ZipSha = '363FB9BF21F4A14D27C739151A2A05D62D51B887C45A2795819870E826444186'; Source = 'https://www.autodesk.com/support/technical/article/caas/tsarticles/ts/1r0objlzvLJeSDzxNV8b87.html' },
        @{ Year = 2026; DllSha = '604E99856E1BF3497C9D7C50AD404999AA65029329E813035301E8E18538F389'; ZipUrl = 'https://damassets.autodesk.net/content/dam/autodesk/www/files/v30.0.zip'; ZipSha = 'D12548D6D7916FB254CEA4C4A6A547BA0B281C168A122F4E08374F7D84120B5F'; Source = 'https://www.autodesk.com/support/technical/article/caas/tsarticles/ts/1r0objlzvLJeSDzxNV8b87.html' },
        @{ Year = 2027; DllSha = '6561439B836826F48FFDEEF30E9C2E300280DF620763A9275D91113A933FE373'; ZipUrl = 'https://damassets.autodesk.net/content/dam/autodesk/www/files/v31.0.zip'; ZipSha = '40614D8419E016FB5CEC81700101AB6E2863AE5C640F4B514955A95FB5386424'; Source = 'https://www.autodesk.com/support/technical/article/caas/tsarticles/ts/1r0objlzvLJeSDzxNV8b87.html' }
    )

    $manifest = [System.Collections.Generic.List[object]]::new()

    foreach ($item in $items) {
        $year = $item.Year
        $yearDir = Join-Path $archive ([string]$year)
        $projectDir = Join-Path $project ('lib\interop\' + $year)
        [System.IO.Directory]::CreateDirectory($yearDir) | Out-Null
        [System.IO.Directory]::CreateDirectory($projectDir) | Out-Null
        $target = Join-Path $yearDir 'Autodesk.Inventor.Interop.dll'

        Add-Line ''
        Add-Line "INVENTOR $year"

        if (-not (Test-Path -LiteralPath $target -PathType Leaf)) {
            if ($item.DllUrl) {
                Add-Line "  DOWNLOAD: $($item.DllUrl)"
                Invoke-WebRequest -Uri $item.DllUrl -OutFile $target -UseBasicParsing
                if ($item.XmlUrl) {
                    $xmlTarget = Join-Path $yearDir 'Autodesk.Inventor.Interop.xml'
                    Invoke-WebRequest -Uri $item.XmlUrl -OutFile $xmlTarget -UseBasicParsing
                }
            }
            else {
                $zipPath = Join-Path $downloads ("v$year.zip")
                Add-Line "  DOWNLOAD: $($item.ZipUrl)"
                Invoke-WebRequest -Uri $item.ZipUrl -OutFile $zipPath -UseBasicParsing
                $zipHash = (Get-FileHash -LiteralPath $zipPath -Algorithm SHA256).Hash
                if ($zipHash -ne $item.ZipSha) { throw "ZIP SHA256 mismatch za Inventor $year." }
                $extract = Join-Path $downloads ("extract-$year-" + [Guid]::NewGuid().ToString('N'))
                Expand-Archive -LiteralPath $zipPath -DestinationPath $extract -Force
                $found = Get-ChildItem -LiteralPath $extract -Filter 'Autodesk.Inventor.Interop.dll' -Recurse -File | Select-Object -First 1
                if ($null -eq $found) { throw "DLL nije pronadjen u ZIP-u za Inventor $year." }
                Copy-Item -LiteralPath $found.FullName -Destination $target -Force
            }
        }

        $hash = (Get-FileHash -LiteralPath $target -Algorithm SHA256).Hash
        if ($hash -ne $item.DllSha) { throw "DLL SHA256 mismatch za Inventor $year." }
        $actualYear = Get-InventorYear $target
        if ($actualYear -ne $year) { throw "Assembly version mismatch za Inventor ${year}: detected $actualYear." }

        Copy-Item -LiteralPath $target -Destination (Join-Path $projectDir 'Autodesk.Inventor.Interop.dll') -Force
        $xml = Join-Path $yearDir 'Autodesk.Inventor.Interop.xml'
        if (Test-Path -LiteralPath $xml -PathType Leaf) {
            Copy-Item -LiteralPath $xml -Destination (Join-Path $projectDir 'Autodesk.Inventor.Interop.xml') -Force
        }

        $sourceText = @(
            "Inventor year: $year"
            "Assembly version: $([System.Reflection.AssemblyName]::GetAssemblyName($target).Version)"
            "SHA256: $hash"
            "Source: $($item.Source)"
            "Usage: build reference only; do not deploy with Expert Export."
        ) -join [Environment]::NewLine
        [System.IO.File]::WriteAllText((Join-Path $yearDir 'source.txt'), $sourceText, [System.Text.UTF8Encoding]::new($false))

        Add-Line "  SAVED: $target"
        Add-Line "  SHA256: $hash"
        Add-Line "  PROJECT COPY: $projectDir"
        $manifest.Add([pscustomobject]@{ Year = $year; Status = 'PRESENT'; SHA256 = $hash; Source = $item.Source })
    }

    $legacyHashes = @{
        2022 = '459871831CA395FA4B1AE1182EADFEFAF20EF6135A87D9A2155E355595CD7671'
        2024 = '231C28375DB535E727A6171B39339D7D97A17691AD77B75ADDE425D9260CD8F2'
    }

    foreach ($year in @(2022, 2024)) {
        $yearDir = Join-Path $archive ([string]$year)
        $projectDir = Join-Path $project ('lib\interop\' + $year)
        [System.IO.Directory]::CreateDirectory($yearDir) | Out-Null
        [System.IO.Directory]::CreateDirectory($projectDir) | Out-Null
        $target = Join-Path $yearDir 'Autodesk.Inventor.Interop.dll'

        $candidate = $null
        if (Test-Path -LiteralPath $target -PathType Leaf) {
            $candidate = Get-Item -LiteralPath $target
        }
        else {
            $projectCandidate = Join-Path $project ("lib\interop\$year\Autodesk.Inventor.Interop.dll")
            $installedCandidate = "C:\Program Files\Autodesk\Inventor $year\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll"
            if (Test-Path -LiteralPath $projectCandidate -PathType Leaf) {
                $candidate = Get-Item -LiteralPath $projectCandidate
            }
            elseif (Test-Path -LiteralPath $installedCandidate -PathType Leaf) {
                $candidate = Get-Item -LiteralPath $installedCandidate
            }
        }

        Add-Line ''
        Add-Line "INVENTOR $year"
        if ($candidate) {
            $actualYear = Get-InventorYear $candidate.FullName
            if ($actualYear -ne $year) { throw "Assembly version mismatch za Inventor ${year}: detected $actualYear." }
            $hash = (Get-FileHash -LiteralPath $candidate.FullName -Algorithm SHA256).Hash
            if ($hash -ne $legacyHashes[$year]) { throw "DLL SHA256 mismatch za Inventor $year." }
            $sourcePath = [System.IO.Path]::GetFullPath($candidate.FullName)
            $targetPath = [System.IO.Path]::GetFullPath($target)
            if (-not [string]::Equals($sourcePath, $targetPath, [System.StringComparison]::OrdinalIgnoreCase)) {
                Copy-Item -LiteralPath $sourcePath -Destination $targetPath -Force
            }
            Copy-Item -LiteralPath $targetPath -Destination (Join-Path $projectDir 'Autodesk.Inventor.Interop.dll') -Force
            $sourceXml = Join-Path $candidate.DirectoryName 'Autodesk.Inventor.Interop.xml'
            if (Test-Path -LiteralPath $sourceXml -PathType Leaf) {
                $sourceXmlPath = [System.IO.Path]::GetFullPath($sourceXml)
                $yearXmlPath = [System.IO.Path]::GetFullPath((Join-Path $yearDir 'Autodesk.Inventor.Interop.xml'))
                if (-not [string]::Equals($sourceXmlPath, $yearXmlPath, [System.StringComparison]::OrdinalIgnoreCase)) {
                    Copy-Item -LiteralPath $sourceXmlPath -Destination $yearXmlPath -Force
                }
                Copy-Item -LiteralPath $sourceXmlPath -Destination (Join-Path $projectDir 'Autodesk.Inventor.Interop.xml') -Force
            }
            $sourceText = @(
                "Inventor year: $year"
                "Assembly version: $([System.Reflection.AssemblyName]::GetAssemblyName($target).Version)"
                "SHA256: $hash"
                "Source: official Autodesk Inventor $year installer"
                "Usage: build reference only; do not deploy with Expert Export."
            ) -join [Environment]::NewLine
            [System.IO.File]::WriteAllText((Join-Path $yearDir 'source.txt'), $sourceText, [System.Text.UTF8Encoding]::new($false))
            Add-Line "  SAVED: $target"
            Add-Line "  SHA256: $hash"
            Add-Line "  PROJECT COPY: $projectDir"
            $manifest.Add([pscustomobject]@{ Year = $year; Status = 'PRESENT'; SHA256 = $hash; Source = "official Autodesk Inventor $year installer" })
        }
        else {
            $note = "Inventor $year Interop is missing. Run fetch_legacy_interop_v2.ps1 -Year $year or copy Autodesk.Inventor.Interop.dll from an installed Inventor $year machine."
            [System.IO.File]::WriteAllText((Join-Path $yearDir 'README.txt'), $note, [System.Text.UTF8Encoding]::new($false))
            Add-Line '  STATUS: MISSING'
            Add-Line "  NEXT: fetch_legacy_interop_v2.ps1 -Year $year"
            $manifest.Add([pscustomobject]@{ Year = $year; Status = 'MISSING'; SHA256 = ''; Source = '' })
        }
    }

    $manifest | Export-Csv -LiteralPath (Join-Path $archive 'manifest.csv') -NoTypeInformation -Encoding UTF8
    $readme = @'
# Expert Export Interop Archive

This folder stores permanent build references for Autodesk Inventor Interop assemblies.

## Folders

- 2022 ... 2027: one folder per Inventor year
- _downloads: temporary official Autodesk ZIP downloads
- manifest.csv: current archive status and SHA256 hashes

## Rules

- net48 uses Inventor 2022 when present, otherwise Inventor 2023 fallback.
- net8.0-windows uses Inventor 2025.
- net10.0-windows uses Inventor 2027.
- Interop DLLs are build references only and must not be deployed with Expert Export.
- Runtime compatibility still requires testing on each installed Inventor version.

## Missing 2022 or 2024

Run:

    pwsh -NoProfile -ExecutionPolicy Bypass -File .\scripts\installer\fetch_legacy_interop_v2.ps1 -Year 2022
    pwsh -NoProfile -ExecutionPolicy Bypass -File .\scripts\installer\fetch_legacy_interop_v2.ps1 -Year 2024

These commands download the official Autodesk installer parts and can require several GB of free disk space.
'@
    [System.IO.File]::WriteAllText((Join-Path $archive 'README.md'), $readme, [System.Text.UTF8Encoding]::new($false))

    Add-Line ''
    Add-Line "MANIFEST: $(Join-Path $archive 'manifest.csv')"
    Add-Line 'RESULT: PASS'
    Add-Line 'NEXT: Ako su 2022/2024 MISSING, pokreni fetch_legacy_interop_v2.ps1 za te godine.'
}
catch {
    Add-Line ''
    Add-Line 'RESULT: FAIL'
    Add-Line "ERROR: $($_.Exception.Message)"
}

$text = $report -join [Environment]::NewLine
Write-Output $text
if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) { Set-Clipboard -Value $text }
else { Write-Warning 'Set-Clipboard nije dostupan na ovoj masini.' }
