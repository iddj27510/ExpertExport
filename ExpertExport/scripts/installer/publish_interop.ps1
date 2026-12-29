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

function Invoke-CheckedDotNet {
    param(
        [Parameter(Mandatory)][string]$Name,
        [Parameter(Mandatory)][string[]]$Arguments
    )

    Add-Line ''
    Add-Line "STEP: $Name"
    $output = @(& dotnet @Arguments 2>&1)
    $exitCode = $LASTEXITCODE
    $text = ($output | ForEach-Object { "$_" }) -join [Environment]::NewLine
    $visible = ($text -split '\r?\n' | Where-Object { $_ -notmatch '^\s*$' -and $_ -notmatch 'Time Elapsed' }) -join [Environment]::NewLine
    if ($visible) { Add-Line $visible }

    if ($exitCode -ne 0) { throw "$Name failed: exit $exitCode" }
    $warnings = @($text -split '\r?\n' | Where-Object { $_ -match ':\s*warning\s+[A-Z]+\d+:' })
    if ($warnings.Count -gt 0) { throw "$Name produced $($warnings.Count) warning(s)." }
    Add-Line 'STEP RESULT: PASS'
}

try {
    Add-Line 'EXPERT EXPORT - PUBLISH WITH INTEROP BASELINES'
    Add-Line "Timestamp: $((Get-Date).ToString('o'))"
    Add-Line ''

    $root = Get-ProjectRoot
    $solution = Join-Path $root 'ExpertExport.sln'
    $project = Join-Path $root 'src\MainAddIn\InventorExport.MainAddIn.csproj'
    if (-not (Test-Path -LiteralPath $project -PathType Leaf)) { throw "AddIn projekat nije pronadjen: $project" }

    $requiredBaselines = @{
        'net8.0-windows' = 'lib\interop\2025\Autodesk.Inventor.Interop.dll'
        'net10.0-windows' = 'lib\interop\2027\Autodesk.Inventor.Interop.dll'
    }
    foreach ($tfm in $requiredBaselines.Keys) {
        $path = Join-Path $root $requiredBaselines[$tfm]
        if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
            throw "Nedostaje Interop baseline za $tfm`: $path. Pokreni prvo install_interop_baselines.ps1."
        }
        Add-Line "INTEROP BASELINE: $tfm | $path | SHA256=$((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash)"
    }

    $net48 = Join-Path $root 'lib\interop\2022\Autodesk.Inventor.Interop.dll'
    if (Test-Path -LiteralPath $net48 -PathType Leaf) {
        Add-Line "INTEROP BASELINE: net48 | $net48 | SHA256=$((Get-FileHash -LiteralPath $net48 -Algorithm SHA256).Hash)"
    }
    elseif (Test-Path -LiteralPath (Join-Path $root 'lib\interop\2023\Autodesk.Inventor.Interop.dll') -PathType Leaf) {
        $net48Fallback = Join-Path $root 'lib\interop\2023\Autodesk.Inventor.Interop.dll'
        Add-Line "INTEROP BASELINE: net48 <- Inventor 2023 FALLBACK; Inventor 2022 NOT VERIFIED | SHA256=$((Get-FileHash -LiteralPath $net48Fallback -Algorithm SHA256).Hash)"
    }
    else {
        Add-Line 'INTEROP BASELINE: net48 <- NOT VERIFIED; fallback lib DLL will be used.'
    }

    Invoke-CheckedDotNet 'Clean Release' @('clean', $solution, '-c', 'Release', '--verbosity', 'minimal')

    foreach ($tfm in @('net48', 'net8.0-windows', 'net10.0-windows')) {
        $out = Join-Path $root ("artifacts\publish\" + $tfm)
        Invoke-CheckedDotNet "Publish $tfm" @(
            'publish', $project, '-c', 'Release', '-f', $tfm,
            '-o', $out, '--verbosity', 'minimal'
        )

        $required = @(
            'InventorExport.MainAddIn.dll', 'InventorExport.Core.dll',
            'InventorExport.UI.dll', 'InventorExport.Engines.dll',
            'ExpertExport.Inventor.addin'
        )
        if ($tfm -ne 'net48') { $required += 'InventorExport.MainAddIn.deps.json' }

        foreach ($name in $required) {
            $path = Join-Path $out $name
            if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Nedostaje: $tfm\$name" }
            Add-Line "VERIFIED: $tfm\$name | SHA256=$((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash)"
        }
    }

    Add-Line ''
    Add-Line 'RESULT: PASS'
    if (Test-Path -LiteralPath $net48 -PathType Leaf) {
        Add-Line 'NEXT: Pokreni deploy.ps1.'
    }
    else {
        Add-Line 'NEXT: 2025/2026/2027 build je spreman. Za 2022-2024 dodaj lib\interop\2022\Autodesk.Inventor.Interop.dll pa ponovi publish.'
    }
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
