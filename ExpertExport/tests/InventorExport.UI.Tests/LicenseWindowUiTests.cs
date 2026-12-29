using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using InventorExport.Core;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

public sealed class LicenseWindowUiTests
{
    [Fact]
    public void LicenseWindowExposesStatusKeyAndActionsWithoutInventor()
    {
        RunSta(() =>
        {
            var service = new EntitlementService(new EntitlementServiceOptions
            {
                EnablePersistence = false,
                MachineHash = "ui-test-machine"
            });
            var window = new LicenseWindow(null, service) { ShowInTaskbar = false };
            try
            {
                window.Show();
                Assert.IsType<TextBlock>(window.FindName("StatusTextBlock"));
                Assert.IsType<TextBox>(window.FindName("LicenseKeyTextBox"));
                Assert.IsType<Button>(window.FindName("RemoveButton"));
                Assert.Contains("Free", service.StatusMessage, StringComparison.OrdinalIgnoreCase);
            }
            finally
            {
                window.Close();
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
