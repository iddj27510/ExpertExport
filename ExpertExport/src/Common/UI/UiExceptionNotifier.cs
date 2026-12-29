using System;
using System.Linq;
using System.Threading;
using System.Windows;
using InventorExport.Core.Diagnostics;
using InventorExport.Engines;

namespace InventorExport.UI;

public static class UiExceptionNotifier
{
    private static int _showing;

    public static void Show(Exception exception)
    {
        if (Interlocked.Exchange(ref _showing, 1) != 0)
            return;

        try
        {
            CrashReportTracker.Default.RecordAction(CrashReportAction.CrashReportOpened);
            var snapshot = CrashReportSnapshotFactory.Create("UI", exception);
            var reportPath = CrashReportLocalStore.SaveText(snapshot);
            var owner = Application.Current?.Windows
                .OfType<Window>()
                .FirstOrDefault(window => window.IsVisible);
            var window = new CrashReportWindow(snapshot, owner, reportSaved: reportPath is not null);
            window.ShowDialog();
        }
        catch
        {
            try
            {
                MessageBox.Show(
                    "Expert Export encountered an unexpected error and recovered where possible.",
                    ProductInfo.DisplayName,
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            catch
            {
                // A failure to show the notification must not crash Inventor.
            }
        }
        finally
        {
            Volatile.Write(ref _showing, 0);
        }
    }
}
