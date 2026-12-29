$ErrorActionPreference='Stop'
$t=Get-Date -Format 'yyyyMMdd_HHmmss';$r=New-Object 'System.Collections.Generic.List[string]';$failed=$false
function A($s){$r.Add($s)}
try{
$repo='D:\projects\Autodesk\Add-in\ExpertExport'
A "Timestamp: $t";A 'Action: remaining runtime gates preflight (read-only)'
A ('PS: PASS | '+$PSVersionTable.PSVersion.ToString());A ('STA: '+$(if([Threading.Thread]::CurrentThread.GetApartmentState()-eq[Threading.ApartmentState]::STA){'PASS'}else{'FAIL'}));A ('OS: PASS | '+[Environment]::OSVersion.VersionString)
$h=& git -C $repo rev-parse HEAD;$b=& git -C $repo branch --show-current;$st=@(& git -C $repo status '--porcelain=v1' 2>&1);A ('Git: PASS | head='+$h+'; branch='+$b+'; dirty='+$st.Count)
$roots=@('HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall','HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall','HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall');$entries=@();foreach($root in $roots){if(Test-Path $root){$entries+=@(Get-ChildItem $root -ErrorAction SilentlyContinue|ForEach-Object{$p=Get-ItemProperty $_.PSPath -ErrorAction SilentlyContinue;if($p-and$p.PSObject.Properties['DisplayName']){[pscustomobject]@{Name=$p.DisplayName;Version=$p.DisplayVersion;Location=$p.InstallLocation}}})}}
$inv=@($entries|Where-Object{$_.Name-match'(?i)Autodesk Inventor'}|Sort-Object Name -Unique);$vault=@($entries|Where-Object{$_.Name-match'(?i)Autodesk Vault|Vault Client'}|Sort-Object Name -Unique)
A ('INVENTOR_UNINSTALL_ENTRIES='+$inv.Count);foreach($x in $inv){A ('INVENTOR='+$x.Name+' | version='+$x.Version+' | path='+$x.Location)}
A ('VAULT_UNINSTALL_ENTRIES='+$vault.Count);foreach($x in $vault){A ('VAULT='+$x.Name+' | version='+$x.Version+' | path='+$x.Location)}
$ad='C:\Program Files\Autodesk';$dirs=@();if(Test-Path $ad){$dirs=@(Get-ChildItem $ad -Directory -ErrorAction SilentlyContinue|Where-Object{$_.Name-match'(?i)Inventor|Vault'}|Sort-Object Name)};A ('AUTODESK_DIRS='+$dirs.Count);foreach($x in $dirs){A ('DIR='+$x.FullName)}
$ik='HKLM:\SOFTWARE\Autodesk\Inventor';$ikeys=@();if(Test-Path $ik){$ikeys=@(Get-ChildItem $ik -ErrorAction SilentlyContinue|Select-Object -ExpandProperty PSChildName)};A ('INVENTOR_REGISTRY_KEYS='+($ikeys-join','));$com=Test-Path 'Registry::HKEY_CLASSES_ROOT\Inventor.Application\CurVer';A ('COM_PROGID='+$(if($com){'PASS | Inventor.Application present; instantiation PENDING'}else{'FAIL | Inventor.Application missing'}))
$scripts=@(Get-ChildItem "$repo\scripts" -Recurse -File -ErrorAction SilentlyContinue|Where-Object{$_.Name-match'(?i)Inventor.*(2022|2023|2024|2025|2026)|Vault|Runtime.*Verify|Verify.*Runtime'}|Sort-Object FullName);A ('CANDIDATE_RUNTIME_SCRIPTS='+$scripts.Count);foreach($x in $scripts){A ('SCRIPT='+$x.FullName)}
$vfiles=@(Get-ChildItem "$repo\scripts\verification" -File -ErrorAction SilentlyContinue|Sort-Object Name);A ('VERIFICATION_FILES='+$vfiles.Count);foreach($x in $vfiles){A ('VERIFY='+$x.FullName)}
$free=[math]::Round((Get-PSDrive D).Free/1073741824,2);A ('DiskD: PASS | freeGb='+$free)
$invOld=@($inv|Where-Object{$_.Name-match'(?i)Inventor (2022|2023|2024|2025|2026)'});if($invOld.Count-eq0){A 'INVENTOR_2022_2026_RUNTIME=PENDING | no installed 2022-2026 host detected'}else{A ('INVENTOR_2022_2026_RUNTIME=READY | hosts='+$invOld.Count)}
if($vault.Count-eq0){A 'VAULT_RUNTIME=PENDING | Vault Client Basic not detected'}else{A 'VAULT_RUNTIME=READY | Vault Client detected'}
A 'Backup: NONE | read-only preflight';A 'Next: send only clipboard content to AI'
}
catch{$failed=$true;A ('ERROR='+$_.Exception.Message);A 'Backup: NONE | read-only preflight';A 'Next: send only clipboard content to AI'}
finally{$text=$r-join[Environment]::NewLine;try{Set-Clipboard -Value $text;$rb=(Get-Clipboard -Raw).TrimEnd([char[]]@([char]13,[char]10));if($rb-ne$text.TrimEnd([char[]]@([char]13,[char]10))){throw 'Clipboard readback mismatch'};Write-Host 'CLIPBOARD_READBACK=PASS'}catch{Write-Host ('CLIPBOARD_READBACK=FAIL | '+$_.Exception.Message)}}
if($failed){exit 1}
