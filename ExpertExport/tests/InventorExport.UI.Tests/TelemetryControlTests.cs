using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows.Controls;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

public sealed class TelemetryControlTests
{
    [Fact]
    public void TelemetryControlExposesPrivacyControls()
    {
        RunSta(() =>
        {
            var control = new TelemetryControl();

            Assert.IsType<ComboBox>(control.FindName("TelemetryLevelCombo"));
            Assert.IsType<TextBlock>(control.FindName("TelemetryDescription"));
            Assert.IsType<TextBlock>(control.FindName("TelemetryDeliveryNotice"));
            var notice = (TextBlock)control.FindName("TelemetryDeliveryNotice")!;
            Assert.Contains("ON by default", notice.Text, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("startup", notice.Text, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("allowlisted option values", notice.Text, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("Selected values are never sent as free text", notice.Text, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("No click sequence", notice.Text, StringComparison.OrdinalIgnoreCase);
            Assert.IsType<TextBlock>(control.FindName("TelemetrySummary"));
            Assert.IsType<Button>(control.FindName("CopyTelemetrySummaryButton"));
            Assert.IsType<Button>(control.FindName("ClearTelemetryDataButton"));
            Assert.IsType<Button>(control.FindName("SendTelemetryNowButton"));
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
