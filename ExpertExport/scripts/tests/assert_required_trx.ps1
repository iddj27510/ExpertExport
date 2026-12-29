#requires -Version 5.1
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$TrxPath,
    [ValidateRange(1, 2147483647)][int]$MinimumTotal = 1
)

$ErrorActionPreference = 'Stop'
$exitCode = 1
try {
    if (-not (Test-Path -LiteralPath $TrxPath -PathType Leaf)) {
        throw "TRX not found: $TrxPath"
    }
    [xml]$xml = [IO.File]::ReadAllText($TrxPath)
    $counters = $xml.SelectSingleNode("//*[local-name()='Counters']")
    if ($null -eq $counters) { throw 'TRX Counters node is missing.' }
    $total = [int]$counters.total
    $passed = [int]$counters.passed
    $failed = [int]$counters.failed
    $notExecuted = [int]$counters.notExecuted
    $detail = "total=$total passed=$passed failed=$failed notExecuted=$notExecuted"
    if ($total -lt $MinimumTotal) { throw "Required test count is too low. $detail" }
    if ($failed -ne 0) { throw "Required tests failed. $detail" }
    if ($notExecuted -ne 0) { throw "Required tests were skipped. $detail" }
    if ($passed -ne $total) { throw "Required tests did not all pass. $detail" }
    Write-Host "REQUIRED_TRX=PASS $detail"
    $exitCode = 0
}
catch {
    Write-Host "REQUIRED_TRX=FAIL $($_.Exception.Message)"
    $exitCode = 1
}
finally {
    $text = 'REQUIRED_TRX=' + $(if ($exitCode -eq 0) { 'PASS' } else { 'FAIL' }) + ' | ' + $TrxPath
    try { Set-Clipboard -Value $text -ErrorAction Stop; $text += ' | CLIPBOARD=PASS' }
    catch { $text += ' | CLIPBOARD=UNAVAILABLE' }
    Write-Host $text
    exit $exitCode
}
