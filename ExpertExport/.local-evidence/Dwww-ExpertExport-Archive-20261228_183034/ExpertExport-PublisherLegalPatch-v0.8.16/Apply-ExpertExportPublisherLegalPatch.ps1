[CmdletBinding()]
param(
    [string]$Repo = 'D:\projects\Autodesk\Add-in\ExpertExport',
    [string]$ExpectedHead = 'bcc24b4dbb12cd35356d93a76a664740bd3ad946'
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem | Out-Null

function Write-Utf8NoBom {
    param(
        [string]$Path,
        [string]$Content
    )
    $normalized = $Content -replace "`r?`n", "`r`n"
    [System.IO.File]::WriteAllText($Path, $normalized, (New-Object System.Text.UTF8Encoding($false)))
}

function Backup-File {
    param(
        [string]$Source,
        [string]$BackupRoot
    )
    if (-not (Test-Path -LiteralPath $Source -PathType Leaf)) {
        return
    }
    $relative = $Source.Substring($Repo.Length).TrimStart('\')
    $target = Join-Path $BackupRoot $relative
    $parent = Split-Path -Parent $target
    if (-not (Test-Path -LiteralPath $parent)) {
        New-Item -ItemType Directory -Path $parent -Force | Out-Null
    }
    Copy-Item -LiteralPath $Source -Destination $target -Force
}

if (-not (Test-Path -LiteralPath $Repo -PathType Container)) {
    throw "Repository not found: $Repo"
}

$head = (& git -C $Repo rev-parse HEAD).Trim()
if ($head -ne $ExpectedHead) {
    throw "HEAD mismatch. Expected $ExpectedHead, found $head. No changes applied."
}

$stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
$backupRoot = Join-Path 'D:\www' ("ExpertExport-Backup-PublisherLegalPatch-" + $stamp)
$logPath = Join-Path 'D:\www' ("ExpertExport-PublisherLegalPatch-" + $stamp + ".log")
New-Item -ItemType Directory -Path $backupRoot -Force | Out-Null

$transcript = New-Object System.Collections.Generic.List[string]
function Log {
    param([string]$Text)
    $transcript.Add($Text)
    Write-Output $Text
}

Log ("ACTION=Apply ExpertExport publisher/legal/media documentation patch")
Log ("UTC=" + [DateTime]::UtcNow.ToString('o'))
Log ("REPO=" + $Repo)
Log ("HEAD=" + $head)
Log ("BACKUP=" + $backupRoot)

$sourceRoot = $PSScriptRoot
$copyMap = @(
    @{ Source = (Join-Path $sourceRoot 'EULA.md'); Target = (Join-Path $Repo 'documents\legal\EULA.md') },
    @{ Source = (Join-Path $sourceRoot 'Privacy-Policy.md'); Target = (Join-Path $Repo 'documents\legal\Privacy-Policy.md') },
    @{ Source = (Join-Path $sourceRoot 'Listing-Draft.md'); Target = (Join-Path $Repo 'documents\marketplace\v1.0.0\Listing-Draft.md') }
)

foreach ($item in $copyMap) {
    if (-not (Test-Path -LiteralPath $item.Source -PathType Leaf)) {
        throw ("Source file missing: " + $item.Source)
    }
    Backup-File -Source $item.Target -BackupRoot $backupRoot
    Copy-Item -LiteralPath $item.Source -Destination $item.Target -Force
    Log ("UPDATED=" + $item.Target)
}

$noticeV1 = Join-Path $Repo 'documents\legal\Third-Party-Notices-v1.0.0.md'
$licensesV1 = Join-Path $Repo 'documents\legal\Third-Party-Licenses-v1.0.0.txt'
$noticeTarget = Join-Path $Repo 'documents\legal\Third-Party-Notices.md'

if (-not (Test-Path -LiteralPath $noticeV1 -PathType Leaf)) {
    throw ("Required notice source missing: " + $noticeV1)
}
if (-not (Test-Path -LiteralPath $licensesV1 -PathType Leaf)) {
    throw ("Required licence source missing: " + $licensesV1)
}

Backup-File -Source $noticeTarget -BackupRoot $backupRoot
$noticeHeader = @(
    '# Expert Export Third-Party Notices'
    ''
    '**Release:** v0.8.16 candidate'
    "**Source HEAD:** $head"
    '**Status:** Documentation patch prepared 2026-12-29; final legal and binary-inventory review pending'
    ''
    'This file combines the canonical dependency notice and full licence texts for the submitted package. Older versioned notices remain immutable release evidence.'
    ''
) -join "`r`n"
$noticeBody = Get-Content -LiteralPath $noticeV1 -Raw -Encoding UTF8
$licenceBody = Get-Content -LiteralPath $licensesV1 -Raw -Encoding UTF8
$noticeContent = $noticeHeader + "`r`n" + '## Dependency notices' + "`r`n" + $noticeBody + "`r`n" + '## Full licence texts' + "`r`n" + $licenceBody
Write-Utf8NoBom -Path $noticeTarget -Content $noticeContent
Log ("UPDATED=" + $noticeTarget)

$helpPath = Join-Path $Repo 'documents\product\help\index.html'
if (-not (Test-Path -LiteralPath $helpPath -PathType Leaf)) {
    throw ("Help file missing: " + $helpPath)
}
Backup-File -Source $helpPath -BackupRoot $backupRoot
$html = Get-Content -LiteralPath $helpPath -Raw -Encoding UTF8

$html = $html.Replace('V1 reference, updated 2026-12-24<br>Source baseline v0.8.15', 'V1 reference, updated 2026-12-29<br>Source baseline v0.8.16 / bcc24b4')
$html = [regex]::Replace($html, '<!-- EXPERT_EXPORT_RELEASE_TRUTH_0\.8\.15 -->.*?<!-- END_EXPERT_EXPORT_RELEASE_TRUTH_0\.8\.15 -->', "<!-- Current release: 0.8.16 candidate | Source HEAD: $head -->", [System.Text.RegularExpressions.RegexOptions]::Singleline)

$html = $html.Replace('The published v0.8.13 line has recorded Inventor 2027 runtime verification on Windows 11.', 'Expert Export 0.8.16 has recorded Inventor 2027 runtime verification on Windows 11 for the tested bundle payload.')
$html = $html.Replace('Inventor 2022-2026 and Windows 10 remain build targets only until clean-VM evidence is recorded.', 'Inventor 2022-2026 and Windows 10 are not runtime-verified for this release.')
$html = $html.Replace('Phase 1 source changes remain unreleased until their own gates pass.', 'Marketplace submission remains pending final legal, media, installer and security gates.')

$html = $html.Replace('pre code { padding: 0; background: transparent; }', 'pre code { padding: 0; background: transparent; } .legal-text { white-space: pre-wrap; overflow-wrap: anywhere; }')

$eulaText = [System.Net.WebUtility]::HtmlEncode((Get-Content -LiteralPath (Join-Path $Repo 'documents\legal\EULA.md') -Raw -Encoding UTF8))
$privacyText = [System.Net.WebUtility]::HtmlEncode((Get-Content -LiteralPath (Join-Path $Repo 'documents\legal\Privacy-Policy.md') -Raw -Encoding UTF8))

$installSection = @(
    '      <section id="installation" data-search-section>'
    '        <h2>Installation</h2>'
    '        <ol>'
    '          <li>Close Autodesk Inventor.</li>'
    '          <li>Download the AppBundle only from the official Marketplace listing.</li>'
    '          <li>Verify the published SHA256 hash before installation.</li>'
    '          <li>Install using the Autodesk Marketplace bundle installer as Administrator.</li>'
    '          <li>Open Inventor 2027 and the <strong>Expert Export</strong> ribbon.</li>'
    '        </ol>'
    '        <div class="callout warn"><strong>Unsigned release:</strong> this package is not digitally signed. Windows may show Unknown publisher or SmartScreen warnings. Do not disable Windows security features.</div>'
    '      </section>'
    ''
) -join "`r`n"

$proSection = @(
    '      <section id="pro-activation" data-search-section>'
    '        <h2>Pro activation</h2>'
    '        <ol>'
    '          <li>Obtain a valid Pro licence from the Publisher.</li>'
    '          <li>Open the Licence window in Expert Export.</li>'
    '          <li>Load the signed licence file.</li>'
    '          <li>Confirm that the edition changes to Pro.</li>'
    '        </ol>'
    '        <p>Pro is machine-bound and validated locally. No account or network activation is required. For reinstall, device replacement or licence recovery, contact <strong>iddjiddj1@gmail.com</strong>.</p>'
    '      </section>'
    ''
) -join "`r`n"

$legalSection = @(
    '      <section id="legal" data-search-section>'
    '        <h2>Legal, privacy and support</h2>'
    '        <p><a href="https://iddj27510.github.io/ExpertExport-Public/eula.html">End User License Agreement</a> | <a href="https://iddj27510.github.io/ExpertExport-Public/privacy.html">Privacy Policy</a></p>'
    '        <p>Support: <a href="mailto:iddjiddj1@gmail.com">iddjiddj1@gmail.com</a>. Community support is provided on a best-effort basis.</p>'
    '        <details>'
    '          <summary>Full End User License Agreement</summary>'
    "          <pre class=`"legal-text`">$eulaText</pre>"
    '        </details>'
    '        <details>'
    '          <summary>Full Privacy Policy</summary>'
    "          <pre class=`"legal-text`">$privacyText</pre>"
    '        </details>'
    '      </section>'
    ''
) -join "`r`n"

$quickMarker = '      <section id="quick-start" data-search-section>'
if (-not $html.Contains($quickMarker)) { throw 'Quick-start marker not found in help page.' }
$html = $html.Replace($quickMarker, $installSection + $quickMarker)

$namingMarker = '      <section id="naming" data-search-section>'
if (-not $html.Contains($namingMarker)) { throw 'Naming marker not found in help page.' }
$html = $html.Replace($namingMarker, $proSection + $namingMarker)

$privacyMarker = '      <section id="privacy" data-search-section>'
if (-not $html.Contains($privacyMarker)) { throw 'Privacy marker not found in help page.' }
$html = $html.Replace($privacyMarker, $legalSection + $privacyMarker)

Write-Utf8NoBom -Path $helpPath -Content $html
Log ("UPDATED=" + $helpPath)

$releaseInfo = Join-Path $Repo 'documents\Release-Info.txt'
$runtimeStatus = Join-Path $Repo 'documents\testing\Runtime-Test-Status.txt'
foreach ($docPath in @($releaseInfo, $runtimeStatus)) {
    if (-not (Test-Path -LiteralPath $docPath -PathType Leaf)) {
        throw ("Required status file missing: " + $docPath)
    }
    Backup-File -Source $docPath -BackupRoot $backupRoot
    $doc = Get-Content -LiteralPath $docPath -Raw -Encoding UTF8
    $block = @(
    ''
    'PUBLISHER_LEGAL_PATCH=APPLIED'
    "PUBLISHER_LEGAL_PATCH_TIMESTAMP=$([DateTime]::UtcNow.ToString('o'))"
    "PUBLISHER_LEGAL_PATCH_HEAD=$head"
    'PUBLISHER_LEGAL_PATCH_SCOPE=EULA;Privacy;Listing;Third-Party-Notices;Help'
    'PUBLISHER_LEGAL_PATCH_COMMIT=NONE'
    'PUBLISHER_LEGAL_PATCH_PUSH=NONE'
    'PUBLISHER_LEGAL_PATCH_PUBLICATION=NONE'
) -join "`r`n"
    $doc = $doc.TrimEnd() + $block + "`r`n"
    Write-Utf8NoBom -Path $docPath -Content $doc
    Log ("UPDATED=" + $docPath)
}

$statusLines = @(& git -C $Repo status '--porcelain=v1')
$trackedDirty = @($statusLines | Where-Object { -not $_.StartsWith('??') }).Count
$untracked = @($statusLines | Where-Object { $_.StartsWith('??') }).Count
$docsDirty = @($statusLines | Where-Object { -not $_.StartsWith('??') -and $_ -match 'documents[\\/]' }).Count

foreach ($docPath in @($releaseInfo, $runtimeStatus)) {
    $doc = Get-Content -LiteralPath $docPath -Raw -Encoding UTF8
    $doc = [regex]::Replace($doc, '(?m)^DIRTY_FILES=.*$', "DIRTY_FILES=$trackedDirty")
    $doc = [regex]::Replace($doc, '(?m)^UNTRACKED_FILES=.*$', "UNTRACKED_FILES=$untracked")
    $doc = [regex]::Replace($doc, '(?m)^DOCS_DIRTY=.*$', "DOCS_DIRTY=$docsDirty")
    Write-Utf8NoBom -Path $docPath -Content $doc
}

Log ("DIRTY_FILES=" + $trackedDirty)
Log ("UNTRACKED_FILES=" + $untracked)
Log ("DOCS_DIRTY=" + $docsDirty)

& git -C $Repo -c core.safecrlf=false diff --check
$diffExit = $LASTEXITCODE
Log ("GIT_DIFF_CHECK_EXIT=" + $diffExit)

$phase6 = Join-Path $Repo 'scripts\verification\phase6_source_verify.ps1'
$phase6Exit = -1
if (Test-Path -LiteralPath $phase6 -PathType Leaf) {
    $command = Get-Command -Name $phase6
    $phaseOutput = @()
    if ($command.Parameters.ContainsKey('RepoRoot')) {
        $phaseOutput = @(& $phase6 -RepoRoot $Repo -SkipBuild 2>&1)
    } else {
        Push-Location $Repo
        try {
            $phaseOutput = @(& $phase6 -SkipBuild 2>&1)
        } finally {
            Pop-Location
        }
    }
    $phase6Exit = $LASTEXITCODE
    $phaseOutput | ForEach-Object { Log ("PHASE6=" + $_.ToString()) }
} else {
    Log ("PHASE6=NOT_FOUND")
}

Log ("PHASE6_EXIT=" + $phase6Exit)
Log ("RESULT=" + $(if ($diffExit -eq 0 -and $phase6Exit -eq 0) { 'PASS' } else { 'FAIL' }))
Log "COMMIT=NONE"
Log "PUSH=NONE"
Log "TAG=NONE"
Log "RELEASE=NONE"
Log "INSTALLER=NONE"
Log "DEPLOY=NONE"
Log "MARKETPLACE_PUBLICATION=NONE"
Log "NEXT=Review diff, then run legal/media/technical closure gates"

$logText = $transcript -join [Environment]::NewLine
[System.IO.File]::WriteAllText($logPath, $logText, (New-Object System.Text.UTF8Encoding($false)))
if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) {
    Set-Clipboard -Value $logText
    Log "CLIPBOARD=PASS"
} else {
    Log "CLIPBOARD=UNAVAILABLE"
}
Write-Output ("LOG=" + $logPath)

if ($diffExit -ne 0 -or $phase6Exit -ne 0) {
    exit 1
}
