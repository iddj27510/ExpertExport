$ErrorActionPreference='Stop'
Set-StrictMode -Version Latest
$t=Get-Date -Format 'yyyyMMdd_HHmmss';$r=New-Object 'System.Collections.Generic.List[string]';$f=$null
function S($n,[scriptblock]$b){Write-Host "[RUN] $n";try{$r.Add("$n`: PASS | $(& $b)")}catch{$r.Add("$n`: FAIL | $($_.Exception.Message)");throw}}
$repo='D:\projects\Autodesk\Add-in\ExpertExport';$rel='tests/InventorExport.UI.Tests/AutomationWindowUiAutomationTests.cs';$runnerRel='scripts/verification/sec11_automation_ui_runtime_verify.ps1';$p="$repo\$rel";$runner="$repo\$runnerRel"
$eh='bcc24b4dbb12cd35356d93a76a664740bd3ad946';$eb='security/harden-sec11-bounds-20261228_123310';$et='F35C563614977F5DED020AFA2A9D90F2269143C990F8DC9EA0D917EAEA422A6F'
$s=Get-Date -Format 'yyyyMMdd_HHmmss';$log="D:\www\ExpertExport-SEC11-PatchTestRun-$s.log";$bk="D:\www\ExpertExport-Backup-SEC11Test-$s"
try{
S Preflight {
$h=& git -C $repo rev-parse HEAD;if($h-ne$eh){throw "Unexpected HEAD: $h"};$b=& git -C $repo branch --show-current;if($b-ne$eb){throw "Unexpected branch: $b"};$d=@(& git -C $repo status '--porcelain=v1' 2>&1);if($LASTEXITCODE){throw ($d-join';')};$paths=@($d|ForEach-Object{$_.Substring(3).Replace('\','/').TrimEnd("`r")});$u=@($paths|Where-Object{$_ -ne $rel -and $_ -ne $runnerRel});if($u.Count){throw ('Unexpected dirty: '+($u-join','))};$th=(Get-FileHash $p -Algorithm SHA256).Hash;if($th-ne$et){throw "Unexpected test hash: $th"};"head=$h; branch=$b; dirty=$($d.Count); test=$th"
}
S Backup {
New-Item -ItemType Directory -Path $bk -Force|Out-Null;Copy-Item $p "$bk\test.cs" -Force;"backup=$bk; test=$((Get-FileHash "$bk\test.cs" -Algorithm SHA256).Hash)"
}
S Patch {
$bytes=[IO.File]::ReadAllBytes($p);$bom=($bytes.Length-ge3-and$bytes[0]-eq0xEF-and$bytes[1]-eq0xBB-and$bytes[2]-eq0xBF);$enc=if($bom){[Text.UTF8Encoding]::new($true)}else{[Text.UTF8Encoding]::new($false)};$text=[IO.File]::ReadAllText($p)
$old='            Assert.NotNull(fixture.Find("ExpertExport_AutomationRunProfile"));'+[Environment]::NewLine+'            Assert.NotNull(fixture.Find("ExpertExport_AutomationSchedules"));'+[Environment]::NewLine+'            Assert.NotNull(fixture.Find("ExpertExport_AutomationSaveSchedule"));'+[Environment]::NewLine+'            Assert.NotNull(fixture.Find("ExpertExport_AutomationStatus"));'
$new='            Assert.NotNull(fixture.Find("ExpertExport_AutomationRunProfile"));'+[Environment]::NewLine+[Environment]::NewLine+'            fixture.SelectTab("Scheduled export");'+[Environment]::NewLine+'            Assert.NotNull(fixture.Find("ExpertExport_AutomationSchedules"));'+[Environment]::NewLine+'            Assert.NotNull(fixture.Find("ExpertExport_AutomationSaveSchedule"));'+[Environment]::NewLine+'            Assert.NotNull(fixture.Find("ExpertExport_AutomationStatus"));'
if(-not$text.Contains($old)){throw 'Expected assertion block not found'};$text=$text.Replace($old,$new)
$anchor='        public void SetValue(AutomationElement element, string value)'
$helper=@'
        public void SelectTab(string name)
        {
            var condition = new AndCondition(
                new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.TabItem),
                new PropertyCondition(AutomationElement.NameProperty, name));
            var tab = Root.FindFirst(TreeScope.Descendants, condition);
            if (tab is null)
                throw new InvalidOperationException("UI Automation tab not found: " + name);
            var selection = tab.GetCurrentPattern(SelectionItemPattern.Pattern) as SelectionItemPattern;
            if (selection is null)
                throw new InvalidOperationException("SelectionItemPattern not supported: " + name);
            selection.Select();
            Pump(TimeSpan.FromMilliseconds(350));
        }

'@
if(-not$text.Contains($anchor)){throw 'SetValue anchor not found'};$helper=$helper.Replace("`r`n","`n").Replace("`n",[Environment]::NewLine);$text=$text.Replace($anchor,$helper+$anchor);[IO.File]::WriteAllText($p,$text,$enc);$nh=(Get-FileHash $p -Algorithm SHA256).Hash;"newSha256=$nh; diff=+ SelectTab helper; + fixture.SelectTab( Scheduled export )"
}
S Run {
& powershell.exe -STA -NoProfile -ExecutionPolicy Bypass -File $runner *> $log;$exit=$LASTEXITCODE;$tail=if(Test-Path $log){Get-Content $log -Tail 100}else{@()};$h=& git -C $repo rev-parse HEAD;$b=& git -C $repo branch --show-current;$d=@(& git -C $repo status '--porcelain=v1' 2>&1);if($exit-ne0){throw "SEC11 runner failed exit=$exit; tail=$($tail-join' | ')"};if($h-ne$eh-or$b-ne$eb-or$d.Count-ne2){throw 'Repository state changed'};"exit=0; head=$h; branch=$b; dirty=$($d.Count); log=$log; tail=$($tail-join' | ')"
}
}
catch{$f=$_.Exception.Message}
finally{
$o=@("Timestamp: $t")+@($r)+@("Log: $log","Backup: $bk",'Runtime gates: Inventor 2022-2026=PENDING; Vault=PENDING; SEC13=PENDING; production signing=BLOCKED','Next: send only clipboard content to AI');if($f){$o+="Fatal: $f"};try{Set-Clipboard -Value ($o-join[Environment]::NewLine);Write-Host 'Clipboard: READY'}catch{Write-Host "Clipboard: FAIL | $($_.Exception.Message)"}
}
if($f){exit 1}
exit 0
