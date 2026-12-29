[CmdletBinding()]
param(
    [string]$Repo='D:\projects\Autodesk\Add-in\ExpertExport'
)
$ErrorActionPreference='Stop'
$PSNativeCommandUseErrorActionPreference=$false
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss'
$backup=Join-Path $Repo ("backups\p0-reset-defaults-"+$stamp)
$report="D:\www\ExpertExport-P0-Reset-Defaults-$stamp.txt"
$lines=[Collections.Generic.List[string]]::new()
$failed=$false
function Say([string]$s){$lines.Add($s);Write-Host $s}
function Check([string]$n,[bool]$ok,[string]$d=''){if(-not$ok){$script:failed=$true};$l="$n=$(if($ok){'PASS'}else{'FAIL'})";if($d){$l+=" | $d"};Say $l}
function ReadText([string]$p){[IO.File]::ReadAllText($p)}
function NormalizeText([string]$s){$s.Replace("`r`n","`n")}
function WriteText([string]$p,[string]$s){$s=NormalizeText $s;$s=$s.Replace("`n","`r`n");[IO.File]::WriteAllText($p,$s,[Text.UTF8Encoding]::new($false))}
function Backup-File([string]$relative){
    $source=Join-Path $Repo $relative
    if(-not(Test-Path -LiteralPath $source)){throw "Missing source file: $relative"}
    $target=Join-Path $backup $relative
    $dir=Split-Path -Parent $target
    if(-not(Test-Path -LiteralPath $dir)){[IO.Directory]::CreateDirectory($dir)|Out-Null}
    Copy-Item -LiteralPath $source -Destination $target -Force
}
function Replace-Exact([string]$text,[string]$old,[string]$new,[string]$label){
    $text=NormalizeText $text
    $old=NormalizeText $old
    $new=NormalizeText $new
    $count=([regex]::Matches($text,[regex]::Escape($old))).Count
    if($count -ne 1){throw "$label expected exactly one match, found $count"}
    return $text.Replace($old,$new)
}
try{
    if(-not(Test-Path -LiteralPath $Repo)){throw "Repository not found: $Repo"}
    [IO.Directory]::CreateDirectory($backup)|Out-Null
    Say "BACKUP=$backup"

    $files=@(
        'src\Common\Core\UserSettings.cs',
        'src\Common\Core\ExportPresetStore.cs',
        'src\Common\UI\MainViewModel.cs',
        'src\Common\UI\MainViewModel.PresetsAndSettings.cs',
        'src\Common\UI\MainWindow.xaml'
    )
    foreach($f in $files){Backup-File $f}

    # UserSettings: one authoritative reset path with a durable pre-reset backup.
    $p=Join-Path $Repo 'src\Common\Core\UserSettings.cs'
    $t=ReadText $p
    $old=@'
    public void Save()
'@
    $new=@'
    public string ResetToDefaults()
    {
        lock (_sync)
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (string.IsNullOrEmpty(directory))
                throw new InvalidOperationException("Settings path has no parent directory.");
            Directory.CreateDirectory(directory);

            var backupPath = _filePath + ".before-reset-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff") + "-" + Guid.NewGuid().ToString("N");
            if (File.Exists(_filePath))
                File.Copy(_filePath, backupPath, false);

            var previous = _levels;
            var previousProjectId = _projectId;
            try
            {
                _levels = CreateDefaults(_projectId);
                Save();
                return File.Exists(backupPath) ? backupPath : string.Empty;
            }
            catch
            {
                _levels = previous;
                _projectId = previousProjectId;
                throw;
            }
        }
    }

    public void Save()
'@
    $t=Replace-Exact $t $old $new 'UserSettings.ResetToDefaults insertion'
    WriteText $p $t
    Check 'PATCH_UserSettings_ResetToDefaults' $true

    # Preset store: clear all atomically and keep a pre-reset copy.
    $p=Join-Path $Repo 'src\Common\Core\ExportPresetStore.cs'
    $t=ReadText $p
    $old=@'
    private void LoadCore()
'@
    $new=@'
    public string ClearAll()
    {
        lock (_sync)
        {
            var backupPath = _filePath + ".before-reset-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff") + "-" + Guid.NewGuid().ToString("N");
            if (File.Exists(_filePath))
                File.Copy(_filePath, backupPath, false);
            _presets = new List<ExportPreset>();
            SaveCore();
            return File.Exists(backupPath) ? backupPath : string.Empty;
        }
    }

    private void LoadCore()
'@
    $t=Replace-Exact $t $old $new 'ExportPresetStore.ClearAll insertion'
    WriteText $p $t
    Check 'PATCH_ExportPresetStore_ClearAll' $true

    # MainViewModel: command registration and public command property.
    $p=Join-Path $Repo 'src\Common\UI\MainViewModel.cs'
    $t=ReadText $p
    $t=Replace-Exact $t '        CloseCommand = new RelayCommand(Close);' '        CloseCommand = new RelayCommand(Close);' 'CloseCommand anchor'
    $t=Replace-Exact $t '        CloseCommand = new RelayCommand(Close);' "        CloseCommand = new RelayCommand(Close);`r`n        ResetToDefaultsCommand = new RelayCommand(ResetToDefaults, () => !IsBusy);" 'ResetToDefaultsCommand registration'
    $t=Replace-Exact $t '    public ICommand CloseCommand { get; }' "    public ICommand CloseCommand { get; }`r`n`r`n    public ICommand ResetToDefaultsCommand { get; }" 'ResetToDefaultsCommand property'
    WriteText $p $t
    Check 'PATCH_MainViewModel_ResetCommand' $true

    # Reset workflow: confirmation, backups, data clearing, settings reset and UI refresh.
    $p=Join-Path $Repo 'src\Common\UI\MainViewModel.PresetsAndSettings.cs'
    $t=ReadText $p
    $old=@'
    private void OpenExportScope()
'@
    $new=@'
    private void ResetToDefaults()
    {
        if (IsBusy)
        {
            StatusText = "Wait for the current operation to finish before resetting defaults.";
            StatusTone = "Warning";
            return;
        }

        var confirmation = MessageBox.Show(
            "Reset all Expert Export settings, presets, local history and local usage data to defaults? A backup will be kept.",
            ProductInfo.DisplayName,
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);
        if (confirmation != MessageBoxResult.Yes)
            return;

        try
        {
            var stamp = DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff");
            var settingsDirectory = Path.GetDirectoryName(_settings.FilePath);
            if (string.IsNullOrEmpty(settingsDirectory))
                throw new InvalidOperationException("Settings path has no parent directory.");
            var backupDirectory = Path.Combine(settingsDirectory, "reset-backups", stamp);
            Directory.CreateDirectory(backupDirectory);

            if (HistoryRecords.Count > 0)
            {
                var historyBackup = Path.Combine(backupDirectory, "history.db");
                var historyBackupResult = _historyService.BackupDatabase(historyBackup);
                if (!historyBackupResult.Success)
                    throw new InvalidOperationException("History backup failed: " + historyBackupResult.Message);
            }

            var presetBackup = _presetStore.ClearAll();
            var historyDeleteResult = _historyService.DeleteAll();
            if (!historyDeleteResult.Success)
                throw new InvalidOperationException("History delete failed: " + historyDeleteResult.Message);
            _localInsights.Clear();
            var settingsBackup = _settings.ResetToDefaults();

            Candidates.Clear();
            SelectedPreset = null;
            PresetName = string.Empty;
            SessionSummary = string.Empty;
            IsSummaryExpanded = false;
            ReloadSettingsFromViewModel();
            RefreshLocalInsights();
            ResetToDefaultsCommand.NotifyCanExecuteChanged();

            var backupPaths = new[] { settingsBackup, presetBackup }
                .Where(path => !string.IsNullOrWhiteSpace(path));
            StatusText = "Defaults restored. Backup: " + backupDirectory +
                (backupPaths.Any() ? " | " + string.Join(" | ", backupPaths) : string.Empty);
            StatusTone = "Success";
        }
        catch (Exception ex)
        {
            StatusText = "Reset to defaults failed: " + ex.Message;
            StatusTone = "Error";
        }
    }

    private void OpenExportScope()
'@
    $t=Replace-Exact $t $old $new 'ResetToDefaults workflow insertion'
    WriteText $p $t
    Check 'PATCH_ResetToDefaults_Workflow' $true

    # MainWindow: visible reset action and literal ESC contract for the main window.
    $p=Join-Path $Repo 'src\Common\UI\MainWindow.xaml'
    $t=ReadText $p
    $t=Replace-Exact $t '<KeyBinding Key="Escape" Command="{Binding CloseSummaryCommand}" />' '<KeyBinding Key="Escape" Command="{Binding CloseCommand}" />' 'Escape binding'
    $old=@'
                <Button Content="Close" Command="{Binding CloseCommand}" AutomationProperties.Name="Close Expert Export"
                        AutomationProperties.AutomationId="ExpertExport_CloseBtn" Width="100" Height="34"
                        Style="{StaticResource SecondaryButtonStyle}" />
'@
    $new=@'
                <Button Content="Reset to Defaults" Command="{Binding ResetToDefaultsCommand}"
                        AutomationProperties.Name="Reset all Expert Export settings and local data to defaults"
                        AutomationProperties.AutomationId="ExpertExport_ResetDefaultsBtn"
                        ToolTip="Reset settings, presets, history and local usage data after confirmation."
                        Width="150" Height="34" Margin="0,0,10,0" Style="{StaticResource SecondaryButtonStyle}" />
                <Button Content="Close" Command="{Binding CloseCommand}" AutomationProperties.Name="Close Expert Export"
                        AutomationProperties.AutomationId="ExpertExport_CloseBtn" Width="100" Height="34"
                        Style="{StaticResource SecondaryButtonStyle}" />
'@
    $t=Replace-Exact $t $old $new 'Reset button insertion'
    WriteText $p $t
    Check 'PATCH_MainWindow_ResetAndEscape' $true

    # Unit tests for the two new storage contracts.
    $testDir=Join-Path $Repo 'tests\InventorExport.Core.Tests'
    if(-not(Test-Path -LiteralPath $testDir)){
        $candidate=Get-ChildItem -LiteralPath (Join-Path $Repo 'tests') -Directory -ErrorAction SilentlyContinue | Where-Object {$_.Name -like '*Core*Tests*'} | Select-Object -First 1
        if($null -eq $candidate){throw 'Core test project directory not found.'}
        $testDir=$candidate.FullName
    }
    $testFile=Join-Path $testDir 'ResetToDefaultsTests.cs'
    $existingTest=Get-ChildItem -LiteralPath $testDir -Filter '*.cs' -File -ErrorAction SilentlyContinue | Select-Object -First 1
    $testNamespace='InventorExport.Core.Tests'
    if($null -ne $existingTest){
        $existingText=ReadText $existingTest.FullName
        if($existingText -match 'namespace\s+([\w\.]+)'){$testNamespace=$matches[1]}
    }
    $testCode=@'
using System;
using System.IO;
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

    # Source-level contract checks before compilation.
    $xaml=ReadText (Join-Path $Repo 'src\Common\UI\MainWindow.xaml')
    Check 'ESCAPE_CLOSES_MAIN_WINDOW' ($xaml.Contains('<KeyBinding Key="Escape" Command="{Binding CloseCommand}" />'))
    Check 'RESET_BUTTON_PRESENT' ($xaml.Contains('ExpertExport_ResetDefaultsBtn'))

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
