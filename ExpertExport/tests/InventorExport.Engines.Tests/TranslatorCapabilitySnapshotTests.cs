using System;
using System.Linq;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class TranslatorCapabilitySnapshotTests
{
    [Fact]
    public void UnknownSnapshotContainsEveryRuntimeFormatInStableOrder()
    {
        var snapshot = TranslatorCapabilitySnapshot.Unknown();

        Assert.False(snapshot.IsCaptured);
        Assert.Equal(
            new[] { ExportFormat.Pdf, ExportFormat.Dxf, ExportFormat.Step, ExportFormat.Stl },
            snapshot.Formats.Select(item => item.Format));
        Assert.All(snapshot.Formats, item =>
        {
            Assert.Equal(CapabilityState.Unknown, item.State);
            Assert.Equal("Capability has not been probed.", item.Reason);
            Assert.Empty(item.FileExtensions);
        });
        Assert.Empty(snapshot.Warnings);
    }

    [Fact]
    public void UnknownSnapshotReportsUnavailableUntilProbed()
    {
        var snapshot = TranslatorCapabilitySnapshot.Unknown();

        Assert.False(snapshot.IsAvailable(ExportFormat.Dxf));
        Assert.Null(snapshot.Find((ExportFormat)999));
        Assert.Equal("Capability has not been probed.", snapshot.GetReason(ExportFormat.Step));
        Assert.Equal("Format capability is unknown.", snapshot.GetReason((ExportFormat)999));
        Assert.Empty(snapshot.GetAvailableFormats());
    }

    [Fact]
    public void CapturedSnapshotFindsAvailableFormatsAndReasons()
    {
        var capturedUtc = new DateTimeOffset(2026, 12, 22, 12, 0, 0, TimeSpan.Zero);
        var snapshot = new TranslatorCapabilitySnapshot
        {
            CapturedUtc = capturedUtc,
            IsCaptured = true,
            Translators = new[]
            {
                new TranslatorAddInInfo
                {
                    AddInId = "DXF",
                    DisplayName = "DXF Translator",
                    FileExtensions = new[] { ".dxf" },
                    HasSaveCopyAsOptionsMember = true
                }
            },
            Formats = new[]
            {
                new ExportFormatCapability
                {
                    Format = ExportFormat.Dxf,
                    State = CapabilityState.Available,
                    Reason = "Available.",
                    TranslatorAddInId = "DXF",
                    FileExtensions = new[] { ".dxf" },
                    DetectionSource = "LIVE"
                },
                new ExportFormatCapability
                {
                    Format = ExportFormat.Step,
                    State = CapabilityState.Unavailable,
                    Reason = "Translator missing.",
                    DetectionSource = "LIVE"
                }
            },
            Warnings = new[] { "One translator could not be inspected." }
        };

        Assert.True(snapshot.IsAvailable(ExportFormat.Dxf));
        Assert.False(snapshot.IsAvailable(ExportFormat.Step));
        Assert.Equal("Translator missing.", snapshot.GetReason(ExportFormat.Step));
        Assert.Equal(new[] { ExportFormat.Dxf }, snapshot.GetAvailableFormats());
        Assert.Equal("DXF", snapshot.Find(ExportFormat.Dxf)!.TranslatorAddInId);
    }

    [Fact]
    public void GetReportIncludesCaptureStateFormatsAndWarnings()
    {
        var snapshot = new TranslatorCapabilitySnapshot
        {
            IsCaptured = true,
            Formats = new[]
            {
                new ExportFormatCapability
                {
                    Format = ExportFormat.Pdf,
                    State = CapabilityState.Available,
                    Reason = "Native PDF translator.",
                    TranslatorAddInId = "PDF",
                    FileExtensions = new[] { ".pdf" },
                    DetectionSource = "LIVE"
                }
            },
            Warnings = new[] { "Warning text." }
        };

        var report = snapshot.GetReport();

        Assert.Contains("TRANSLATOR CAPABILITIES", report, StringComparison.Ordinal);
        Assert.Contains("Runtime enumeration: CAPTURED", report, StringComparison.Ordinal);
        Assert.Contains("Pdf: Available", report, StringComparison.Ordinal);
        Assert.Contains("translator=PDF", report, StringComparison.Ordinal);
        Assert.Contains("extensions=.pdf", report, StringComparison.Ordinal);
        Assert.Contains("WARNING: Warning text.", report, StringComparison.Ordinal);
    }

    [Fact]
    public void GetReportUsesUnknownValuesWhenCaptureDataIsMissing()
    {
        var report = TranslatorCapabilitySnapshot.Unknown().GetReport();

        Assert.Contains("Captured UTC: UNKNOWN", report, StringComparison.Ordinal);
        Assert.Contains("Runtime enumeration: NOT_CAPTURED", report, StringComparison.Ordinal);
        Assert.Contains("translator=NONE", report, StringComparison.Ordinal);
        Assert.Contains("extensions=NONE", report, StringComparison.Ordinal);
    }
}
