$ErrorActionPreference='Stop'
Set-StrictMode -Version Latest
$t=Get-Date -Format 'yyyyMMdd_HHmmss';$r=New-Object 'System.Collections.Generic.List[string]';$f=$null;$ok=$false
function S($n,[scriptblock]$b){Write-Host "[RUN] $n";try{$r.Add("$n`: PASS | $(& $b)")}catch{$r.Add("$n`: FAIL | $($_.Exception.Message)");throw}}
$repo='D:\projects\Autodesk\Add-in\ExpertExport';$root="$repo\documents";$ev='D:\www\ExpertExport-SEC11AutomationUI-20261228_142921';$head='bcc24b4dbb12cd35356d93a76a664740bd3ad946';$branch='security/harden-sec11-bounds-20261228_123310';$rels=@('CHANGELOG.md','security/SEC04-SEC15-Remediation-20261228.md');$s=Get-Date -Format 'yyyyMMdd_HHmmss';$bk="D:\www\ExpertExport-Backup-SEC11Docs2-$s"
try{
S Preflight {
$h=& git -C $repo rev-parse HEAD;if($h-ne$head){throw "Unexpected HEAD: $h"};$b=& git -C $repo branch --show-current;if($b-ne$branch){throw "Unexpected branch: $b"};$rep=Get-Content "$ev\report.txt" -Raw;if($rep-notmatch'SEC11_AUTOMATION_UI_RUNTIME=PASS' -or $rep-notmatch'SEC11_TRX=PASS \| total=3 passed=3 failed=0 notExecuted=0'){throw 'SEC11 PASS evidence marker missing'};"head=$h; branch=$b; evidence=$ev"
}
S Backup {
New-Item -ItemType Directory -Path $bk -Force|Out-Null;foreach($rel in $rels){$src=Join-Path $root $rel;$dst=Join-Path $bk $rel;New-Item -ItemType Directory -Path (Split-Path $dst) -Force|Out-Null;Copy-Item -LiteralPath $src -Destination $dst -Force};"backup=$bk; files=$($rels.Count)"
}
S Patch {
$changed=@();foreach($rel in $rels){$p=Join-Path $root $rel;$bytes=[IO.File]::ReadAllBytes($p);$bom=($bytes.Length-ge3-and$bytes[0]-eq0xEF-and$bytes[1]-eq0xBB-and$bytes[2]-eq0xBF);$enc=if($bom){[Text.UTF8Encoding]::new($true)}else{[Text.UTF8Encoding]::new($false)};$text=[IO.File]::ReadAllText($p);$before=$text
if($rel-eq'CHANGELOG.md'){$old='- Direct AutomationWindow runtime remains PENDING because the current `OpenAutomation` command does not expose that window.';$new='- Direct AutomationWindow WPF runtime PASS at 2026-12-28T14:29:21Z: total=3 passed=3 failed=0 notExecuted=0. Evidence: `'+$ev+'`. The dedicated STA harness selects the Scheduled export tab; V1 `OpenAutomation` policy remains unchanged.'}
else{$old='- Direct AutomationWindow runtime: PENDING because the current `OpenAutomation` command does not expose that window. Bounded evaluator and automation regression tests PASS.';$new='- Direct AutomationWindow runtime: PASS at 2026-12-28T14:29:21Z on HEAD `'+$head+'`, total=3 passed=3 failed=0 notExecuted=0. Evidence: `'+$ev+'`. The dedicated STA harness selects the Scheduled export tab; V1 entitlement policy remains unchanged. Bounded evaluator and automation regression tests PASS.'}
if(-not$text.Contains($old)){throw "Expected pending bullet not found in $rel"};$text=$text.Replace($old,$new);[IO.File]::WriteAllText($p,$text,$enc);$changed+=$rel}
"changed=$($changed.Count); files=$($changed-join', ')"
}
S Verify {
foreach($rel in $rels){$x=Get-Content (Join-Path $root $rel) -Raw;if($x-match'Direct AutomationWindow.*PENDING'){throw "Stale pending bullet in $rel"};if($x-notmatch'Direct AutomationWindow.*PASS'){throw "Missing PASS bullet in $rel"}};'CHANGELOG and security remediation docs PASS'
}
S GitDiffCheck {
$o=@(& git -C $repo diff --check 2>&1);$e=$LASTEXITCODE;if($e-ne0){throw ($o-join'; ')};'git diff --check PASS'
}
$ok=$true
}
catch{$f=$_.Exception.Message;if(-not$ok-and(Test-Path $bk)){foreach($rel in $rels){$src=Join-Path $bk $rel;if(Test-Path $src){Copy-Item -LiteralPath $src -Destination (Join-Path $root $rel) -Force}};$r.Add('Rollback: PASS | restored documentation from backup')}}
finally{
$o=@("Timestamp: $t")+@($r)+@("Evidence: $ev","Backup: $bk",'Runtime gates: Inventor 2022-2026=PENDING; Vault=PENDING; SEC13=PENDING; production signing=BLOCKED','Commit: NONE','Push: NONE','Tag: NONE','Release: NONE','Next: send only clipboard content to AI');if($f){$o+="Fatal: $f"};try{Set-Clipboard -Value ($o-join[Environment]::NewLine);Write-Host 'Clipboard: READY'}catch{Write-Host "Clipboard: FAIL | $($_.Exception.Message)"}
}
if($f){exit 1}
exit 0
