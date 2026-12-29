. (Join-Path (Split-Path -Parent $PSScriptRoot) "_common.ps1")

# ACTION: Cisti sve Release build artefakte kroz dotnet clean.
# VERIFY: Solution clean uspeh bez warning-a.
# FEEDBACK: Rezultat se kopira u clipboard.

Start-Report "EXPERT EXPORT - CLEAN"
try {
    $root = Get-ProjectRoot
    $solution = Join-Path $root "ExpertExport.sln"
    if (-not (Test-Path -LiteralPath $solution)) { throw "Solution nije pronadjena: $solution" }

    Invoke-CheckedDotNet "Clean Release" @("clean", $solution, "-c", "Release", "--verbosity", "minimal")
    Complete-Report -Success $true -Next "Pokreni build_all.ps1 ili publish.ps1."
}
catch {
    Complete-Report -Success $false -Error $_.Exception.Message
}
