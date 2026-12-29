[CmdletBinding()]
param([string]$Repo='D:\projects\Autodesk\Add-in\ExpertExport')
$ErrorActionPreference='Stop'
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss-fff'
$report="D:\www\ExpertExport-V083-Help-Support-UI-$stamp.txt"
$backup=Join-Path $Repo ("backups\v083-help-support-ui-$stamp")
$lines=[Collections.Generic.List[string]]::new()
$failed=$false
function Say([string]$s){$lines.Add($s);Write-Host $s}
function Check([string]$n,[bool]$ok,[string]$d=''){if(!$ok){$script:failed=$true};$l="$n=$(if($ok){'PASS'}else{'FAIL'})";if($d){$l+=" | $d"};Say $l}
function Write-Utf8([string]$path,[string]$content){$p=Join-Path $Repo $path;New-Item -ItemType Directory -Path (Split-Path -Parent $p) -Force|Out-Null;[IO.File]::WriteAllText($p,$content,[Text.UTF8Encoding]::new($false));Say "WROTE=$path"}
try{
    $mainXaml=Join-Path $Repo 'src\Common\UI\MainWindow.xaml'
    $mainCode=Join-Path $Repo 'src\Common\UI\MainWindow.xaml.cs'
    foreach($p in @($mainXaml,$mainCode)){
        $rel=$p.Substring($Repo.Length+1)
        $dst=Join-Path $backup $rel
        New-Item -ItemType Directory -Path (Split-Path -Parent $dst) -Force|Out-Null
        Copy-Item -LiteralPath $p -Destination $dst -Force
    }
    Say "BACKUP=$backup"

    $xaml=[IO.File]::ReadAllText($mainXaml)
    $footerPattern='(?s)<WrapPanel Grid\.Row="8".*?</WrapPanel>'
    if($xaml -notmatch $footerPattern){throw 'Footer WrapPanel not found.'}
    $footer=@'
<WrapPanel Grid.Row="8" HorizontalAlignment="Right" Margin="0,8,0,0">
                <Button Content="Help ▾" Click="OnHelpMenuRequested"
                        AutomationProperties.AutomationId="ExpertExport_HelpMenuBtn"
                        AutomationProperties.Name="Open Help menu"
                        Width="100" Height="34" Margin="0,0,10,0" Style="{StaticResource SecondaryButtonStyle}">
                    <Button.ContextMenu>
                        <ContextMenu>
                            <MenuItem Header="Quick Start" Tag="QuickStart" Click="OnHelpRequested"
                                      AutomationProperties.AutomationId="ExpertExport_HelpQuickStartItem" AutomationProperties.Name="Open Quick Start help"/>
                            <MenuItem Header="Keyboard Shortcuts" Tag="Shortcuts" Click="OnHelpRequested"
                                      AutomationProperties.AutomationId="ExpertExport_HelpShortcutsItem" AutomationProperties.Name="Open keyboard shortcuts"/>
                            <MenuItem Header="Troubleshooting" Tag="Troubleshooting" Click="OnHelpRequested"
                                      AutomationProperties.AutomationId="ExpertExport_HelpTroubleshootingItem" AutomationProperties.Name="Open troubleshooting help"/>
                            <Separator/>
                            <MenuItem Header="Open Output Folder" Click="OnOpenOutputFolderRequested"
                                      AutomationProperties.AutomationId="ExpertExport_HelpOpenOutputItem" AutomationProperties.Name="Open export output folder"/>
                            <MenuItem Header="Open Logs Folder" Click="OnOpenLogsFolderRequested"
                                      AutomationProperties.AutomationId="ExpertExport_HelpOpenLogsItem" AutomationProperties.Name="Open Expert Export logs folder"/>
                            <MenuItem Header="Diagnostics / Sys" Click="OnDiagnosticsRequested"
                                      AutomationProperties.AutomationId="ExpertExport_HelpDiagnosticsItem" AutomationProperties.Name="Open system diagnostics"/>
                            <Separator/>
                            <MenuItem Header="About" Click="OnAboutRequested"
                                      AutomationProperties.AutomationId="ExpertExport_HelpAboutItem" AutomationProperties.Name="Open About"/>
                        </ContextMenu>
                    </Button.ContextMenu>
                </Button>
                <Button Content="Support ▾" Click="OnSupportMenuRequested"
                        AutomationProperties.AutomationId="ExpertExport_SupportMenuBtn"
                        AutomationProperties.Name="Open Support menu"
                        Width="110" Height="34" Margin="0,0,10,0" Style="{StaticResource SecondaryButtonStyle}">
                    <Button.ContextMenu>
                        <ContextMenu>
                            <MenuItem Header="Create Support Bundle" Click="OnSupportRequested"
                                      AutomationProperties.AutomationId="ExpertExport_SupportBundleItem" AutomationProperties.Name="Create support bundle"/>
                            <MenuItem Header="Send Feedback" Click="OnFeedbackRequested"
                                      AutomationProperties.AutomationId="ExpertExport_SupportFeedbackItem" AutomationProperties.Name="Open feedback window"/>
                            <Separator/>
                            <MenuItem Header="Open Logs Folder" Click="OnOpenLogsFolderRequested"
                                      AutomationProperties.AutomationId="ExpertExport_SupportOpenLogsItem" AutomationProperties.Name="Open Expert Export logs folder"/>
                        </ContextMenu>
                    </Button.ContextMenu>
                </Button>
                <Button Content="About" Click="OnAboutRequested"
                        AutomationProperties.AutomationId="ExpertExport_AboutBtn"
                        AutomationProperties.Name="Open About"
                        Width="100" Height="34" Margin="0,0,10,0" Style="{StaticResource SecondaryButtonStyle}" />
                <Button Content="License" Command="{Binding OpenLicenseCommand}" AutomationProperties.AutomationId="ExpertExport_LicenseBtn"
                        AutomationProperties.Name="Open License" ToolTip="{Binding LicenseStatusText}"
                        Width="100" Height="34" Margin="0,0,10,0" Style="{StaticResource SecondaryButtonStyle}" />
                <Button Content="Privacy" Command="{Binding PrivacyCommand}"
                        AutomationProperties.AutomationId="ExpertExport_PrivacyBtn"
                        AutomationProperties.Name="Open privacy settings"
                        Width="100" Height="34" Margin="0,0,10,0" Style="{StaticResource SecondaryButtonStyle}" />
                <Button Content="Summary" Command="{Binding SummaryCommand}"
                        AutomationProperties.AutomationId="ExpertExport_SummaryBtn"
                        AutomationProperties.Name="Generate session summary"
                        Width="100" Height="34" Margin="0,0,10,0" Style="{StaticResource BlueButtonStyle}" />
                <Button Content="Apply" Command="{Binding ApplyCommand}" AutomationProperties.Name="Apply settings"
                        AutomationProperties.AutomationId="ExpertExport_ApplyBtn" Width="100" Height="34"
                        Margin="0,0,10,0" Style="{StaticResource BlueButtonStyle}" />
                <Button Content="Close" Command="{Binding CloseCommand}" AutomationProperties.Name="Close Expert Export"
                        AutomationProperties.AutomationId="ExpertExport_CloseBtn" Width="100" Height="34"
                        Style="{StaticResource SecondaryButtonStyle}" />
            </WrapPanel>
'@
    $xaml=[regex]::Replace($xaml,$footerPattern,[System.Text.RegularExpressions.MatchEvaluator]{param($m)$footer})
    [IO.File]::WriteAllText($mainXaml,$xaml,[Text.UTF8Encoding]::new($false))
    Say 'PATCHED=src/Common/UI/MainWindow.xaml'

    $code=[IO.File]::ReadAllText($mainCode)
    if($code -notmatch 'using System\.Diagnostics;'){$code=$code.Replace('using System.Linq;',"using System.Linq;`r`nusing System.Diagnostics;`r`nusing System.IO;")}
    $anchor='    private void OnLayoutSettled()'
    if(-not $code.Contains($anchor)){throw 'MainWindow code anchor not found.'}
    $handlers=@'
    private static void OpenButtonMenu(object sender)
    {
        if (sender is not Button button || button.ContextMenu is null) return;
        button.ContextMenu.PlacementTarget = button;
        button.ContextMenu.IsOpen = true;
    }

    private void OnHelpMenuRequested(object sender, RoutedEventArgs e) => OpenButtonMenu(sender);
    private void OnSupportMenuRequested(object sender, RoutedEventArgs e) => OpenButtonMenu(sender);

    private void OnHelpRequested(object sender, RoutedEventArgs e)
    {
        var tab = (sender as MenuItem)?.Tag as string ?? "QuickStart";
        var compression = ZipCompressionModeExtensions.ParseValue(_settings.ZipCompression);
        new HelpWindow(this, _viewModel?.OutputFolder ?? string.Empty, compression, tab).ShowDialog();
    }

    private void OnDiagnosticsRequested(object sender, RoutedEventArgs e) => new DiagnosticsWindow(this).ShowDialog();

    private void OnSupportRequested(object sender, RoutedEventArgs e)
    {
        var compression = ZipCompressionModeExtensions.ParseValue(_settings.ZipCompression);
        new ExpertExport.Common.UI.SupportBundleWindow(this, compression).ShowDialog();
    }

    private void OnFeedbackRequested(object sender, RoutedEventArgs e)
    {
        var compression = ZipCompressionModeExtensions.ParseValue(_settings.ZipCompression);
        new ExpertExport.Common.UI.FeedbackWindow(this, compression).ShowDialog();
    }

    private void OnOpenOutputFolderRequested(object sender, RoutedEventArgs e)
    {
        var path = _viewModel?.OutputFolder;
        if (string.IsNullOrWhiteSpace(path))
        {
            MessageBox.Show(this, "Configure an export output folder first.", ProductInfo.DisplayName, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        try { UiFolderLauncher.OpenFolder(path); }
        catch (Exception ex) { MessageBox.Show(this, "Output folder could not be opened: " + ex.Message, ProductInfo.DisplayName, MessageBoxButton.OK, MessageBoxImage.Warning); }
    }

    private void OnOpenLogsFolderRequested(object sender, RoutedEventArgs e)
    {
        try { UiFolderLauncher.OpenLogsFolder(); }
        catch (Exception ex) { MessageBox.Show(this, "Logs folder could not be opened: " + ex.Message, ProductInfo.DisplayName, MessageBoxButton.OK, MessageBoxImage.Warning); }
    }

'@
    $code=$code.Replace($anchor,$handlers+$anchor)
    [IO.File]::WriteAllText($mainCode,$code,[Text.UTF8Encoding]::new($false))
    Say 'PATCHED=src/Common/UI/MainWindow.xaml.cs'

    Write-Utf8 'src\Common\UI\UiFolderLauncher.cs' @'
using System;
using System.Diagnostics;
using System.IO;
using InventorExport.Engines;

namespace InventorExport.UI;

public static class UiFolderLauncher
{
    public static string LogFolder
    {
        get
        {
            var local = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), LogNames.AppDataFolderName);
            if (Directory.Exists(local)) return local;
            var temp = Path.Combine(Path.GetTempPath(), LogNames.AppDataFolderName);
            if (Directory.Exists(temp)) return temp;
            return Path.GetTempPath();
        }
    }

    public static void OpenFolder(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Folder path is empty.", nameof(path));
        var full = Path.GetFullPath(path);
        Directory.CreateDirectory(full);
        Process.Start(new ProcessStartInfo("explorer.exe", "\"" + full + "\"") { UseShellExecute = true });
    }

    public static void OpenLogsFolder() => OpenFolder(LogFolder);
}
'@

    Write-Utf8 'src\Common\UI\HelpWindow.xaml' @'
<Window x:Class="InventorExport.UI.HelpWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Expert Export - Help" Width="780" Height="580" MinWidth="620" MinHeight="480"
        WindowStartupLocation="CenterOwner" ShowInTaskbar="False"
        Background="{DynamicResource EE.WindowBackground}" Foreground="{DynamicResource EE.Foreground}"
        AutomationProperties.AutomationId="ExpertExport_HelpWindow"
        AutomationProperties.Name="Expert Export Help">
    <Window.Resources>
        <Style x:Key="UtilityButton" TargetType="Button">
            <Setter Property="Background" Value="{DynamicResource EE.SecondaryBackground}"/>
            <Setter Property="Foreground" Value="{DynamicResource EE.Foreground}"/>
            <Setter Property="BorderBrush" Value="{DynamicResource EE.Border}"/>
            <Setter Property="Padding" Value="12,6"/>
            <Setter Property="Margin" Value="0,0,8,0"/>
            <Setter Property="Cursor" Value="Hand"/>
        </Style>
        <Style TargetType="TextBlock">
            <Setter Property="Foreground" Value="{DynamicResource EE.Foreground}"/>
        </Style>
    </Window.Resources>
    <Border Background="#222225" Margin="8" CornerRadius="10" Padding="16" BorderBrush="#343437" BorderThickness="1">
        <Grid>
            <Grid.RowDefinitions>
                <RowDefinition Height="Auto"/>
                <RowDefinition Height="*"/>
                <RowDefinition Height="Auto"/>
            </Grid.RowDefinitions>
            <StackPanel>
                <TextBlock Text="EXPERT EXPORT HELP" FontSize="24" FontWeight="SemiBold"/>
                <TextBlock Text="Quick start, shortcuts and troubleshooting. All actions remain local unless you choose to email support."
                           Foreground="{DynamicResource EE.MutedForeground}" Margin="0,6,0,12" TextWrapping="Wrap"/>
            </StackPanel>
            <TabControl x:Name="HelpTabs" Grid.Row="1" AutomationProperties.AutomationId="ExpertExport_HelpTabs"
                        AutomationProperties.Name="Help topics" Background="{DynamicResource EE.ControlBackground}" Foreground="{DynamicResource EE.Foreground}">
                <TabItem x:Name="QuickStartTab" Header="Quick Start">
                    <Border Padding="16" Background="{DynamicResource EE.ControlBackground}">
                        <TextBlock TextWrapping="Wrap" LineHeight="22" Text="1. Open a valid Inventor sheet-metal part or assembly.&#x0A;2. Choose Mode and Source mode. Smart uses the active document first.&#x0A;3. Set Quick Export output folder and choose DXF or STEP AP214.&#x0A;4. Click Refresh / Collect to discover candidates.&#x0A;5. Select the rows to export. Use Preview Names and Validate before a large batch.&#x0A;6. Click Export DXF or use Quick Export for the configured output.&#x0A;7. Click Verify Export and review the session Summary.&#x0A;8. Use Queue / Watch for persistent background processing."/>
                    </Border>
                </TabItem>
                <TabItem x:Name="ShortcutsTab" Header="Keyboard Shortcuts">
                    <Border Padding="16" Background="{DynamicResource EE.ControlBackground}">
                        <TextBlock TextWrapping="Wrap" FontFamily="Consolas" LineHeight="24" Text="Ctrl+Shift+E   Open Export Scope&#x0A;F5             Refresh / Collect&#x0A;Ctrl+A         Select all candidates&#x0A;Ctrl+E         Export DXF&#x0A;F6             Verify exported DXF&#x0A;Esc            Close session summary"/>
                    </Border>
                </TabItem>
                <TabItem x:Name="TroubleshootingTab" Header="Troubleshooting">
                    <Border Padding="16" Background="{DynamicResource EE.ControlBackground}">
                        <TextBlock TextWrapping="Wrap" LineHeight="22" Text="E_DXF_NO_GEOMETRY: the selected fixture has no sheet-metal body geometry. Open a valid source document and collect again.&#x0A;&#x0A;E_VERIFY_STEP or E_VERIFY_STEP_UNIT: open Diagnostics / Sys, then create a Support Bundle if the issue repeats.&#x0A;&#x0A;Apprentice Server NOT_INSTALLED: optional. Full Inventor is still required for unfold and DXF export.&#x0A;&#x0A;Unsigned installer warning: verify the published SHA256 before running the installer.&#x0A;&#x0A;Nothing is uploaded automatically. Support and Feedback create local ZIP/email drafts only."/>
                    </Border>
                </TabItem>
            </TabControl>
            <WrapPanel Grid.Row="2" HorizontalAlignment="Right" Margin="0,12,0,0">
                <Button Content="Open Output Folder" Click="OpenOutput_Click" Style="{StaticResource UtilityButton}"
                        AutomationProperties.AutomationId="ExpertExport_HelpOpenOutputBtn" AutomationProperties.Name="Open export output folder"/>
                <Button Content="Open Logs Folder" Click="OpenLogs_Click" Style="{StaticResource UtilityButton}"
                        AutomationProperties.AutomationId="ExpertExport_HelpOpenLogsBtn" AutomationProperties.Name="Open logs folder"/>
                <Button Content="Diagnostics / Sys" Click="Diagnostics_Click" Style="{StaticResource UtilityButton}"
                        AutomationProperties.AutomationId="ExpertExport_HelpDiagnosticsBtn" AutomationProperties.Name="Open diagnostics"/>
                <Button Content="Support" Click="Support_Click" Style="{StaticResource UtilityButton}"
                        AutomationProperties.AutomationId="ExpertExport_HelpSupportBtn" AutomationProperties.Name="Open support bundle"/>
                <Button Content="Close" Click="Close_Click" Style="{StaticResource UtilityButton}" Margin="0"
                        AutomationProperties.AutomationId="ExpertExport_HelpCloseBtn" AutomationProperties.Name="Close Help"/>
            </WrapPanel>
        </Grid>
    </Border>
</Window>
'@

    Write-Utf8 'src\Common\UI\HelpWindow.xaml.cs' @'
using System.Windows;
using ExpertExport.Common.UI;
using InventorExport.Engines;

namespace InventorExport.UI;

public partial class HelpWindow : Window
{
    private readonly string _outputFolder;
    private readonly ZipCompressionMode _compressionMode;

    public HelpWindow(Window owner, string outputFolder, ZipCompressionMode compressionMode, string initialTab = "QuickStart")
    {
        InitializeComponent();
        _outputFolder = outputFolder;
        _compressionMode = compressionMode;
        InventorThemeService.Apply(this);
        if (owner is { IsVisible: true }) Owner = owner;
        if (string.Equals(initialTab, "Shortcuts", StringComparison.OrdinalIgnoreCase)) ShortcutsTab.IsSelected = true;
        if (string.Equals(initialTab, "Troubleshooting", StringComparison.OrdinalIgnoreCase)) TroubleshootingTab.IsSelected = true;
        Loaded += (_, _) =>
        {
            Localization.LocalizationService.Apply(this);
            Accessibility.AccessibilityService.Apply(this);
        };
    }

    private void OpenOutput_Click(object sender, RoutedEventArgs e)
    {
        try { UiFolderLauncher.OpenFolder(_outputFolder); }
        catch (System.Exception ex) { MessageBox.Show("Output folder could not be opened: " + ex.Message, ProductInfo.DisplayName, MessageBoxButton.OK, MessageBoxImage.Warning); }
    }

    private void OpenLogs_Click(object sender, RoutedEventArgs e)
    {
        try { UiFolderLauncher.OpenLogsFolder(); }
        catch (System.Exception ex) { MessageBox.Show("Logs folder could not be opened: " + ex.Message, ProductInfo.DisplayName, MessageBoxButton.OK, MessageBoxImage.Warning); }
    }
    private void Diagnostics_Click(object sender, RoutedEventArgs e) => new DiagnosticsWindow(this).ShowDialog();
    private void Support_Click(object sender, RoutedEventArgs e) => new SupportBundleWindow(this, _compressionMode).ShowDialog();
    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
'@

    Write-Utf8 'src\Common\UI\DiagnosticsWindow.xaml' @'
<Window x:Class="InventorExport.UI.DiagnosticsWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Expert Export - Diagnostics / Sys" Width="820" Height="620" MinWidth="640" MinHeight="480"
        WindowStartupLocation="CenterOwner" ShowInTaskbar="False"
        Background="{DynamicResource EE.WindowBackground}" Foreground="{DynamicResource EE.Foreground}"
        AutomationProperties.AutomationId="ExpertExport_DiagnosticsWindow"
        AutomationProperties.Name="Expert Export system diagnostics">
    <Window.Resources>
        <Style x:Key="UtilityButton" TargetType="Button">
            <Setter Property="Background" Value="{DynamicResource EE.SecondaryBackground}"/>
            <Setter Property="Foreground" Value="{DynamicResource EE.Foreground}"/>
            <Setter Property="BorderBrush" Value="{DynamicResource EE.Border}"/>
            <Setter Property="Padding" Value="12,6"/>
            <Setter Property="Margin" Value="0,0,8,0"/>
            <Setter Property="Cursor" Value="Hand"/>
        </Style>
    </Window.Resources>
    <Border Background="#222225" Margin="8" CornerRadius="10" Padding="16" BorderBrush="#343437" BorderThickness="1">
        <Grid>
            <Grid.RowDefinitions>
                <RowDefinition Height="Auto"/>
                <RowDefinition Height="*"/>
                <RowDefinition Height="Auto"/>
            </Grid.RowDefinitions>
            <StackPanel>
                <TextBlock Text="DIAGNOSTICS / SYS" FontSize="24" FontWeight="SemiBold"/>
                <TextBlock Text="Local system inventory, versions, paths and optional Apprentice status. Nothing is uploaded automatically."
                           Foreground="{DynamicResource EE.MutedForeground}" Margin="0,6,0,12" TextWrapping="Wrap"/>
            </StackPanel>
            <TextBox x:Name="ReportText" Grid.Row="1" IsReadOnly="True" AcceptsReturn="True"
                     AutomationProperties.AutomationId="ExpertExport_DiagnosticsReport"
                     AutomationProperties.Name="System diagnostics report"
                     FontFamily="Consolas" FontSize="12" TextWrapping="NoWrap"
                     VerticalScrollBarVisibility="Auto" HorizontalScrollBarVisibility="Auto"
                     Background="{DynamicResource EE.ControlBackground}" Foreground="{DynamicResource EE.Foreground}"
                     BorderBrush="{DynamicResource EE.Border}" Padding="8"/>
            <WrapPanel Grid.Row="2" HorizontalAlignment="Right" Margin="0,12,0,0">
                <Button Content="Refresh" Click="Refresh_Click" Style="{StaticResource UtilityButton}"
                        AutomationProperties.AutomationId="ExpertExport_DiagnosticsRefreshBtn" AutomationProperties.Name="Refresh diagnostics"/>
                <Button Content="Copy" Click="Copy_Click" Style="{StaticResource UtilityButton}"
                        AutomationProperties.AutomationId="ExpertExport_DiagnosticsCopyBtn" AutomationProperties.Name="Copy diagnostics report"/>
                <Button Content="Save .txt" Click="Save_Click" Style="{StaticResource UtilityButton}"
                        AutomationProperties.AutomationId="ExpertExport_DiagnosticsSaveBtn" AutomationProperties.Name="Save diagnostics report"/>
                <Button Content="Open Logs" Click="OpenLogs_Click" Style="{StaticResource UtilityButton}"
                        AutomationProperties.AutomationId="ExpertExport_DiagnosticsOpenLogsBtn" AutomationProperties.Name="Open logs folder"/>
                <Button Content="Close" Click="Close_Click" Style="{StaticResource UtilityButton}" Margin="0"
                        AutomationProperties.AutomationId="ExpertExport_DiagnosticsCloseBtn" AutomationProperties.Name="Close diagnostics"/>
            </WrapPanel>
        </Grid>
    </Border>
</Window>
'@

    Write-Utf8 'src\Common\UI\DiagnosticsWindow.xaml.cs' @'
using System;
using System.IO;
using System.Windows;
using Microsoft.Win32;

namespace InventorExport.UI;

public partial class DiagnosticsWindow : Window
{
    public DiagnosticsWindow(Window owner)
    {
        InitializeComponent();
        InventorThemeService.Apply(this);
        if (owner is { IsVisible: true }) Owner = owner;
        RefreshReport();
        Loaded += (_, _) =>
        {
            Localization.LocalizationService.Apply(this);
            Accessibility.AccessibilityService.Apply(this);
        };
    }

    private void RefreshReport() => ReportText.Text = SystemInventoryService.BuildReport();
    private void Refresh_Click(object sender, RoutedEventArgs e) => RefreshReport();
    private void Copy_Click(object sender, RoutedEventArgs e) => Clipboard.SetText(ReportText.Text);

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
            FileName = "ExpertExport-Diagnostics-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".txt",
            DefaultExt = ".txt",
            AddExtension = true
        };
        if (dialog.ShowDialog(this) == true) File.WriteAllText(dialog.FileName, ReportText.Text);
    }

    private void OpenLogs_Click(object sender, RoutedEventArgs e)
    {
        try { UiFolderLauncher.OpenLogsFolder(); }
        catch (Exception ex) { MessageBox.Show("Logs folder could not be opened: " + ex.Message, ProductInfo.DisplayName, MessageBoxButton.OK, MessageBoxImage.Warning); }
    }
    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
'@

    $required=@(
        'src\Common\UI\MainWindow.xaml','src\Common\UI\MainWindow.xaml.cs','src\Common\UI\UiFolderLauncher.cs',
        'src\Common\UI\HelpWindow.xaml','src\Common\UI\HelpWindow.xaml.cs',
        'src\Common\UI\DiagnosticsWindow.xaml','src\Common\UI\DiagnosticsWindow.xaml.cs'
    )
    foreach($rel in $required){Check "FILE_$rel" (Test-Path -LiteralPath (Join-Path $Repo $rel))}
    foreach($id in @('ExpertExport_HelpMenuBtn','ExpertExport_SupportMenuBtn','ExpertExport_HelpOpenOutputItem','ExpertExport_HelpOpenLogsItem','ExpertExport_HelpDiagnosticsItem','ExpertExport_SupportBundleItem','ExpertExport_SupportFeedbackItem')){
        Check "AUTOMATION_ID_$id" ([IO.File]::ReadAllText($mainXaml).Contains($id))
    }
}catch{Check 'ERROR' $false $_.Exception.Message}
finally{
    Say "RESULT=$(if($failed){'FAIL'}else{'PASS'})"
    Say ('REPORT='+$report)
    [IO.File]::WriteAllText($report,($lines -join [Environment]::NewLine),[Text.UTF8Encoding]::new($false))
    try{Set-Clipboard -Value ($lines -join [Environment]::NewLine)}catch{}
}
if($failed){exit 1}
