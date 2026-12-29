#requires -Version 7.0
<#
.SYNOPSIS
  Creates one Inventor instance through COM and opens a document through Documents.Open.
.DESCRIPTION
  Do not pass a document path directly to Inventor.exe in automated tests. On Inventor
  2027 that launch pattern reproduced Design Data/Backgrounds warnings. COM-only creation
  followed by Documents.Open(path, true) was verified without those warnings.
#>
Set-StrictMode -Version Latest

function New-InventorComSession {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [string]$DocumentPath,

        [ValidateRange(0, 120)]
        [int]$StartupDelaySeconds = 15
    )

    if (-not (Test-Path -LiteralPath $DocumentPath -PathType Leaf)) {
        throw "Inventor fixture not found: $DocumentPath"
    }

    Write-Output 'ACTION: Create Inventor through COM, wait for initialization, then open the document through Documents.Open.'
    $app = New-Object -ComObject Inventor.Application
    Write-Output 'COM_CREATE: PASS'

    Start-Sleep -Seconds $StartupDelaySeconds
    try {
        $app.Visible = $true
    }
    catch {
        Write-Output "VISIBLE_WARNING: $($_.Exception.Message)"
    }

    Write-Output 'OPENING_DOCUMENT_VIA_COM'
    $document = $app.Documents.Open($DocumentPath, $true)
    Write-Output "DOCUMENT_OPENED: $($document.FullFileName)"

    $process = Get-Process Inventor -ErrorAction SilentlyContinue |
        Where-Object { $_.MainWindowHandle -ne 0 } |
        Sort-Object StartTime |
        Select-Object -First 1

    if ($null -eq $process) {
        throw 'Inventor process not detected after COM document open.'
    }

    Write-Output "INVENTOR_PID: $($process.Id)"
    Write-Output 'VERIFY: PASS'

    [pscustomobject]@{
        Application = $app
        Document    = $document
        Process     = $process
    }
}

function Close-InventorComSession {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        $Session
    )

    $closed = $false
    try {
        if ($null -ne $Session.Document) {
            $Session.Document.Close($true)
            $closed = $true
        }
    }
    catch {
        Write-Output "DOCUMENT_CLOSE_WARNING: $($_.Exception.Message)"
    }

    try {
        if ($null -ne $Session.Application) {
            $Session.Application.Quit()
            $closed = $true
        }
    }
    catch {
        Write-Output "APPLICATION_QUIT_WARNING: $($_.Exception.Message)"
    }

    if ($closed) {
        Write-Output 'INVENTOR_CLOSED: PASS'
    }
}