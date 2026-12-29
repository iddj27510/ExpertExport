[CmdletBinding()]
param(
    [string]$Destination = 'lib'
)

$ErrorActionPreference = 'Stop'
try {
$uri = 'https://damassets.autodesk.net/content/dam/autodesk/www/files/v31.0.zip'
$expected = '6561439B836826F48FFDEEF30E9C2E300280DF620763A9275D91113A933FE373'
$zip = Join-Path $env:RUNNER_TEMP 'inventor-v31.0.zip'
$extract = Join-Path $env:RUNNER_TEMP 'inventor-v31.0'
if (Test-Path -LiteralPath $extract) { Remove-Item -LiteralPath $extract -Recurse -Force }
Invoke-WebRequest -Uri $uri -OutFile $zip
Expand-Archive -LiteralPath $zip -DestinationPath $extract -Force
$dll = Join-Path $extract 'v31.0/Autodesk.Inventor.Interop.dll'
if (-not (Test-Path -LiteralPath $dll -PathType Leaf)) { throw "Interop DLL nije pronadjen: $dll" }
$actual = (Get-FileHash -LiteralPath $dll -Algorithm SHA256).Hash
if ($actual -ne $expected) { throw "Interop SHA256 mismatch: expected=$expected actual=$actual" }
New-Item -ItemType Directory -Path $Destination -Force | Out-Null
Copy-Item -LiteralPath $dll -Destination (Join-Path $Destination 'Autodesk.Inventor.Interop.dll') -Force
Write-Output "INTEROP SHA256: PASS | $actual"
}
catch {
    Write-Error $_.Exception.Message -ErrorAction Continue
    throw
}
