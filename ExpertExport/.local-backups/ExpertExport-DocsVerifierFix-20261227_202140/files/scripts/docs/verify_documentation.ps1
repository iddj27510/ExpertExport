#Requires -Version 5.1
[CmdletBinding()]
param(
    [switch]$AllowDirty
)

# Verify current documentation facts and the guarded Inventor 2027 acceptance harness.
# This script does not change source files, commit, push, deploy or start Inventor.
$ErrorActionPreference = 'Stop'
$repo = 'D:\projects\Autodesk\Add-in\ExpertExport'
$expectedHead = 'a168cd9170eeac4bcf7082393649edb55235e9e9'
$expectedBranch = 'feat/quick-status-accessibility-20261226_005000'
$mainAddInHash = 'B7C8990B0DA4BBD078CC282894EDEAF418C492C0C58CC484269ADEA459DE7C3B'
$uiHash = 'E69F3E8CDC5A37265E258ACDE8EFA8EDAEA2D4017469CAF39C242C47407E83C0'
$enginesHash = '889732F02F15305A8D8AB415628EDEC728E9AC1F41A424990A8FB06C503E5CB1'
$coreHash = '0A69B0CB5C5AAE49A1A0617FDC3D0AF2662EF6A2CEC8BCEBAB38EC4F110CC184'
$marker = 'EXPERTEXPORT_ASYNC_SCOPE_PATCH_20261226'
$runtimeHarness = Join-Path $repo 'scripts\verification\inventor_2027_project_scope_acceptance.ps1'
$timestampUtc = (Get-Date).ToUniversalTime().ToString('yyyy-MM-ddTHH:mm:ssZ')
$report = New-Object 'System.Collections.Generic.List[string]'
$failures = New-Object 'System.Collections.Generic.List[string]'
$clipboardOk = $false

function Add-Report([string]$Text) { $report.Add($Text) }
function Add-Failure([string]$Text) {
    $failures.Add($Text)
    Add-Report ('FAIL=' + $Text)
    Write-Host ('FAIL=' + $Text)
}
function Assert-Contains([string]$Path, [string]$Content, [string[]]$Required, [string]$Label) {
    foreach ($item in $Required) {
        if (-not $Content.Contains($item)) { Add-Failure ($Label + ' missing marker: ' + $item + ' | file=' + $Path) }
    }
}
function Read-Text([string]$Path) {
    if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) { Add-Failure ('File not found: ' + $Path); return '' }
    return [IO.File]::ReadAllText($Path)
}

$currentDocs = @(
    'D:\projects\Autodesk\Add-in\documents\CURRENT.md',
    'D:\projects\Autodesk\Add-in\documents\HANDOFF.txt',
    'D:\projects\Autodesk\Add-in\documents\INDEX.md',
    'D:\projects\Autodesk\Add-in\documents\README.txt',
    'D:\projects\Autodesk\Add-in\documents\Release-Info.txt',
    'D:\projects\Autodesk\Add-in\documents\testing\Runtime-Test-Status.txt',
    'D:\projects\Autodesk\Add-in\documents\testing\V1.0.0-QA-and-Compatibility-Status.md',
    'D:\projects\Autodesk\Add-in\ExpertExport\documents\CURRENT.md',
    'D:\projects\Autodesk\Add-in\ExpertExport\documents\HANDOFF.txt',
    'D:\projects\Autodesk\Add-in\ExpertExport\documents\ExpertExport-Status.txt',
    'D:\projects\Autodesk\Add-in\ExpertExport\documents\Release-Info.txt',
    'D:\projects\Autodesk\Add-in\ExpertExport\documents\INDEX.md',
    'D:\projects\Autodesk\Add-in\ExpertExport\documents\CHANGELOG.md',
    'D:\projects\Autodesk\Add-in\ExpertExport\documents\README.txt',
    'D:\projects\Autodesk\Add-in\ExpertExport\documents\testing\Runtime-Test-Status.txt',
    'D:\projects\Autodesk\Add-in\ExpertExport\documents\testing\V1-Test-Acceptance-Matrix-v1.0.0.md',
    'D:\projects\Autodesk\Add-in\ExpertExport\documents\testing\Inventor-2022-2027-Runtime-Matrix-Plan-20261219.md',
    'D:\projects\Autodesk\Add-in\ExpertExport\documents\planning\Capability-Registry-v1.0.0.md',
    'D:\projects\Autodesk\Add-in\ExpertExport\documents\product\User-Guide.txt',
    'D:\projects\Autodesk\Add-in\ExpertExport\documents\product\README.md',
    'D:\projects\Autodesk\Add-in\ExpertExport\documents\support\Known-Issues.md',
    'D:\projects\Autodesk\Add-in\ExpertExport\documents\support\Troubleshooting.md'
)

Add-Report ('TIMESTAMP_UTC=' + $timestampUtc)
Add-Report ('REPOSITORY=' + $repo)
Add-Report 'MODE=READ_ONLY_VERIFY'
Add-Report 'COMMIT=NONE'
Add-Report 'PUSH=NONE'
Add-Report 'DEPLOY=NONE'
Add-Report 'INVENTOR_RUNTIME=NOT_RUN'

try {
    Write-Host '[1/4] Git stanje'
    $head = (& git -C $repo rev-parse HEAD).Trim()
    $branch = (& git -C $repo rev-parse --abbrev-ref HEAD).Trim()
    Add-Report ('HEAD=' + $head)
    Add-Report ('BRANCH=' + $branch)
    if ($head -ne $expectedHead) { Add-Failure ('Unexpected HEAD: ' + $head) }
    if ($branch -ne $expectedBranch) { Add-Failure ('Unexpected branch: ' + $branch) }

    $statusLines = @(& git -C $repo status --porcelain -uall)
    $statusExit = $LASTEXITCODE
    if ($statusExit -ne 0) { Add-Failure ('Unable to read Git status. Exit code: ' + $statusExit) }
    $sourceChangeCount = @($statusLines).Count
    Add-Report ('SOURCE_CHANGES=' + $sourceChangeCount)
    if ($sourceChangeCount -gt 0) {
        Add-Report ('SOURCE_STATUS=' + ($statusLines -join ' || '))
        if (-not $AllowDirty) {
            Add-Failure ('Working tree has ' + $sourceChangeCount + ' change(s). Use -AllowDirty only for an approved dirty-tree documentation check.')
        }
    }

    Write-Host '[2/4] Current-state dokumentacija'
    foreach ($path in $currentDocs) {
        $content = Read-Text $path
        if ($content.Length -eq 0) { continue }
        Assert-Contains $path $content @($marker, $expectedHead, $expectedBranch, $mainAddInHash, $uiHash, $enginesHash, $coreHash, '982', '182', '386', 'NOT_RUN', 'Project scope', 'Cancel') 'CURRENT_DOC'
        $encodingMarkers = @(
            ([char]0x251C).ToString(), ([char]0x00C4).ToString(), ([char]0x253C).ToString(), ([char]0x2566).ToString(),
            ([char]0x015B).ToString(), ([char]0x017D).ToString(),
            (([char]0x00E2).ToString() + ([char]0x20AC).ToString()),
            ([char]0x00C3).ToString(), ([char]0x00D0).ToString(), ([char]0x00D1).ToString(),
            ([char]0x0129).ToString(), ([char]0x02C7).ToString(), ([char]0xFFFD).ToString()
        )
        $foundEncodingMarkers = @($encodingMarkers | Where-Object { $content.Contains($_) })
        if ($foundEncodingMarkers.Count -gt 0) {
            Add-Failure ('Mojibake markers found: ' + ($foundEncodingMarkers -join ', ') + ' | file=' + $path)
        }
        # EXPERTEXPORT_DOCUMENTATION_VERIFIER_ASCII_GUARD_V21_20261227
        $finalPassMarker = 'EXPERTEXPORT_INVENTOR2027_PROJECT_SCOPE_ACCEPTANCE_PASS_V18_20261227_060400'
        $finalEvidence = 'Inventor2027-ProjectScope-Acceptance-20261227_055935'
        if ($content -match '(?i)(INVENTOR_RUNTIME=PASS|RUNTIME_ACCEPTANCE=PASS)') {
            if (-not ($content.Contains($finalPassMarker) -and $content.Contains($finalEvidence))) {
                Add-Failure ('Current document claims runtime PASS without final evidence: ' + $path)
            }
        }
    }

    Write-Host '[3/4] Runtime acceptance harness'
    $harnessText = Read-Text $runtimeHarness
    if ($harnessText.Length -gt 0) {
        Assert-Contains $runtimeHarness $harnessText @(
            '-RunRuntime',
            'IAsyncDocumentCollector',
            'CollectFromProjectScopeAsync',
            'ExpertExport_ScopeCancelPreviewBtn',
            'Project scope',
            'Windows 11 Home',
            'Free edition',
            'Backup-PluginFolder',
            'Restore-PluginFolder',
            'Set-Clipboard',
            'Get-Clipboard'
        ) 'RUNTIME_HARNESS'
        $tokens = $null
        $parseErrors = $null
        [System.Management.Automation.Language.Parser]::ParseFile($runtimeHarness, [ref]$tokens, [ref]$parseErrors) | Out-Null
        if ($null -ne $parseErrors -and $parseErrors.Count -gt 0) {
            foreach ($err in $parseErrors) { Add-Failure ('Runtime harness parse error: ' + [string]$err) }
        }
    }

    Write-Host '[4/4] Documentation verifier parse'
    $self = $PSCommandPath
    $tokens = $null
    $parseErrors = $null
    [System.Management.Automation.Language.Parser]::ParseFile($self, [ref]$tokens, [ref]$parseErrors) | Out-Null
    if ($null -ne $parseErrors -and $parseErrors.Count -gt 0) {
        foreach ($err in $parseErrors) { Add-Failure ('Verifier parse error: ' + [string]$err) }
    }

    Add-Report ('FAILURES=' + $failures.Count)
    if ($failures.Count -gt 0) { throw ('Documentation verification failed with ' + $failures.Count + ' failure(s).') }
    Add-Report 'DOCUMENTATION_VERIFY=PASS'
    Write-Host 'DOCUMENTATION_VERIFY=PASS'
}
catch {
    Add-Report ('DOCUMENTATION_VERIFY=FAIL | ' + $_.Exception.Message)
    Write-Host ('DOCUMENTATION_VERIFY=FAIL | ' + $_.Exception.Message)
    throw
}
finally {
    Add-Report 'CLIPBOARD_READBACK=PENDING'
    $clipboardText = $report -join [Environment]::NewLine
    try {
        Set-Clipboard -Value $clipboardText
        $readback = (Get-Clipboard -Raw).TrimEnd([char[]]@([char]13, [char]10))
        if ($readback -ne $clipboardText.TrimEnd([char[]]@([char]13, [char]10))) { throw 'Clipboard readback mismatch.' }
        $finalText = $clipboardText.Replace('CLIPBOARD_READBACK=PENDING', 'CLIPBOARD_READBACK=PASS')
        Set-Clipboard -Value $finalText
        $finalReadback = (Get-Clipboard -Raw).TrimEnd([char[]]@([char]13, [char]10))
        if ($finalReadback -ne $finalText.TrimEnd([char[]]@([char]13, [char]10))) { throw 'Final clipboard readback mismatch.' }
        $clipboardOk = $true
        Write-Host 'CLIPBOARD_READBACK=PASS'
    }
    catch {
        Write-Host ('CLIPBOARD_READBACK=FAIL | ' + $_.Exception.Message)
    }
    Write-Host ('DOCUMENTATION_VERIFY_FLOW=' + $(if ($clipboardOk -and $failures.Count -eq 0) { 'PASS' } else { 'FAIL' }))
}
