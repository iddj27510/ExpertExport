$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$t = Get-Date -Format 'yyyyMMdd_HHmmss'
$r = New-Object 'System.Collections.Generic.List[string]'
$f = $null
function S($n, [scriptblock]$b) {
    Write-Host "[RUN] $n"
    try { $r.Add("$n`: PASS | $(& $b)") }
    catch { $r.Add("$n`: FAIL | $($_.Exception.Message)") }
}
$repo = 'D:\projects\Autodesk\Add-in\ExpertExport'
$runnerRel = 'scripts/verification/sec11_automation_ui_runtime_verify.ps1'
$testRel = 'tests/InventorExport.UI.Tests/AutomationWindowUiAutomationTests.cs'
$correctedRunnerHash = 'EE3845AA48A1ABA6E3E9944C39160712B991E7919E137FE99218D1FA9FA06862'
$correctedBundleHash = 'E4E268F4A887EC0C0EBF9F0D0B006AB534DEE952AE74A1CB3AC2987A859C7932'
function Get-HexHash([byte[]]$Bytes) {
    $sha = [Security.Cryptography.SHA256]::Create()
    try { ([BitConverter]::ToString($sha.ComputeHash($Bytes))).Replace('-', '').ToUpperInvariant() }
    finally { $sha.Dispose() }
}
try {
    S Truth {
        $h = & git -C $repo rev-parse HEAD
        $b = & git -C $repo branch --show-current
        $s = @(& git -C $repo status '--porcelain=v1' 2>&1)
        "head=$h; branch=$b; dirty=$($s.Count);`n$($s -join [Environment]::NewLine)"
    }
    S CurrentRunner {
        $p = Join-Path $repo $runnerRel
        if (-not (Test-Path $p)) { throw "Missing $p" }
        $h = (Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash
        $c = Get-Content -LiteralPath $p -Raw
        "path=$p; sha256=$h; lines=$((Get-Content -LiteralPath $p).Count)`n$c"
    }
    S CurrentTest {
        $p = Join-Path $repo $testRel
        if (-not (Test-Path $p)) { throw "Missing $p" }
        $h = (Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash
        $c = Get-Content -LiteralPath $p -Raw
        "path=$p; sha256=$h; lines=$((Get-Content -LiteralPath $p).Count)`n$c"
    }
    S FailedEvidence {
        $root = 'D:\www\ExpertExport-SEC11AutomationUI-20261228_134841'
        if (-not (Test-Path $root)) { throw "Missing $root" }
        $files = @(Get-ChildItem -LiteralPath $root -Recurse -File -ErrorAction SilentlyContinue)
        $out = foreach ($file in $files) {
            $rel = $file.FullName.Substring($root.Length).TrimStart('\')
            $h = (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash
            $body = ''
            if ($file.Extension -match '^\.(log|txt|json|xml|ps1|cs)$') {
                $body = Get-Content -LiteralPath $file.FullName -Raw
            }
            "FILE: $rel | bytes=$($file.Length) | sha256=$h`n$body"
        }
        $out -join [Environment]::NewLine
    }
    S Candidates {
        $items = @(Get-ChildItem -LiteralPath 'D:\www' -Recurse -ErrorAction SilentlyContinue | Where-Object { $_.Name -match 'SEC11|sec11|AutomationUI' })
        if ($items.Count -eq 0) { throw 'No SEC11 candidates under D:\www' }
        $out = foreach ($item in $items) {
            if ($item.PSIsContainer) {
                "DIR: $($item.FullName)"
                continue
            }
            $h = (Get-FileHash -LiteralPath $item.FullName -Algorithm SHA256).Hash
            $tag = ''
            if ($h -eq $correctedRunnerHash) { $tag = 'MATCH_CORRECTED_RUNNER' }
            if ($h -eq $correctedBundleHash) { $tag = 'MATCH_CORRECTED_BUNDLE' }
            "FILE: $($item.FullName) | bytes=$($item.Length) | sha256=$h $tag"
            if ($item.Extension -eq '.zip') {
                try {
                    $zip = [IO.Compression.ZipFile]::OpenRead($item.FullName)
                    try {
                        foreach ($e in $zip.Entries) {
                            if ($e.FullName -match 'sec11|AutomationWindowUiAutomationTests') {
                                $ms = New-Object IO.MemoryStream
                                try {
                                    $st = $e.Open()
                                    try { $st.CopyTo($ms) }
                                    finally { $st.Dispose() }
                                    $eh = Get-HexHash $ms.ToArray()
                                    "ZIP_ENTRY: $($e.FullName) | bytes=$($e.Length) | sha256=$eh"
                                    if ($eh -eq $correctedRunnerHash) {
                                        $txt = [Text.Encoding]::UTF8.GetString($ms.ToArray())
                                        "CORRECTED_RUNNER_CONTENT:`n$txt"
                                    }
                                }
                                finally { $ms.Dispose() }
                            }
                        }
                    }
                    finally { $zip.Dispose() }
                }
                catch { "ZIP_READ_FAIL: $($_.Exception.Message)" }
            }
            if ($h -eq $correctedRunnerHash) {
                "CORRECTED_RUNNER_CONTENT:`n$(Get-Content -LiteralPath $item.FullName -Raw)"
            }
        }
        $out -join [Environment]::NewLine
    }
}
catch { $f = $_.Exception.Message }
finally {
    $o = @("Timestamp: $t") + @($r) + @(
        'Runtime gates: PENDING | no SEC11 WPF run performed',
        'Backup: NONE | read-only inspection',
        "Repo: $repo",
        'Next: send only clipboard content to AI'
    )
    if ($f) { $o += "Fatal: $f" }
    try { Set-Clipboard -Value ($o -join [Environment]::NewLine); Write-Host 'Clipboard: READY' }
    catch { Write-Host "Clipboard: FAIL | $($_.Exception.Message)" }
}
