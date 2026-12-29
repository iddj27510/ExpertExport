param()

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()

function Add-Line([string]$Text) { $report.Add($Text) }

function Get-ProjectRoot {
    $candidate = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
    if (Test-Path -LiteralPath (Join-Path $candidate 'ExpertExport.sln') -PathType Leaf) { return $candidate }

    $knownRoot = 'D:\Projects\Autodesk\Add-in\ExpertExport'
    if (Test-Path -LiteralPath (Join-Path $knownRoot 'ExpertExport.sln') -PathType Leaf) { return $knownRoot }

    $addInBase = 'D:\Projects\Autodesk\Add-in'
    if (Test-Path -LiteralPath $addInBase -PathType Container) {
        $found = Get-ChildItem -LiteralPath $addInBase -Filter 'ExpertExport.sln' -File -Recurse -Depth 4 -ErrorAction SilentlyContinue |
            Select-Object -First 1
        if ($null -ne $found) { return $found.DirectoryName }
    }

    if (Test-Path -LiteralPath (Join-Path (Get-Location).Path 'ExpertExport.sln') -PathType Leaf) { return (Get-Location).Path }
    throw 'ExpertExport.sln nije pronadjen. Proveri da li projekat postoji u D:\Projects\Autodesk\Add-in\ExpertExport.'
}

try {
    Add-Line 'EXPERT EXPORT - DEPLOY INTEROP MATRIX V3'
    Add-Line "Timestamp: $((Get-Date).ToString('o'))"
    Add-Line ''

    $root = Get-ProjectRoot
    $tfmByYear = @{
        2022 = 'net48'; 2023 = 'net48'; 2024 = 'net48'
        2025 = 'net8.0-windows'; 2026 = 'net8.0-windows'; 2027 = 'net10.0-windows'
    }

    $targets = @()
    foreach ($year in 2022..2027) {
        $exe = Join-Path 'C:\Program Files\Autodesk' ("Inventor $year\Bin\Inventor.exe")
        $source = Join-Path $root ("artifacts\publish\" + $tfmByYear[$year])
        if (Test-Path -LiteralPath $exe -PathType Leaf) {
            if (-not (Test-Path -LiteralPath $source -PathType Container)) {
                Add-Line "INVENTOR ${year}: INSTALLED, ALI PUBLISH FOLDER NE POSTOJI: $source"
                continue
            }
            $targets += [pscustomobject]@{
                Year = $year
                Exe = $exe
                Tfm = $tfmByYear[$year]
                Source = $source
                Destination = Join-Path 'C:\ProgramData\Autodesk\ApplicationPlugins' ("ExpertExport-$year")
            }
        }
        else {
            Add-Line "INVENTOR ${year}: NOT INSTALLED"
        }
    }

    if ($targets.Count -eq 0) { throw 'Nema ni jedne instalirane Inventor verzije sa odgovarajucim publish artefaktima.' }

    Get-Process Inventor -ErrorAction SilentlyContinue | Stop-Process -Force
    Start-Sleep -Seconds 3

    $backupRoot = Join-Path $root ('backups\deploy-matrix-' + (Get-Date -Format 'yyyyMMdd-HHmmss'))
    [System.IO.Directory]::CreateDirectory($backupRoot) | Out-Null
    Add-Line "BACKUP ROOT: $backupRoot"

    $legacy = Join-Path 'C:\ProgramData\Autodesk\ApplicationPlugins' 'ExpertExport'
    if (Test-Path -LiteralPath $legacy -PathType Container) {
        Move-Item -LiteralPath $legacy -Destination (Join-Path $backupRoot 'ExpertExport-legacy')
        Add-Line 'LEGACY FOLDER BACKED UP: ExpertExport'
    }

    foreach ($target in $targets) {
        Add-Line ''
        Add-Line "DEPLOY: Inventor $($target.Year) | $($target.Tfm)"
        if (Test-Path -LiteralPath $target.Destination -PathType Container) {
            Move-Item -LiteralPath $target.Destination -Destination (Join-Path $backupRoot ("ExpertExport-$($target.Year)"))
        }
        [System.IO.Directory]::CreateDirectory($target.Destination) | Out-Null

        $excluded = @('Autodesk.Inventor.Interop.dll', 'stdole.dll')
        Get-ChildItem -LiteralPath $target.Source -File |
            Where-Object { $_.Name -notin $excluded -and $_.Extension -ne '.pdb' } |
            ForEach-Object { Copy-Item -LiteralPath $_.FullName -Destination (Join-Path $target.Destination $_.Name) -Force }

        $manifestSource = Join-Path $target.Source 'ExpertExport.Inventor.addin'
        $manifestTarget = Join-Path $target.Destination 'ExpertExport.Inventor.addin'
        [xml]$manifest = Get-Content -LiteralPath $manifestSource -Raw
        $inventorVersion = $target.Year - 2000
        $manifest.Addin.SupportedSoftwareVersionGreaterThan = "$($inventorVersion - 1).."
        $manifest.Save($manifestTarget)

        $required = @(
            'ExpertExport.Inventor.addin', 'InventorExport.MainAddIn.dll',
            'InventorExport.Core.dll', 'InventorExport.UI.dll',
            'InventorExport.Engines.dll'
        )
        if ($target.Tfm -ne 'net48') { $required += 'InventorExport.MainAddIn.deps.json' }

        foreach ($name in $required) {
            $sourcePath = Join-Path $target.Source $name
            $targetPath = Join-Path $target.Destination $name
            if (-not (Test-Path -LiteralPath $targetPath -PathType Leaf)) { throw "Nedostaje deploy fajl: $name" }
            if ($name -ne 'ExpertExport.Inventor.addin') {
                $sourceHash = (Get-FileHash -LiteralPath $sourcePath -Algorithm SHA256).Hash
                $targetHash = (Get-FileHash -LiteralPath $targetPath -Algorithm SHA256).Hash
                if ($sourceHash -ne $targetHash) { throw "Deploy hash mismatch: $name" }
                Add-Line "  VERIFIED: $name | SHA256=$targetHash"
            }
        }
        Add-Line "  DESTINATION: $($target.Destination)"
        Add-Line "  MANIFEST RANGE: greater than $($inventorVersion - 1).. (per-version plugin folder)"
    }

    Add-Line ''
    Add-Line 'RESULT: PASS'
    Add-Line 'NEXT: Otvori Inventor i pokreni runtime_check.ps1 za svaku instaliranu verziju.'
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
