[CmdletBinding()]
param(
    [string]$Root = (Get-Location).Path
)

$ErrorActionPreference = 'Stop'
try {
$root = (Resolve-Path -LiteralPath $Root).ProviderPath
Set-Location $root
$warnings = [System.Collections.Generic.List[string]]::new()

function Pass([string]$Text) { Write-Output "PASS | $Text" }
function Warn([string]$Text) { $warnings.Add($Text); Write-Output "WARN | $Text" }

$tracked = @(& git ls-files)
if ($LASTEXITCODE -ne 0) { throw 'git ls-files failed.' }
$forbidden = @($tracked | Where-Object { $_ -match '(?i)\.(dll|exe|msi|pdb|zip|interop(\..+)?)$' })
if ($forbidden.Count -gt 0) { throw "Tracked forbidden binaries: $($forbidden -join '; ')" }
Pass "Source-only tracked files=$($tracked.Count)"

$secretHits = @(& git grep -n -I -E 'BEGIN (RSA |EC |OPENSSH )?PRIVATE KEY|AccountKey=|SharedAccessSignature=|ghp_[A-Za-z0-9]{20,}|github_pat_[A-Za-z0-9_]{20,}|AKIA[0-9A-Z]{16}' -- . ':(exclude)scripts/security/validate_ci_security.ps1' 2>&1)
if ($LASTEXITCODE -eq 0 -and $secretHits.Count -gt 0) { throw "Potential secrets: $($secretHits -join '; ')" }
$assignmentHits = @(& git grep -n -I -i -E '(password|pwd|api[_-]?key|secret|token)\s*=\s*["''][^"'']{6,}["'']' -- . ':(exclude)scripts/security/validate_ci_security.ps1' 2>&1)
if ($LASTEXITCODE -eq 0 -and $assignmentHits.Count -gt 0) { throw "Potential secret assignments: $($assignmentHits -join '; ')" }
Pass 'Secret pattern scan'

$trackedLocks = @(& git ls-files -- '**/packages.lock.json')
if ($LASTEXITCODE -ne 0) { throw 'git ls-files lock check failed.' }
$generatedLocks = @($trackedLocks | Where-Object { $_ -match 'tests/ExpertExport\..*Smoke/packages\.lock\.json$' })
if ($generatedLocks.Count -gt 0) { throw "Generated smoke lock files must not be tracked: $($generatedLocks -join '; ')" }
Pass "Lock policy=PASS tracked=$($trackedLocks.Count) generated_smoke_tracked=0"

$vuln = & dotnet list ExpertExport.sln package --vulnerable --include-transitive 2>&1
$vulnExit = $LASTEXITCODE
$vulnText = $vuln | Out-String
if ($vulnText -match '(?i)\b(high|critical)\b') { throw "High/Critical vulnerabilities:`n$vulnText" }
if ($vulnText -match '(?i)\b(moderate|low)\b') { Warn "Moderate/Low vulnerabilities:`n$vulnText" }
elseif ($vulnExit -eq 0) { Pass 'NuGet vulnerability scan' }
else { Warn "NuGet vulnerability scan exit=$vulnExit" }

$hardcoded = @(& git grep -n -I 'C:\\Users\\' -- installer 2>&1)
if ($LASTEXITCODE -eq 0 -and $hardcoded.Count -gt 0) { Warn "Hardcoded user paths in installer: $($hardcoded -join '; ')" }
else { Pass 'No hardcoded user paths in installer' }

$hardcodedOutput = @(& git grep -n -I -E 'ExpertExport-Setup-[0-9]+\.[0-9]+\.[0-9]+\.(exe|msi)' -- 'installer/*.ps1' 'installer/wix/*.ps1' 2>&1)
if ($LASTEXITCODE -eq 0 -and $hardcodedOutput.Count -gt 0) { throw "Hardcoded installer output version: $($hardcodedOutput -join '; ')" }
Pass 'Installer output names are version-derived'

$networkMarkers = 'HttpClient|HttpWebRequest|WebRequest|WebClient|Cloudflare|workers\.dev|example\.invalid'
$networkFiles = Get-ChildItem -LiteralPath (Join-Path $root 'src') -Recurse -File |
    Where-Object { $_.Extension -in @('.cs', '.xaml', '.csproj') -and $_.FullName -notmatch '[\\/](obj|bin)[\\/]' }
$networkHits = $networkFiles | Select-String -Pattern $networkMarkers
if ($networkHits) { throw ("Active FREE runtime network markers found: " + (($networkHits | Select-Object -First 10 | ForEach-Object { $_.Path + ':' + $_.LineNumber }) -join ', ')) }
else { Pass 'No active runtime network client or cloud endpoint markers' }

Write-Output "CI SECURITY VALIDATION: PASS | warnings=$($warnings.Count)"
}
catch {
    Write-Error $_.Exception.Message -ErrorAction Continue
    throw
}
