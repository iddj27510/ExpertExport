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
    'documents\Expert Export.txt',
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
    if ([string]::IsNullOrWhiteSpace($ExpectedDocumentedHead)) {
        $currentDocPath = Join-Path $repo 'documents/CURRENT.md'
        if (Test-Path -LiteralPath $currentDocPath -PathType Leaf) {
            $documentedHeadMatch = [regex]::Match([System.IO.File]::ReadAllText($currentDocPath), '(?m)^DOCUMENTED_SOURCE_HEAD=([0-9a-fA-F]{40})\s*$')
            if ($documentedHeadMatch.Success) { $ExpectedDocumentedHead = $documentedHeadMatch.Groups[1].Value }
        }
    }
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
    $isDirty = $statusLines.Count -gt 0
    if ($isDirty) {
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
        if (-not $content.Contains('RELEASE_PUBLICATION=PENDING')) { Add-Failure ('Current release PENDING marker missing: ' + $relative) }
        foreach ($marker in @('SIGNING_POLICY=UNSIGNED_PUBLIC')) {
            if (-not $content.Contains($marker)) { Add-Failure ('Current documentation marker missing in ' + $relative + ': ' + $marker) }
        }
        $stateCheckDocs = @('documents\CURRENT.md', 'documents\Release-Info.txt', 'documents\INDEX.md', 'documents\testing\Runtime-Test-Status.txt', 'README.md')
        if ($stateCheckDocs -contains $relative) {
            $worktreeMatch = [regex]::Match($content, '(?m)^WORKTREE=(CLEAN|DIRTY)\s*$')
            if ($worktreeMatch.Success) {
                $expectedWorktree = if ($isDirty) { 'DIRTY' } else { 'CLEAN' }
                if ($worktreeMatch.Groups[1].Value -ne $expectedWorktree) { Add-Failure ('WORKTREE marker does not match Git state in ' + $relative) }
            }
            $dirtyCountMatch = [regex]::Match($content, '(?m)^DIRTY_FILES=(\d+)\s*$')
            if ($dirtyCountMatch.Success -and [int]$dirtyCountMatch.Groups[1].Value -ne $statusLines.Count) {
                Add-Failure ('DIRTY_FILES marker does not match Git status in ' + $relative)
            }
            $currentHeadMatch = [regex]::Match($content, '(?m)^CURRENT_SOURCE_HEAD=([0-9a-fA-F]{40})\s*$')
            if ($currentHeadMatch.Success) {
                $currentSourceHead = $currentHeadMatch.Groups[1].Value
                $validSourceHead = & git -C $repo cat-file -e ($currentSourceHead + '^{commit}') 2>$null
                $validSourceHeadExit = $LASTEXITCODE
                $sourceHeadAncestor = & git -C $repo merge-base --is-ancestor $currentSourceHead $head 2>$null
                $sourceHeadAncestorExit = $LASTEXITCODE
                if ($validSourceHeadExit -ne 0 -or $sourceHeadAncestorExit -ne 0) {
                    Add-Failure ('CURRENT_SOURCE_HEAD is not a valid ancestor of Git HEAD in ' + $relative)
                }
            }
        }
        $staleMarkers = @(
            'DOCS_SYNC=PENDING_COMMIT',
            'ExpertExport-V1Acceptance-20261227-210414',
            'D:\www\ExpertExport-UnsignedReleaseV5-20261227_225410',
            'Published EXE/MSI are development self-signed',
            'Installers are development-signed',
            '- Current HEAD: `c2f88be94f74e29e0c799701d3cc2c9d86f30a80`',
            'Source HEAD: c2f88be94f74e29e0c799701d3cc2c9d86f30a80'
        )
        foreach ($staleMarker in $staleMarkers) {
            if ($content.Contains($staleMarker)) { Add-Failure ('Stale current truth marker in ' + $relative + ': ' + $staleMarker) }
        }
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
        foreach ($marker in @('TAGGED_SOURCE_RELEASE_STATUS_PENDING', 'Engine 957 passed', 'UI 174 passed', 'Runtime state: **PENDING**', 'BASELINE_BUILD_SOURCE_HEAD=df80fd587c0cc18191d2f5113f4d668ec411d9cb', 'HISTORICAL_PASS')) {
            if (-not $current.Contains($marker)) { Add-Failure ('CURRENT.md missing marker: ' + $marker) }
        }
        if ($current -match 'Current runtime:\s*\*\*PASS\*\*|Runtime state:\s*\*\*PASS\*\*') {
            if (-not (($current.Contains('EXPERTEXPORT_INVENTOR2027_PROJECT_SCOPE_ACCEPTANCE_PASS_') -and $current.Contains('Inventor2027-ProjectScope-Acceptance-')) -or ($current.Contains('EXPERTEXPORT_CLI_PHASE2_ACCEPTANCE_PASS_') -and $current.Contains('ExpertExport-CLIPhase2-df80fd5-')))) {
                Add-Failure 'CURRENT.md claims runtime PASS without final evidence.'
            }
        }
    }

    $readme = $contents['README.md']
    if ($readme) {
        foreach ($marker in @('git clone --branch v0.8.16', 'Dirty worktree Inventor 2027 runtime: **PENDING**', 'Documentation is synchronized to **v0.8.16 tagged source**', ('Current source HEAD: `'), 'UNSIGNED_PUBLIC', 'SHA256SUMS-UNSIGNED-0.8.16.txt')) {
            if (-not $readme.Contains($marker)) { Add-Failure ('README.md missing marker: ' + $marker) }
        }
    }

        $readmeHeadMatch = [regex]::Match($readme, 'Current source HEAD: `([0-9a-fA-F]{40})`')
        if (-not $readmeHeadMatch.Success) {
            Add-Failure 'README.md missing Current source HEAD marker.'
        }
        else {
            $readmeSourceHead = $readmeHeadMatch.Groups[1].Value
            $validReadmeHead = & git -C $repo cat-file -e ($readmeSourceHead + '^{commit}') 2>$null
            $validReadmeHeadExit = $LASTEXITCODE
            $readmeHeadAncestor = & git -C $repo merge-base --is-ancestor $readmeSourceHead $head 2>$null
            $readmeHeadAncestorExit = $LASTEXITCODE
            if ($validReadmeHeadExit -ne 0 -or $readmeHeadAncestorExit -ne 0) {
                Add-Failure 'README.md Current source HEAD is not a valid ancestor of Git HEAD.'
            }
        }
    foreach ($relative in @('documents\INDEX.md', 'documents\README.txt')) {
        $content = $contents[$relative]
        if ($content -and -not $content.Contains('releases/v0.8.16/Release-Notes-v0.8.16.md')) {
            Add-Failure ('v0.8.16 release notes link missing: ' + $relative)
        }
    }

    Write-Host '[3/5] Scope policy alignment'
    $scopeDocs = @('documents\CURRENT.md', 'documents\Release-Info.txt', 'documents\INDEX.md', 'documents\testing\Runtime-Test-Status.txt', 'README.md')
    foreach ($relative in $scopeDocs) {
        $content = $contents[$relative]
        if (-not $content) { continue }
        foreach ($marker in @('Inventor 2022', 'Paid', 'telemetry', 'Vault Client Basic')) {
            if (-not $content.Contains($marker)) { Add-Failure ('Scope policy marker missing in ' + $relative + ': ' + $marker) }
        }
        if ($content -match 'Inventor 2022[-ÔÇô]2026[^\r\n]*OUT OF SCOPE') { Add-Failure ('Inventor 2022-2026 incorrectly marked OUT OF SCOPE: ' + $relative) }
    }
    $policyPath = Join-Path $repo 'documents/planning/Scope-Policy-20261228.json'
    $policyText = Read-Text $policyPath
    if ($policyText.Length -gt 0) {
        foreach ($marker in @('APPROVED_SCOPE_DIRECTION', 'ALL_IMPLEMENTED_CORE_EXPORT_CAPABILITIES_IN_CURRENT_RELEASE', 'automation.queue', 'automation.cli', 'automation.zip', 'EXPLICIT_OPT_IN', 'SUPPORTED_DETECTION_TARGET')) {
            if (-not $policyText.Contains($marker)) { Add-Failure ('Scope policy JSON missing marker: ' + $marker) }
        }
    }
    $registryPath = Join-Path $repo 'documents/planning/Capability-Registry-v1.0.0.json'
    $registryText = Read-Text $registryPath
    if ($registryText.Length -gt 0) {
        foreach ($marker in @('APPROVED_OPTION_A', 'ALL_IMPLEMENTED_CORE_EXPORT_CAPABILITIES', 'ProAutomation', 'OUTSIDE_CURRENT_LOCAL_FIRST_POLICY')) {
            if (-not $registryText.Contains($marker)) { Add-Failure ('Capability registry missing scope marker: ' + $marker) }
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
