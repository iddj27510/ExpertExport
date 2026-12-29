$ErrorActionPreference='Stop'
Set-StrictMode -Version Latest
$t=Get-Date -Format 'yyyyMMdd_HHmmss';$r=New-Object 'System.Collections.Generic.List[string]';$f=$null;$ok=$false
function S($n,[scriptblock]$b){Write-Host "[RUN] $n";try{$r.Add("$n`: PASS | $(& $b)")}catch{$r.Add("$n`: FAIL | $($_.Exception.Message)");throw}}
$repo='D:\projects\Autodesk\Add-in\ExpertExport';$root="$repo\documents";$ev='D:\www\ExpertExport-SEC11AutomationUI-20261228_142921';$head='bcc24b4dbb12cd35356d93a76a664740bd3ad946';$branch='security/harden-sec11-bounds-20261228_123310';$rh='32311861C7CE650B6BF91F1EA6A6544C8C2753E978AE577F2C5579AAA9DFA2FB';$th='D775FC095EF86863AF60E7A3625DEB5F8966576C5FEE4FF9AB8146B357A2E0F4'
$rels=@('CURRENT.md','Expert Export.txt','ExpertExport-Status.txt','HANDOFF.txt','INDEX.md','README.txt','Release-Info.txt');$s=Get-Date -Format 'yyyyMMdd_HHmmss';$bk="D:\www\ExpertExport-Backup-SEC11Docs-$s"
try{
S Preflight {
$h=& git -C $repo rev-parse HEAD;if($h-ne$head){throw "Unexpected HEAD: $h"};$b=& git -C $repo branch --show-current;if($b-ne$branch){throw "Unexpected branch: $b"};$rep=Get-Content "$ev\report.txt" -Raw;if($rep-notmatch'SEC11_AUTOMATION_UI_RUNTIME=PASS' -or $rep-notmatch'SEC11_TRX=PASS \| total=3 passed=3 failed=0 notExecuted=0'){throw 'SEC11 PASS evidence marker missing'};if((Get-FileHash "$repo\scripts\verification\sec11_automation_ui_runtime_verify.ps1" -Algorithm SHA256).Hash-ne$rh){throw 'Runner hash mismatch'};if((Get-FileHash "$repo\tests\InventorExport.UI.Tests\AutomationWindowUiAutomationTests.cs" -Algorithm SHA256).Hash-ne$th){throw 'Test hash mismatch'};"head=$h; branch=$b; evidence=$ev"
}
S Backup {
New-Item -ItemType Directory -Path $bk -Force|Out-Null;foreach($rel in $rels){$src=Join-Path $root $rel;$dst=Join-Path $bk $rel;New-Item -ItemType Directory -Path (Split-Path $dst) -Force|Out-Null;Copy-Item -LiteralPath $src -Destination $dst -Force};"backup=$bk; files=$($rels.Count)"
}
S Patch {
$changed=@();foreach($rel in $rels){$p=Join-Path $root $rel;$bytes=[IO.File]::ReadAllBytes($p);$bom=($bytes.Length-ge3-and$bytes[0]-eq0xEF-and$bytes[1]-eq0xBB-and$bytes[2]-eq0xBF);$enc=if($bom){[Text.UTF8Encoding]::new($true)}else{[Text.UTF8Encoding]::new($false)};$text=[IO.File]::ReadAllText($p);$nl=if($text.Contains("`r`n")){"`r`n"}else{"`n"};$before=$text
$text=$text.Replace('LATEST_TIMESTAMP_UTC=2026-12-28T13:28:49Z','LATEST_TIMESTAMP_UTC=2026-12-28T14:29:21Z').Replace('CURRENT_SOURCE_HEAD=ba5a7d6ed4ea6755774acb4020017c4f370a87d3','CURRENT_SOURCE_HEAD='+$head).Replace('DOCUMENTED_SOURCE_HEAD=ba5a7d6ed4ea6755774acb4020017c4f370a87d3','DOCUMENTED_SOURCE_HEAD='+$head).Replace('security/remediate-sec04-sec15-20261228_102836',$branch)
$text=$text.Replace("WORKTREE=CLEAN$nl","WORKTREE=SEC11_HARNESS_AND_DOCS_DIRTY$nl")
$text=$text.Replace("DOCS_DIRTY=0$nl","DOCS_DIRTY=7$nl")
$text=$text.Replace("DIRTY_FILES=0$nl","DIRTY_FILES=9$nl")
$text=$text.Replace("SOURCE_DIRTY=0$nl","SOURCE_DIRTY=2$nl")
$text=$text.Replace("UNTRACKED_FILES=0$nl","UNTRACKED_FILES=2$nl")
$text=$text.Replace("DOCS_SYNC=COMMITTED$nl","DOCS_SYNC=PENDING_COMMIT$nl")
$text=$text.Replace("DOCS_COMMIT=THIS_COMMIT$nl","DOCS_COMMIT=NONE$nl")
$text=$text.Replace("DOCS_COMMIT_HASH=SEE_GIT_HEAD$nl","DOCS_COMMIT_HASH=NONE$nl")
$status='SEC11_AUTOMATION_UI_RUNTIME=PASS | total=3 passed=3 failed=0 notExecuted=0 | evidence='+$ev;$text=$text.Replace('SEC11_AUTOMATION_UI_RUNTIME=PENDING',$status)
if($rel-eq'Expert Export.txt'){$text=$text.Replace('Open gates: SEC-13 custody evidence; SEC11 AutomationWindow runtime; Inventor 2022-2026 runtime; Vault runtime; production signing; VirusTotal vendor review; SmartScreen; legal; Marketplace','Open gates: SEC-13 custody evidence; Inventor 2022-2026 runtime; Vault runtime; production signing; VirusTotal vendor review; SmartScreen; legal; Marketplace')}
if($text-ne$before){[IO.File]::WriteAllText($p,$text,$enc);$changed+=$rel}}
"changed=$($changed.Count); files=$($changed-join', ')"
}
S Verify {
$statusFiles=@('CURRENT.md','Expert Export.txt','ExpertExport-Status.txt','HANDOFF.txt','INDEX.md','README.txt','Release-Info.txt');foreach($rel in $statusFiles){$x=Get-Content (Join-Path $root $rel) -Raw;if($x-notmatch'SEC11_AUTOMATION_UI_RUNTIME=PASS \| total=3 passed=3 failed=0 notExecuted=0'){throw "Missing SEC11 PASS in $rel"};if($x-match'SEC11_AUTOMATION_UI_RUNTIME=PENDING'){throw "Stale SEC11 PENDING in $rel"}};$x=Get-Content "$root\Expert Export.txt" -Raw;if($x-match'Open gates:.*SEC11 AutomationWindow runtime'){throw 'SEC11 still listed as open gate'};'SEC11 documentation consistency PASS'
}
$ok=$true
}
catch{$f=$_.Exception.Message;if(-not$ok-and(Test-Path $bk)){foreach($rel in $rels){$src=Join-Path $bk $rel;if(Test-Path $src){Copy-Item -LiteralPath $src -Destination (Join-Path $root $rel) -Force}};$r.Add('Rollback: PASS | restored documentation from backup')}}
finally{
$o=@("Timestamp: $t")+@($r)+@("Evidence: $ev","Backup: $bk",'Runtime gates: Inventor 2022-2026=PENDING; Vault=PENDING; SEC13=PENDING; production signing=BLOCKED','Commit: NONE','Push: NONE','Tag: NONE','Release: NONE','Next: send only clipboard content to AI');if($f){$o+="Fatal: $f"};try{Set-Clipboard -Value ($o-join[Environment]::NewLine);Write-Host 'Clipboard: READY'}catch{Write-Host "Clipboard: FAIL | $($_.Exception.Message)"}
}
if($f){exit 1}
exit 0
