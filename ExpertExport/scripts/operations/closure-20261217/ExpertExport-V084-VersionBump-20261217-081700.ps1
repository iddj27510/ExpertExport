[CmdletBinding()]
param([string]$Repo='D:\projects\Autodesk\Add-in\ExpertExport',[string]$ReportRoot='D:\www')
$ErrorActionPreference='Stop'
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss-fff'
$report="$ReportRoot\ExpertExport-V084-VersionBump-$stamp.txt"
$backup="$Repo\backups\v084-version-bump-$stamp"
$lines=[Collections.Generic.List[string]]::new()
$failed=$false
function Say([string]$s){$lines.Add($s);Write-Host $s}
function Check([string]$n,[bool]$ok,[string]$d=''){if(!$ok){$script:failed=$true};$l="$n=$(if($ok){'PASS'}else{'FAIL'})";if($d){$l+=" | $d"};Say $l}
function Write-File([string]$rel,[string]$text){$p=Join-Path $Repo $rel;$old=if(Test-Path -LiteralPath $p){[IO.File]::ReadAllText($p)}else{''};$nl=if($old.Contains("`r`n")){"`r`n"}else{"`n"};$text=$text.Replace("`r`n","`n").Replace("`n",$nl);New-Item -ItemType Directory -Path (Split-Path -Parent $p) -Force|Out-Null;[IO.File]::WriteAllText($p,$text,[Text.UTF8Encoding]::new($false));Say "WROTE=$rel"}
try{
    $projects=@('src/Common/Core/InventorExport.Core.csproj','src/Common/UI/InventorExport.UI.csproj','src/Features/Engines/InventorExport.Engines.csproj','src/MainAddIn/InventorExport.MainAddIn.csproj')
    $other=@('src/MainAddIn/AddInDefinition.cs','src/MainAddIn/app.manifest','installer/ExpertExport.iss','installer/wix/ExpertExport.wxs','src/Common/UI/MainWindow.xaml','src/Common/Core/Licensing/HttpWebRequestEntitlementTransport.cs')
    foreach($rel in ($projects+$other)){
        $src=Join-Path $Repo $rel
        if(-not(Test-Path -LiteralPath $src)){throw "Missing version source: $rel"}
        $dst=Join-Path $backup $rel
        New-Item -ItemType Directory -Path (Split-Path -Parent $dst) -Force|Out-Null
        Copy-Item -LiteralPath $src -Destination $dst -Force
    }
    Say "BACKUP=$backup"
    foreach($rel in $projects){
        $p=Join-Path $Repo $rel
        $t=[IO.File]::ReadAllText($p)
        $t=[regex]::Replace($t,'<Version>0\.8\.3</Version>','<Version>0.8.4</Version>')
        $t=[regex]::Replace($t,'<AssemblyVersion>0\.8\.3\.0</AssemblyVersion>','<AssemblyVersion>0.8.4.0</AssemblyVersion>')
        $t=[regex]::Replace($t,'<FileVersion>0\.8\.3\.0</FileVersion>','<FileVersion>0.8.4.0</FileVersion>')
        [IO.File]::WriteAllText($p,$t,[Text.UTF8Encoding]::new($false))
        Say "BUMPED=$rel"
    }
    $p=Join-Path $Repo 'src/MainAddIn/AddInDefinition.cs'
    $t=[IO.File]::ReadAllText($p).Replace('public const string Version = "0.8.3";','public const string Version = "0.8.4";')
    [IO.File]::WriteAllText($p,$t,[Text.UTF8Encoding]::new($false));Say 'BUMPED=src/MainAddIn/AddInDefinition.cs'
    $p=Join-Path $Repo 'src/MainAddIn/app.manifest'
    $t=[IO.File]::ReadAllText($p).Replace('assemblyIdentity version="0.8.3.0"','assemblyIdentity version="0.8.4.0"')
    [IO.File]::WriteAllText($p,$t,[Text.UTF8Encoding]::new($false));Say 'BUMPED=src/MainAddIn/app.manifest'
    $p=Join-Path $Repo 'installer/ExpertExport.iss'
    $t=[IO.File]::ReadAllText($p).Replace('#define MyAppVersion "0.8.3"','#define MyAppVersion "0.8.4"')
    [IO.File]::WriteAllText($p,$t,[Text.UTF8Encoding]::new($false));Say 'BUMPED=installer/ExpertExport.iss'
    $p=Join-Path $Repo 'installer/wix/ExpertExport.wxs'
    $t=[IO.File]::ReadAllText($p).Replace('Name="Expert Export 0.8.3"','Name="Expert Export 0.8.4"').Replace('Version="0.8.3.0"','Version="0.8.4.0"')
    [IO.File]::WriteAllText($p,$t,[Text.UTF8Encoding]::new($false));Say 'BUMPED=installer/wix/ExpertExport.wxs'
    $p=Join-Path $Repo 'src/Common/UI/MainWindow.xaml'
    $t=[IO.File]::ReadAllText($p).Replace('Title="Expert Export 0.8.3"','Title="Expert Export 0.8.4"')
    [IO.File]::WriteAllText($p,$t,[Text.UTF8Encoding]::new($false));Say 'BUMPED=src/Common/UI/MainWindow.xaml'
    $p=Join-Path $Repo 'src/Common/Core/Licensing/HttpWebRequestEntitlementTransport.cs'
    $t=[IO.File]::ReadAllText($p).Replace('ExpertExport/0.8.3 AutodeskEntitlement/1','ExpertExport/0.8.4 AutodeskEntitlement/1')
    [IO.File]::WriteAllText($p,$t,[Text.UTF8Encoding]::new($false));Say 'BUMPED=src/Common/Core/Licensing/HttpWebRequestEntitlementTransport.cs'

    $notes=@'
# Expert Export v0.8.4 — Release Notes

## Startup performance and Inventor Home stability

- Removed synchronous Inventor theme COM inspection from add-in activation.
- Added a local appearance cache; the main window now opens immediately with the cached or safe default theme.
- Added one theme refresh per session on WPF UI idle after the window has rendered.
- Deferred queue, preset, history, local-insights and license initialization until after the main window is shown.
- Disabled automatic Smart/Active Document folder fallback when Inventor has no active document.
- Removed `ScreenUpdating = false` from read-only document collection so the Inventor Home ribbon and Recent Files area no longer turn gray during scans.
- Preserved explicit Folder Scan behavior and manual Collect behavior.

## Verification

- Build, packaging and regression evidence are required before release.
- Existing v0.8.3 test baseline remains 451/451.
- Startup verification must include a fresh Inventor session with no active document and a second open/close cycle.

## Compatibility and limitations

- Runtime target remains Inventor 2027 / Windows 11 until external VM evidence is available.
- Inventor 2022–2026 and Windows 10 packages are included but are NOT runtime-verified.
- Manual 150%/200% DPI, High Contrast and screen-reader sign-off remain pending.
- The installed Apprentice read-only probe path is not runtime-verified because Apprentice Server is not installed on the verification machine.
- EXE and MSI installers are unsigned. Windows SmartScreen or antivirus may show additional warnings.
- Geometric-sanity verification is not BRep or manufacturing validation.
- v1.0.0 remains a future milestone until all external and manual release gates are closed.

## Assets

- `ExpertExport-Release-0.8.4.zip`
- `ExpertExport-Setup-0.8.4.exe`
- `ExpertExport-Setup-0.8.4.msi`
- `SHA256SUMS.txt`
'@
    Write-File 'documents/releases/v0.8.4/Release-Notes-v0.8.4.md' $notes
    $noticeSource=Join-Path $Repo 'documents/legal/Third-Party-Notices-v0.8.3.md'
    if(-not(Test-Path -LiteralPath $noticeSource)){throw 'Missing v0.8.3 notices source.'}
    $notices=[IO.File]::ReadAllText($noticeSource).Replace('v0.8.3','v0.8.4').Replace('0.8.3','0.8.4')
    Write-File 'documents/legal/Third-Party-Notices-v0.8.4.md' $notices
    . (Join-Path $Repo 'installer/_version.ps1')
    $version=Assert-ExpertExportVersionConsistency -Root $Repo
    Check 'VERSION_CONSISTENCY' $true "version=$version"
    Say 'COMMIT=NO';Say 'TAG=NO';Say 'RELEASE=NO'
}catch{Check 'ERROR' $false $_.Exception.Message}
finally{
    Say "RESULT=$(if($failed){'FAIL'}else{'PASS'})"
    Say ('REPORT='+$report)
    [IO.File]::WriteAllText($report,($lines -join [Environment]::NewLine),[Text.UTF8Encoding]::new($false))
    try{Set-Clipboard -Value ($lines -join [Environment]::NewLine)}catch{}
}
if($failed){exit 1}
