[CmdletBinding()]
param([string]$Repo='D:\projects\Autodesk\Add-in\ExpertExport',[string]$ReportRoot='D:\www')
$ErrorActionPreference='Stop'
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss-fff'
$report="$ReportRoot\ExpertExport-V083-Build-Package-$stamp.txt"
$lines=[Collections.Generic.List[string]]::new()
$failed=$false
function Say([string]$s){$lines.Add($s);Write-Host $s}
function Check([string]$n,[bool]$ok,[string]$d=''){$status=if($ok){'PASS'}else{'FAIL'};$script:failed=$script:failed-or!$ok;$l="$n=$status";if($d){$l+=" | $d"};Say $l}
function Invoke-Command([string]$file,[string[]]$Arguments,[string]$LogPath){
    $old=$ErrorActionPreference
    $ErrorActionPreference='Continue'
    try{$output=& $file @Arguments 2>&1;$code=$LASTEXITCODE}finally{$ErrorActionPreference=$old}
    $text=(@($output|ForEach-Object{$_.ToString()}) -join [Environment]::NewLine)
    [IO.File]::WriteAllText($LogPath,$text,[Text.UTF8Encoding]::new($false))
    return [pscustomobject]@{ExitCode=$code;Output=$text}
}
try{
    $solution=Join-Path $Repo 'ExpertExport.sln'
    $tests=Join-Path $Repo 'tests\InventorExport.Engines.Tests\InventorExport.Engines.Tests.csproj'
    Say 'RESTORE=START'
    $restore=Invoke-Command 'dotnet' @('restore',$solution,'--locked-mode','-v:minimal') "$ReportRoot\ExpertExport-V083-Restore-$stamp.log"
    Check 'RESTORE' ($restore.ExitCode-eq0) "exit=$($restore.ExitCode)"
    if($restore.ExitCode-ne0){Say (($restore.Output -split [Environment]::NewLine|Select-Object -Last 40) -join [Environment]::NewLine);throw 'Restore failed.'}

    Say 'BUILD=START'
    $build=Invoke-Command 'dotnet' @('build',$solution,'-c','Release','--no-restore','-v:minimal','-p:TreatWarningsAsErrors=true','-p:NuGetAudit=false') "$ReportRoot\ExpertExport-V083-Build-$stamp.log"
    Check 'BUILD' ($build.ExitCode-eq0) "exit=$($build.ExitCode)"
    if($build.ExitCode-ne0){Say (($build.Output -split [Environment]::NewLine|Select-Object -Last 50) -join [Environment]::NewLine);throw 'Build failed.'}

    Say 'TESTS=START'
    $test=Invoke-Command 'dotnet' @('test',$tests,'-c','Release','--no-build','--no-restore','-v:minimal') "$ReportRoot\ExpertExport-V083-Tests-$stamp.log"
    $passed=[regex]::Match($test.Output,'Passed:\s*(\d+)')
    $failedTests=[regex]::Match($test.Output,'Failed:\s*(\d+)')
    $passedCount=if($passed.Success){$passed.Groups[1].Value}else{'0'}
    $failedCount=if($failedTests.Success){$failedTests.Groups[1].Value}else{'UNKNOWN'}
    Check 'TESTS' ($test.ExitCode-eq0 -and $failedCount-eq'0' -and [int]$passedCount-ge451) "passed=$passedCount failed=$failedCount exit=$($test.ExitCode)"
    if($test.ExitCode-ne0){Say (($test.Output -split [Environment]::NewLine|Select-Object -Last 50) -join [Environment]::NewLine);throw 'Tests failed.'}

    Say 'PACKAGE=START'
    $package=Invoke-Command 'pwsh' @('-NoProfile','-ExecutionPolicy','Bypass','-File',(Join-Path $Repo 'scripts/installer/ci_package_release.ps1'),'-Version','0.8.3','-Root',$Repo) "$ReportRoot\ExpertExport-V083-Package-$stamp.log"
    Check 'PACKAGE' ($package.ExitCode-eq0) "exit=$($package.ExitCode)"
    if($package.ExitCode-ne0){Say (($package.Output -split [Environment]::NewLine|Select-Object -Last 60) -join [Environment]::NewLine);throw 'Release packaging failed.'}

    $out=Join-Path $Repo 'artifacts/release'
    foreach($name in @('ExpertExport-Release-0.8.3.zip','ExpertExport-Setup-0.8.3.exe','ExpertExport-Setup-0.8.3.msi','SHA256SUMS.txt','ExpertExport-0.8.3-EXPECTED.json','ExpertExport-0.8.3-Release-Notes.md')){
        $p=Join-Path $out $name
        if(-not(Test-Path -LiteralPath $p)){throw "Missing release asset: $name"}
        Say "ASSET=$name | BYTES=$((Get-Item -LiteralPath $p).Length) | SHA256=$((Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash)"
    }
    Say 'VERSION=0.8.3';Say 'COMMIT=NO';Say 'TAG=NO';Say 'RELEASE=NO';Check 'RESULT' (-not$failed)
}catch{Check 'ERROR' $false $_.Exception.Message}
finally{
    Say "RESULT=$(if($failed){'FAIL'}else{'PASS'})"
    Say ('REPORT='+$report)
    [IO.File]::WriteAllText($report,($lines -join [Environment]::NewLine),[Text.UTF8Encoding]::new($false))
    try{Set-Clipboard -Value ($lines -join [Environment]::NewLine)}catch{}
}
if($failed){exit 1}
