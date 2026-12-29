using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ExportCandidatePolicyTests
{
    [Theory]
    [InlineData(InventorDocumentKind.Part, ExportFormat.Pdf, ExportCandidateStatus.Ok)]
    [InlineData(InventorDocumentKind.Part, ExportFormat.Dxf, ExportCandidateStatus.Ok)]
    [InlineData(InventorDocumentKind.Part, ExportFormat.Step, ExportCandidateStatus.Ok)]
    [InlineData(InventorDocumentKind.Part, ExportFormat.Stl, ExportCandidateStatus.Ok)]
    [InlineData(InventorDocumentKind.Assembly, ExportFormat.Pdf, ExportCandidateStatus.Ok)]
    [InlineData(InventorDocumentKind.Drawing, ExportFormat.Pdf, ExportCandidateStatus.Ok)]
    [InlineData(InventorDocumentKind.Presentation, ExportFormat.Pdf, ExportCandidateStatus.Ok)]
    public void SupportedKindAndFormatAreOk(InventorDocumentKind kind, ExportFormat format, ExportCandidateStatus expected)
    {
        var candidate = new ExportCandidate
        {
            FullPath = "Document.ipt",
            Kind = kind,
            IsSheetMetal = true
        };

        ExportCandidatePolicy.Validate(candidate, format);

        Assert.Equal(expected, candidate.Status);
        Assert.True(candidate.IsEligible);
        Assert.False(string.IsNullOrWhiteSpace(candidate.StatusReason));
    }

    [Theory]
    [InlineData(InventorDocumentKind.Assembly, ExportFormat.Dxf)]
    [InlineData(InventorDocumentKind.Drawing, ExportFormat.Dxf)]
    [InlineData(InventorDocumentKind.Drawing, ExportFormat.Step)]
    [InlineData(InventorDocumentKind.Drawing, ExportFormat.Stl)]
    [InlineData(InventorDocumentKind.Presentation, ExportFormat.Dxf)]
    [InlineData(InventorDocumentKind.Presentation, ExportFormat.Step)]
    [InlineData(InventorDocumentKind.Presentation, ExportFormat.Stl)]
    public void UnsupportedKindAndFormatAreBlocked(InventorDocumentKind kind, ExportFormat format)
    {
        var candidate = new ExportCandidate
        {
            FullPath = "Document.idw",
            Kind = kind,
            IsSheetMetal = true
        };

        ExportCandidatePolicy.Validate(candidate, format);

        Assert.Equal(ExportCandidateStatus.Error, candidate.Status);
        Assert.False(candidate.IsEligible);
        Assert.Contains("not supported", candidate.StatusReason, System.StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void UnknownDocumentKindIsBlocked()
    {
        var candidate = new ExportCandidate { FullPath = "Document.ipt" };

        ExportCandidatePolicy.Validate(candidate);

        Assert.Equal(ExportCandidateStatus.Error, candidate.Status);
        Assert.Contains("unknown", candidate.StatusReason, System.StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void NonSheetMetalPartIsWarning()
    {
        var candidate = new ExportCandidate
        {
            FullPath = "Part.ipt",
            Kind = InventorDocumentKind.Part,
            IsSheetMetal = false
        };

        ExportCandidatePolicy.Validate(candidate);

        Assert.Equal(ExportCandidateStatus.Warning, candidate.Status);
        Assert.True(candidate.IsEligible);
        Assert.Contains("not sheet metal", candidate.StatusReason, System.StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void UnknownStatusIsNotEligible()
    {
        var candidate = new ExportCandidate
        {
            FullPath = "Part.ipt",
            Kind = InventorDocumentKind.Part,
            IsSheetMetal = true
        };

        Assert.False(candidate.IsEligible);
    }

    [Fact]
    public void MissingPathIsBlocked()
    {
        var candidate = new ExportCandidate { Kind = InventorDocumentKind.Part, IsSheetMetal = true };

        ExportCandidatePolicy.Validate(candidate);

        Assert.Equal(ExportCandidateStatus.Error, candidate.Status);
        Assert.Contains("path", candidate.StatusReason, System.StringComparison.OrdinalIgnoreCase);
    }
}
