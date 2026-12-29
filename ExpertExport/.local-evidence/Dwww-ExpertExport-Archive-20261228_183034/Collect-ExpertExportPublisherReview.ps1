$ErrorActionPreference = 'Stop'

$repo = 'D:\projects\Autodesk\Add-in\ExpertExport'
$stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
$output = Join-Path 'D:\www' ("ExpertExport-PublisherReview-Input-" + $stamp + ".txt")

$relativeFiles = @(
    'documents\legal\EULA.md',
    'documents\legal\Privacy-Policy.md',
    'documents\legal\Third-Party-Notices.md',
    'documents\legal\Telemetry-Privacy-Analysis.md',
    'documents\marketplace\v1.0.0\Listing-Draft.md',
    'documents\marketplace\v1.0.0\Media-Checklist.md',
    'documents\marketplace\v1.0.0\Publisher-Corner-Field-Map.md',
    'documents\product\help\index.html',
    'documents\releases\v0.3.1\marketplace\ExpertExport-Icon.svg',
    'documents\releases\v0.3.1\marketplace\Quick-Start.md',
    'documents\Release-Info.txt',
    'documents\testing\Runtime-Test-Status.txt'
)

$parts = New-Object System.Collections.Generic.List[string]
$parts.Add('EXPERTEXPORT PUBLISHER / LEGAL / MEDIA REVIEW INPUT')
$parts.Add('UTC=' + [DateTime]::UtcNow.ToString('o'))
$parts.Add('REPO=' + $repo)
$parts.Add('')

$found = 0
$missing = 0

foreach ($relative in $relativeFiles) {
    $full = Join-Path $repo $relative
    if (-not (Test-Path -LiteralPath $full -PathType Leaf)) {
        $parts.Add('===== MISSING: ' + $relative + ' =====')
        $parts.Add('')
        $missing++
        continue
    }

    $hash = (Get-FileHash -LiteralPath $full -Algorithm SHA256).Hash
    $content = Get-Content -LiteralPath $full -Raw -Encoding UTF8

    $parts.Add('===== FILE: ' + $relative + ' =====')
    $parts.Add('SHA256=' + $hash)
    $parts.Add('----- BEGIN CONTENT -----')
    $parts.Add($content)
    $parts.Add('----- END CONTENT -----')
    $parts.Add('')
    $found++
}

$parts.Add('SUMMARY=FOUND=' + $found + ';MISSING=' + $missing)
$text = $parts -join [Environment]::NewLine

[System.IO.File]::WriteAllText($output, $text, (New-Object System.Text.UTF8Encoding($false)))
Set-Clipboard -Value $text

Write-Output ('OUTPUT=' + $output)
Write-Output ('FOUND=' + $found)
Write-Output ('MISSING=' + $missing)
Write-Output ('SHA256=' + (Get-FileHash -LiteralPath $output -Algorithm SHA256).Hash)
Write-Output 'CLIPBOARD=PASS'
Write-Output 'NEXT=Send only clipboard content to AI'
