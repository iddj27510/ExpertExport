using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows.Controls;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

public sealed class LoggingControlTests
{
    [Fact]
    public void LoggingControlExposesLocalControls()
    {
        RunSta(() =>
        {
            var control = new LoggingControl();

            Assert.IsType<CheckBox>(control.FindName("LoggingEnabledToggle"));
            Assert.IsType<TextBlock>(control.FindName("LoggingNotice"));
            Assert.IsType<ComboBox>(control.FindName("LogLevelCombo"));
            Assert.IsType<TextBlock>(control.FindName("LogLevelDescription"));
            Assert.IsType<TextBlock>(control.FindName("LogDirectoryText"));
            Assert.IsType<TextBlock>(control.FindName("CurrentLogPathText"));
            Assert.IsType<Button>(control.FindName("OpenLogFolderButton"));
            Assert.IsType<TextBlock>(control.FindName("LoggingStatusText"));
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
        if (failure is not null)
            ExceptionDispatchInfo.Capture(failure).Throw();
    }
}
