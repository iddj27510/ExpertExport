param()

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()

function Add-Line([string]$Text) {
    $report.Add($Text)
}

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
    Add-Line 'EXPERT EXPORT - VERIFY INTEROP MATRIX'
    Add-Line "Timestamp: $((Get-Date).ToString('o'))"
    Add-Line ''

    $root = Get-ProjectRoot
    $interopRoot = Join-Path $root 'lib\interop'
    Add-Line 'BUILD BASELINES'
    foreach ($year in 2022..2027) {
        $path = Join-Path $interopRoot ("$year\Autodesk.Inventor.Interop.dll")
        if (Test-Path -LiteralPath $path -PathType Leaf) {
            Add-Line "  INVENTOR $year REF: PRESENT"
            Add-Line "    PATH: $path"
            Add-Line "    SHA256: $((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash)"
        }
        else {
            Add-Line "  INVENTOR $year REF: NOT FOUND"
        }
    }

    Add-Line ''
    Add-Line 'INSTALLED INVENTOR VERSIONS'
    $installed = @()
    foreach ($year in 2022..2027) {
        $versionRoot = Join-Path 'C:\Program Files\Autodesk' ("Inventor $year")
        if (Test-Path -LiteralPath $versionRoot -PathType Container) {
            $installed += $year
            $exe = Join-Path $versionRoot 'Bin\Inventor.exe'
            Add-Line "  INVENTOR ${year}: INSTALLED"
            Add-Line "    EXE: $(if (Test-Path -LiteralPath $exe -PathType Leaf) { $exe } else { 'NOT FOUND' })"
            foreach ($relative in @('Bin\Public Assemblies\Autodesk.Inventor.Interop.dll', 'Bin\Autodesk.Inventor.Interop.dll')) {
                $candidate = Join-Path $versionRoot $relative
                if (Test-Path -LiteralPath $candidate -PathType Leaf) {
                    Add-Line "    INTEROP: $candidate"
                    Add-Line "    SHA256: $((Get-FileHash -LiteralPath $candidate -Algorithm SHA256).Hash)"
                }
            }
        }
        else {
            Add-Line "  INVENTOR ${year}: NOT INSTALLED"
        }
    }

    Add-Line ''
    Add-Line 'PUBLISH ARTIFACTS'
    foreach ($tfm in @('net48', 'net8.0-windows', 'net10.0-windows')) {
        $path = Join-Path $root ("artifacts\publish\$tfm\InventorExport.MainAddIn.dll")
        if (Test-Path -LiteralPath $path -PathType Leaf) {
            Add-Line "  ${tfm}: PRESENT | SHA256=$((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash)"
        }
        else {
            Add-Line "  ${tfm}: NOT PUBLISHED"
        }
    }

    Add-Line ''
    Add-Line "INSTALLED INVENTOR YEARS: $($installed -join ', ')"
    Add-Line 'RESULT: PASS'
    Add-Line 'NEXT: Pokreni publish_interop.ps1. Runtime dokaz postoji samo za instalirane Inventor verzije.'
}
catch {
    Add-Line ''
    Add-Line 'RESULT: FAIL'
    Add-Line "ERROR: $($_.Exception.Message)"
}

$text = $report -join [Environment]::NewLine
Write-Output $text
if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) {
    Set-Clipboard -Value $text
}
else {
    Write-Warning 'Set-Clipboard nije dostupan na ovoj masini.'
}
