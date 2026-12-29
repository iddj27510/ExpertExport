[CmdletBinding()]
param(
    [string]$OutputDir = 'D:\www',
    [int]$LogDays = 14,
    [long]$MaxLogBytesPerFile = 2MB,
    [long]$MaxTotalLogBytes = 10MB,
    [switch]$IncludeSettingsSummary
)

$ErrorActionPreference = 'Stop'
$stamp = Get-Date -Format 'yyyyMMdd-HHmmss-fff'
$report = [System.Collections.Generic.List[string]]::new()
$errors = [System.Collections.Generic.List[string]]::new()
$stage = $null
$zipPath = $null

function Add-Report([string]$section, [string]$value) {
    $report.Add(('{0}: {1}' -f $section, $value))
}
function Add-Error([string]$value) {
    $errors.Add($value)
    Add-Report 'ERROR' $value
}
function Copy-WithLimit([string]$Source, [string]$Destination, [long]$Limit) {
    $inputStream = [IO.File]::Open($Source, [IO.FileMode]::Open, [IO.FileAccess]::Read, [IO.FileShare]::ReadWrite)
    $outputStream = [IO.File]::Open($Destination, [IO.FileMode]::CreateNew, [IO.FileAccess]::Write, [IO.FileShare]::None)
    try {
        $buffer = [byte[]]::new(81920)
        $remaining = $Limit
        while ($remaining -gt 0) {
            $read = $inputStream.Read($buffer, 0, [int][Math]::Min($buffer.Length, $remaining))
            if ($read -le 0) { break }
            $outputStream.Write($buffer, 0, $read)
            $remaining -= $read
        }
        return $outputStream.Length
    }
    finally {
        $outputStream.Dispose()
        $inputStream.Dispose()
    }
}
function Get-SafeSettingsSummary([string]$path) {
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { return 'SETTINGS: NOT FOUND' }
    $raw = [IO.File]::ReadAllText($path)
    $safeKeys = 'SchemaVersion|UserLevel|AutoCollect|KeepFlatPattern|EnableLogging|LogLevel|SourceMode|IncludeSubfolders|IncludeAssemblies|DxfVersion|OuterProfileLayer|InteriorProfilesLayer'
    $matches = [regex]::Matches($raw, '"(' + $safeKeys + ')"\s*:\s*("(?:\\.|[^"\\])*"|true|false|-?\d+)', [System.Text.RegularExpressions.RegexOptions]::IgnoreCase)
    if ($matches.Count -eq 0) { return 'SETTINGS: PRESENT, NO SAFE VALUES PARSED' }
    return (($matches | ForEach-Object { $_.Groups[1].Value + '=' + $_.Groups[2].Value }) -join "`r`n")
}

try {
    Add-Report 'ACTION' "Collect Expert Export support logs | $stamp"
    Add-Report 'VERIFY' 'logs, environment, manifests, safe settings summary, ZIP hashes'

    if (-not (Test-Path -LiteralPath $OutputDir -PathType Container)) {
        New-Item -ItemType Directory -Path $OutputDir -Force | Out-Null
    }
    $stage = Join-Path $env:TEMP ("ExpertExport-Support-" + $stamp + "-" + [guid]::NewGuid().ToString('N').Substring(0, 8))
    New-Item -ItemType Directory -Path $stage -Force | Out-Null

    $logRoots = @(
        (Join-Path $env:LOCALAPPDATA 'ExpertExport\logs'),
        $env:TEMP
    ) | Where-Object { -not [string]::IsNullOrWhiteSpace($_) -and (Test-Path -LiteralPath $_ -PathType Container) } | Select-Object -Unique
    $logs = @($logRoots | ForEach-Object {
        Get-ChildItem -LiteralPath $_ -Filter 'ExpertExport*.log' -File -ErrorAction SilentlyContinue
    } | Where-Object { $_.LastWriteTimeUtc -ge (Get-Date).ToUniversalTime().AddDays(-$LogDays) } |
        Group-Object Name | ForEach-Object { $_.Group | Sort-Object LastWriteTimeUtc -Descending | Select-Object -First 1 } |
        Sort-Object LastWriteTimeUtc -Descending)
    $logDir = Join-Path $stage 'logs'
    New-Item -ItemType Directory -Path $logDir -Force | Out-Null
    $totalLogBytes = 0L
    $copiedLogs = 0
    foreach ($log in $logs) {
        $remaining = $MaxTotalLogBytes - $totalLogBytes
        if ($remaining -le 0) {
            Add-Report 'WARNING' 'TOTAL_LOG_SIZE_LIMIT_REACHED'
            break
        }
        $limit = [Math]::Min($MaxLogBytesPerFile, $remaining)
        $destination = Join-Path $logDir $log.Name
        $totalLogBytes += Copy-WithLimit $log.FullName $destination $limit
        $copiedLogs++
        if ($log.Length -gt $limit) { Add-Report 'WARNING' ("LOG_TRUNCATED: {0}" -f $log.Name) }
    }
    Add-Report 'LOGS' ("count={0} copied={1} days={2} max_file={3} max_total={4}" -f $logs.Count, $copiedLogs, $LogDays, $MaxLogBytesPerFile, $MaxTotalLogBytes)
    if ($logs.Count -eq 0) { Add-Report 'WARNING' 'NO_RECENT_LOGS' }

    $envLines = [System.Collections.Generic.List[string]]::new()
    $envLines.Add('GeneratedUtc=' + [DateTime]::UtcNow.ToString('o'))
    $envLines.Add('PowerShell=' + $PSVersionTable.PSVersion.ToString())
    $os = Get-CimInstance -ClassName Win32_OperatingSystem -ErrorAction SilentlyContinue
    if ($os) {
        $envLines.Add('Windows=' + $os.Caption)
        $envLines.Add('WindowsVersion=' + $os.Version)
        $envLines.Add('OSArchitecture=' + $os.OSArchitecture)
    }

    $releaseRoot = 'HKLM:\SOFTWARE\Autodesk\Inventor\Releases'
    if (Test-Path -LiteralPath $releaseRoot) {
        $releases = @(Get-ChildItem -LiteralPath $releaseRoot -ErrorAction SilentlyContinue | Sort-Object Name)
        foreach ($release in $releases) {
            $props = Get-ItemProperty -LiteralPath $release.PSPath -ErrorAction SilentlyContinue
            $version = if ($props -and $props.ProductVersion) { $props.ProductVersion } elseif ($props -and $props.Version) { $props.Version } else { 'UNKNOWN' }
            $envLines.Add('InventorRelease=' + $release.PSChildName + ';Version=' + $version)
        }
        if ($releases.Count -eq 0) { $envLines.Add('InventorRelease=NONE') }
    } else {
        $envLines.Add('InventorRelease=REGISTRY_ROOT_NOT_FOUND')
    }

    $pluginRoot = 'C:\ProgramData\Autodesk\ApplicationPlugins'
    $deployments = @()
    if (Test-Path -LiteralPath $pluginRoot) {
        $deployments = @(Get-ChildItem -LiteralPath $pluginRoot -Directory -Filter 'ExpertExport-*' -ErrorAction SilentlyContinue | Sort-Object Name)
        foreach ($deployment in $deployments) {
            $manifests = @(Get-ChildItem -LiteralPath $deployment.FullName -Filter '*.addin' -File -Recurse -ErrorAction SilentlyContinue)
            $envLines.Add('Deployment=' + $deployment.Name + ';Manifests=' + $manifests.Count)
            foreach ($manifest in $manifests) {
                $relative = $deployment.Name + '\' + $manifest.Name
                $dest = Join-Path (Join-Path $stage 'manifests') $relative
                New-Item -ItemType Directory -Path (Split-Path -Parent $dest) -Force | Out-Null
                Copy-Item -LiteralPath $manifest.FullName -Destination $dest -Force
            }
        }
        if ($deployments.Count -eq 0) { $envLines.Add('Deployment=NONE') }
    } else {
        $envLines.Add('Deployment=PLUGIN_ROOT_NOT_FOUND')
    }

    [IO.File]::WriteAllText((Join-Path $stage 'environment.txt'), ($envLines -join "`r`n"), (New-Object System.Text.UTF8Encoding($false)))

    if ($IncludeSettingsSummary) {
        $settingsPath = Join-Path $env:APPDATA 'ExpertExport\settings.json'
        $summary = Get-SafeSettingsSummary $settingsPath
        [IO.File]::WriteAllText((Join-Path $stage 'settings-summary.txt'), $summary, (New-Object System.Text.UTF8Encoding($false)))
        Add-Report 'SETTINGS' 'SAFE_SUMMARY_ONLY'
    } else {
        Add-Report 'SETTINGS' 'NOT_COLLECTED'
    }

    $files = @(Get-ChildItem -LiteralPath $stage -File -Recurse | Sort-Object FullName)
    $manifestRows = @($files | ForEach-Object {
        $relative = $_.FullName.Substring($stage.Length).TrimStart('\')
        [pscustomobject]@{
            RelativePath = $relative
            Length = $_.Length
            SHA256 = (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash
        }
    })
    $manifestRows | Export-Csv -LiteralPath (Join-Path $stage 'manifest.csv') -NoTypeInformation -Encoding UTF8

    $zipPath = Join-Path $OutputDir ("ExpertExport-Support-" + $stamp + ".zip")
    Compress-Archive -Path (Join-Path $stage '*') -DestinationPath $zipPath -Force
    if (-not (Test-Path -LiteralPath $zipPath -PathType Leaf)) { throw 'ZIP was not created.' }
    $zipHash = (Get-FileHash -LiteralPath $zipPath -Algorithm SHA256).Hash
    Add-Report 'ZIP' ([IO.Path]::GetFileName($zipPath))
    Add-Report 'ZIP_SHA256' $zipHash
    Add-Report 'RESULT' 'PASS'
    Add-Report 'BACKUP' 'NONE'
    Add-Report 'NEXT' 'Prilozi ZIP privatno support-u; ne objavljivati javno.'
} catch {
    Add-Error $_.Exception.Message
    Add-Report 'RESULT' 'ERROR'
    Add-Report 'BACKUP' 'NONE'
    Add-Report 'NEXT' 'Poslati clipboard izlaz i sacuvati staging folder ako postoji.'
} finally {
    if ($stage -and (Test-Path -LiteralPath $stage) -and -not $errors.Count) {
        Remove-Item -LiteralPath $stage -Recurse -Force -ErrorAction SilentlyContinue
    }
    if ($errors.Count -eq 0) { Add-Report 'ERROR' 'NONE' }
    $text = $report -join "`r`n"
    try {
        Set-Clipboard -Value ($text + "`r`nCLIPBOARD: PASS")
        Add-Report 'CLIPBOARD' 'PASS'
    } catch {
        Add-Report 'CLIPBOARD' 'UNAVAILABLE'
    }
    Write-Host ($report -join "`r`n")
}