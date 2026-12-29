$script:Report = [System.Collections.Generic.List[string]]::new()

function Add-Report([string]$Text) {
    $script:Report.Add($Text)
}

function Start-Report([string]$Title) {
    Write-Host $Title
    $script:Report.Clear()
    Add-Report $Title
    Add-Report "Timestamp: $((Get-Date).ToString('o'))"
    Add-Report ""
}

function Complete-Report {
    param(
        [bool]$Success,
        [string]$Next = "",
        [string]$Error = "",
        [string]$Backup = ""
    )

    if ($Backup) { Add-Report "BACKUP: $Backup" }
    Add-Report ""
    Add-Report ("RESULT: " + $(if ($Success) { "PASS" } else { "FAIL" }))
    if ($Error) { Add-Report "ERROR: $Error" }
    if ($Next) { Add-Report "NEXT: $Next" }

    $text = ($script:Report -join [Environment]::NewLine) + [Environment]::NewLine + 'CLIPBOARD: PASS'
    if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) {
        try { Set-Clipboard -Value $text -ErrorAction Stop }
        catch { $text = $text.Replace('CLIPBOARD: PASS', 'CLIPBOARD: UNAVAILABLE') }
    }
    else {
        $text = $text.Replace('CLIPBOARD: PASS', 'CLIPBOARD: UNAVAILABLE')
    }
    Write-Host $text
    return $text
}

function Get-ProjectRoot {
    Split-Path $PSScriptRoot -Parent
}

function Backup-Path([string]$Path, [string]$Category) {
    $root = Get-ProjectRoot
    $backupRoot = Join-Path $root ("backups\" + $Category + "-" + (Get-Date -Format "yyyyMMdd-HHmmss"))
    [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($backupRoot)) | Out-Null
    return $backupRoot
}

function Invoke-CheckedDotNet {
    param(
        [Parameter(Mandatory)][string]$Name,
        [Parameter(Mandatory)][string[]]$Arguments
    )

    Add-Report ""
    Add-Report "STEP: $Name"
    $output = @(& dotnet @Arguments 2>&1)
    $exitCode = $LASTEXITCODE
    $text = ($output | ForEach-Object { "$_" }) -join [Environment]::NewLine
    Add-Report ($text -split '\r?\n' | Where-Object { $_ -notmatch '^\s*$' -and $_ -notmatch 'Time Elapsed' })

    if ($exitCode -ne 0) { throw "$Name failed: exit $exitCode" }
    $warnings = @($text -split '\r?\n' | Where-Object { $_ -match ':\s*warning\s+[A-Z]+\d+:' })
    if ($warnings.Count -gt 0) { throw "$Name produced $($warnings.Count) warning(s)" }
    Add-Report "STEP RESULT: PASS"
}
