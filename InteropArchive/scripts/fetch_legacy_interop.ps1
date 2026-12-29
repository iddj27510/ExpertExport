param(
    [Parameter(Mandatory)]
    [ValidateSet(2022, 2024)]
    [int]$Year,

    [switch]$KeepInstallers
)

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()

function Add-Line([string]$Text) { $report.Add($Text) }

try {
    Add-Line "EXPERT EXPORT - FETCH LEGACY INTEROP $Year"
    Add-Line "Timestamp: $((Get-Date).ToString('o'))"
    Add-Line ''

    $base = 'D:\Projects\Autodesk\Add-in'
    $archive = Join-Path $base 'InteropArchive'
    $project = Join-Path $base 'ExpertExport'
    $installerDir = Join-Path $archive ("_installers\" + $Year)
    $extractDir = Join-Path $archive ("_extracted\" + $Year + "-" + (Get-Date -Format 'yyyyMMdd-HHmmss'))
    [System.IO.Directory]::CreateDirectory($installerDir) | Out-Null
    [System.IO.Directory]::CreateDirectory($extractDir) | Out-Null

    $config = @{
        2022 = @{
            Guid = '15FAE334-7AC7-3147-BA02-CD075026EA49'
            ExpectedMajor = 26
            Parts = 3
        }
        2024 = @{
            Guid = '0B739F57-E75B-3A3D-B2A3-BFB7B2346754'
            ExpectedMajor = 28
            Parts = 3
        }
    }[$Year]

    Add-Line "INSTALLER FOLDER: $installerDir"
    Add-Line "EXTRACT FOLDER: $extractDir"
    Add-Line 'WARNING: Ovaj korak moze preuzeti nekoliko GB i trajati nekoliko minuta.'

    $parts = @()
    for ($part = 1; $part -le $config.Parts; $part++) {
        $name = "Inventor_Pro_${Year}_English_Win_64bit_Dlm_{0:D3}_{1:D3}.sfx.exe" -f $part, $config.Parts
        $url = "https://dds.autodesk.com/NetSWDLD/$Year/INVPROSA/$($config.Guid)/SFX/$name"
        $target = Join-Path $installerDir $name
        Add-Line ''
        Add-Line "DOWNLOAD PART $part/$($config.Parts): $url"
        if (-not (Test-Path -LiteralPath $target -PathType Leaf)) {
            Invoke-WebRequest -Uri $url -OutFile $target -UseBasicParsing
        }
        $size = (Get-Item -LiteralPath $target).Length
        Add-Line "  SAVED: $target | BYTES=$size"
        $parts += $target
    }

    Add-Line ''
    Add-Line 'EXTRACT: pokrecem Autodesk SFX bez instalacije (-suppresslaunch -d).'
    $arguments = '-suppresslaunch -d "' + $extractDir + '"'
    $process = Start-Process -FilePath $parts[0] -ArgumentList $arguments -Wait -PassThru
    Add-Line "  EXIT CODE: $($process.ExitCode)"

    $found = Get-ChildItem -LiteralPath $extractDir -Filter 'Autodesk.Inventor.Interop.dll' -Recurse -File -ErrorAction SilentlyContinue |
        Where-Object {
            try { [System.Reflection.AssemblyName]::GetAssemblyName($_.FullName).Version.Major -eq $config.ExpectedMajor }
            catch { $false }
        } |
        Select-Object -First 1

    if ($null -eq $found) {
        throw "Interop DLL za Inventor $Year nije pronadjen nakon extract-a. Proveri da li su svi delovi instalatera bili u istom folderu."
    }

    $hash = (Get-FileHash -LiteralPath $found.FullName -Algorithm SHA256).Hash
    $yearDir = Join-Path $archive ([string]$Year)
    $projectDir = Join-Path $project ('lib\interop\' + $Year)
    [System.IO.Directory]::CreateDirectory($yearDir) | Out-Null
    [System.IO.Directory]::CreateDirectory($projectDir) | Out-Null

    $dllTarget = Join-Path $yearDir 'Autodesk.Inventor.Interop.dll'
    Copy-Item -LiteralPath $found.FullName -Destination $dllTarget -Force
    Copy-Item -LiteralPath $dllTarget -Destination (Join-Path $projectDir 'Autodesk.Inventor.Interop.dll') -Force

    $xmlSource = Join-Path $found.DirectoryName 'Autodesk.Inventor.Interop.xml'
    if (Test-Path -LiteralPath $xmlSource -PathType Leaf) {
        Copy-Item -LiteralPath $xmlSource -Destination (Join-Path $yearDir 'Autodesk.Inventor.Interop.xml') -Force
        Copy-Item -LiteralPath $xmlSource -Destination (Join-Path $projectDir 'Autodesk.Inventor.Interop.xml') -Force
    }

    $source = @(
        "Inventor year: $Year"
        "Assembly version: $([System.Reflection.AssemblyName]::GetAssemblyName($dllTarget).Version)"
        "SHA256: $hash"
        "Source: official Autodesk Inventor $Year installer"
        "Installer GUID: $($config.Guid)"
        "Usage: build reference only; do not deploy with Expert Export."
    ) -join [Environment]::NewLine
    [System.IO.File]::WriteAllText((Join-Path $yearDir 'source.txt'), $source, [System.Text.UTF8Encoding]::new($false))

    Add-Line ''
    Add-Line "FOUND: $($found.FullName)"
    Add-Line "SAVED: $dllTarget"
    Add-Line "SHA256: $hash"
    Add-Line "PROJECT COPY: $projectDir"

    if (-not $KeepInstallers) {
        Add-Line ''
        Add-Line 'CLEANUP: brisem installere i extract folder da ne trose disk.'
        Remove-Item -LiteralPath $installerDir -Recurse -Force -ErrorAction SilentlyContinue
        Remove-Item -LiteralPath $extractDir -Recurse -Force -ErrorAction SilentlyContinue
    }

    Add-Line ''
    Add-Line 'RESULT: PASS'
    Add-Line 'NEXT: Pokreni ensure_interop_archive.ps1 pa publish_interop.ps1.'
}
catch {
    Add-Line ''
    Add-Line 'RESULT: FAIL'
    Add-Line "ERROR: $($_.Exception.Message)"
    Add-Line 'NEXT: Proveri slobodan prostor i da li su svi delovi instalatera skinuti.'
}

$text = $report -join [Environment]::NewLine
Write-Output $text
if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) { Set-Clipboard -Value $text }
else { Write-Warning 'Set-Clipboard nije dostupan na ovoj masini.' }
