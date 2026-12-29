[CmdletBinding()]
param(
    [string]$Repo = 'D:\projects\Autodesk\Add-in\ExpertExport',
    [string]$OutputRoot = 'D:\projects\Autodesk\Add-in\evidence\Version-Inventory',
    [string]$ExpectedHead = ''
)

$ErrorActionPreference = 'Stop'
$report = New-Object System.Collections.Generic.List[string]

function Add-Report([string]$Key, [string]$Value) {
    $report.Add("$Key`: $Value")
}

try {
    $stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
    Add-Report 'ACTION' "Inventory Expert Export version fields | $stamp"
    Add-Report 'VERIFY' 'HEAD, clean tree, version-bearing source and installer files; no changes'

    if (-not (Test-Path -LiteralPath $Repo)) { throw "Repository not found: $Repo" }
    $head = (& git -C $Repo rev-parse HEAD).Trim()
    if ($ExpectedHead -and $head -ne $ExpectedHead) { throw "HEAD mismatch: expected $ExpectedHead, got $head" }
    $status = @(& git -C $Repo status --porcelain)
    if ($LASTEXITCODE -ne 0) { throw "git status failed: $($status -join ' | ')" }
    if ($status.Count -gt 0) { throw "Working tree is not clean: $($status -join ' | ')" }
    Add-Report 'BASELINE' "HEAD=$head CLEAN=YES"

    $files = @()
    $files += @(Get-ChildItem -LiteralPath $Repo -Recurse -File -Filter 'AddInDefinition.cs' -ErrorAction SilentlyContinue)
    $files += @(Get-ChildItem -LiteralPath $Repo -Recurse -File -Include '*.csproj', '*.props', '*.targets' -ErrorAction SilentlyContinue)
    $files += @(Get-ChildItem -LiteralPath $Repo -Recurse -File -Filter '*.iss' -ErrorAction SilentlyContinue)
    $files += @(Get-ChildItem -LiteralPath $Repo -Recurse -File -Filter '*.wxs' -ErrorAction SilentlyContinue)
    $files += @(Get-ChildItem -LiteralPath $Repo -Recurse -File -Filter 'package.json' -ErrorAction SilentlyContinue | Where-Object { $_.FullName -notmatch '\\node_modules\\' })
    $files = @($files | Sort-Object FullName -Unique)

    $inventory = @()
    foreach ($file in $files) {
        $relative = $file.FullName.Substring($Repo.Length).TrimStart('\')
        $lines = @(Get-Content -LiteralPath $file.FullName -ErrorAction SilentlyContinue)
        for ($index = 0; $index -lt $lines.Count; $index++) {
            $line = $lines[$index]
            $matches = @()
            if ($file.Name -eq 'AddInDefinition.cs') {
                $matches += [regex]::Matches($line, '(?:Version|AssemblyVersion|FileVersion)\s*(?:=>|=)\s*"([^"]+)"')
            }
            elseif ($file.Extension -in '.csproj', '.props', '.targets') {
                $matches += [regex]::Matches($line, '<(Version|AssemblyVersion|FileVersion|ProductVersion)>([^<]+)</\1>')
            }
            elseif ($file.Extension -eq '.iss') {
                $matches += [regex]::Matches($line, '(?:#define\s+AppVersion|AppVersion\s*=)\s*"?([^"\r\n]+)"?')
            }
            elseif ($file.Extension -eq '.wxs') {
                $matches += [regex]::Matches($line, 'Version\s*=\s*"([^"]+)"')
            }
            elseif ($file.Name -eq 'package.json') {
                $matches += [regex]::Matches($line, '"version"\s*:\s*"([^"]+)"')
            }
            foreach ($match in $matches) {
                $value = if ($match.Groups.Count -ge 3) { $match.Groups[2].Value.Trim() } else { $match.Groups[1].Value.Trim() }
                $inventory += [pscustomobject]@{
                    file = $relative
                    line = $index + 1
                    value = $value
                    text = $line.Trim()
                }
            }
        }
    }

    $outputDirectory = Join-Path $OutputRoot $stamp
    New-Item -ItemType Directory -Path $outputDirectory -Force | Out-Null
    $result = [ordered]@{
        timestamp_utc = (Get-Date).ToUniversalTime().ToString('o')
        repo_head = $head
        target_version = '0.1.0'
        file_count = @($files).Count
        inventory = @($inventory)
        changed_files = @()
        result = 'PASS'
        notes = 'Read-only inventory. No version values were changed.'
    }
    $result | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $outputDirectory 'version-inventory.json') -Encoding UTF8
    @($inventory) | Export-Csv -LiteralPath (Join-Path $outputDirectory 'version-inventory.csv') -NoTypeInformation -Encoding UTF8

    Add-Report 'OUTPUT_DIRECTORY' $outputDirectory
    Add-Report 'FILES_SCANNED' [string]@($files).Count
    Add-Report 'VERSION_FIELDS' [string]@($inventory).Count
    if (@($inventory).Count -gt 0) {
        Add-Report 'VALUES' ((@($inventory) | Select-Object -ExpandProperty value -Unique) -join ', ')
    }
    Add-Report 'RESULT' 'PASS'
    Add-Report 'FINAL_HEAD' $head
    Add-Report 'FINAL_STATUS' 'CLEAN'
    Add-Report 'ERROR' 'NONE'
    Add-Report 'CHANGED_FILES' 'NONE'
    Add-Report 'NEXT' 'Review version-inventory.json before applying the 0.1.0 version bump.'
}
catch {
    Add-Report 'RESULT' 'ERROR'
    Add-Report 'ERROR' $_.Exception.Message
    Add-Report 'NEXT' 'Send clipboard output; no version values were changed.'
}

$text = $report -join [Environment]::NewLine
$text | Set-Clipboard
Write-Output $text
Write-Output 'CLIPBOARD: PASS'
