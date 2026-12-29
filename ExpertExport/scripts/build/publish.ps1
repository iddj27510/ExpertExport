. (Join-Path (Split-Path -Parent $PSScriptRoot) "_common.ps1")

# ACTION: Cisti i publishuje net48, net8.0-windows i net10.0-windows.
# VERIFY: Nula warning-a i obavezni publish fajlovi po TFM-u.
# FEEDBACK: Rezultat se kopira u clipboard.

Start-Report "EXPERT EXPORT - PUBLISH ALL"
try {
    $root = Get-ProjectRoot
    $solution = Join-Path $root "ExpertExport.sln"
    $project = Join-Path $root "src\MainAddIn\InventorExport.MainAddIn.csproj"
    if (-not (Test-Path -LiteralPath $project)) { throw "AddIn projekat nije pronadjen: $project" }

    Invoke-CheckedDotNet "Restore" @("restore", $solution, "--verbosity", "minimal")
    Invoke-CheckedDotNet "Clean Release" @("clean", $solution, "-c", "Release", "--verbosity", "minimal")

    foreach ($tfm in @("net48", "net8.0-windows", "net10.0-windows")) {
        $out = Join-Path $root ("artifacts\publish\" + $tfm)
        Invoke-CheckedDotNet "Publish $tfm" @(
            "publish", $project, "-c", "Release", "-f", $tfm,
            "-o", $out, "--verbosity", "minimal"
        )

        $required = @(
            "InventorExport.MainAddIn.dll", "InventorExport.Core.dll",
            "InventorExport.UI.dll", "InventorExport.Engines.dll",
            "ExpertExport.Inventor.addin"
        )
        if ($tfm -ne "net48") { $required += "InventorExport.MainAddIn.deps.json" }
        foreach ($name in $required) {
            $path = Join-Path $out $name
            if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Nedostaje: $tfm\$name" }
            Add-Report "VERIFIED: $tfm\$name | SHA256=$((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash)"
        }
    }

    $cliProject = Join-Path $root "src\Automation\ExpertExport.Automation.Cli\ExpertExport.Automation.Cli.csproj"
    $cliOut = Join-Path $root "artifacts\automation"
    Invoke-CheckedDotNet "Publish Automation CLI" @(
        "publish", $cliProject, "-c", "Release", "-o", $cliOut, "--verbosity", "minimal"
    )
    $cliDll = Join-Path $cliOut 'ExpertExport.Automation.Cli.dll'
    if (-not (Test-Path -LiteralPath $cliDll -PathType Leaf)) { throw "Nedostaje Automation CLI: $cliDll" }
    Add-Report "VERIFIED: automation\ExpertExport.Automation.Cli.dll | SHA256=$((Get-FileHash -LiteralPath $cliDll -Algorithm SHA256).Hash)"

    $resultText = Complete-Report -Success $true -Next "Run deploy.ps1."
}
catch {
    $resultText = Complete-Report -Success $false -Error $_.Exception.Message
}

Write-Output $resultText
if ($resultText -match '(?m)^RESULT: PASS\r?$') { return } else { throw 'Script failed with exit code 1.' }
