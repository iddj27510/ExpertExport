[CmdletBinding()]
param(
    [string]$Repo='D:\projects\Autodesk\Add-in\ExpertExport'
)
$ErrorActionPreference='Stop'
$PSNativeCommandUseErrorActionPreference=$false
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss'
$report="D:\www\ExpertExport-P0-Reset-Defaults-Resume-$stamp.txt"
$lines=[Collections.Generic.List[string]]::new()
$failed=$false
function Say([string]$s){$lines.Add($s);Write-Host $s}
function Check([string]$n,[bool]$ok,[string]$d=''){if(-not$ok){$script:failed=$true};$l="$n=$(if($ok){'PASS'}else{'FAIL'})";if($d){$l+=" | $d"};Say $l}
function ReadText([string]$p){[IO.File]::ReadAllText($p)}
function WriteText([string]$p,[string]$s){$s=$s.Replace("`r`n","`n").Replace("`n","`r`n");[IO.File]::WriteAllText($p,$s,[Text.UTF8Encoding]::new($false))}
try{
    if(-not(Test-Path -LiteralPath $Repo)){throw "Repository not found: $Repo"}

    $settings=ReadText (Join-Path $Repo 'src\Common\Core\UserSettings.cs')
    $presets=ReadText (Join-Path $Repo 'src\Common\Core\ExportPresetStore.cs')
    $vm=ReadText (Join-Path $Repo 'src\Common\UI\MainViewModel.cs')
    $workflow=ReadText (Join-Path $Repo 'src\Common\UI\MainViewModel.PresetsAndSettings.cs')
    $xaml=ReadText (Join-Path $Repo 'src\Common\UI\MainWindow.xaml')
    Check 'PATCH_UserSettings_ResetToDefaults' ($settings.Contains('public string ResetToDefaults()'))
    Check 'PATCH_ExportPresetStore_ClearAll' ($presets.Contains('public string ClearAll()'))
    Check 'PATCH_MainViewModel_ResetCommand' ($vm.Contains('ResetToDefaultsCommand = new RelayCommand(ResetToDefaults'))
    Check 'PATCH_ResetToDefaults_Workflow' ($workflow.Contains('private void ResetToDefaults()'))
    Check 'PATCH_MainWindow_ResetAndEscape' (($xaml.Contains('ExpertExport_ResetDefaultsBtn')) -and ($xaml.Contains('<KeyBinding Key="Escape" Command="{Binding CloseCommand}" />')))
    if($failed){throw 'One or more patch markers are missing; resume stopped.'}

    $projects=Get-ChildItem -LiteralPath (Join-Path $Repo 'tests') -Filter '*.csproj' -File -Recurse -ErrorAction SilentlyContinue | Where-Object {$_.FullName -notmatch '\\(bin|obj)\\'}
    if($null -eq $projects){throw 'No test project found.'}
    $scored=@()
    foreach($project in $projects){
        $content=ReadText $project.FullName
        $score=0
        if($content -match 'InventorExport\.Core'){$score+=3}
        if($content -match 'InventorExport\.Engines'){$score+=2}
        if($content -match 'xunit'){$score+=1}
        $scored += [pscustomobject]@{Project=$project;Score=$score}
    }
    $chosen=($scored | Sort-Object Score -Descending | Select-Object -First 1).Project
    if($null -eq $chosen){throw 'Could not choose a test project.'}
    $testDir=Split-Path -Parent $chosen.FullName
    Say "TEST_PROJECT=$($chosen.FullName)"

    $existingTest=Get-ChildItem -LiteralPath $testDir -Filter '*.cs' -File -ErrorAction SilentlyContinue | Select-Object -First 1
    $testNamespace='InventorExport.Tests'
    if($null -ne $existingTest){
        $existingText=ReadText $existingTest.FullName
        if($existingText -match 'namespace\s+([\w\.]+)'){$testNamespace=$matches[1]}
    }
    Say "TEST_NAMESPACE=$testNamespace"

    $testFile=Join-Path $testDir 'ResetToDefaultsTests.cs'
    $testCode=@'
using System;
using System.IO;
using InventorExport.Core;
using Xunit;

namespace TEST_NAMESPACE;

public sealed class ResetToDefaultsTests
{
    [Fact]
    public void ResetToDefaultsRestoresFactoryValuesAndKeepsBackup()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExportTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var path = Path.Combine(root, "settings.json");
            var settings = new UserSettings(path);
            settings.SetUserLevel("ADVANCED");
            settings.SetValue("User", "OutputFolder", root);
            settings.SetValue("Project", "IncludeSubfolders", true);
            settings.Save();

            var backup = settings.ResetToDefaults();

            Assert.Equal("STANDARD", settings.UserLevel);
            Assert.Equal(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), settings.OutputFolder);
            Assert.False(settings.IncludeSubfolders);
            Assert.True(File.Exists(backup));
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }

    [Fact]
    public void ClearAllRemovesPresetsAndKeepsBackup()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExportTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var path = Path.Combine(root, "presets.json");
            var store = new ExportPresetStore(path);
            store.SavePreset(new ExportPreset { Name = "Reset test", OutputFolder = root, FileNameTemplate = "{doc:Name}" });
            Assert.Single(store.Presets);

            var backup = store.ClearAll();

            Assert.Empty(store.Presets);
            Assert.True(File.Exists(backup));
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }
}
'@
    $testCode=$testCode.Replace('TEST_NAMESPACE',$testNamespace)
    WriteText $testFile $testCode
    Check 'TESTS_ADDED' $true $testFile

    $sln=Get-ChildItem -LiteralPath $Repo -Filter '*.sln' -Recurse -ErrorAction SilentlyContinue | Where-Object {$_.FullName -notmatch '\\(bin|obj|node_modules)\\'} | Select-Object -First 1
    if($null -eq $sln){throw 'Solution file not found.'}
    Say "SOLUTION=$($sln.FullName)"
    $dotnet=(Get-Command dotnet -ErrorAction Stop).Source
    Say "DOTNET=$dotnet"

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
}catch{
    Check 'ERROR' $false $_.Exception.Message
}
finally{
    Say "RESULT=$(if($failed){'FAIL'}else{'PASS'})"
    Say ('REPORT='+$report)
    [IO.File]::WriteAllText($report,($lines-join[Environment]::NewLine),[Text.UTF8Encoding]::new($false))
    try{Set-Clipboard -Value ($lines-join[Environment]::NewLine)}catch{}
}
if($failed){exit 1}
