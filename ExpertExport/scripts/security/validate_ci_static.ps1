#requires -Version 7.0
[CmdletBinding()]
param(
    [string]$Root = (Split-Path (Split-Path $PSScriptRoot -Parent) -Parent)
)

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
$exitCode = 1

function Add-Line([string]$Text) { $report.Add($Text) }

try {
    $root = (Resolve-Path -LiteralPath $Root).ProviderPath
    . (Join-Path $root 'installer/_version.ps1')
    $version = Assert-ExpertExportVersionConsistency -Root $root

    Add-Line 'EXPERT EXPORT - CI STATIC VALIDATION'
    Add-Line "Timestamp: $(Get-Date -Format o)"
    Add-Line "Version: $version"
    Add-Line 'ACTION: Verify version, required files, XML, PowerShell syntax, clipboard policy and source-only Git rules.'

    $required = @(
        'ExpertExport.sln',
        'ExpertExport.Inventor.addin',
        'src/MainAddIn/AddInDefinition.cs',
        'src/MainAddIn/InventorExport.MainAddIn.csproj',
        'src/Common/Core/InventorExport.Core.csproj',
        'src/Common/UI/InventorExport.UI.csproj',
        'src/Features/Engines/InventorExport.Engines.csproj',
        'src/Common/UI/MainWindow.xaml',
        'installer/ExpertExport.iss',
        'installer/wix/ExpertExport.wxs',
        'installer/wix/build_msi.ps1',
        'scripts/_common.ps1',
        'scripts/build/build_all.ps1',
        'scripts/installer/ci_package_release.ps1',
        'scripts/security/validate_ci_security.ps1',
        'scripts/security/validate_ci_static.ps1',
        'scripts/security/validate_powershell_policy.ps1',
        'scripts/docs/verify_documentation.ps1',
        'documents/README.txt',
        'documents/INDEX.md',
        'documents/HANDOFF.txt',
        'documents/ExpertExport-Status.txt',
        'documents/Release-Info.txt',
        'documents/CHANGELOG.md',
        '.github/workflows/ci.yml',
        '.github/workflows/codeql.yml',
        '.github/workflows/release.yml'
    )
    foreach ($relative in $required) {
        if (-not (Test-Path -LiteralPath (Join-Path $root $relative) -PathType Leaf)) {
            throw "Missing required file: $relative"
        }
    }
    Add-Line "REQUIRED_FILES=PASS count=$($required.Count)"

    $xmlFiles = @(
        'ExpertExport.Inventor.addin',
        'src/Common/Core/InventorExport.Core.csproj',
        'src/Common/UI/InventorExport.UI.csproj',
        'src/Features/Engines/InventorExport.Engines.csproj',
        'src/MainAddIn/InventorExport.MainAddIn.csproj',
        'src/Common/UI/MainWindow.xaml',
        'installer/wix/ExpertExport.wxs'
    )
    foreach ($relative in $xmlFiles) {
        [xml]([IO.File]::ReadAllText((Join-Path $root $relative))) | Out-Null
    }
    Add-Line 'XML_PARSE=PASS'

    $scripts = @(Get-ChildItem -LiteralPath (Join-Path $root 'scripts'), (Join-Path $root 'installer') -Recurse -File -Filter '*.ps1' |
        Where-Object { $_.FullName -notmatch '[\\/]archive[\\/]' -and $_.FullName -notmatch '[\\/]_archive[\\/]' })
    foreach ($scriptFile in $scripts) {
        $tokens = $null
        $errors = $null
        [void][System.Management.Automation.Language.Parser]::ParseFile($scriptFile.FullName, [ref]$tokens, [ref]$errors)
        if ($errors.Count -gt 0) {
            throw "PowerShell parse failed: $($scriptFile.FullName): $($errors -join ' | ')"
        }
        $text = [IO.File]::ReadAllText($scriptFile.FullName)
        $interactivePattern = '(?m)^\s*(' + ('Read' + '-Host') + '|' + ('pa' + 'use') + ')\b'
        $appendMarker = [string][char]62 + [char]62
        if ($text -match $interactivePattern) {
            throw "Interactive prompt is not allowed: $($scriptFile.FullName)"
        }
        if ($text.Contains($appendMarker)) {
            throw "Append redirection is not allowed: $($scriptFile.FullName)"
        }
    }
    Add-Line "POWERSHELL_POLICY=PASS scripts=$($scripts.Count)"

    & (Join-Path $root 'scripts/security/validate_powershell_policy.ps1') -Root $root | Out-Host
    Add-Line 'POWERSHELL_CLIPBOARD_POLICY=PASS'

    $tracked = @(& git -C $root ls-files)
    if ($LASTEXITCODE -ne 0) { throw 'git ls-files failed.' }
    $forbidden = @($tracked | Where-Object {
        $_ -match '(?i)\.(dll|exe|msi|pdb|zip|xlsx|xls|pem|pfx|key|interop(\..+)?)$' -or
        $_ -match '(^|/)_archive/' -or
        $_ -match '^archive/'
    })
    if ($forbidden.Count -gt 0) {
        throw "Forbidden tracked files: $($forbidden -join ', ')"
    }
    Add-Line "SOURCE_ONLY_CHECK=PASS tracked=$($tracked.Count) forbidden=0"

    Add-Line 'RESULT=PASS'
    Add-Line 'ERROR=NONE'
    Add-Line 'NEXT=Run workflow YAML validation, security validation, build/tests and the hardened Inventor runtime suite.'
    $exitCode = 0
}
catch {
    Add-Line 'RESULT=FAIL'
    Add-Line "ERROR=$($_.Exception.Message)"
    Add-Line 'NEXT=Fix the first failure before merge or release.'
    $exitCode = 1
}

$output = ($report -join [Environment]::NewLine) + [Environment]::NewLine + 'CLIPBOARD=PASS'
try { Set-Clipboard -Value $output -ErrorAction Stop }
catch { $output = $output.Replace('CLIPBOARD=PASS', 'CLIPBOARD=UNAVAILABLE') }
Write-Output $output
if ($exitCode -ne 0) { throw "Script failed with exit code $exitCode" }
return
