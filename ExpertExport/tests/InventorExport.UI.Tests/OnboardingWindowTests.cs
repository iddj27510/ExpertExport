using System;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using InventorExport.Core;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

public sealed class OnboardingWindowTests
{
    [Fact]
    public void ClosingOnboardingPersistsCompletedChoice()
    {
        RunSta(() =>
        {
            var root = Path.Combine(Path.GetTempPath(), "ExpertExport-Onboarding-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            var settingsPath = Path.Combine(root, "settings.json");
            var settings = new UserSettings(settingsPath);
            var owner = new Window { ShowInTaskbar = false };
            owner.Show();
            Window? window = null;
            try
            {
                window = new OnboardingWindow(owner, settings) { ShowInTaskbar = false };
                window.Show();

                Assert.IsType<CheckBox>(window.FindName("ShowOnStartupCheck"));
                Assert.IsType<Button>(window.FindName("StartButton"));
                var notice = Assert.IsType<TextBlock>(window.FindName("TelemetryPrivacyNotice"));
                Assert.Contains("ON for new installations", notice.Text, StringComparison.OrdinalIgnoreCase);
                Assert.Contains("turn it Off", notice.Text, StringComparison.OrdinalIgnoreCase);
                window.Close();
                window = null;

                var reloaded = new UserSettings(settingsPath);
                Assert.True(reloaded.OnboardingCompleted);
            }
            finally
            {
                window?.Close();
                owner.Close();
                try { Directory.Delete(root, recursive: true); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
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
