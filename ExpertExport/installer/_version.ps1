function Get-CsprojProperty {
    [CmdletBinding()]
    param([Parameter(Mandatory = $true)][string]$Path, [Parameter(Mandatory = $true)][string]$Name)
    if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) { throw "Project file not found: $Path" }
    $text = [System.IO.File]::ReadAllText($Path)
    $match = [regex]::Match($text, "(?m)<$([regex]::Escape($Name))>([^<]+)</$([regex]::Escape($Name))>")
    if (-not $match.Success) { throw "Property $Name not found in $Path" }
    return $match.Groups[1].Value.Trim()
}

function Get-ExpertExportVersion {
    [CmdletBinding()]
    param([Parameter(Mandatory = $true)][string]$Root)
    $project = Join-Path $Root 'src/MainAddIn/InventorExport.MainAddIn.csproj'
    return Get-CsprojProperty -Path $project -Name 'Version'
}

function Assert-ExpertExportVersionConsistency {
    [CmdletBinding()]
    param([Parameter(Mandatory = $true)][string]$Root)
    $version = Get-ExpertExportVersion -Root $Root
    if ($version -notmatch '^\d+\.\d+\.\d+$') { throw "Unsupported product version format: $version" }
    $assemblyVersion = "$version.0"
    $projects = @(
    'src/Common/Core/InventorExport.Core.csproj',
    'src/Common/UI/InventorExport.UI.csproj',
    'src/Features/Engines/InventorExport.Engines.csproj',
    'src/MainAddIn/InventorExport.MainAddIn.csproj',
    'src/MainAddIn/InventorExport.MainAddIn.csproj'
)
    foreach ($relative in $projects) {
        $path = Join-Path $Root $relative
        foreach ($property in @('Version', 'AssemblyVersion', 'FileVersion')) {
            $actual = Get-CsprojProperty -Path $path -Name $property
            $expected = if ($property -eq 'Version') { $version } else { $assemblyVersion }
            if ($actual -ne $expected) { throw "$relative has $property=$actual; expected $expected" }
        }
    }

    $checks = @(
        @{ Path = 'src/MainAddIn/AddInDefinition.cs'; Pattern = '(?m)public const string Version = "([^"]+)"'; Expected = $version },
        @{ Path = 'src/MainAddIn/app.manifest'; Pattern = 'assemblyIdentity version="([^"]+)"'; Expected = $assemblyVersion },
        @{ Path = 'installer/ExpertExport.iss'; Pattern = '(?m)^\s*#define\s+MyAppVersion\s+"([^"]+)"'; Expected = $version },
        @{ Path = 'installer/ExpertExport.version'; Pattern = '^\s*(\d+\.\d+\.\d+)\s*$'; Expected = $version },
        @{ Path = 'installer/wix/ExpertExport.wxs'; Pattern = '<Product\b[^>]*\bVersion="([^"]+)"'; Expected = $assemblyVersion },
        @{ Path = 'src/Common/UI/MainWindow.xaml'; Pattern = 'Title="Expert Export ([^"]+)"'; Expected = $version }
    )
    foreach ($check in $checks) {
        $path = Join-Path $Root $check.Path
        if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Version check file not found: $path" }
        $text = [System.IO.File]::ReadAllText($path)
        $match = [regex]::Match($text, $check.Pattern)
        if (-not $match.Success) { throw "Version marker not found in $path" }
        if ($match.Groups[1].Value -ne $check.Expected) { throw "$($check.Path) version=$($match.Groups[1].Value); expected $($check.Expected)" }
    }
    $manifestFiles = @('ExpertExport.Inventor.addin') + @(2022..2027 | ForEach-Object { "installer/manifests/ExpertExport-$_.addin" })
    foreach ($relative in $manifestFiles) {
        $path = Join-Path $Root $relative
        if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Manifest file not found: $path" }
        $text = [System.IO.File]::ReadAllText($path)
        $match = [regex]::Match($text, '<Assembly>([^<]+)</Assembly>')
        if (-not $match.Success) { throw "Assembly marker not found in $relative" }
        if ($match.Groups[1].Value -ne 'InventorExport.MainAddIn.dll') { throw "$relative assembly=$($match.Groups[1].Value); expected=InventorExport.MainAddIn.dll" }
    }
    return $version
}