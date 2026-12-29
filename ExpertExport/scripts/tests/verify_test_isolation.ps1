#requires -Version 5.1
[CmdletBinding()]
param(
    [string]$Repo = (Get-Location).Path,
    [string]$PublishRoot = ''
)

# Verify that test projects and test-only hooks never become production dependencies.
$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
$failed = 0

function Add-Line([string]$Text) { $report.Add($Text) }
function Check([string]$Name, [bool]$Condition, [string]$Detail = '') {
    if ($Condition) {
        Add-Line "$Name=PASS$(if ($Detail) { " | $Detail" })"
    }
    else {
        $script:failed++
        Add-Line "$Name=FAIL$(if ($Detail) { " | $Detail" })"
    }
}
function Test-IsTestArtifactPath([string]$Path) {
    $normalized = $Path.Replace('\', '/')
    return $normalized -match '(^|/)(tests?|testresults)(/|$)' -or
           $normalized -match '\.tests\.(dll|exe|pdb|json)$' -or
           $normalized -match '(^|/)(xunit|coverlet|microsoft\.net\.test\.sdk|testhost)[^/]*\.dll$'
}

try {
    $root = (Resolve-Path -LiteralPath $Repo).ProviderPath
    $testRoot = Join-Path $root 'tests'
    $sourceRoot = Join-Path $root 'src'
    Add-Line 'EXPERT EXPORT - TEST ISOLATION VERIFY'
    Add-Line ('TIMESTAMP_UTC=' + (Get-Date).ToUniversalTime().ToString('o'))
    Add-Line ('REPO=' + $root)

    $testProjects = @(Get-ChildItem -LiteralPath $testRoot -Recurse -File -Filter '*.csproj')
    Check 'TEST_PROJECTS_PRESENT' ($testProjects.Count -ge 2) "count=$($testProjects.Count)"
    foreach ($project in $testProjects) {
        $text = [IO.File]::ReadAllText($project.FullName)
        $relative = $project.FullName.Substring($root.Length).TrimStart([char[]]@('\', '/'))
        Check ('TEST_PROJECT_NOT_PUBLISHABLE_' + $project.BaseName) ($text -match '<IsPublishable>\s*false\s*</IsPublishable>') $relative
    }

    $sourceProjects = @(Get-ChildItem -LiteralPath $sourceRoot -Recurse -File -Filter '*.csproj')
    Check 'SOURCE_PROJECTS_PRESENT' ($sourceProjects.Count -gt 0) "count=$($sourceProjects.Count)"
    foreach ($project in $sourceProjects) {
        $text = [IO.File]::ReadAllText($project.FullName)
        $relative = $project.FullName.Substring($root.Length).TrimStart([char[]]@('\', '/'))
        $badReferences = [regex]::Matches($text, '(?is)<(ProjectReference|PackageReference)\b[^>]*(?:\.Tests\b|xunit|nunit|mstest|Microsoft\.NET\.Test\.Sdk|coverlet)[^>]*>')
        Check ('SOURCE_PROJECT_NO_TEST_REFERENCES_' + $project.BaseName) ($badReferences.Count -eq 0) $relative
    }

    $hookPattern = 'EXPERTEXPORT_UI_TEST|EXPERTEXPORT_RUN_INVENTOR_TESTS|#\s*if\s+TEST\b'
    $badHooks = @(Get-ChildItem -LiteralPath $sourceRoot -Recurse -File -Filter '*.cs' | Where-Object {
        [IO.File]::ReadAllText($_.FullName) -match $hookPattern
    })
    Check 'SOURCE_NO_TEST_HOOKS' ($badHooks.Count -eq 0) "count=$($badHooks.Count)"

    if (-not [string]::IsNullOrWhiteSpace($PublishRoot)) {
        $publish = (Resolve-Path -LiteralPath $PublishRoot).ProviderPath
        $artifacts = @(Get-ChildItem -LiteralPath $publish -Recurse -File | Where-Object {
            Test-IsTestArtifactPath $_.FullName
        })
        Check 'PUBLISH_NO_TEST_ARTIFACTS' ($artifacts.Count -eq 0) "count=$($artifacts.Count)"
    }
    else {
        Add-Line 'PUBLISH_NO_TEST_ARTIFACTS=NOT_CHECKED'
    }

    Add-Line ('RESULT=' + $(if ($failed -eq 0) { 'PASS' } else { 'FAIL' }))
    Add-Line ('FAILED_CHECKS=' + $failed)
}
catch {
    $failed++
    Add-Line ('RESULT=FAIL')
    Add-Line ('ERROR=' + $_.Exception.Message)
}

$text = $report -join [Environment]::NewLine
Write-Output $text
try {
    Set-Clipboard -Value $text -ErrorAction Stop
    $readback = Get-Clipboard -Raw
    if ($readback.TrimEnd([char[]]"`r`n") -eq $text.TrimEnd([char[]]"`r`n")) {
        Add-Line 'CLIPBOARD_READBACK=PASS'
    }
    else {
        Add-Line 'CLIPBOARD_READBACK=FAIL'
    }
}
catch {
    Add-Line 'CLIPBOARD_READBACK=UNAVAILABLE'
}
Write-Output ($report[-1])
if ($failed -ne 0) { exit 1 }
exit 0
