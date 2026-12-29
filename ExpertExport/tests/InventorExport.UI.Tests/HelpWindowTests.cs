using System;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using InventorExport.Engines;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

public sealed class HelpWindowTests
{
    [Theory]
    [InlineData("QuickStart", 0)]
    [InlineData("Shortcuts", 1)]
    [InlineData("Troubleshooting", 2)]
    [InlineData("Unknown", 0)]
    public void HelpWindowSelectsInitialTabAndShowsVersion(string initialTab, int expectedIndex)
    {
        RunSta(() =>
        {
            var owner = new Window { ShowInTaskbar = false };
            owner.Show();
            Window? window = null;
            try
            {
                window = new HelpWindow(owner, Path.GetTempPath(), ZipCompressionMode.Optimal, initialTab)
                {
                    ShowInTaskbar = false
                };
                window.Show();

                var tabs = Assert.IsType<TabControl>(window.FindName("HelpTabs"));
                var version = Assert.IsType<TextBlock>(window.FindName("VersionSupportTextBlock"));
                var fullHelp = Assert.IsType<Button>(window.FindName("FullHelpButton"));
                Assert.Equal(expectedIndex, tabs.SelectedIndex);
                Assert.Contains("Version", version.Text, StringComparison.Ordinal);
                Assert.Contains("Inventor", version.Text, StringComparison.OrdinalIgnoreCase);
                Assert.Equal("Full Help", fullHelp.Content);
            }
            finally
            {
                window?.Close();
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
