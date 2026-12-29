. (Join-Path (Split-Path -Parent $PSScriptRoot) "_common.ps1")

# ACTION: Proverava da sva tri publisha sadrze obavezne artefakte.
# VERIFY: Fajlovi postoje i nisu prazni.
# FEEDBACK: Rezultat se kopira u clipboard.

Start-Report "EXPERT EXPORT - PUBLISH SMOKE TEST"
try {
    $root = Get-ProjectRoot
    foreach ($tfm in @("net48", "net8.0-windows", "net10.0-windows")) {
        $out = Join-Path $root ("artifacts\publish\" + $tfm)
        $required = @(
            "InventorExport.MainAddIn.dll", "InventorExport.Core.dll",
            "InventorExport.UI.dll", "InventorExport.Engines.dll",
            "ExpertExport.Inventor.addin"
        )
        if ($tfm -ne "net48") { $required += "InventorExport.MainAddIn.deps.json" }

        foreach ($name in $required) {
            $path = Join-Path $out $name
            if (-not (Test-Path -LiteralPath $path -PathType Leaf) -or (Get-Item -LiteralPath $path).Length -eq 0) {
                throw "Nedostaje ili je prazan: $tfm\$name"
            }
            Add-Report "VERIFIED: $tfm\$name | SHA256=$((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash)"
        }
    }

    Complete-Report -Success $true -Next "Pokreni deploy.ps1."
}
catch {
    Complete-Report -Success $false -Error $_.Exception.Message
}
