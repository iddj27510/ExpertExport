. (Join-Path (Split-Path -Parent $PSScriptRoot) "_common.ps1")

# ACTION: Cisti i build-uje citavo Expert Export resenje za sve TFM-ove.
# VERIFY: Nula warning-a i nula gresaka.
# FEEDBACK: Rezultat se kopira u clipboard.

Start-Report "EXPERT EXPORT - BUILD ALL"
try {
    $root = Get-ProjectRoot
    $solution = Join-Path $root "ExpertExport.sln"
    if (-not (Test-Path -LiteralPath $solution)) { throw "Solution nije pronadjena: $solution" }

    Invoke-CheckedDotNet "Restore" @("restore", $solution, "--verbosity", "minimal")
    Invoke-CheckedDotNet "Clean Release" @("clean", $solution, "-c", "Release", "--verbosity", "minimal")
    Invoke-CheckedDotNet "Build all TFMs" @("build", $solution, "-c", "Release", "--verbosity", "minimal")
    Complete-Report -Success $true -Next "Pokreni publish.ps1."
}
catch {
    Complete-Report -Success $false -Error $_.Exception.Message
}
