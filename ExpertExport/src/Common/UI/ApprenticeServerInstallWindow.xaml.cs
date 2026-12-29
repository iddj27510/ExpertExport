using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using InventorExport.Engines;
using Microsoft.Win32;

namespace InventorExport.UI;

public partial class ApprenticeServerInstallWindow : Window
{
    private readonly int _initialYear;
    private string _registrationTool = string.Empty;
    private string _installRoot = string.Empty;
    private ApprenticeServerInstallService.InstallerSignatureInfo? _signature;
    private bool _busy;

    public ApprenticeServerInstallWindow(Window owner, int? inventorYear = null)
    {
        InitializeComponent();
        _initialYear = NormalizeYear(inventorYear ?? SystemDetectionService.Current.InventorVersion.Year ?? 2027);
        Owner = owner ?? throw new ArgumentNullException(nameof(owner));
        InventorThemeService.Apply(this);
        YearComboBox.ItemsSource = ApprenticeServerInstallService.SupportedYears;
        YearComboBox.SelectedItem = _initialYear;
        RefreshStatus();
        UpdateActions();
        Loaded += (_, _) =>
        {
            Localization.LocalizationService.Apply(this);
            Accessibility.AccessibilityService.Apply(this);
        };
        Closing += OnClosing;
    }

    private int SelectedYear => YearComboBox.SelectedItem is int year ? year : _initialYear;

    private void YearComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsLoaded || YearComboBox.SelectedItem is not int) return;
        RequirementsTextBlock.Text = ApprenticeServerInstallService.GetRequirements(SelectedYear);
        InstructionsTextBlock.Text = ApprenticeServerInstallService.GetDownloadInstructions(SelectedYear);
        _signature = null;
        SignatureTextBlock.Text = "Signature: NOT_CHECKED";
        RefreshStatus();
        UpdateActions();
    }

    private void OpenDownload_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            ApprenticeServerInstallService.OpenOfficialDownloadPage(SelectedYear);
            SetActionStatus("Official Autodesk download page opened. Download the standalone installer, then select it below.");
        }
        catch (Exception ex)
        {
            SetActionStatus("The Autodesk download page could not be opened: " + ex.Message);
        }
    }

    private void OpenInstallFolder_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_installRoot)) return;
        try { UiFolderLauncher.OpenFolder(_installRoot); }
        catch (Exception ex) { SetActionStatus("The installation folder could not be opened: " + ex.Message); }
    }

    private void BrowseInstaller_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filter = "Autodesk installer (*.exe)|*.exe|All files (*.*)|*.*",
            FileName = string.IsNullOrWhiteSpace(InstallerPathTextBox.Text) ? string.Empty : Path.GetFileName(InstallerPathTextBox.Text),
            DefaultExt = ".exe",
            AddExtension = true,
            CheckFileExists = true,
            Multiselect = false
        };
        if (dialog.ShowDialog(this) != true) return;
        InstallerPathTextBox.Text = dialog.FileName;
        _signature = null;
        SignatureTextBlock.Text = "Signature: NOT_CHECKED";
        SetActionStatus("Installer selected. Verify its Autodesk signature before installation.");
        UpdateActions();
    }

    private void VerifyInstaller_Click(object sender, RoutedEventArgs e)
    {
        var path = InstallerPathTextBox.Text.Trim().Trim('"');
        _signature = ApprenticeServerInstallService.InspectInstallerSignature(path);
        SignatureTextBlock.Text = "Signature: " + _signature.Status +
            (_signature.IsSigned ? " | " + _signature.Subject : string.Empty) +
            (!string.IsNullOrWhiteSpace(_signature.Error) ? " | " + _signature.Error : string.Empty);
        SetActionStatus(_signature.IsValid
            ? "Installer signature is valid and signed by Autodesk."
            : "Installer is not approved. Use the official Autodesk download and verify the signature.");
        UpdateActions();
    }

    private async void Install_Click(object sender, RoutedEventArgs e)
    {
        var path = InstallerPathTextBox.Text.Trim().Trim('"');
        _signature = ApprenticeServerInstallService.InspectInstallerSignature(path);
        UpdateActions();
        if (_signature is not { IsValid: true })
        {
            SetActionStatus("Installation blocked: the installer does not have a valid Autodesk signature.");
            return;
        }

        var answer = MessageBox.Show(this,
            "The verified Autodesk installer will now open. You must accept the Autodesk EULA and approve UAC. " +
            "If registration is still missing after installation, Expert Export will run ApprenticeRegSvr.exe /install with administrator rights. Continue?",
            ProductInfo.DisplayName, MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes) return;

        SetBusy(true);
        try
        {
            var exitCode = await RunProcessAsync(
                ApprenticeServerInstallService.CreateInstallerStartInfo(path),
                "Autodesk installer started. Follow the Autodesk instructions and approve UAC if requested.");
            if (exitCode is null) return;
            if (exitCode != 0 && exitCode != 3010)
            {
                SetActionStatus("Autodesk installer returned exit code " + exitCode.Value.ToString(CultureInfo.InvariantCulture) + ".");
                return;
            }

            RefreshStatus();
            var status = ApprenticeServerService.GetStatus();
            if (!status.IsRegistered && !string.IsNullOrWhiteSpace(_registrationTool))
            {
                SetActionStatus("Installer finished. Apprentice is not available yet, starting registration with administrator rights.");
                var registrationExitCode = await RunProcessAsync(
                    ApprenticeServerInstallService.CreateRegistrationStartInfo(SelectedYear),
                    "Registration started. Approve UAC if requested.");
                if (registrationExitCode is null) return;
                if (registrationExitCode != 0)
                {
                    SetActionStatus("Registration returned exit code " + registrationExitCode.Value.ToString(CultureInfo.InvariantCulture) + ".");
                    return;
                }
            }

            VerifyInstallation();
            if (exitCode == 3010)
                SetActionStatus("Installation completed. A Windows restart is required to finish the Autodesk installation.");
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void Register_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_registrationTool)) return;
        var answer = MessageBox.Show(this,
            "Expert Export will run ApprenticeRegSvr.exe /install with administrator rights to register or repair Apprentice Server. Continue?",
            ProductInfo.DisplayName, MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes) return;

        SetBusy(true);
        try
        {
            var exitCode = await RunProcessAsync(
                ApprenticeServerInstallService.CreateRegistrationStartInfo(SelectedYear),
                "Registration started. Approve UAC if requested.");
            if (exitCode is null) return;
            if (exitCode != 0)
            {
                SetActionStatus("Registration returned exit code " + exitCode.Value.ToString(CultureInfo.InvariantCulture) + ".");
                return;
            }
            VerifyInstallation();
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void Verify_Click(object sender, RoutedEventArgs e) => VerifyInstallation();

    private void VerifyInstallation()
    {
        var snapshot = ApprenticeServerService.Inspect();
        StatusTextBlock.Text = snapshot.StatusText +
            (snapshot.IsRegistered ? " | COM registration found" : " | COM registration not found");
        VersionTextBlock.Text = "Version: " + snapshot.Version;
        if (snapshot.IsRegistered)
            SetActionStatus("Apprentice Server COM registration found. Expert Export V1 keeps runtime COM probing disabled.");
        else
            SetActionStatus("Apprentice Server is not registered yet. Install it, run registration, or restart Windows if the installer requested it.");
        RefreshRegistrationTool();
        UpdateActions();
    }

    private void RefreshStatus()
    {
        var snapshot = ApprenticeServerService.GetStatus();
        StatusTextBlock.Text = snapshot.StatusText +
            (snapshot.IsRegistered ? " | COM registration found" : " | COM registration not found");
        VersionTextBlock.Text = "Version: " + snapshot.Version;
        if (!string.IsNullOrWhiteSpace(snapshot.Error)) VersionTextBlock.Text += " | " + snapshot.Error;
        RequirementsTextBlock.Text = ApprenticeServerInstallService.GetRequirements(SelectedYear);
        InstructionsTextBlock.Text = ApprenticeServerInstallService.GetDownloadInstructions(SelectedYear);
        RefreshRegistrationTool();
    }

    private void RefreshRegistrationTool()
    {
        _registrationTool = ApprenticeServerInstallService.FindRegistrationTool(SelectedYear);
        _installRoot = ApprenticeServerInstallService.FindInstallRoot(SelectedYear);
        RegistrationToolTextBlock.Text = "Registration tool: " +
            (string.IsNullOrWhiteSpace(_registrationTool) ? "NOT_FOUND" : _registrationTool);
    }

    private async Task<int?> RunProcessAsync(ProcessStartInfo startInfo, string startedMessage)
    {
        try
        {
            using var process = Process.Start(startInfo);
            if (process is null)
            {
                SetActionStatus("The process did not start.");
                return null;
            }
            SetActionStatus(startedMessage);
            return await Task.Run(() =>
            {
                process.WaitForExit();
                return process.ExitCode;
            });
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == 1223)
        {
            SetActionStatus("Cancelled. Administrator approval was not granted.");
            return null;
        }
        catch (Exception ex)
        {
            SetActionStatus("The process failed: " + ex.GetType().Name + ": " + ex.Message);
            return null;
        }
    }

    private void CopyReport_Click(object sender, RoutedEventArgs e)
    {
        var snapshot = ApprenticeServerService.GetStatus();
        var builder = new StringBuilder();
        builder.AppendLine("UTC: " + DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture));
        builder.AppendLine("Inventor year: " + SelectedYear.ToString(CultureInfo.InvariantCulture));
        builder.AppendLine("Status: " + snapshot.StatusText);
        builder.AppendLine("Version: " + snapshot.Version);
        builder.AppendLine("Registered: " + snapshot.IsRegistered);
        builder.AppendLine("Available: " + snapshot.IsAvailable);
        builder.AppendLine("Registration tool: " + (string.IsNullOrWhiteSpace(_registrationTool) ? "NOT_FOUND" : _registrationTool));
        builder.AppendLine("Installer: " + (string.IsNullOrWhiteSpace(InstallerPathTextBox.Text) ? "NOT_SELECTED" : InstallerPathTextBox.Text));
        builder.AppendLine("Signature: " + (_signature?.Status ?? "NOT_CHECKED"));
        builder.AppendLine("Requirements: " + ApprenticeServerInstallService.GetRequirements(SelectedYear));
        builder.AppendLine("Official page: " + ApprenticeServerInstallService.GetDownloadPage(SelectedYear));
        builder.AppendLine("Last action: " + ActionStatusTextBlock.Text);
        if (!string.IsNullOrWhiteSpace(snapshot.Error)) builder.AppendLine("Error: " + snapshot.Error);
        try
        {
            Clipboard.SetText(builder.ToString());
            SetActionStatus("Report copied to clipboard.");
        }
        catch (Exception ex)
        {
            SetActionStatus("Clipboard is not available: " + ex.Message);
        }
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        BusyProgress.Visibility = busy ? Visibility.Visible : Visibility.Collapsed;
        UpdateActions();
    }

    private void UpdateActions()
    {
        var enabled = !_busy;
        YearComboBox.IsEnabled = enabled;
        OpenDownloadButton.IsEnabled = enabled;
        OpenInstallFolderButton.IsEnabled = enabled && !string.IsNullOrWhiteSpace(_installRoot);
        BrowseInstallerButton.IsEnabled = enabled;
        VerifyInstallerButton.IsEnabled = enabled && !string.IsNullOrWhiteSpace(InstallerPathTextBox.Text);
        InstallButton.IsEnabled = enabled && _signature is { IsValid: true };
        RegisterButton.IsEnabled = enabled && !string.IsNullOrWhiteSpace(_registrationTool);
        VerifyButton.IsEnabled = enabled;
        CopyReportButton.IsEnabled = enabled;
        CloseButton.IsEnabled = enabled;
    }

    private void SetActionStatus(string text) => ActionStatusTextBlock.Text = text;

    private void OnClosing(object? sender, CancelEventArgs e)
    {
        if (!_busy) return;
        e.Cancel = true;
        SetActionStatus("Wait for the current Autodesk process to finish before closing this window.");
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();

    private static int NormalizeYear(int year) =>
        ApprenticeServerInstallService.IsSupportedYear(year) ? year : ApprenticeServerInstallService.MaximumSupportedYear;
}
