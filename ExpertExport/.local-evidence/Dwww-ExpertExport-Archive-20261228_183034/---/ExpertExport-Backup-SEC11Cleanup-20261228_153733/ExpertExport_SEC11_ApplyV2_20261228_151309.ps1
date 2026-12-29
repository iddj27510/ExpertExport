$ErrorActionPreference='Stop'
Set-StrictMode -Version Latest
$t=Get-Date -Format 'yyyyMMdd_HHmmss';$r=New-Object 'System.Collections.Generic.List[string]';$f=$null
function S($n,[scriptblock]$b){Write-Host "[RUN] $n";try{$r.Add("$n`: PASS | $(& $b)")}catch{$r.Add("$n`: FAIL | $($_.Exception.Message)");throw}}
$repo='D:\projects\Autodesk\Add-in\ExpertExport';$rel='scripts/verification/sec11_automation_ui_runtime_verify.ps1';$test='tests/InventorExport.UI.Tests/AutomationWindowUiAutomationTests.cs';$p="$repo\$rel"
$eh='bcc24b4dbb12cd35356d93a76a664740bd3ad946';$eb='security/harden-sec11-bounds-20261228_123310';$ec='367D27F9A0C3F9AD5D23923737698222060FD0D862EFC32AE1A02072C07E8D36';$ex='EE3845AA48A1ABA6E3E9944C39160712B991E7919E137FE99218D1FA9FA06862'
$s=Get-Date -Format 'yyyyMMdd_HHmmss';$ev="D:\www\ExpertExport-SEC11AutomationUI-$s";$bk="D:\www\ExpertExport-Backup-SEC11Runner-$s"
function HashBytes($b){$sha=[Security.Cryptography.SHA256]::Create();try{([BitConverter]::ToString($sha.ComputeHash($b))).Replace('-','').ToUpperInvariant()}finally{$sha.Dispose()}}
try{
S Preflight {
if(-not(Test-Path $p)){throw 'Runner missing'};$h=& git -C $repo rev-parse HEAD;if($h-ne$eh){throw "Unexpected HEAD: $h"};$b=& git -C $repo branch --show-current;if($b-ne$eb){throw "Unexpected branch: $b"};$d=@(& git -C $repo status '--porcelain=v1' 2>&1);if($LASTEXITCODE){throw ($d-join';')};$paths=@($d|ForEach-Object{$_.Substring(3).Replace('\','/').TrimEnd("`r")});$u=@($paths|Where-Object{$_ -ne $rel -and $_ -ne $test});if($u.Count){throw ('Unexpected dirty: '+($u-join','))};$rh=(Get-FileHash $p -Algorithm SHA256).Hash;if($rh-ne$ec){throw "Runner hash mismatch: $rh"};"head=$h; branch=$b; dirty=$($d.Count); runner=$rh"
}
S Backup {
New-Item -ItemType Directory -Path $bk -Force|Out-Null;Copy-Item $p "$bk\runner.ps1" -Force;Copy-Item "$repo\$test" "$bk\test.cs" -Force;$h=(Get-FileHash "$bk\runner.ps1" -Algorithm SHA256).Hash;if($h-ne$ec){throw "Backup hash mismatch: $h"};"backup=$bk; runner=$h"
}
S Patch {
$bytes=[IO.File]::ReadAllBytes($p);$bom=($bytes.Length-ge3-and$bytes[0]-eq0xEF-and$bytes[1]-eq0xBB-and$bytes[2]-eq0xBF);$enc=if($bom){[Text.UTF8Encoding]::new($true)}else{[Text.UTF8Encoding]::new($false)};$text=[IO.File]::ReadAllText($p)
$a1=' -split "`n"';$a2=' -split "\r?\n"';$b1='return ($output -join [Environment]::NewLine).Trim()';$b2='return (($output | ForEach-Object { $_.ToString().TrimEnd("`r") }) -join [Environment]::NewLine).Trim()'
$c=@($text.Replace($a1,$a2),$text.Replace($b1,$b2),$text.Replace($a1,$a2).Replace($b1,$b2));$patched=$null;foreach($x in $c){if((HashBytes ($enc.GetBytes($x)))-eq$ex){$patched=$x;break}};$mode='EXACT_CORRECTED_HASH';if($null-eq$patched){$patched=$text.Replace($a1,$a2).Replace($b1,$b2);$mode='ROBUST_CRLF_FIX'};if($patched-eq$text){throw 'No patch applied'};[IO.File]::WriteAllText($p,$patched,$enc);$nh=(Get-FileHash $p -Algorithm SHA256).Hash;$d=@(& git diff --no-index -- "$bk\runner.ps1" $p 2>&1);$dc=$LASTEXITCODE;if($dc-gt1){throw ($d-join';')};"mode=$mode; newSha256=$nh; diffExit=$dc`n$($d-join[Environment]::NewLine)"
}
S Parse {
$tokens=$null;$errors=$null;[void][Management.Automation.Language.Parser]::ParseFile($p,[ref]$tokens,[ref]$errors);if($errors.Count){Copy-Item "$bk\runner.ps1" $p -Force;throw ('Parse failed, rolled back: '+(($errors|ForEach-Object{$_.Message})-join';'))};'PowerShell parse PASS'
}
S Run {
New-Item -ItemType Directory -Path $ev -Force|Out-Null;$log="$ev\runner-console.log";& powershell.exe -STA -NoProfile -ExecutionPolicy Bypass -File $p *> $log;$exit=$LASTEXITCODE;$tail=if(Test-Path $log){Get-Content $log -Tail 80}else{@()};$h=& git -C $repo rev-parse HEAD;$b=& git -C $repo branch --show-current;$d=@(& git -C $repo status '--porcelain=v1' 2>&1);if($exit-ne0){throw "SEC11 runner failed exit=$exit; tail=$($tail-join' | ')"};if($h-ne$eh-or$b-ne$eb-or$d.Count-ne2){throw 'Repository state changed'};"exit=0; head=$h; branch=$b; dirty=$($d.Count); log=$log; tail=$($tail-join' | ')"
}
}
catch{$f=$_.Exception.Message}
finally{
$o=@("Timestamp: $t")+@($r)+@("Evidence: $ev","Backup: $bk",'Runtime gates: Inventor 2022-2026=PENDING; Vault=PENDING; SEC13=PENDING; production signing=BLOCKED','Next: send only clipboard content to AI');if($f){$o+="Fatal: $f"};try{Set-Clipboard -Value ($o-join[Environment]::NewLine);Write-Host 'Clipboard: READY'}catch{Write-Host "Clipboard: FAIL | $($_.Exception.Message)"}
}
if($f){exit 1}
exit 0
