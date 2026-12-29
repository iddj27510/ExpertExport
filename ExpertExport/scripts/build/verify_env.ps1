. (Join-Path (Split-Path -Parent $PSScriptRoot) "_common.ps1")

# ACTION: Proverava .NET SDK, solution, interop baseline i dokumentaciju.
# VERIFY: Obavezni fajlovi postoje i interop hashovi odgovaraju matrici.
# FEEDBACK: Rezultat se kopira u clipboard.

Start-Report "EXPERT EXPORT - VERIFY ENVIRONMENT"
try {
    $root = Get-ProjectRoot
    $checks = [ordered]@{
        "Solution" = Join-Path $root "ExpertExport.sln"
        "AddIn project" = Join-Path $root "src\MainAddIn\InventorExport.MainAddIn.csproj"
        "Interop 2022" = Join-Path $root "lib\interop\2022\Autodesk.Inventor.Interop.dll"
        "Interop 2025" = Join-Path $root "lib\interop\2025\Autodesk.Inventor.Interop.dll"
        "Interop 2027" = Join-Path $root "lib\interop\2027\Autodesk.Inventor.Interop.dll"
        "Product specification" = Join-Path $root "documents\product\Expert Export.txt"
        "Master rules" = "D:\Projects\Autodesk\Add-in\documents\product\Add-Ins.txt"
        "Lessons" = "D:\Projects\Autodesk\Add-in\documents\planning\Lessons-Learned.txt"
    }

    foreach ($name in $checks.Keys) {
        if (-not (Test-Path -LiteralPath $checks[$name] -PathType Leaf)) { throw "Nedostaje: $name -> $($checks[$name])" }
        Add-Report "VERIFIED: $name"
    }

    $expected = @{
        "Interop 2022" = "459871831CA395FA4B1AE1182EADFEFAF20EF6135A87D9A2155E355595CD7671"
        "Interop 2025" = "C1FAB7B4BD070AACFF11C6790CC72BFF3A60C3F77E24AFE561B9786EFE24AC72"
        "Interop 2027" = "6561439B836826F48FFDEEF30E9C2E300280DF620763A9275D91113A933FE373"
    }
    foreach ($name in $expected.Keys) {
        $hash = (Get-FileHash -LiteralPath $checks[$name] -Algorithm SHA256).Hash
        if ($hash -ne $expected[$name]) { throw "$name SHA256 mismatch: $hash" }
        Add-Report "VERIFIED: $name SHA256=$hash"
    }

    $sdks = @(& dotnet --list-sdks 2>&1)
    if ($LASTEXITCODE -ne 0 -or $sdks.Count -eq 0) { throw ".NET SDK nije dostupan." }
    Add-Report "VERIFIED: .NET SDKs: $($sdks -join '; ')"
    Complete-Report -Success $true -Next "Pokreni build_all.ps1 ili publish.ps1."
}
catch {
    Complete-Report -Success $false -Error $_.Exception.Message
}
