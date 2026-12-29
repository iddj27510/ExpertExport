#Requires -Version 5.1
[CmdletBinding()]
param(
    [string]$Repo = (Split-Path (Split-Path $PSScriptRoot -Parent) -Parent),
    [switch]$AllowDirty,
    [string]$ExpectedHead,
    [string]$ExpectedDocumentedHead = ''
)

$ErrorActionPreference = 'Stop'
$repo = [System.IO.Path]::GetFullPath($Repo)
$report = New-Object 'System.Collections.Generic.List[string]'
$failures = New-Object 'System.Collections.Generic.List[string]'
$clipboardOk = $false

function Add-Report([string]$Text) { $report.Add($Text) }
function Add-Failure([string]$Text) {
    $failures.Add($Text)
    Add-Report ('FAIL=' + $Text)
    Write-Host ('FAIL=' + $Text)
}
function Read-Text([string]$Path) {
    if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) {
        Add-Failure ('File not found: ' + $Path)
        return ''
    }
    return [System.IO.File]::ReadAllText($Path)
}

$currentDocs = @(
    'documents\CURRENT.md',
    'documents\HANDOFF.txt',
    'documents\testing\Runtime-Test-Status.txt',
    'documents\Release-Info.txt',
    'documents\ExpertExport-Status.txt',
    'documents\INDEX.md',
    'documents\README.txt',
    'README.md',
    'AI-SESSION-MEMORY.md'
)

Add-Report ('TIMESTAMP_UTC=' + (Get-Date).ToUniversalTime().ToString('yyyy-MM-ddTHH:mm:ssZ'))
Add-Report ('REPOSITORY=' + $repo)
Add-Report 'MODE=READ_ONLY_VERIFY'
Add-Report 'COMMIT=NONE'
Add-Report 'PUSH=NONE'
Add-Report 'DEPLOY=NONE'
Add-Report 'INVENTOR_RUNTIME=NOT_RUN'

try {
    Write-Host '[1/5] Git state'
    $head = (& git -C $repo rev-parse HEAD).Trim()
    $branch = (& git -C $repo branch --show-current).Trim()
    Add-Report ('HEAD=' + $head)
    Add-Report ('BRANCH=' + $branch)
    $documentedHead = if ([string]::IsNullOrWhiteSpace($ExpectedDocumentedHead)) { $head } else { $ExpectedDocumentedHead }
    Add-Report ('DOCUMENTED_HEAD=' + $documentedHead)
    if ($ExpectedDocumentedHead) {
        & git -C $repo merge-base --is-ancestor $ExpectedDocumentedHead $head | Out-Null
        if ($LASTEXITCODE -ne 0) { Add-Failure ('Documented HEAD is not an ancestor of current HEAD: ' + $ExpectedDocumentedHead) }
    }
    if ($ExpectedHead -and $head -ne $ExpectedHead) { Add-Failure ('Unexpected HEAD: ' + $head) }

    $statusLines = @(& git -C $repo status --porcelain -uall)
    if ($LASTEXITCODE -ne 0) { Add-Failure ('Unable to read Git status. Exit code: ' + $LASTEXITCODE) }
    Add-Report ('SOURCE_CHANGES=' + $statusLines.Count)
    if ($statusLines.Count -gt 0) {
        Add-Report ('SOURCE_STATUS=' + ($statusLines -join ' || '))
        if (-not $AllowDirty) { Add-Failure ('Working tree has ' + $statusLines.Count + ' change(s). Use -AllowDirty only for an approved dirty-tree documentation check.') }
    }

    Write-Host '[2/5] Current documentation'
    $contents = @{}
    foreach ($relative in $currentDocs) {
        $path = Join-Path $repo $relative
        $content = Read-Text $path
        $bytes = [System.IO.File]::ReadAllBytes($path)
        if ($bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF) { Add-Failure ('UTF-8 BOM is not allowed in canonical document: ' + $relative) }
        if ($content.Length -eq 0) { continue }
        $contents[$relative] = $content
        if (-not $content.Contains($documentedHead)) { Add-Failure ('Documented HEAD missing: ' + $relative) }
        if (-not $content.Contains('0.8.16')) { Add-Failure ('Current version missing: ' + $relative) }
        if (-not $content.Contains('PENDING')) { Add-Failure ('Current runtime PENDING marker missing: ' + $relative) }
        if ($content -match '\$(branch|head|ReleaseCommit|PublicationCommit|ZipSha256|ExeSha256|MsiSha256)') {
            Add-Failure ('Unresolved documentation placeholder: ' + $relative)
        }
        $encodingMarkers = @(
    ([char]0x251C).ToString(),
    ([char]0x00C4).ToString(),
    ([char]0x253C).ToString(),
    ([char]0x2566).ToString(),
    ([char]0x015A).ToString(),
    ([char]0x017D).ToString(),
    (([char]0x00E2).ToString() + ([char]0x20AC).ToString()),
    ([char]0x00C3).ToString(),
    ([char]0x00D0).ToString(),
    ([char]0x00D1).ToString(),
    ([char]0x0129).ToString(),
    ([char]0x02C7).ToString(),
    ([char]0xFFFD).ToString(),
    (([char]0x00D4).ToString() + ([char]0x00C7).ToString() + ([char]0x00F6).ToString()),
    (([char]0x251C).ToString() + ([char]0x00F6).ToString() + ([char]0x251C).ToString() + ([char]0x00E7).ToString() + ([char]0x251C).ToString() + ([char]0x00C2).ToString()),
    (([char]0x251C).ToString() + ([char]0x00F6).ToString() + ([char]0x251C).ToString() + ([char]0x00E7).ToString() + ([char]0x251C).ToString() + ([char]0x2524).ToString()),
    (([char]0x00D4).ToString() + ([char]0x00F6).ToString() + ([char]0x0165).ToString() + ([char]0x251C).ToString() + ([char]0x00C2).ToString() + ([char]0x00D4).ToString() + ([char]0x00F6).ToString() + ([char]0x0165).ToString() + ([char]0x251C).ToString() + ([char]0x017E).ToString() + ([char]0x00D4).ToString() + ([char]0x00F6).ToString() + ([char]0x0165).ToString() + ([char]0x251C).ToString() + ([char]0x00E9).ToString()),
    (([char]0x252C).ToString() + ([char]0x2524).ToString() + ([char]0x00D4).ToString() + ([char]0x013D).ToString() + ([char]0x015A).ToString() + ([char]0x00D4).ToString() + ([char]0x00F6).ToString() + ([char]0x00C9).ToString()),
    (([char]0x00B4).ToString() + ([char]0x2557).ToString() + ([char]0x2510).ToString()),
    (([char]0x00D4).ToString() + ([char]0x00C7).ToString() + ([char]0x00F6).ToString()),
    (([char]0x00D4).ToString() + ([char]0x00C7).ToString() + ([char]0x00F4).ToString())
)

$foundEncodingMarkers = @($encodingMarkers | Where-Object { $content.Contains($_) })
        if ($foundEncodingMarkers.Count -gt 0) { Add-Failure ('Mojibake markers found: ' + $relative) }
    }

    $current = $contents['documents\CURRENT.md']
    if ($current) {
        foreach ($marker in @('TAGGED_SOURCE_RELEASE_STATUS_PENDING', 'Engine 957 passed', 'UI 173 passed', 'Runtime state: **PENDING**', 'HISTORICAL_PASS')) {
            if (-not $current.Contains($marker)) { Add-Failure ('CURRENT.md missing marker: ' + $marker) }
        }
        if ($current -match 'Current runtime:\s*\*\*PASS\*\*|Runtime state:\s*\*\*PASS\*\*') {
            if (-not ($current.Contains('EXPERTEXPORT_INVENTOR2027_PROJECT_SCOPE_ACCEPTANCE_PASS_') -and $current.Contains('Inventor2027-ProjectScope-Acceptance-'))) {
                Add-Failure 'CURRENT.md claims runtime PASS without final evidence.'
            }
        }
    }

    $readme = $contents['README.md']
    if ($readme) {
        foreach ($marker in @('git clone --branch v0.8.16', 'v0.8.16 Inventor 2027 runtime: **PENDING**', 'Documentation is synchronized to **v0.8.16 tagged source**')) {
            if (-not $readme.Contains($marker)) { Add-Failure ('README.md missing marker: ' + $marker) }
        }
    }

    foreach ($relative in @('documents\INDEX.md', 'documents\README.txt')) {
        $content = $contents[$relative]
        if ($content -and -not $content.Contains('releases/v0.8.16/Release-Notes-v0.8.16.md')) {
            Add-Failure ('v0.8.16 release notes link missing: ' + $relative)
        }
    }

    Write-Host '[3/5] Historical release truth preservation'
    foreach ($relative in @('documents\CURRENT.md', 'README.md', 'documents\Release-Info.txt', 'documents\ExpertExport-Status.txt', 'documents\INDEX.md', 'documents\README.txt', 'documents\testing\Runtime-Test-Status.txt')) {
        $content = $contents[$relative]
        if ($content -and -not ($content.Contains('HISTORICAL') -and $content.Contains('0.8.15'))) {
            Add-Failure ('Historical v0.8.15 truth missing or unmarked: ' + $relative)
        }
    }

    Write-Host '[4/5] Runtime acceptance harness'
    $harness = Join-Path $repo 'scripts\verification\inventor_2027_project_scope_acceptance.ps1'
    $harnessText = Read-Text $harness
    if ($harnessText.Length -gt 0) {
        foreach ($marker in @('-RunRuntime', 'IAsyncDocumentCollector', 'CollectFromProjectScopeAsync', 'ExpertExport_ScopeCancelPreviewBtn', 'Project scope', 'Windows 11 Home', 'Free edition', 'Backup-PluginFolder', 'Restore-PluginFolder', 'Set-Clipboard', 'Get-Clipboard')) {
            if (-not $harnessText.Contains($marker)) { Add-Failure ('Runtime harness missing marker: ' + $marker) }
        }
        $tokens = $null
        $parseErrors = $null
        [System.Management.Automation.Language.Parser]::ParseFile($harness, [ref]$tokens, [ref]$parseErrors) | Out-Null
        if ($null -ne $parseErrors -and $parseErrors.Count -gt 0) {
            foreach ($errorItem in $parseErrors) { Add-Failure ('Runtime harness parse error: ' + [string]$errorItem) }
        }
    }

    Write-Host '[5/5] Verifier parse'
    $tokens = $null
    $parseErrors = $null
    [System.Management.Automation.Language.Parser]::ParseFile($PSCommandPath, [ref]$tokens, [ref]$parseErrors) | Out-Null
    if ($null -ne $parseErrors -and $parseErrors.Count -gt 0) {
        foreach ($errorItem in $parseErrors) { Add-Failure ('Verifier parse error: ' + [string]$errorItem) }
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
    catch { Write-Host ('CLIPBOARD_READBACK=FAIL | ' + $_.Exception.Message) }
    Write-Host ('DOCUMENTATION_VERIFY_FLOW=' + $(if ($clipboardOk -and $failures.Count -eq 0) { 'PASS' } else { 'FAIL' }))
    if ($failures.Count -gt 0) { exit 1 }
}
