using System;
using System.Runtime.InteropServices;
using Inventor;
using InventorExport.Core.Platform;

namespace InventorExport.AddIn;

[Guid(AddInGuid.Value)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class StandardAddInServer : ApplicationAddInServer
{
#if NET48
        // EXPERTEXPORT_SQLITE_PRELOAD_20261226
        // Inventor resolves this provider dynamically by name, so preload it from the add-in folder.
        static StandardAddInServer()
        {
            var addInDirectory = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            if (System.String.IsNullOrWhiteSpace(addInDirectory))
            {
                throw new System.InvalidOperationException("ExpertExport add-in assembly path is unavailable.");
            }

            var sqliteAssemblies = new[]
            {
                "SQLitePCLRaw.core",
                "SQLitePCLRaw.batteries_v2",
                "SQLitePCLRaw.provider.dynamic_cdecl"
            };

            foreach (var assemblyName in sqliteAssemblies)
            {
                var assemblyPath = System.IO.Path.Combine(addInDirectory, assemblyName + ".dll");
                if (!System.IO.File.Exists(assemblyPath))
                {
                    throw new System.IO.FileNotFoundException("Required SQLite runtime assembly was not found.", assemblyPath);
                }

                try
                {
                    System.Reflection.Assembly.LoadFrom(assemblyPath);
                }
                catch (System.Exception ex)
                {
                    throw new System.InvalidOperationException("Failed to preload SQLite runtime assembly: " + assemblyPath, ex);
                }
            }
        }
#endif
    private AddInRuntime? _runtime;
    private RibbonBuilder? _settingsRibbon;
    private RibbonBuilder? _quickSettingsRibbon;
    private RibbonBuilder? _quickExportRibbon;
    private RibbonBuilder? _helpRibbon;
    private RibbonBuilder? _supportRibbon;
    private RibbonBuilder? _feedbackRibbon;

    public object Automation => null!;

    public void Activate(ApplicationAddInSite site, bool firstTime)
    {
        try
        {
            InventorThreadGuard.Assert();
            _runtime = new AddInRuntime(site.Application);
            AddInDiagnostics.WriteSource(
                "BuildIdentity: SourceCommit=" + BuildIdentity.SourceCommit +
                "; DeployedMainAddInSha256=" + BuildIdentity.DeployedMainAddInSha256);
            _quickExportRibbon = new RibbonBuilder(
                site,
                RibbonCommandCatalog.QuickExport,
                QuickExport,
                _runtime.SystemEnvironment.Capabilities);
            _settingsRibbon = new RibbonBuilder(
                site,
                RibbonCommandCatalog.Settings,
                ShowMainWindow,
                _runtime.SystemEnvironment.Capabilities);            _quickSettingsRibbon = new RibbonBuilder(
                site,
                RibbonCommandCatalog.QuickSettings,
                ShowMainWindow,
                _runtime.SystemEnvironment.Capabilities);
            _helpRibbon = new RibbonBuilder(
                site,
                RibbonCommandCatalog.Help,
                ShowHelp,
                _runtime.SystemEnvironment.Capabilities);
            _supportRibbon = new RibbonBuilder(
                site,
                RibbonCommandCatalog.Support,
                ShowSupport,
                _runtime.SystemEnvironment.Capabilities);
            _feedbackRibbon = new RibbonBuilder(
                site,
                RibbonCommandCatalog.Feedback,
                ShowFeedback,
                _runtime.SystemEnvironment.Capabilities);

            // Build order defines left-to-right command order inside each ribbon panel.
            _quickExportRibbon.Build();
            _settingsRibbon.Build();
            _quickSettingsRibbon.Build();
            _helpRibbon.Build();
            _supportRibbon.Build();
            _feedbackRibbon.Build();
            if (string.Equals(System.Environment.GetEnvironmentVariable("EXPERTEXPORT_AUTO_SHOW_MAIN_WINDOW"), "1", StringComparison.OrdinalIgnoreCase))
            {
                System.Windows.Threading.Dispatcher.CurrentDispatcher.BeginInvoke(
                    new Action(_runtime.ShowMainWindow),
                    System.Windows.Threading.DispatcherPriority.ApplicationIdle);
            }
            AddInDiagnostics.WriteSource(
                "Activate: PASS v" + AddInDefinition.Version +
                "; context=" + _runtime.CurrentRibbonContext +
                "; SettingsCommandId=" + _settingsRibbon.CommandId +
                "; QuickSettingsCommandId=" + _quickSettingsRibbon.CommandId +
                "; QuickExportCommandId=" + _quickExportRibbon.CommandId +
                "; HelpCommandId=" + _helpRibbon.CommandId +
                "; SupportCommandId=" + _supportRibbon.CommandId +
                "; FeedbackCommandId=" + _feedbackRibbon.CommandId);
        }
        catch (Exception ex)
        {
            AddInDiagnostics.WriteSource("Activate: FAIL " + ex);
            var logHint = AddInDiagnostics.IsEnabled
                ? " See " + AddInDiagnostics.LogPath
                : " Local logging is disabled. Enable it in Expert Export Settings and reproduce the issue.";
            System.Windows.MessageBox.Show("Expert Export activation failed." + logHint);
        }
    }

    public void Deactivate()
    {
        _feedbackRibbon?.Dispose();
        _supportRibbon?.Dispose();
        _helpRibbon?.Dispose();
        _quickExportRibbon?.Dispose();
        _quickSettingsRibbon?.Dispose();
        _settingsRibbon?.Dispose();
        _runtime?.Dispose();
        AddInDiagnostics.WriteSource("Deactivate: complete");
    }

    public void ExecuteCommand(int commandId)
    {
        try
        {
            AddInDiagnostics.WriteSource(
                "ExecuteCommand: received=" + commandId +
                "; settings=" + _settingsRibbon?.CommandId +
                "; quickSettings=" + _quickSettingsRibbon?.CommandId +
                "; quickExport=" + _quickExportRibbon?.CommandId +
                "; help=" + _helpRibbon?.CommandId +
                "; support=" + _supportRibbon?.CommandId +
                "; feedback=" + _feedbackRibbon?.CommandId);
            var handled = _settingsRibbon?.Execute(commandId) ?? false;
            handled |= _quickExportRibbon?.Execute(commandId) ?? false;
            handled |= _quickSettingsRibbon?.Execute(commandId) ?? false;
            handled |= _helpRibbon?.Execute(commandId) ?? false;
            handled |= _supportRibbon?.Execute(commandId) ?? false;
            handled |= _feedbackRibbon?.Execute(commandId) ?? false;
            if (handled)
                AddInDiagnostics.WriteSource("ExecuteCommand: complete");
        }
        catch (Exception ex)
        {
            AddInDiagnostics.WriteSource("ExecuteCommand: FAIL " + ex);
        }
    }

    private void ShowMainWindow()
    {
        try
        {
            AddInDiagnostics.WriteSource("ShowMainWindow: start");
            _runtime?.ShowMainWindow();
            AddInDiagnostics.WriteSource("ShowMainWindow: complete");
        }
        catch (Exception ex)
        {
            AddInDiagnostics.WriteSource("ShowMainWindow: FAIL " + ex);
        }
    }

    private void QuickExport()
    {
        try
        {
            AddInDiagnostics.WriteSource("QuickExport: start; context=" + _runtime?.CurrentRibbonContext);
            _runtime?.QuickExport();
            AddInDiagnostics.WriteSource("QuickExport: complete");
        }
        catch (Exception ex)
        {
            AddInDiagnostics.WriteSource("QuickExport: FAIL " + ex);
        }
    }

    private void ShowHelp()
    {
        try
        {
            AddInDiagnostics.WriteSource("Help: start");
            _runtime?.ShowHelp();
            AddInDiagnostics.WriteSource("Help: complete");
        }
        catch (Exception ex)
        {
            AddInDiagnostics.WriteSource("Help: FAIL " + ex);
        }
    }

    private void ShowSupport()
    {
        try
        {
            AddInDiagnostics.WriteSource("Support: start");
            _runtime?.ShowSupport();
            AddInDiagnostics.WriteSource("Support: complete");
        }
        catch (Exception ex)
        {
            AddInDiagnostics.WriteSource("Support: FAIL " + ex);
        }
    }

    private void ShowFeedback()
    {
        try
        {
            AddInDiagnostics.WriteSource("Feedback: start");
            _runtime?.ShowFeedback();
            AddInDiagnostics.WriteSource("Feedback: complete");
        }
        catch (Exception ex)
        {
            AddInDiagnostics.WriteSource("Feedback: FAIL " + ex);
        }
    }
}
