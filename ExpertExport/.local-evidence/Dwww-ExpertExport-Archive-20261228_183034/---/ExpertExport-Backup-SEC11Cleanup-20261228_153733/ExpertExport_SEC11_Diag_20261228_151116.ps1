$ErrorActionPreference='Stop'
Set-StrictMode -Version Latest
$t=Get-Date -Format 'yyyyMMdd_HHmmss';$r=New-Object 'System.Collections.Generic.List[string]';$f=$null
function S($n,[scriptblock]$b){Write-Host "[RUN] $n";try{$r.Add("$n`: PASS | $(& $b)")}catch{$r.Add("$n`: FAIL | $($_.Exception.Message)")}}
$repo='D:\projects\Autodesk\Add-in\ExpertExport';$rel='scripts/verification/sec11_automation_ui_runtime_verify.ps1';$runner="$repo\$rel";$backup='D:\www\ExpertExport-Backup-SEC11Runner-20261228_151013\runner.ps1';$wrapperEvidence='D:\www\ExpertExport-SEC11AutomationUI-20261228_151013'
try{
S Truth {$h=& git -C $repo rev-parse HEAD;$b=& git -C $repo branch --show-current;$s=@(& git -C $repo status '--porcelain=v1' 2>&1);"head=$h; branch=$b; dirty=$($s.Count);`n$($s-join[Environment]::NewLine)"}
S Runner {if(-not(Test-Path $runner)){throw'Runner missing'};$h=(Get-FileHash $runner -Algorithm SHA256).Hash;$m=@(Select-String -LiteralPath $runner -Pattern 'return \(|dirtyBefore|dirtyAfter|Substring|split|throw' -Context 2,2);"sha256=$h; lines=$((Get-Content $runner).Count)`n$(($m|ForEach-Object{"$($_.Path):$($_.LineNumber): $($_.Line.Trim())"})-join[Environment]::NewLine)"}
S Backup {if(-not(Test-Path $backup)){throw'Backup missing'};$h=(Get-FileHash $backup -Algorithm SHA256).Hash;"path=$backup; sha256=$h"}
S WrapperEvidence {if(-not(Test-Path $wrapperEvidence)){throw'Wrapper evidence missing'};$files=@(Get-ChildItem $wrapperEvidence -Recurse -File);$out=foreach($file in $files){$body=if($file.Extension-match'^\.(log|txt|json|xml|trx)$'){Get-Content $file.FullName -Raw}else{''};"FILE: $($file.FullName) | bytes=$($file.Length)`n$body"};$out-join[Environment]::NewLine}
S LatestEvidence {$dirs=@(Get-ChildItem 'D:\www' -Directory -Filter 'ExpertExport-SEC11AutomationUI-*'|Sort-Object LastWriteTime -Descending|Select-Object -First 6);$out=foreach($dir in $dirs){"DIR: $($dir.FullName) | lastWrite=$($dir.LastWriteTime.ToString('o'))";$files=@(Get-ChildItem $dir.FullName -Recurse -File);foreach($file in $files){$body=if($file.Extension-match'^\.(log|txt|json|xml|trx)$'){Get-Content $file.FullName -Raw}else{''};"FILE: $($file.FullName) | bytes=$($file.Length)`n$body"}};$out-join[Environment]::NewLine}
}
catch{$f=$_.Exception.Message}
finally{$o=@("Timestamp: $t")+@($r)+@('Runtime gates: PENDING | diagnostic only','Backup: D:\www\ExpertExport-Backup-SEC11Runner-20261228_151013','Next: send only clipboard content to AI');if($f){$o+="Fatal: $f"};try{Set-Clipboard -Value ($o-join[Environment]::NewLine);Write-Host 'Clipboard: READY'}catch{Write-Host "Clipboard: FAIL | $($_.Exception.Message)"}}
