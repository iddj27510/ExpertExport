[CmdletBinding()]
param([string]$Repo='D:\projects\Autodesk\Add-in\ExpertExport')
$ErrorActionPreference='Stop'
$PSNativeCommandUseErrorActionPreference=$false
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss'
$report="D:\www\ExpertExport-P0-Reset-Command-Fix-$stamp.txt"
$lines=[Collections.Generic.List[string]]::new();$failed=$false
function Say([string]$s){$lines.Add($s);Write-Host $s}
function Check([string]$n,[bool]$ok,[string]$d=''){if(-not$ok){$script:failed=$true};$l="$n=$(if($ok){'PASS'}else{'FAIL'})";if($d){$l+=" | $d"};Say $l}
try{
    $p=Join-Path $Repo 'src\Common\UI\MainViewModel.cs'
    $backup=Join-Path $Repo ("backups\p0-reset-command-fix-"+$stamp)
    [IO.Directory]::CreateDirectory($backup)|Out-Null
    Copy-Item -LiteralPath $p -Destination (Join-Path $backup 'MainViewModel.cs') -Force
    Say "BACKUP=$backup"
    $text=[IO.File]::ReadAllText($p)
    $old='public ICommand ResetToDefaultsCommand { get; }'
    $new='public RelayCommand ResetToDefaultsCommand { get; }'
    $count=([regex]::Matches($text,[regex]::Escape($old))).Count
    if($count -ne 1){throw "Expected one ResetToDefaultsCommand property, found $count"}
    $text=$text.Replace($old,$new)
    [IO.File]::WriteAllText($p,$text,[Text.UTF8Encoding]::new($false))
    Check 'PATCH_ResetCommand_Type' $true

    $sln=Get-ChildItem -LiteralPath $Repo -Filter '*.sln' -Recurse -ErrorAction SilentlyContinue | Where-Object {$_.FullName -notmatch '\\(bin|obj|node_modules)\\'} | Select-Object -First 1
    if($null -eq $sln){throw 'Solution file not found.'}
    $dotnet=(Get-Command dotnet -ErrorAction Stop).Source
    $buildOutput=& $dotnet build $sln.FullName -c Release -warnaserror 2>&1 | Out-String
    $buildExit=$LASTEXITCODE
    Say $buildOutput.TrimEnd()
    Check 'BUILD' ($buildExit -eq 0) "exit=$buildExit"
    if($buildExit -ne 0){throw 'Build failed; tests were not run.'}
    $testOutput=& $dotnet test $sln.FullName -c Release --no-build 2>&1 | Out-String
    $testExit=$LASTEXITCODE
    Say $testOutput.TrimEnd()
    Check 'TESTS' ($testExit -eq 0) "exit=$testExit"
    if($testExit -ne 0){throw 'Tests failed.'}
}catch{Check 'ERROR' $false $_.Exception.Message}
finally{
    Say "RESULT=$(if($failed){'FAIL'}else{'PASS'})";Say ('REPORT='+$report)
    [IO.File]::WriteAllText($report,($lines-join[Environment]::NewLine),[Text.UTF8Encoding]::new($false))
    try{Set-Clipboard -Value ($lines-join[Environment]::NewLine)}catch{}
}
if($failed){exit 1}
