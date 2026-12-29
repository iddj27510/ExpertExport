[CmdletBinding()]
param(
    [string]$Repo='D:\projects\Autodesk\Add-in\ExpertExport',
    [string]$ExpectedHash='6CBCDE5C774B918B47BEBADA3EA3653447CBFA5A8BD1592DAFDE68E93ED34C2C'
)
$ErrorActionPreference='Stop'
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss-fff'
$report="D:\www\ExpertExport-V083-MSI-Repair-Verify-$stamp.txt"
$log="D:\www\ExpertExport-V083-MSI-Repair-Verify-$stamp.log"
$lines=[Collections.Generic.List[string]]::new()
$failed=$false
function Say([string]$s){$lines.Add($s);Write-Host $s}
function Check([string]$n,[bool]$ok,[string]$d=''){if(!$ok){$script:failed=$true};$l="$n=$(if($ok){'PASS'}else{'FAIL'})";if($d){$l+=" | $d"};Say $l}
function Get-MsiEntry{
    $roots=@(
        'HKLM:\Software\Microsoft\Windows\CurrentVersion\Uninstall',
        'HKLM:\Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall',
        'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall'
    )
    $all=@(foreach($root in $roots){if(Test-Path -LiteralPath $root){Get-ItemProperty (Join-Path $root '*') -ErrorAction SilentlyContinue}})
    $all|Where-Object{$_.DisplayName -like 'Expert Export 0.8.3*' -and $_.UninstallString -match '(?i)msiexec'}|Select-Object -First 1
}
try{
    $msi=Join-Path $Repo 'releases\ExpertExport-Setup-0.8.3.msi'
    if(-not(Test-Path -LiteralPath $msi)){throw "Missing MSI: $msi"}
    Get-Process Inventor -ErrorAction SilentlyContinue|ForEach-Object{$_.CloseMainWindow()|Out-Null}
    Start-Sleep -Seconds 2
    Get-Process Inventor -ErrorAction SilentlyContinue|Stop-Process -Force

    Say "MSI=$msi"
    Say "EXPECTED_HASH=$ExpectedHash"
    Say 'REPAIR=START'
    $args="/i `"$msi`" MSIRESTARTMANAGERCONTROL=Disable /qn /norestart REINSTALL=ALL REINSTALLMODE=vamus /L*v `"$log`""
    $p=Start-Process -FilePath 'msiexec.exe' -ArgumentList $args -Wait -PassThru
    $exitCode=$p.ExitCode
    Say "MSI_REPAIR_EXIT_CODE=$exitCode"
    Check 'MSI_REPAIR_EXIT_ACCEPTED' ($exitCode -in @(0,3010,1641)) "exit=$exitCode"

    $dll='C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2027\InventorExport.MainAddIn.dll'
    $manifest='C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2027\ExpertExport.Inventor.addin'
    Check 'REPAIR_DEPLOY_FILES' ((Test-Path -LiteralPath $dll) -and (Test-Path -LiteralPath $manifest))
    if(Test-Path -LiteralPath $dll){
        $version=(Get-Item -LiteralPath $dll).VersionInfo.FileVersion
        $hash=(Get-FileHash -LiteralPath $dll -Algorithm SHA256).Hash
        Say "DEPLOYED_VERSION=$version"
        Say "DEPLOYED_HASH=$hash"
        Check 'REPAIR_DEPLOY_VERSION' ($version-eq'0.8.3.0') $version
        Check 'REPAIR_DEPLOY_HASH' ($hash-eq$ExpectedHash) $hash
    }
    $entry=Get-MsiEntry
    Check 'REPAIR_MSI_ENTRY' ([bool]$entry) $(if($entry){"$($entry.DisplayName)|$($entry.DisplayVersion)|$($entry.PSChildName)"}else{'MISSING'})
    Check 'REPAIR_LOG_PRESENT' (Test-Path -LiteralPath $log) $log
}catch{Check 'ERROR' $false $_.Exception.Message}
finally{
    Say "RESULT=$(if($failed){'FAIL'}else{'PASS'})"
    Say ('REPORT='+$report)
    [IO.File]::WriteAllText($report,($lines -join [Environment]::NewLine),[Text.UTF8Encoding]::new($false))
    try{Set-Clipboard -Value ($lines -join [Environment]::NewLine)}catch{}
}
if($failed){exit 1}
