#requires -Version 7.0
[CmdletBinding()]
param(
    [string]$Repo = 'D:\Projects\Autodesk\Add-in\ExpertExport',
    [switch]$Open
)

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
$failed = $false

try {
    $template = Join-Path $Repo 'documents/testing/Phase6-Manual-Signoff-Template-20261217.json'
    $signoff = Join-Path $Repo 'documents/testing/Phase6-Manual-Signoff-20261217.json'
    if (-not (Test-Path -LiteralPath $template -PathType Leaf)) { throw "Template not found: $template" }

    if (-not (Test-Path -LiteralPath $signoff -PathType Leaf)) {
        Copy-Item -LiteralPath $template -Destination $signoff
        $report.Add("CREATED: $signoff")
    }
    else {
        $report.Add("EXISTS: $signoff")
    }

    $json = Get-Content -LiteralPath $signoff -Raw | ConvertFrom-Json
    $migrated = $false
    if (-not $json.PSObject.Properties['notApplicable']) {
        $json | Add-Member -NotePropertyName 'notApplicable' -NotePropertyValue @()
        $migrated = $true
    }
    if (-not $json.PSObject.Properties['notApplicableReasons']) {
        $json | Add-Member -NotePropertyName 'notApplicableReasons' -NotePropertyValue ([pscustomobject]@{})
        $migrated = $true
    }
    if ($migrated) {
        $json | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $signoff -Encoding utf8 -NoNewline
        $report.Add('SCHEMA_MIGRATION: PASS')
    }

    $report.Add("VERSION: $($json.version)")
    $report.Add("RESULT: $($json.result)")
    $report.Add("SOURCE_COMMIT: $($json.sourceCommit)")
    $report.Add("TIMESTAMP_UTC: $($json.timestampUtc)")

    $checkProperties = @($json.checks.PSObject.Properties)
    $knownNames = @($checkProperties.Name)
    $na = @($json.notApplicable | Where-Object { $null -ne $_ -and [string]$_ })
    $unknownNa = @($na | Where-Object { $_ -notin $knownNames })
    $missingNaReasons = @($na | Where-Object { [string]($json.notApplicableReasons.$_) -notmatch '\S' })
    $pendingChecks = @($checkProperties | Where-Object { $_.Value -ne $true -and $_.Name -notin $na } | ForEach-Object { $_.Name })
    $trueCount = @($checkProperties | Where-Object { $_.Value -eq $true }).Count
    $report.Add("CHECKS_TOTAL: $($checkProperties.Count)")
    $report.Add("CHECKS_TRUE: $trueCount")
    $report.Add("CHECKS_NOT_APPLICABLE: $($na.Count)")
    $report.Add("CHECKS_PENDING: $($pendingChecks.Count)")
    if ($na.Count -gt 0) { $report.Add("NOT_APPLICABLE_NAMES: $($na -join ', ')") }
    if ($pendingChecks.Count -gt 0) { $report.Add("PENDING_NAMES: $($pendingChecks -join ', ')") }
    if ($unknownNa.Count -gt 0) { $report.Add("INVALID_NOT_APPLICABLE: $($unknownNa -join ', ')") }
    if ($missingNaReasons.Count -gt 0) { $report.Add("NOT_APPLICABLE_MISSING_REASON: $($missingNaReasons -join ', ')") }

    $evidenceCount = @($json.evidence).Count
    $report.Add("EVIDENCE_ENTRIES: $evidenceCount")

    $commitValid = [string]$json.sourceCommit -match '^[0-9a-fA-F]{40}$'
    $timestampValid = $null -ne $json.timestampUtc
    $naValid = $unknownNa.Count -eq 0 -and $missingNaReasons.Count -eq 0
    $complete = $json.result -eq 'PASS' -and $pendingChecks.Count -eq 0 -and $naValid -and $evidenceCount -gt 0 -and $commitValid -and $timestampValid
    $report.Add($(if ($complete) { 'MANUAL_SIGNOFF: PASS' } else { 'MANUAL_SIGNOFF: INCOMPLETE' }))

    if ($Open -and -not $complete) {
        Start-Process -FilePath 'notepad.exe' -ArgumentList $signoff
        $report.Add('NOTEPAD: OPENED')
    }
}
catch {
    $failed = $true
    $report.Add('MANUAL_SIGNOFF_HELPER: FAIL')
    $report.Add("ERROR: $($_.Exception.Message)")
}
finally {
    $text = $report -join [Environment]::NewLine
    Write-Host $text
    try { Set-Clipboard -Value $text -ErrorAction Stop; Write-Host 'CLIPBOARD: PASS' }
    catch { Write-Host 'CLIPBOARD: UNAVAILABLE' }
}

if ($failed) { throw 'Manual sign-off helper failed.' }
