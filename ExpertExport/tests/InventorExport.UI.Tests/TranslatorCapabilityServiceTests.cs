using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Threading;
using InventorExport.Engines;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

public sealed class TranslatorCapabilityServiceTests
{
    [Fact]
    public void PendingInitializationPublishesNativeDxfWithoutDispatcher()
    {
        var snapshot = TranslatorCapabilityService.InitializePending();

        Assert.False(snapshot.IsCaptured);
        Assert.True(snapshot.IsAvailable(ExportFormat.Dxf));
        Assert.False(snapshot.IsAvailable(ExportFormat.Pdf));
        Assert.Contains("Native Inventor API", snapshot.GetReport());
    }

    [Fact]
    public void RuntimeEnumerationMapsTranslatorExtensionsAndNativeDxf()
    {
        var application = new FakeApplication
        {
            ApplicationAddIns = new List<object>
            {
                new FakeAddIn { AddInId = "pdf-id", TranslatorAddIn = new FakeTranslator { FileExtensions = new[] { "pdf" }, HasSaveCopyAsOptions = true } },
                new FakeAddIn { AddInId = "step-id", TranslatorAddIn = new FakeTranslator { FileExtensions = new[] { "step", "stp" } } },
                new FakeAddIn { AddInId = "stl-id", TranslatorAddIn = new FakeTranslator { FileExtensions = new[] { "stl" } } },
                new FakeAddIn { AddInId = "dwg-id", TranslatorAddIn = new FakeTranslator { FileExtensions = new[] { "dwg" } } }
            }
        };

        var snapshot = TranslatorCapabilityService.Initialize(application);

        Assert.True(snapshot.IsCaptured);
        Assert.True(snapshot.IsAvailable(ExportFormat.Dxf));
        Assert.True(snapshot.IsAvailable(ExportFormat.Pdf));
        Assert.True(snapshot.IsAvailable(ExportFormat.Step));
        Assert.True(snapshot.IsAvailable(ExportFormat.Stl));
        Assert.Equal(4, snapshot.Formats.Count);
        Assert.All(snapshot.Formats, item => Assert.Contains(item.Format, ExportFormatCapabilities.V1Formats));
        Assert.Contains("Native Inventor API", snapshot.GetReport());
    }

    [Fact]
    public void DirectTranslatorAddInsAreRecognized()
    {
        var application = new FakeApplication
        {
            ApplicationAddIns = new List<object>
            {
                new FakeTranslator { AddInId = "pdf-id", DisplayName = "PDF", FileExtensions = new[] { "pdf" }, HasSaveCopyAsOptions = true },
                new FakeTranslator { AddInId = "step-id", DisplayName = "STEP", FileExtensions = new[] { "step", "stp" } },
                new FakeTranslator { AddInId = "stl-id", DisplayName = "STL", FileExtensions = new[] { "stl" } }
            }
        };

        var snapshot = TranslatorCapabilityService.Initialize(application);

        Assert.True(snapshot.IsCaptured);
        Assert.True(snapshot.IsAvailable(ExportFormat.Pdf));
        Assert.True(snapshot.IsAvailable(ExportFormat.Step));
        Assert.True(snapshot.IsAvailable(ExportFormat.Stl));
    }

    [Fact]
    public void KnownTranslatorIdsAreRecognizedWhenEnumerationIsEmpty()
    {
        var application = new FakeApplication
        {
            ApplicationAddIns = new FakeApplicationAddIns
            {
                Translators = new Dictionary<string, object>
                {
                    ["{0AC6FD96-2F4D-42CE-8BE0-8AEA580399E4}"] = new FakeTranslator { AddInId = "pdf-id", FileExtensions = new[] { "pdf" } },
                    ["{90AF7F40-0C01-11D5-8E83-0010B541CD80}"] = new FakeTranslator { AddInId = "step-id", FileExtensions = new[] { "step", "stp" } },
                    ["{533E9A98-FC3B-11D4-8E7E-0010B541CD80}"] = new FakeTranslator { AddInId = "stl-id", FileExtensions = new[] { "stl" } }
                }
            }
        };
        var snapshot = TranslatorCapabilityService.Initialize(application);
        Assert.True(snapshot.IsCaptured);
        Assert.True(snapshot.IsAvailable(ExportFormat.Pdf));
        Assert.True(snapshot.IsAvailable(ExportFormat.Step));
        Assert.True(snapshot.IsAvailable(ExportFormat.Stl));
    }

    [Fact]
    public void MissingApplicationAddInsIsReportedAsUnknown()
    {
        var snapshot = TranslatorCapabilityService.Initialize(new FakeApplication());

        Assert.False(snapshot.IsCaptured);
        Assert.Equal(CapabilityState.Unknown, snapshot.Find(ExportFormat.Pdf)!.State);
        Assert.Contains(snapshot.Warnings, warning => warning.Contains("ApplicationAddIns", System.StringComparison.Ordinal));
    }

    [Fact]
    public void DeferredInitializationPublishesNativeDxfBeforeEnumerationCompletes()
    {
        RunSta(() =>
        {
            var application = new FakeApplication
            {
                ApplicationAddIns = new List<object>
                {
                    new FakeTranslator { AddInId = "pdf-id", FileExtensions = new[] { "pdf" } }
                }
            };

            var snapshot = TranslatorCapabilityService.InitializeDeferred(application);

            Assert.False(snapshot.IsCaptured);
            Assert.True(snapshot.IsAvailable(ExportFormat.Dxf));
            Assert.Equal(CapabilityState.Unknown, snapshot.Find(ExportFormat.Pdf)!.State);
            Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.Background);
            Assert.True(TranslatorCapabilityService.Current.IsCaptured);
            Assert.True(TranslatorCapabilityService.Current.IsAvailable(ExportFormat.Pdf));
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
        if (failure is not null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
    }

    private sealed class FakeApplicationAddIns
    {
        public Dictionary<string, object> Translators { get; set; } = new Dictionary<string, object>();
        public int Count => 0;
        public object? Item(int index) => null;
        public object? ItemById(string id) => Translators.TryGetValue(id, out var translator) ? translator : null;
    }
    private sealed class FakeApplication
    {
        public object? ApplicationAddIns { get; set; }
    }

    private sealed class FakeAddIn
    {
        public string AddInId { get; set; } = string.Empty;
        public object? TranslatorAddIn { get; set; }
    }

    private sealed class FakeTranslator
    {
        public string AddInId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public object FileExtensions { get; set; } = new List<string>();
        public object? HasSaveCopyAsOptions { get; set; }
    }
}
