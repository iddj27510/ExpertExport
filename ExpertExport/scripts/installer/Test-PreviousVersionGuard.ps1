#requires -Version 5.1
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
try {
    $repoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
    $helper = Join-Path $repoRoot 'installer\ExpertExport-RemovePreviousVersions.ps1'
    $contracts = Join-Path $repoRoot 'installer\tests\installer_contract_tests.ps1'
    if (-not (Test-Path -LiteralPath $helper -PathType Leaf)) { throw "Missing helper: $helper" }
    if (-not (Test-Path -LiteralPath $contracts -PathType Leaf)) { throw "Missing contract tests: $contracts" }
    & $helper -SelfTest
    if ($LASTEXITCODE -ne 0) { throw 'Helper self-test failed.' }
    & $contracts
    if ($LASTEXITCODE -ne 0) { throw 'Installer contract tests failed.' }
    $text = "ACTION=verify previous-version guard`nVERIFY=helper self-test + installer contracts`nRESULT=PASS`nCLIPBOARD=$(if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) { 'PASS' } else { 'UNAVAILABLE' })"
    Write-Output $text
    if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) { Set-Clipboard -Value $text }
}
catch {
    $text = "ACTION=verify previous-version guard`nVERIFY=FAILED`nRESULT=FAIL`nERROR=$($_.Exception.Message)`nCLIPBOARD=$(if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) { 'PASS' } else { 'UNAVAILABLE' })"
    Write-Output $text
    if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) { Set-Clipboard -Value $text }
    exit 1
}
