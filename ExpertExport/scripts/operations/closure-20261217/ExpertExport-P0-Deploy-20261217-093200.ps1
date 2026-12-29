[CmdletBinding()]
param([string]$Repo='D:\projects\Autodesk\Add-in\ExpertExport')
$ErrorActionPreference='Stop'
$PSNativeCommandUseErrorActionPreference=$false
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss-fff'
$report="D:\www\ExpertExport-P0-Deploy-$stamp.txt"
$publish="D:\www\ExpertExport-P0-Publish-$stamp"
$backup=Join-Path $Repo ("backups\p0-deploy-"+$stamp)
$destination='C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2027'
$lines=[Collections.Generic.List[string]]::new();$failed=$false
function Say([string]$s){$lines.Add($s);Write-Host $s}
function Check([string]$n,[bool]$ok,[string]$d=''){if(-not$ok){$script:failed=$true};$l="$n=$(if($ok){'PASS'}else{'FAIL'})";if($d){$l+=" | $d"};Say $l}
function Invoke-Dotnet([string[]]$Arguments,[string]$LogPath){
 $old=$ErrorActionPreference;$ErrorActionPreference='Continue'
 try{$output=& dotnet @Arguments 2>&1;$code=$LASTEXITCODE}finally{$ErrorActionPreference=$old}
 $text=(@($output|ForEach-Object{$_.ToString()}) -join [Environment]::NewLine)
 [IO.File]::WriteAllText($LogPath,$text,[Text.UTF8Encoding]::new($false))
 return [pscustomobject]@{ExitCode=$code;Output=$text}
}
try{
    Say "REPO=$Repo";Say "PUBLISH=$publish";Say "DESTINATION=$destination"
    $running=@(Get-Process Inventor -ErrorAction SilentlyContinue)
    if($running.Count -gt 0){
        Say 'INVENTOR_CLOSE=START'
        $running|ForEach-Object{$_.CloseMainWindow()|Out-Null}
        Start-Sleep -Seconds 5
        Get-Process Inventor -ErrorAction SilentlyContinue|Stop-Process -Force
        Say 'INVENTOR_CLOSE=PASS'
    }else{Say 'INVENTOR_CLOSE=NOT_RUNNING'}

    [IO.Directory]::CreateDirectory($backup)|Out-Null
    if(Test-Path -LiteralPath $destination){
        Copy-Item -LiteralPath $destination -Destination (Join-Path $backup 'ExpertExport-2027') -Recurse -Force
        Check 'DEPLOY_BACKUP' $true $backup
    }else{Say 'DEPLOY_BACKUP=NO_EXISTING_DEPLOYMENT'}
    $oldHash=if(Test-Path -LiteralPath (Join-Path $destination 'InventorExport.MainAddIn.dll')){(Get-FileHash -LiteralPath (Join-Path $destination 'InventorExport.MainAddIn.dll') -Algorithm SHA256).Hash}else{'MISSING'}
    Say "OLD_MAINADDIN_SHA256=$oldHash"

    $publishLog="D:\www\ExpertExport-P0-Publish-$stamp.log"
    $result=Invoke-Dotnet @('publish',(Join-Path $Repo 'src\MainAddIn\InventorExport.MainAddIn.csproj'),'-c','Release','-f','net10.0-windows','--no-restore','-o',$publish,'-v:minimal','-p:TreatWarningsAsErrors=true','-p:NuGetAudit=false') $publishLog
    Check 'PUBLISH' ($result.ExitCode -eq 0) "exit=$($result.ExitCode)"
    if($result.ExitCode -ne 0){Say (($result.Output -split [Environment]::NewLine|Select-Object -Last 60) -join [Environment]::NewLine);throw 'Publish failed.'}

    $required=@('InventorExport.MainAddIn.dll','InventorExport.Core.dll','InventorExport.UI.dll','InventorExport.Engines.dll','InventorExport.MainAddIn.deps.json','ExpertExport.Inventor.addin')
    foreach($name in $required){Check ("PUBLISH_FILE_$name") (Test-Path -LiteralPath (Join-Path $publish $name))}
    $newHash=(Get-FileHash -LiteralPath (Join-Path $publish 'InventorExport.MainAddIn.dll') -Algorithm SHA256).Hash
    Say "NEW_MAINADDIN_SHA256=$newHash"
    Check 'NEW_HASH_DIFFERS' ($newHash -ne $oldHash)

    if(Test-Path -LiteralPath $destination){Remove-Item -LiteralPath $destination -Recurse -Force}
    [IO.Directory]::CreateDirectory($destination)|Out-Null
    Get-ChildItem -LiteralPath $publish|Copy-Item -Destination $destination -Recurse -Force
    Check 'DEPLOY_FILES' (@($required|Where-Object{-not(Test-Path -LiteralPath (Join-Path $destination $_))}).Count -eq 0)
    $deployedHash=(Get-FileHash -LiteralPath (Join-Path $destination 'InventorExport.MainAddIn.dll') -Algorithm SHA256).Hash
    Say "DEPLOYED_MAINADDIN_SHA256=$deployedHash"
    Check 'DEPLOYED_HASH_MATCHES' ($deployedHash -eq $newHash)

    $xaml=[IO.File]::ReadAllText((Join-Path $Repo 'src\Common\UI\MainWindow.xaml'))
    Check 'RESET_BUTTON_DEPLOYED_SOURCE' ($xaml.Contains('ExpertExport_ResetDefaultsBtn'))
    Check 'ESCAPE_CLOSE_DEPLOYED_SOURCE' ($xaml.Contains('<KeyBinding Key="Escape" Command="{Binding CloseCommand}" />'))
    Say 'MANUAL_CHECK=Open Inventor > Expert Export > Reset to Defaults > confirm > verify defaults > press Escape > main window must close.'
}catch{Check 'ERROR' $false $_.Exception.Message}
finally{
    Say "RESULT=$(if($failed){'FAIL'}else{'PASS'})";Say ('REPORT='+$report)
    [IO.File]::WriteAllText($report,($lines-join[Environment]::NewLine),[Text.UTF8Encoding]::new($false))
    try{Set-Clipboard -Value ($lines-join[Environment]::NewLine)}catch{}
}
if($failed){exit 1}
