$ErrorActionPreference='Stop'
Set-StrictMode -Version Latest
$t=Get-Date -Format 'yyyyMMdd_HHmmss';$r=New-Object 'System.Collections.Generic.List[string]';$f=$null
function S($n,[scriptblock]$b){Write-Host "[RUN] $n";try{$r.Add("$n`: PASS | $(& $b)")}catch{$r.Add("$n`: FAIL | $($_.Exception.Message)");throw}}
$d='D:\www';$keep='D:\www\ExpertExport-SEC11AutomationUI-20261228_142921';$keepLog='D:\www\ExpertExport-SEC11-PatchTestRun-20261228_152921.log';$s=Get-Date -Format 'yyyyMMdd_HHmmss';$bk="$d\ExpertExport-Backup-SEC11Cleanup-$s"
try{
S Preflight {
if(-not(Test-Path "$keep\report.txt")){throw 'Successful SEC11 evidence missing'};$rep=Get-Content "$keep\report.txt" -Raw;if($rep-notmatch'SEC11_AUTOMATION_UI_RUNTIME=PASS' -or $rep-notmatch'SEC11_TRX=PASS \| total=3 passed=3 failed=0 notExecuted=0'){throw 'Successful SEC11 evidence marker missing'};$o=@(& git -C 'D:\projects\Autodesk\Add-in\ExpertExport' diff --check 2>&1);if($LASTEXITCODE-ne0){throw ($o-join'; ')};"keep=$keep; diff-check=PASS"
}
S BackupAndMove {
New-Item -ItemType Directory -Path $bk -Force|Out-Null;$stale=@(Get-ChildItem -LiteralPath $d -Directory -Filter 'ExpertExport-SEC11AutomationUI-*'|Where-Object{$_.FullName-ne$keep});$stale+=@(Get-ChildItem -LiteralPath $d -File|Where-Object{($_.Name-match'^ExpertExport_SEC11_.*\.ps1$'-or $_.Name-match'^ExpertExport_SEC11-.*\.log$'-or $_.Name-match'^D_\d{8}_\d{6}(?:_\d+)?\.ps1$'-or $_.Name-match'^D2_\d{8}_\d{6}(?:_\d+)?\.ps1$')-and $_.FullName-ne$keepLog-and $_.FullName-ne$PSCommandPath});$moved=@();foreach($x in $stale){Move-Item -LiteralPath $x.FullName -Destination $bk -Force;$moved+=$x.Name};"backup=$bk; moved=$($moved.Count); items=$($moved-join', ')"
}
S Verify {
if(-not(Test-Path "$keep\report.txt")){throw 'Successful evidence was removed'};$remaining=@(Get-ChildItem -LiteralPath $d -Directory -Filter 'ExpertExport-SEC11AutomationUI-*');$remaining+=@(Get-ChildItem -LiteralPath $d -File|Where-Object{$_.Name-match'^ExpertExport_SEC11_.*\.ps1$'-or $_.Name-match'^ExpertExport_SEC11-.*\.log$'-or $_.Name-match'^D_\d{8}_\d{6}(?:_\d+)?\.ps1$'-or $_.Name-match'^D2_\d{8}_\d{6}(?:_\d+)?\.ps1$'});"remaining=$($remaining.Count); keep=$keep; successfulLog=$keepLog"
}
}
catch{$f=$_.Exception.Message}
finally{
$o=@("Timestamp: $t")+@($r)+@("Backup: $bk",'Runtime gates: Inventor 2022-2026=PENDING; Vault=PENDING; SEC13=PENDING; production signing=BLOCKED','Commit: NONE','Push: NONE','Tag: NONE','Release: NONE','Next: send only clipboard content to AI');if($f){$o+="Fatal: $f"};try{Set-Clipboard -Value ($o-join[Environment]::NewLine);Write-Host 'Clipboard: READY'}catch{Write-Host "Clipboard: FAIL | $($_.Exception.Message)"}
}
if($f){exit 1}
exit 0
