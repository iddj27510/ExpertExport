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
    $nonInteractive = @(
        'installer/_version.ps1',
        'scripts/installer/ci_fetch_interop.ps1',
        'scripts/installer/ci_package_release.ps1',
        'scripts/runtime/Inventor-Com-Launcher.ps1',
        'scripts/security/validate_ci_security.ps1'
    )
    $helperLibrary = 'installer/_version.ps1'
    $interactivePattern = '(?m)^\s*(' + ('Read' + '-Host') + '|' + ('pa' + 'use') + ')\b'
    $appendMarker = [string][char]62 + [char]62

    $files = @()
    foreach ($base in @('scripts', 'installer')) {
        $basePath = Join-Path $root $base
        if (Test-Path -LiteralPath $basePath) {
            $files += Get-ChildItem -LiteralPath $basePath -Recurse -File -Filter '*.ps1' |
                Where-Object { $_.FullName -notmatch '[\\/]archive[\\/]' -and $_.FullName -notmatch '[\\/]_archive[\\/]' }
        }
    }

    Add-Line 'EXPERT EXPORT - POWERSHELL POLICY VALIDATION'
    Add-Line "Timestamp: $(Get-Date -Format o)"
    Add-Line "Scripts: $($files.Count)"

    foreach ($file in $files) {
        $relative = [IO.Path]::GetRelativePath($root, $file.FullName).Replace('\', '/')
        $text = [IO.File]::ReadAllText($file.FullName)
        $tokens = $null
        $errors = $null
        [void][System.Management.Automation.Language.Parser]::ParseFile($file.FullName, [ref]$tokens, [ref]$errors)
        if ($errors.Count -gt 0) { throw "PowerShell parse failed: ${relative}: $($errors -join ' | ')" }
        if ($text -match $interactivePattern) { throw "Interactive prompt is not allowed: $relative" }
        if ($text.Contains($appendMarker)) { throw "Append redirection is not allowed: $relative" }

        if ($relative -ne $helperLibrary) {
            if ($text -notmatch '(?i)\btry\b') { throw "Missing try block: $relative" }
            if ($text -notmatch '(?i)\bcatch\b') { throw "Missing catch block: $relative" }
        }

        if ($relative -notin $nonInteractive) {
            if ($text -notmatch 'Set-Clipboard' -and $text -notmatch 'Complete-Report') {
                throw "Missing clipboard report finalization: $relative"
            }
        }
    }

    Add-Line 'POWERSHELL PARSE: PASS'
    Add-Line 'NO INTERACTIVE PROMPTS: PASS'
    Add-Line 'NO APPEND REDIRECTION: PASS'
    Add-Line 'TRY/CATCH POLICY: PASS'
    Add-Line 'CLIPBOARD POLICY: PASS'
    Add-Line 'RESULT: PASS'
    Add-Line 'ERROR: NONE'
    $exitCode = 0
}
catch {
    Add-Line 'RESULT: FAIL'
    Add-Line "ERROR: $($_.Exception.Message)"
    $exitCode = 1
}

$output = ($report -join [Environment]::NewLine) + [Environment]::NewLine + 'CLIPBOARD: PASS'
try { Set-Clipboard -Value $output -ErrorAction Stop }
catch { $output = $output.Replace('CLIPBOARD: PASS', 'CLIPBOARD: UNAVAILABLE') }
Write-Output $output
if ($exitCode -ne 0) { throw "Script failed with exit code $exitCode" }
return
