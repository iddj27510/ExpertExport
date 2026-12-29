[CmdletBinding()]
param([string]$ReportRoot='D:\www')
$ErrorActionPreference='Stop'
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss-fff'
$report="$ReportRoot\ExpertExport-Dxf-NoGeometry-Runtime-$stamp.txt"
$work="$ReportRoot\ExpertExport-Dxf-NoGeometry-Runtime-$stamp"
$repo='D:\projects\Autodesk\Add-in\ExpertExport'
$modulePath="$repo\scripts\automation\ExpertExport.Automation.psd1"
$env:EXPERTEXPORT_AUTOMATION_CLI="$repo\src\Automation\ExpertExport.Automation.Cli\bin\Release\net8.0\ExpertExport.Automation.Cli.dll"
$positive='D:\projects\Autodesk\- samples\Autodesk\inventor-sheet-metal-punchtool-new-ide-files\Metric\DimpleSimple_Metric.ipt'
$negative='D:\projects\Autodesk\- samples\Autodesk\intr2024M03_data\Printer-Sheet-Metal\Motor Bracket_001.ipt'
$lines=[Collections.Generic.List[string]]::new()
$failed=$false
function Say([string]$s){$lines.Add($s);Write-Host $s}
function Check([string]$n,[bool]$ok,[string]$d=''){$status=if($ok){'PASS'}else{'FAIL'};$script:failed=$script:failed-or!$ok;$l="$n=$status";if($d){$l+=" | $d"};Say $l}
function Wait-Job([string]$id,[int]$timeout=300){
 $sw=[Diagnostics.Stopwatch]::StartNew()
 do{$job=Get-ExpertExportJob -Id $id;if($job.status -in @('Pending','Processing','CancelRequested')){Start-Sleep -Seconds 1}}while($job.status -in @('Pending','Processing','CancelRequested') -and $sw.Elapsed.TotalSeconds -lt $timeout)
 $job
}
try{
 New-Item -ItemType Directory -Path $work -Force|Out-Null
 Say 'EXPERT EXPORT - DXF NO GEOMETRY RUNTIME'
 if(-not(Test-Path -LiteralPath $modulePath)){throw "Automation module not found: $modulePath"}
 if(-not(Test-Path -LiteralPath $positive)){throw "Positive fixture not found: $positive"}
 if(-not(Test-Path -LiteralPath $negative)){throw "Negative fixture not found: $negative"}
 $proc=Get-Process Inventor -ErrorAction SilentlyContinue|Where-Object{$_.MainWindowHandle-ne0}|Select-Object -First 1
 if(-not$proc){
  $exe='C:\Program Files\Autodesk\Inventor 2027\Bin\Inventor.exe'
  if(-not(Test-Path -LiteralPath $exe)){throw 'Inventor 2027 executable not found.'}
  Say 'INVENTOR_START=YES';Start-Process -FilePath $exe|Out-Null
  $deadline=(Get-Date).AddSeconds(120)
  do{Start-Sleep -Seconds 2;$proc=Get-Process Inventor -ErrorAction SilentlyContinue|Where-Object{$_.MainWindowHandle-ne0}|Select-Object -First 1}while(-not$proc -and (Get-Date)-lt$deadline)
  if(-not$proc){throw 'Inventor main window did not appear.'}
 }else{Say "INVENTOR_ALREADY_RUNNING=PID=$($proc.Id)"}
 Say 'ADDIN_STARTUP_WAIT=20s';Start-Sleep -Seconds 20
 if(-not(Test-Path -LiteralPath $env:EXPERTEXPORT_AUTOMATION_CLI)){throw "Automation CLI not found: $env:EXPERTEXPORT_AUTOMATION_CLI"}
 Import-Module $modulePath -Force
 Say "MODULE=$modulePath"
 Say "CLI=$env:EXPERTEXPORT_AUTOMATION_CLI"
 $doctor=Get-ExpertExportDoctor
 Check 'DOCTOR_READY' ([bool]$doctor.Ready) (($doctor.Warnings)-join'; ')
 if(-not$doctor.Ready){throw 'Automation doctor is not ready.'}
 Say '[1/3] Positive control'
 $p=Submit-ExpertExportJob -Source $positive -Output (Join-Path $work 'Positive') -Format DXF -FileNameTemplate '{doc:Name}' -OutputLayout Flat -DisplayName 'NoGeometry Positive' -KeepFlatPattern $false -OuterProfileLayer 0 -InteriorProfilesLayer 0 -IdempotencyKey ("nogeo-positive-$stamp")
 $p=Wait-Job $p.id
 Check 'POSITIVE_SUCCEEDED' ($p.status-eq'Succeeded') "status=$($p.status) error=$($p.lastError)"
 if($p.status-eq'Succeeded'){$v=Verify-ExpertExportJob -Id $p.id;Check 'POSITIVE_VERIFIED' ($v.verifyStatus-eq'Passed') $v.message}
 $logPath=Join-Path $env:TEMP 'ExpertExport_Activate.log'
 $logStart=if(Test-Path -LiteralPath $logPath){@(Get-Content -LiteralPath $logPath).Count}else{0}
 Say '[2/3] Empty Motor Bracket fixture'
 $n=Submit-ExpertExportJob -Source $negative -Output (Join-Path $work 'Negative') -Format DXF -FileNameTemplate '{doc:Name}' -OutputLayout Flat -DisplayName 'NoGeometry Negative' -KeepFlatPattern $false -OuterProfileLayer 0 -InteriorProfilesLayer 0 -IdempotencyKey ("nogeo-negative-$stamp")
 $n=Wait-Job $n.id
 Check 'NEGATIVE_FAILED_AS_EXPECTED' ($n.status-eq'Failed') "status=$($n.status)"
 Check 'NEGATIVE_ERROR_CODE' ([string]$n.lastError-match'E_DXF_NO_GEOMETRY') $n.lastError
 Check 'NEGATIVE_NO_DXF' (-not(Get-ChildItem (Join-Path $work 'Negative') -Filter '*.dxf' -File -Recurse -ErrorAction SilentlyContinue))
 Say '[3/3] Add-in log assertions'
 if(Test-Path -LiteralPath $logPath){$new=@(Get-Content -LiteralPath $logPath|Select-Object -Skip $logStart)}else{$new=@()}
 $newText=$new -join "`r`n"
 Check 'EMPTY_GEOMETRY_PROBE_LOGGED' ($newText-match'DXF GEOMETRY PROBE \| surface_bodies=0')
 Check 'NO_UNFOLD_AFTER_PROBE' (-not($newText-match'DXF BASE FACE|DXF FAIL \| stage=UNFOLD'))
}catch{Check 'RUNTIME_ERROR' $false $_.Exception.Message}
finally{
 Say "RESULT=$(if($failed){'FAIL'}else{'PASS'})"
 Say "REPORT=$report"
 [IO.File]::WriteAllText($report,($lines-join"`r`n"),[Text.UTF8Encoding]::new($false))
 try{Set-Clipboard -Value ($lines-join"`r`n")}catch{}
}
if($failed){exit 1}
