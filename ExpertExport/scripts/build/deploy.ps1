param()

. (Join-Path (Split-Path -Parent $PSScriptRoot) "_common.ps1")

# ACTION: Compatibility wrapper za aktuelni per-year deploy.
# VERIFY: Poziva deploy_interop_v3.ps1 i proverava exit code.
# FEEDBACK: Rezultat se kopira u clipboard.

Start-Report "EXPERT EXPORT - DEPLOY"
try {
    $deploy = Join-Path (Split-Path -Parent $PSScriptRoot) "installer\deploy_interop_v3.ps1"
    if (-not (Test-Path -LiteralPath $deploy -PathType Leaf)) { throw "Nedostaje deploy skripta: $deploy" }
    $deployOutput = & $deploy
    $deployText = $deployOutput -join [Environment]::NewLine
    Write-Output $deployText
    if ($deployText -notmatch 'RESULT:\s*PASS') { throw 'deploy_interop_v3.ps1 did not report PASS.' }
    Complete-Report -Success $true -Next "Pokreni runtime_check.ps1."
}
catch {
    Complete-Report -Success $false -Error $_.Exception.Message
}