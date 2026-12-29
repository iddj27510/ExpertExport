using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using InventorExport.Core;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

public sealed class ApprenticeServerAssistantUiTests
{
    [Fact]
    public void AboutWindowExposesApprenticeInstallAssistantButton()
    {
        RunSta(() =>
        {
            var service = new EntitlementService(new EntitlementServiceOptions
            {
                EnablePersistence = false,
                MachineHash = "apprentice-ui-test"
            });
            var owner = new Window { ShowInTaskbar = false, Width = 1, Height = 1, ShowActivated = false };
            owner.Show();
            var window = new AboutWindow(owner, service) { ShowInTaskbar = false };
            try
            {
                window.Show();
                var button = Assert.IsType<Button>(window.FindName("ApprenticeServerInstallButton"));
                Assert.Equal("ExpertExport_ApprenticeServerInstallBtn", AutomationProperties.GetAutomationId(button));
                Assert.Contains("Install / repair", button.Content?.ToString() ?? string.Empty, StringComparison.OrdinalIgnoreCase);
                Assert.False(ApprenticeServerService.GetStatus().IsAvailable);
                Assert.Equal("DISABLED", ApprenticeServerService.GetStatus().ProbeStatus);
            }
            finally
            {
                window.Close();
                owner.Close();
            }
        });
    }

    [Fact]
    public void ApprenticeAssistantExposesSafeActionsWithoutActivatingRuntime()
    {
        RunSta(() =>
        {
            var owner = new Window { ShowInTaskbar = false, Width = 1, Height = 1, ShowActivated = false };
            owner.Show();
            var window = new ApprenticeServerInstallWindow(owner, 2027) { ShowInTaskbar = false };
            try
            {
                window.Show();
                Assert.IsType<Button>(window.FindName("OpenDownloadButton"));
                Assert.IsType<Button>(window.FindName("VerifyInstallerButton"));
                Assert.IsType<Button>(window.FindName("InstallButton"));
                Assert.IsType<Button>(window.FindName("RegisterButton"));
                Assert.IsType<Button>(window.FindName("VerifyButton"));
                var installButton = Assert.IsType<Button>(window.FindName("InstallButton"));
                Assert.False(installButton.IsEnabled);
                Assert.False(ApprenticeServerService.GetStatus().IsAvailable);
                Assert.Equal("DISABLED", ApprenticeServerService.GetStatus().ProbeStatus);
            }
            finally
            {
                window.Close();
                owner.Close();
            }
        });
    }

    private static void RunSta(Action action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try { action(); }
            catch (Exception ex) { failure = ex; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure is not null) ExceptionDispatchInfo.Capture(failure).Throw();
    }
}
