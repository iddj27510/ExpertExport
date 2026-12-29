param(
 [string]$Repository='D:\projects\Autodesk\Add-in\ExpertExport',
 [string]$InventorExe='C:\Program Files\Autodesk\Inventor 2027\Bin\Inventor.exe',
 [string]$SamplePath='D:\projects\Autodesk\- samples\Autodesk\autodesk_inventor_2022_samples\Models\Sheet Metal\Mounting Bracket\Mounting Bracket.ipt',
 [string]$OutputFolder='',
 [int]$TimeoutSec=300,
 [string]$ExpectedHead='',
 [switch]$SkipBuildDeploy
)
$ErrorActionPreference='Stop'
$report=[System.Collections.Generic.List[string]]::new()
$startedCleanSession=$false
$startedInventorIds=@()
$deployBackup='NONE'
function L([string]$x){$report.Add($x);Write-Host $x}
function Invoke-Step([string]$Name,[string]$ScriptPath){
 $push=Get-Location
 try{
  Push-Location $Repository
  $out=@(& pwsh -NoProfile -ExecutionPolicy Bypass -File $ScriptPath 2>&1)
  $code=$LASTEXITCODE
 }finally{Pop-Location}
 $text=($out|ForEach-Object{$_.ToString()}) -join [Environment]::NewLine
 if($code -ne 0 -or $text -notmatch 'RESULT:\s*PASS'){throw "$Name failed. Exit=$code. Output=$text"}
 L "STEP: $Name | PASS"
 return $text
}
function Get-InventorProcesses{@(Get-Process -Name Inventor -ErrorAction SilentlyContinue)}
function Close-InventorStartedByScript{
 if(-not $startedCleanSession){return}
 L 'ACTION: Closing Inventor instance started by this script.'
 $helper=Join-Path ([IO.Path]::GetTempPath()) ('ExpertExport_CloseLayers_'+[guid]::NewGuid().ToString('N')+'.ps1')
 $content=@'
$ErrorActionPreference='Stop'
try{$app=[System.Runtime.InteropServices.Marshal]::GetActiveObject('Inventor.Application');foreach($d in @($app.Documents)){try{$d.Close($false)}catch{}};try{$app.Quit()}catch{};exit 0}catch{exit 1}
'@
 [IO.File]::WriteAllText($helper,$content,[Text.UTF8Encoding]::new($true))
 try{& powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File $helper|Out-Null}finally{Remove-Item -LiteralPath $helper -Force -ErrorAction SilentlyContinue}
 $deadline=(Get-Date).AddSeconds(20)
 while((Get-Date) -lt $deadline){$left=@(Get-InventorProcesses|Where-Object{$startedInventorIds -contains $_.Id});if($left.Count -eq 0){break};Start-Sleep -Milliseconds 500}
 foreach($p in @(Get-InventorProcesses|Where-Object{$startedInventorIds -contains $_.Id})){Stop-Process -Id $p.Id -Force}
}
function Get-VisibleInventorProcess{
 Get-Process -ErrorAction SilentlyContinue|Where-Object{$_.ProcessName -like 'Inventor*' -and $_.MainWindowTitle -like 'Autodesk Inventor*'}|Sort-Object StartTime|Select-Object -First 1
}
function Set-UiaValue($Element,[string]$Value){
 if($null -eq $Element){throw 'UI Automation element missing.'}
 $Element.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern).SetValue($Value)
 Start-Sleep -Milliseconds 200
}
function Get-DxfFacts([string]$Path){
 if(-not (Test-Path -LiteralPath $Path -PathType Leaf)){throw "DXF missing: $Path"}
 $lines=@(Get-Content -LiteralPath $Path)
 if(($lines.Count%2)-ne 0){throw 'DXF has odd group-code/value line count.'}
 $section='';$table='';$expectSection=$false;$expectTable=$false;$inLayerRecord=$false
 $entityCount=0;$pendingEntity=$false;$sawEntities=$false;$sawEof=$false
 $layerTable=[System.Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
 $layerRefs=[System.Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
 for($i=0;$i -lt $lines.Count;$i+=2){
  $code=$lines[$i].Trim();$value=$lines[$i+1].Trim()
  if($code -eq '0'){
   switch($value){
    'SECTION'{$expectSection=$true}
    'ENDSEC'{$section='';$table='';$pendingEntity=$false;$inLayerRecord=$false}
    'TABLE'{if($section -eq 'TABLES'){$expectTable=$true}}
    'LAYER'{if($section -eq 'TABLES' -and $table -eq 'LAYER'){$inLayerRecord=$true}elseif($section -eq 'ENTITIES'){if($pendingEntity){$entityCount++};$pendingEntity=$true}}
    'EOF'{$sawEof=$true}
    default{if($section -eq 'ENTITIES'){if($pendingEntity){$entityCount++};$pendingEntity=$true}}
   }
   continue
  }
  if($expectSection -and $code -eq '2'){$section=$value.ToUpperInvariant();if($section -eq 'ENTITIES'){$sawEntities=$true};$expectSection=$false;continue}
  if($expectTable -and $code -eq '2'){$table=$value.ToUpperInvariant();$expectTable=$false;$inLayerRecord=$false;continue}
  if($section -eq 'TABLES' -and $table -eq 'LAYER' -and $inLayerRecord -and $code -eq '2'){[void]$layerTable.Add($value)}
  if(($section -eq 'ENTITIES' -or $section -eq 'BLOCKS') -and $code -eq '8'){[void]$layerRefs.Add($value)}
 }
 if($pendingEntity){$entityCount++}
 if(-not $sawEntities -or $entityCount -lt 1 -or -not $sawEof){throw 'DXF structural verification failed.'}
 return [pscustomobject]@{Bytes=(Get-Item -LiteralPath $Path).Length;Entities=$entityCount;LayerTable=($layerTable|Sort-Object);LayerReferences=($layerRefs|Sort-Object)}
}
try{
 L 'EXPERT EXPORT - DXF LAYERS RUNTIME';L "Timestamp: $((Get-Date).ToString('o'))"
 L 'ACTION: Publish/deploy, set OUTER_RT and INNER_RT through UI, export in Inventor 2027, verify DXF layer table and entity references.'
 $head=(& git -C $Repository rev-parse HEAD).Trim();$status=@(& git -C $Repository status --porcelain=v1 --untracked-files=all)
 L "VERIFY: HEAD=$head | status_count=$($status.Count)"
 if(($ExpectedHead -and $head -ne $ExpectedHead) -or $status.Count -ne 0){throw 'Preflight failed: expected clean matching HEAD.'}
 if(-not (Test-Path -LiteralPath $InventorExe -PathType Leaf)){throw "Inventor executable missing: $InventorExe"}
 if(-not (Test-Path -LiteralPath $SamplePath -PathType Leaf)){throw "Sample missing: $SamplePath"}
 if(-not $SkipBuildDeploy){
  Invoke-Step 'PUBLISH' (Join-Path $Repository 'scripts\build\publish.ps1')|Out-Null
  $deployText=Invoke-Step 'DEPLOY' (Join-Path $Repository 'scripts\installer\deploy_interop_v3.ps1')
  $m=[regex]::Match($deployText,'BACKUP ROOT:\s*(.+)');if($m.Success){$deployBackup=$m.Groups[1].Value.Trim()}
 }else{L 'STEP: PUBLISH/DEPLOY | SKIPPED (already completed)'}
 $before=@(Get-InventorProcesses|ForEach-Object{$_.Id})
 $started=Start-Process -FilePath $InventorExe -PassThru;$startedCleanSession=$true;L "INVENTOR: started launcher PID=$($started.Id)"
 $deadline=(Get-Date).AddSeconds(120)
 do{Start-Sleep -Seconds 1;$startedInventorIds=@(Get-InventorProcesses|Where-Object{$before -notcontains $_.Id}|ForEach-Object{$_.Id});$p=Get-VisibleInventorProcess}while((Get-Date) -lt $deadline -and $null -eq $p)
 if($null -eq $p){throw 'Inventor visible window timeout.'}
 $activationLog=Join-Path ([IO.Path]::GetTempPath()) 'ExpertExport_Activate.log';$ready=$false;$deadline=(Get-Date).AddSeconds(120)
 while((Get-Date) -lt $deadline){if(Test-Path -LiteralPath $activationLog){$item=Get-Item -LiteralPath $activationLog;$tail=@(Get-Content -LiteralPath $activationLog -Tail 40);if($item.LastWriteTime -ge $p.StartTime -and @($tail|Where-Object{$_ -match 'Activate: PASS'}).Count -gt 0){$ready=$true;break}};Start-Sleep -Seconds 2}
 if(-not $ready){throw 'Fresh add-in activation log timeout.'};L 'ACTIVATION: PASS'
 $helper=Join-Path ([IO.Path]::GetTempPath()) ('ExpertExport_OpenLayers_'+[guid]::NewGuid().ToString('N')+'.ps1')
 $helperContent=@'
param([string]$Path)
$ErrorActionPreference='Stop'
try{$app=[System.Runtime.InteropServices.Marshal]::GetActiveObject('Inventor.Application');$app.Visible=$true;$doc=$app.Documents.Open($Path,$true);Write-Output "OPENED: $($doc.FullFileName)";exit 0}catch{Write-Output "ERROR: $($_.Exception.Message)";exit 1}
'@
 [IO.File]::WriteAllText($helper,$helperContent,[Text.UTF8Encoding]::new($true))
 try{$openOut=@(& powershell.exe -NoProfile -ExecutionPolicy Bypass -File $helper -Path $SamplePath 2>&1);if($LASTEXITCODE -ne 0 -or ($openOut -join "`n") -match 'ERROR:'){throw "Open sample failed: $($openOut -join '; ')"}}finally{Remove-Item -LiteralPath $helper -Force -ErrorAction SilentlyContinue}
 L "SAMPLE: $SamplePath"
 if([string]::IsNullOrWhiteSpace($OutputFolder)){$OutputFolder=Join-Path ([IO.Path]::GetTempPath()) ('ExpertExport-DxfLayers-'+[guid]::NewGuid().ToString('N'))}
 [IO.Directory]::CreateDirectory($OutputFolder)|Out-Null
 if(@(Get-ChildItem -LiteralPath $OutputFolder -File).Count -gt 0){throw "Output folder must be empty: $OutputFolder"}
 L "OUTPUT: $OutputFolder"
 Add-Type -AssemblyName UIAutomationClient;Add-Type -AssemblyName UIAutomationTypes
 $root=[System.Windows.Automation.AutomationElement]::RootElement;$pidCondition=New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ProcessIdProperty,$p.Id)
 $mainWindow=$root.FindAll([System.Windows.Automation.TreeScope]::Children,$pidCondition)|Where-Object{$_.Current.Name -like 'Autodesk Inventor*'}|Select-Object -First 1
 if($null -eq $mainWindow){throw 'Inventor UI Automation window missing.'}
 $tab=$mainWindow.FindFirst([System.Windows.Automation.TreeScope]::Descendants,(New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::AutomationIdProperty,'ExpertExportTab')))
 if($null -eq $tab){throw 'ExpertExportTab missing.'};$tab.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke();Start-Sleep -Milliseconds 750
 $collectLog=Join-Path ([IO.Path]::GetTempPath()) 'ExpertExport_Collect.log';if(Test-Path -LiteralPath $collectLog){Remove-Item -LiteralPath $collectLog -Force}
 $runBtn=$mainWindow.FindFirst([System.Windows.Automation.TreeScope]::Descendants,(New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::AutomationIdProperty,'ExpertExport_RunBtn')))
 if($null -eq $runBtn){throw 'ExpertExport_RunBtn missing.'};$runBtn.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()
 $windowCondition=New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ControlTypeProperty,[System.Windows.Automation.ControlType]::Window)
 $addinWindow=$null;$deadline=(Get-Date).AddSeconds(20)
 while((Get-Date) -lt $deadline){$addinWindow=$mainWindow.FindAll([System.Windows.Automation.TreeScope]::Descendants,$windowCondition)|Where-Object{$_.Current.Name -like 'Expert Export*'}|Select-Object -First 1;if($null -ne $addinWindow){break};Start-Sleep -Milliseconds 300}
 if($null -eq $addinWindow){throw 'Expert Export window missing.'};$addinWindow.SetFocus()
 $deadline=(Get-Date).AddSeconds(60);$collect=$null;$refreshAttempted=$false;$collectStart=Get-Date
 while((Get-Date) -lt $deadline){if(Test-Path -LiteralPath $collectLog){$collect=Get-Content -LiteralPath $collectLog|Where-Object{$_ -match 'RESULT=PASS \| candidates='}|Select-Object -Last 1;if($null -ne $collect){break}};if(-not $refreshAttempted -and ((Get-Date)-$collectStart).TotalSeconds -ge 5){$refresh=$addinWindow.FindFirst([System.Windows.Automation.TreeScope]::Descendants,(New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::NameProperty,'Refresh')));if($null -ne $refresh){L 'AUTO COLLECT FALLBACK: Refresh invoked';$refresh.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()};$refreshAttempted=$true};Start-Sleep -Milliseconds 300}
 if($null -eq $collect -or $collect -notmatch 'candidates=[1-9][0-9]*'){throw "Auto Collect failed: $collect"};L "COLLECT: $collect"
 $selectAll=$addinWindow.FindFirst([System.Windows.Automation.TreeScope]::Descendants,(New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::AutomationIdProperty,'ExpertExport_SelectAllBtn')))
 if($null -eq $selectAll){$selectAll=$addinWindow.FindFirst([System.Windows.Automation.TreeScope]::Descendants,(New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::NameProperty,'Select All')))}
 if($null -eq $selectAll){throw 'Select All missing.'};$selectAll.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()
 $folder=$addinWindow.FindFirst([System.Windows.Automation.TreeScope]::Descendants,(New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::AutomationIdProperty,'ExpertExport_OutputFolder')))
 Set-UiaValue $folder $OutputFolder
 $outer=$addinWindow.FindFirst([System.Windows.Automation.TreeScope]::Descendants,(New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::AutomationIdProperty,'ExpertExport_OuterProfileLayer')))
 $inner=$addinWindow.FindFirst([System.Windows.Automation.TreeScope]::Descendants,(New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::AutomationIdProperty,'ExpertExport_InteriorProfilesLayer')))
 if($null -eq $outer -or $null -eq $inner){throw 'Layer TextBox controls missing.'}
 Set-UiaValue $outer 'OUTER_RT';Set-UiaValue $inner 'INNER_RT';L 'UI LAYERS: OUTER_RT / INNER_RT'
 $exportLog=Join-Path ([IO.Path]::GetTempPath()) 'ExpertExport_Export.log';if(Test-Path -LiteralPath $exportLog){Remove-Item -LiteralPath $exportLog -Force}
 $exportBtn=$addinWindow.FindFirst([System.Windows.Automation.TreeScope]::Descendants,(New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::AutomationIdProperty,'ExpertExport_ExportDxfBtn')))
 if($null -eq $exportBtn){throw 'Export DXF button missing.'};$exportBtn.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()
 $batch=$null;$deadline=(Get-Date).AddSeconds($TimeoutSec)
 while((Get-Date) -lt $deadline){if(Test-Path -LiteralPath $exportLog){$batch=Get-Content -LiteralPath $exportLog|Where-Object{$_ -match 'BATCH_RESULT='}|Select-Object -Last 1;if($null -ne $batch){break}};Start-Sleep -Milliseconds 300}
 if($null -eq $batch -or $batch -notmatch 'BATCH_RESULT=PASS'){throw "Export failed: $batch"};L "BATCH: $batch"
 $dxf=Get-ChildItem -LiteralPath $OutputFolder -Filter '*.dxf' -File|Sort-Object LastWriteTime|Select-Object -Last 1
 if($null -eq $dxf){throw 'No DXF produced.'};$facts=Get-DxfFacts $dxf.FullName
 L "DXF: $($dxf.Name) | bytes=$($facts.Bytes) | entities=$($facts.Entities) | STRUCTURAL PASS"
 L "LAYER TABLE: $($facts.LayerTable -join ', ')"
 L "LAYER REFERENCES: $($facts.LayerReferences -join ', ')"
 if($facts.LayerTable -notcontains 'OUTER_RT' -or $facts.LayerTable -notcontains 'INNER_RT'){throw 'Requested layers missing from DXF LAYER table.'}
 if($facts.LayerReferences -notcontains 'OUTER_RT' -or $facts.LayerReferences -notcontains 'INNER_RT'){throw 'Requested layers missing from DXF entity/block code 8 references.'}
 $temp=@(Get-ChildItem -LiteralPath $OutputFolder -Filter '.ExpertExport_*.tmp.dxf' -File -Force);if($temp.Count -gt 0){throw 'Temp DXF cleanup failed.'}
 L 'VERIFY: DXF_LAYER_RUNTIME=PASS | OUTER_RT | INNER_RT'
 L 'RESULT: PASS';L 'ERROR: NONE';L "BACKUP: $deployBackup";L 'NEXT: Record runtime evidence in status documentation. Do not tag or publish.'
}catch{L 'RESULT: FAIL';L "ERROR: $($_.Exception.Message)";L "BACKUP: $deployBackup";L 'NEXT: Send this clipboard report. Do not tag or publish.'}
finally{try{Close-InventorStartedByScript}catch{L "CLOSE ERROR: $($_.Exception.Message)"}}
$text=$report -join [Environment]::NewLine;Write-Output $text
try{Set-Clipboard -Value $text;Write-Host 'CLIPBOARD: READY'}catch{Write-Warning 'CLIPBOARD: UNAVAILABLE'}
