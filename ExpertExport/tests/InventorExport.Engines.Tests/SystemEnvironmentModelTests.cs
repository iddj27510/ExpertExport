using System;
using System.Linq;
using InventorExport.Core.Platform;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class SystemEnvironmentModelTests
{
    [Theory]
    [InlineData("Autodesk Inventor 2027", 31, 0, "27.0.0", 2027)]
    [InlineData("Autodesk Inventor 2022", 26, 0, "26.0.0", 2022)]
    [InlineData("Inventor", 29, 1, "", 2025)]
    [InlineData("Autodesk Inventor 2021", 25, 0, "25.0.0", 2021)]
    public void InventorVersionParsesDisplayMajorAndRawVersion(string displayName, int? major, int? minor, string rawVersion, int expectedYear)
    {
        var version = InventorVersionInfo.Parse(displayName, major, minor, rawVersion);

        Assert.Equal(expectedYear, version.Year);
        Assert.Equal(expectedYear >= 2022, version.IsSupported);
    }

    [Fact]
    public void InventorVersionUsesRawVersionWhenDisplayNameHasNoYear()
    {
        var version = InventorVersionInfo.Parse("Inventor", null, null, "2026.0.1234");

        Assert.Equal(2026, version.Year);
        Assert.True(version.IsSupported);
    }

    [Fact]
    public void UnknownInventorVersionIsNotReportedAsSupported()
    {
        var version = InventorVersionInfo.Parse();

        Assert.False(version.IsKnown);
        Assert.False(version.IsSupported);
    }

    [Theory]
    [InlineData(2022, false, true)]
    [InlineData(2026, false, true)]
    [InlineData(2027, true, true)]
    [InlineData(2021, false, false)]
    public void CapabilitiesFollowInventorVersion(int year, bool expectedModernCommands, bool expectedPdf)
    {
        var version = InventorVersionInfo.Parse("Autodesk Inventor " + year, year - 1996, 0, year.ToString());
        var capabilities = InventorCapabilities.ForVersion(version);

        Assert.Equal(expectedModernCommands, capabilities.ModernCommandApi);
        Assert.Equal(expectedPdf, capabilities.PdfTranslator);
        Assert.True(capabilities.LegacyButtonEvents);
        Assert.Equal(year >= 2027, capabilities.ModelStateGenerateOnSaveApi);
        Assert.Equal(year >= 2022, capabilities.ModelStateApi);
        Assert.Equal(year >= 2022, capabilities.DocumentUpdate2Api);
        Assert.Equal(year >= 2022, capabilities.AllReferencedDocumentsApi);
        Assert.Equal(year >= 2022, capabilities.MissingReferencesApi);
        Assert.Equal(year >= 2022, capabilities.ReferencedFileDescriptorsApi);
        Assert.Equal(year >= 2022, capabilities.ReferencedDocumentDescriptorsApi);
    }

    [Theory]
    [InlineData("Autodesk Vault Client 2027", true)]
    [InlineData("Autodesk Vault Professional 2026", true)]
    [InlineData("Autodesk Inventor 2027", false)]
    [InlineData("", false)]
    public void VaultProductMatchingIsExplicit(string displayName, bool expected)
    {
        Assert.Equal(expected, VaultClientInfo.IsVaultProduct(displayName));
    }

    [Theory]
    [InlineData("Vault Client 2027", true, "2027")]
    [InlineData("Vault Client", true, "")]
    [InlineData("Vault Server 2027", false, "2027")]
    [InlineData("Inventor 2027", false, "2027")]
    public void VaultClientDirectoryMatchingAndYearAreExplicit(string directoryName, bool expectedMatch, string expectedYear)
    {
        Assert.Equal(expectedMatch, VaultClientInfo.IsVaultClientDirectory(directoryName));
        Assert.Equal(expectedYear, VaultClientInfo.GetYearFromName(directoryName));
    }

    [Theory]
    [InlineData(528040, ".NET Framework 4.8")]
    [InlineData(533320, ".NET Framework 4.8.1 or later")]
    [InlineData(null, "Not exposed")]
    public void DotNetFrameworkReleaseIsDescribed(int? release, string expected)
    {
        Assert.Equal(expected, DotNetRuntimeInfo.DescribeFrameworkRelease(release));
    }

    [Fact]
    public void MemoryValuesAreConvertedToGiB()
    {
        var memory = new MemoryInfo
        {
            IsAvailable = true,
            TotalBytes = 16UL * 1024UL * 1024UL * 1024UL,
            AvailableBytes = 8UL * 1024UL * 1024UL * 1024UL,
            LoadPercent = 50
        };

        Assert.Equal(16d, memory.TotalGiB);
        Assert.Equal(8d, memory.AvailableGiB);
    }

    [Fact]
    public void SnapshotItemsExposeStatusSourceAndReason()
    {
        var snapshot = new SystemEnvironmentSnapshot
        {
            Source = "TEST",
            Confidence = EnvironmentSnapshotConfidence.High,
            InventorVersion = InventorVersionInfo.Parse("Autodesk Inventor 2027", 31, 0, "27.0")
        };

        var item = snapshot.Items.Single(candidate => candidate.Key == "inventor.version");
        Assert.Equal(EnvironmentSnapshotStatus.Pass, item.Status);
        Assert.Equal("COM/process", item.Source);
        Assert.False(string.IsNullOrWhiteSpace(item.Reason));

        var report = string.Join(System.Environment.NewLine, snapshot.GetReportLines());
        Assert.Contains("Schema version: 1", report, StringComparison.Ordinal);
        Assert.Contains("Source: TEST", report, StringComparison.Ordinal);
        Assert.Contains("Confidence: High", report, StringComparison.Ordinal);
        Assert.Contains("Item: inventor.version=", report, StringComparison.Ordinal);
    }

    [Fact]
    public void UnknownSnapshotProducesStableLogLine()
    {
        var snapshot = SystemEnvironmentSnapshot.Unknown();

        var line = snapshot.ToLogLine();

        Assert.StartsWith("SystemDetection:", line, StringComparison.Ordinal);
        Assert.Contains("Supported=False", line, StringComparison.Ordinal);
        Assert.Contains("MemoryAvailableGiB=UNKNOWN", line, StringComparison.Ordinal);
        Assert.Contains("Schema=1", line, StringComparison.Ordinal);
        Assert.Contains("Source=UNKNOWN", line, StringComparison.Ordinal);
        Assert.Contains("Confidence=Unknown", line, StringComparison.Ordinal);
        Assert.Equal(1, snapshot.SchemaVersion);
        Assert.Equal("UNKNOWN", snapshot.Source);
        Assert.Equal(EnvironmentSnapshotConfidence.Unknown, snapshot.Confidence);
        Assert.NotEmpty(snapshot.Items);
        Assert.Contains(snapshot.Items, item => item.Key == "vault.client" && item.Status == EnvironmentSnapshotStatus.NotRun);
        Assert.Contains(snapshot.Items, item => item.Key == "apprentice" && item.Status == EnvironmentSnapshotStatus.NotRun);
        var itemLines = snapshot.ToItemLogLines();
        Assert.NotEmpty(itemLines);
        Assert.All(itemLines, line => Assert.Contains("status=", line, StringComparison.Ordinal));
        Assert.Contains(itemLines, line => line.Contains("inventor.version=", StringComparison.Ordinal));
        var report = string.Join(System.Environment.NewLine, snapshot.GetReportLines());

        Assert.Contains("modelStateGenerateOnSaveApi=", report, StringComparison.Ordinal);
        Assert.Contains("allReferencedDocumentsApi=", report, StringComparison.Ordinal);
        Assert.Contains("referencedDocumentDescriptorsApi=", report, StringComparison.Ordinal);
        Assert.Contains("Apprentice=NOT_INSTALLED", line, StringComparison.Ordinal);
    }
}
