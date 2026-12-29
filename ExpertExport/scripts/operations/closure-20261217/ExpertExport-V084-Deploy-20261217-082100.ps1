[CmdletBinding()]
param([string]$Repo='D:\projects\Autodesk\Add-in\ExpertExport')
$ErrorActionPreference='Stop'
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss-fff'
$report="D:\www\ExpertExport-V084-Deploy-$stamp.txt"
$publish="D:\www\ExpertExport-V084-Publish-$stamp"
$backup=Join-Path $Repo ("backups\v083-deploy-$stamp")
$destination='C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2027'
$lines=[Collections.Generic.List[string]]::new()
$failed=$false
function Say([string]$s){$lines.Add($s);Write-Host $s}
function Check([string]$n,[bool]$ok,[string]$d=''){$status=if($ok){'PASS'}else{'FAIL'};$script:failed=$script:failed-or!$ok;$l="$n=$status";if($d){$l+=" | $d"};Say $l}
function Invoke-Dotnet([string[]]$Arguments,[string]$LogPath){
    $old=$ErrorActionPreference
    $ErrorActionPreference='Continue'
    try{$output=& dotnet @Arguments 2>&1;$code=$LASTEXITCODE}finally{$ErrorActionPreference=$old}
    $text=(@($output|ForEach-Object{$_.ToString()}) -join [Environment]::NewLine)
    [IO.File]::WriteAllText($LogPath,$text,[Text.UTF8Encoding]::new($false))
    return [pscustomobject]@{ExitCode=$code;Output=$text}
}
try{
    Say "REPO=$Repo"
    Say "PUBLISH=$publish"
    Say "DESTINATION=$destination"
    Get-Process Inventor -ErrorAction SilentlyContinue|ForEach-Object{$_.CloseMainWindow()|Out-Null}
    Start-Sleep -Seconds 2
    Get-Process Inventor -ErrorAction SilentlyContinue|Stop-Process -Force

    New-Item -ItemType Directory -Path $backup -Force|Out-Null
    if(Test-Path -LiteralPath $destination){
        Copy-Item -LiteralPath $destination -Destination (Join-Path $backup 'ExpertExport-2027') -Recurse -Force
        Say 'BACKUP=PASS'
    }else{Say 'BACKUP=NO_EXISTING_DEPLOYMENT'}
    $oldHash=if(Test-Path -LiteralPath (Join-Path $destination 'InventorExport.MainAddIn.dll')){(Get-FileHash -LiteralPath (Join-Path $destination 'InventorExport.MainAddIn.dll') -Algorithm SHA256).Hash}else{'MISSING'}
    Say "OLD_MAINADDIN_SHA256=$oldHash"

    Say 'PUBLISH=START'
    $publishLog="D:\www\ExpertExport-V084-Publish-$stamp.log"
    $result=Invoke-Dotnet @('publish',(Join-Path $Repo 'src\MainAddIn\InventorExport.MainAddIn.csproj'),'-c','Release','-f','net10.0-windows','--no-restore','-o',$publish,'-v:minimal','-p:TreatWarningsAsErrors=true','-p:NuGetAudit=false') $publishLog
    Check 'PUBLISH' ($result.ExitCode-eq0) "exit=$($result.ExitCode)"
    if($result.ExitCode-ne0){Say (($result.Output -split [Environment]::NewLine|Select-Object -Last 50) -join [Environment]::NewLine);throw 'Publish failed.'}

    $required=@('InventorExport.MainAddIn.dll','InventorExport.Core.dll','InventorExport.UI.dll','InventorExport.Engines.dll','InventorExport.MainAddIn.deps.json','ExpertExport.Inventor.addin')
    foreach($name in $required){$p=Join-Path $publish $name;Check ("PUBLISH_FILE_$name") (Test-Path -LiteralPath $p)}
    $newHash=(Get-FileHash -LiteralPath (Join-Path $publish 'InventorExport.MainAddIn.dll') -Algorithm SHA256).Hash
    Say "NEW_MAINADDIN_SHA256=$newHash"
    Check 'NEW_HASH_DIFFERS' ($newHash-ne$oldHash)

    if(Test-Path -LiteralPath $destination){Remove-Item -LiteralPath $destination -Recurse -Force}
    New-Item -ItemType Directory -Path $destination -Force|Out-Null
    Get-ChildItem -LiteralPath $publish|Copy-Item -Destination $destination -Recurse -Force
    Check 'DEPLOY_FILES' (@($required|Where-Object{-not(Test-Path -LiteralPath (Join-Path $destination $_))}).Count -eq0)
    $deployedHash=(Get-FileHash -LiteralPath (Join-Path $destination 'InventorExport.MainAddIn.dll') -Algorithm SHA256).Hash
    Say "DEPLOYED_MAINADDIN_SHA256=$deployedHash"
    Check 'DEPLOYED_HASH_MATCHES' ($deployedHash-eq$newHash)
    Check 'DEPLOYED_VERSION' ((Get-Item -LiteralPath (Join-Path $destination 'InventorExport.MainAddIn.dll')).VersionInfo.FileVersion-eq'0.8.4.0')
}catch{Check 'ERROR' $false $_.Exception.Message}
finally{
    Say "RESULT=$(if($failed){'FAIL'}else{'PASS'})"
    Say ('REPORT='+$report)
    [IO.File]::WriteAllText($report,($lines -join [Environment]::NewLine),[Text.UTF8Encoding]::new($false))
    try{Set-Clipboard -Value ($lines -join [Environment]::NewLine)}catch{}
}
if($failed){exit 1}
