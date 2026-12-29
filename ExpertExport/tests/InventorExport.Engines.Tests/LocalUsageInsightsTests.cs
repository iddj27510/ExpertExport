using System;
using System.IO;
using System.Linq;
using InventorExport.Core;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class LocalUsageInsightsTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport-Local-Insights", Guid.NewGuid().ToString("N"));
    private readonly MutableClock _clock = new MutableClock();

    [Fact]
    public void SuggestionAppearsAfterMinimumSamples()
    {
        var service = CreateService(minimumSamples: 3);
        service.Record(Event("DXF", "out", "{doc:Name}", success: 1));
        service.Record(Event("DXF", "out", "{doc:Name}", success: 1));
        Assert.False(service.GetSuggestion(Context("DXF", "out", "{doc:Name}")).HasSuggestion);
        service.Record(Event("DXF", "out", "{doc:Name}", success: 1));
        var suggestion = service.GetSuggestion(Context("DXF", "out", "{doc:Name}"));
        Assert.True(suggestion.HasSuggestion);
        Assert.True(suggestion.IsCurrentPattern);
        Assert.Equal("SMART", suggestion.SourceMode);
        Assert.Equal(3L, suggestion.SampleCount);
    }

    [Fact]
    public void SuggestionRanksSuccessfulPatternAboveFailureHeavyPattern()
    {
        var service = CreateService(minimumSamples: 2);
        service.Record(Event("DXF", "good", "{doc:Name}", success: 1));
        service.Record(Event("DXF", "good", "{doc:Name}", success: 1));
        service.Record(Event("DXF", "bad", "{doc:Name}", success: 0, failure: 1));
        service.Record(Event("DXF", "bad", "{doc:Name}", success: 0, failure: 1));
        var suggestion = service.GetSuggestion(Context("DXF", "other", "{doc:Name}"));
        Assert.Equal(Path.GetFullPath("good"), suggestion.OutputFolder);
        Assert.Equal(2L, suggestion.SuccessCount);
        Assert.Equal(0L, suggestion.FailureCount);
    }


    [Fact]
    public void SuggestionIncludesLearnedSourceMode()
    {
        var service = CreateService(minimumSamples: 2);
        service.Record(Event("DXF", "out", "{doc:Name}", success: 1, sourceMode: "Folder Scan"));
        service.Record(Event("DXF", "out", "{doc:Name}", success: 1, sourceMode: "Folder Scan"));

        var suggestion = service.GetSuggestion(Context("DXF", "other", "{doc:Name}", sourceMode: "Smart"));

        Assert.True(suggestion.HasSuggestion);
        Assert.Equal("FOLDER SCAN", suggestion.SourceMode);
        Assert.False(suggestion.IsCurrentPattern);
    }

    [Fact]
    public void SourceModeParticipatesInPatternRanking()
    {
        var service = CreateService(minimumSamples: 2);
        service.Record(Event("DXF", "out", "{doc:Name}", success: 1, sourceMode: "Active Document"));
        service.Record(Event("DXF", "out", "{doc:Name}", success: 1, sourceMode: "Active Document"));
        service.Record(Event("DXF", "out", "{doc:Name}", success: 0, failure: 1, sourceMode: "Folder Scan"));
        service.Record(Event("DXF", "out", "{doc:Name}", success: 0, failure: 1, sourceMode: "Folder Scan"));

        var suggestion = service.GetSuggestion(Context("DXF", "out", "{doc:Name}", sourceMode: "Smart"));

        Assert.Equal("ACTIVE DOCUMENT", suggestion.SourceMode);
        Assert.Equal(2L, suggestion.SuccessCount);
        Assert.Equal(0L, suggestion.FailureCount);
    }

    [Fact]
    public void RiskWarningUsesCurrentOutputFolderFailureRate()
    {
        var service = CreateService(minimumSamples: 3);
        service.Record(Event("DXF", "risky", "{doc:Name}", success: 1));
        service.Record(Event("DXF", "risky", "{doc:Name}", success: 0, failure: 1));
        service.Record(Event("DXF", "risky", "{doc:Name}", success: 0, failure: 1));
        var suggestion = service.GetSuggestion(Context("DXF", "risky", "{doc:Name}"));
        Assert.Contains("Risk:", suggestion.RiskWarning, StringComparison.Ordinal);
        Assert.Contains("2 of 3", suggestion.RiskWarning, StringComparison.Ordinal);
    }

    [Fact]
    public void StoredJsonContainsOnlyReviewedAggregateFields()
    {
        var service = CreateService();
        service.Record(Event("DXF", "out", "{doc:Name}", success: 1));
        var json = File.ReadAllText(Path.Combine(_root, "insights.json"));
        Assert.Contains("OutputFolder", json, StringComparison.Ordinal);
        Assert.Contains("SuccessCount", json, StringComparison.Ordinal);
        Assert.DoesNotContain("SourcePath", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("DocumentName", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Geometry", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void PdfFormatIsNotCollapsedToDxf()
    {
        var service = CreateService();
        service.Record(Event("PDF", "out", "{doc:Name}", success: 1));

        var json = File.ReadAllText(Path.Combine(_root, "insights.json"));

        Assert.Contains("PDF", json, StringComparison.Ordinal);
    }

    [Fact]
    public void CorruptFileIsBackedUpAndServiceRecovers()
    {
        Directory.CreateDirectory(_root);
        var path = Path.Combine(_root, "insights.json");
        File.WriteAllText(path, "{not-json");
        var service = CreateService();
        Assert.NotNull(service.LastWarning);
        Assert.Contains(Directory.GetFiles(_root, "insights.json.corrupt.*.bak"), x => true);
        service.Record(Event("DXF", "out", "{doc:Name}", success: 1));
        Assert.True(File.Exists(path));
    }

    [Fact]
    public void ClearDeletesLocalDataFile()
    {
        var service = CreateService();
        service.Record(Event("DXF", "out", "{doc:Name}", success: 1));
        var path = Path.Combine(_root, "insights.json");
        Assert.True(File.Exists(path));
        service.Clear();
        Assert.False(File.Exists(path));
    }

    [Fact]
    public void ExpiredRecordsAreIgnored()
    {
        var service = CreateService(minimumSamples: 1, retentionDays: 30);
        service.Record(Event("DXF", "out", "{doc:Name}", success: 1));
        _clock.UtcNow = _clock.UtcNow.AddDays(31);
        Assert.False(service.GetSuggestion(Context("DXF", "out", "{doc:Name}")).HasSuggestion);
    }

    [Fact]
    public void InvalidOutputFolderIsNotRecorded()
    {
        var service = CreateService();
        service.Record(Event("DXF", "bad\0path", "{doc:Name}", success: 1));
        Assert.False(File.Exists(Path.Combine(_root, "insights.json")));
    }

    private LocalUsageInsightsService CreateService(int minimumSamples = 3, int retentionDays = 90)
    {
        Directory.CreateDirectory(_root);
        return new LocalUsageInsightsService(new LocalUsageInsightsOptions
        {
            FilePath = Path.Combine(_root, "insights.json"),
            MinimumSuggestionSamples = minimumSamples,
            RetentionDays = retentionDays,
            MinimumFailureRate = 0.40,
            Clock = () => _clock.UtcNow
        });
    }

    private static LocalUsageEvent Event(string format, string folder, string template, int success, int failure = 0, string sourceMode = "SMART")
        => new LocalUsageEvent
        {
            Format = format,
            OutputFolder = folder,
            FileNameTemplate = template,
            SourceMode = sourceMode,
            SuccessCount = success,
            FailureCount = failure
        };

    private static LocalUsageContext Context(string format, string folder, string template, string sourceMode = "SMART")
        => new LocalUsageContext
        {
            Format = format,
            OutputFolder = folder,
            FileNameTemplate = template,
            SourceMode = sourceMode
        };

    public void Dispose()
    {
        try { if (Directory.Exists(_root)) Directory.Delete(_root, true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    private sealed class MutableClock
    {
        public DateTimeOffset UtcNow { get; set; } = new DateTimeOffset(2026, 12, 16, 12, 0, 0, TimeSpan.Zero);
    }
}