using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using InventorExport.Core.Telemetry;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class TelemetryServiceTests
{
    [Fact]
    public void DisabledLevelDoesNotCollectAnything()
    {
        var service = CreateService(TelemetryLevel.Disabled);

        service.RecordStartup();
        service.RecordExport(TelemetryFormat.Dxf, true, 3, TimeSpan.FromSeconds(2));
        service.RecordCrash();
        service.RecordFeatureUse(TelemetryFeature.ExportSelected);
        service.RecordOptionUse(TelemetryOption.AutoCollect);

        Assert.Equal(TelemetryLevel.Disabled, service.Level);
        Assert.Equal(0, service.EventCount);
        Assert.Equal(0, service.Snapshot().ExportCount);
        Assert.Equal(0, service.Snapshot().CrashCount);
        Assert.Equal(0, service.Snapshot().StartCount);
        Assert.Empty(service.Snapshot().FeatureCounts);
        Assert.Empty(service.Snapshot().OptionCounts);
    }

    [Fact]
    public void StartupIsCollectedAndCountsTowardEventTotal()
    {
        var service = CreateService(TelemetryLevel.EssentialAnonymous);

        service.RecordStartup();
        service.RecordStartup();

        Assert.Equal(2, service.EventCount);
        Assert.Equal(2, service.Snapshot().StartCount);
        Assert.True(service.Snapshot().IsStartupOnly);
    }

    [Fact]
    public void StartupOnlyBatchBypassesMinimumTransportSize()
    {
        var service = CreateService(TelemetryLevel.EssentialAnonymous);
        service.RecordStartup();

        Assert.True(service.TryCreateTransportBatch(out var batch));
        Assert.Equal(1, batch.EventCount);
        Assert.Equal(1, batch.StartCount);
        Assert.True(batch.IsStartupOnly);
    }

    [Fact]
    public void MixedSmallBatchDoesNotBypassMinimumTransportSize()
    {
        var service = CreateService(TelemetryLevel.EssentialAnonymous);
        service.RecordStartup();
        service.RecordFeatureUse(TelemetryFeature.ExportSelected);

        Assert.False(service.TryCreateTransportBatch(out _));
    }

    [Fact]
    public void DisabledServiceIgnoresStartup()
    {
        var service = CreateService(TelemetryLevel.Disabled);

        service.RecordStartup();

        Assert.Equal(0, service.EventCount);
        Assert.Equal(0, service.Snapshot().StartCount);
    }

    [Fact]
    public void ClearResetsStartupCount()
    {
        var service = CreateService(TelemetryLevel.EssentialAnonymous);
        service.RecordStartup();

        service.Clear();

        Assert.Equal(0, service.EventCount);
        Assert.Equal(0, service.Snapshot().StartCount);
    }

    [Fact]
    public async Task SuccessfulStartupOnlyTransportClearsStartupCount()
    {
        var transport = new FakeTransport(TelemetryTransportResult.Delivered);
        var service = CreateService(TelemetryLevel.EssentialAnonymous, transport);
        service.RecordStartup();

        var result = await service.FlushAsync();

        Assert.Equal(TelemetryTransportResult.Delivered, result);
        Assert.Equal(1, transport.Calls);
        Assert.Equal(0, service.EventCount);
        Assert.Equal(0, service.Snapshot().StartCount);
    }

    [Fact]
    public void EssentialLevelCollectsAggregateCountersWithoutErrorCategories()
    {
        var service = CreateService(TelemetryLevel.EssentialAnonymous);

        service.RecordExport(TelemetryFormat.Dxf, true, 3, TimeSpan.FromSeconds(2));
        service.RecordExport(TelemetryFormat.Step, false, 8, TimeSpan.FromSeconds(12), TelemetryErrorCategory.Export);
        service.RecordCrash();

        var batch = service.Snapshot();
        Assert.Equal(3, batch.EventCount);
        Assert.Equal(2, batch.ExportCount);
        Assert.Equal(1, batch.SuccessCount);
        Assert.Equal(1, batch.FailureCount);
        Assert.Equal(1, batch.CrashCount);
        Assert.Equal(11, batch.DocumentCountTotal);
        Assert.Equal(14_000, batch.DurationTotalMilliseconds);
        Assert.Equal(1, batch.FormatCounts[TelemetryFormat.Dxf]);
        Assert.Equal(1, batch.FormatCounts[TelemetryFormat.Step]);
        Assert.Empty(batch.ErrorCategoryCounts);
    }

    [Fact]
    public void FeatureAndOptionUsageAreCollectedAsAggregates()
    {
        var service = CreateService(TelemetryLevel.EssentialAnonymous);

        service.RecordFeatureUse(TelemetryFeature.ExportSelected);
        service.RecordFeatureUse(TelemetryFeature.ExportSelected);
        service.RecordFeatureUse(TelemetryFeature.GenerateSummary);
        service.RecordOptionUse(TelemetryOption.AutoCollect);
        service.RecordOptionUse(TelemetryOption.ExportFormat);

        var batch = service.Snapshot();
        Assert.Equal(5, batch.EventCount);
        Assert.Equal(3, batch.FeatureUseCount);
        Assert.Equal(2, batch.OptionUseCount);
        Assert.Equal(2, batch.FeatureCounts[TelemetryFeature.ExportSelected]);
        Assert.Equal(1, batch.FeatureCounts[TelemetryFeature.GenerateSummary]);
        Assert.Equal(1, batch.OptionCounts[TelemetryOption.AutoCollect]);
        Assert.Equal(1, batch.OptionCounts[TelemetryOption.ExportFormat]);
    }

    [Fact]
    public void UsageCountsTowardMinimumTransportBatch()
    {
        var service = CreateService(TelemetryLevel.EssentialAnonymous);
        for (var index = 0; index < TelemetryService.MinimumTransportEventCount - 1; index++)
            service.RecordFeatureUse(TelemetryFeature.OpenQueue);

        Assert.False(service.TryCreateTransportBatch(out _));

        service.RecordOptionUse(TelemetryOption.OutputLayout);

        Assert.True(service.TryCreateTransportBatch(out var batch));
        Assert.Equal(TelemetryService.MinimumTransportEventCount, batch.EventCount);
        Assert.Equal(0, batch.ExportCount);
        Assert.Equal(TelemetryService.MinimumTransportEventCount - 1, batch.FeatureUseCount);
        Assert.Equal(1, batch.OptionUseCount);
    }

    [Fact]
    public void UndefinedFeatureAndOptionAreNormalizedToUnknown()
    {
        var service = CreateService(TelemetryLevel.EssentialAnonymous);

        service.RecordFeatureUse((TelemetryFeature)999);
        service.RecordOptionUse((TelemetryOption)999);

        var batch = service.Snapshot();
        Assert.Equal(1, batch.FeatureCounts[TelemetryFeature.Unknown]);
        Assert.Equal(1, batch.OptionCounts[TelemetryOption.Unknown]);
    }

    [Fact]
    public void ChangingLevelClearsUsageCounters()
    {
        var service = CreateService(TelemetryLevel.EssentialAnonymous);
        service.RecordFeatureUse(TelemetryFeature.ExportSelected);
        service.RecordOptionUse(TelemetryOption.AutoCollect);

        service.SetLevel(TelemetryLevel.DetailedOptIn);

        Assert.Equal(0, service.EventCount);
        Assert.Empty(service.Snapshot().FeatureCounts);
        Assert.Empty(service.Snapshot().OptionCounts);
    }

    [Fact]
    public void DetailedOptInAddsOnlyBroadErrorCategoryCounters()
    {
        var service = CreateService(TelemetryLevel.DetailedOptIn);

        service.RecordExport(TelemetryFormat.Pdf, false, 1, TimeSpan.FromMilliseconds(250), TelemetryErrorCategory.Export);
        service.RecordExport(TelemetryFormat.Dxf, true, 1, TimeSpan.FromMilliseconds(100));
        service.RecordCrash(TelemetryErrorCategory.Other);

        var batch = service.Snapshot();
        Assert.Equal(1, batch.ErrorCategoryCounts[TelemetryErrorCategory.Export]);
        Assert.Equal(1, batch.ErrorCategoryCounts[TelemetryErrorCategory.Other]);
        Assert.DoesNotContain(TelemetryErrorCategory.None, batch.ErrorCategoryCounts.Keys);
    }

    [Fact]
    public void ChangingLevelClearsEarlierAggregates()
    {
        var service = CreateService(TelemetryLevel.EssentialAnonymous);
        service.RecordExport(TelemetryFormat.Dxf, true, 1, TimeSpan.FromSeconds(1));

        service.SetLevel(TelemetryLevel.DetailedOptIn);

        Assert.Equal(TelemetryLevel.DetailedOptIn, service.Level);
        Assert.Equal(0, service.EventCount);
    }

    [Fact]
    public void TransportBatchRequiresMinimumAggregateSize()
    {
        var service = CreateService(TelemetryLevel.EssentialAnonymous);
        for (var index = 0; index < TelemetryService.MinimumTransportEventCount - 1; index++)
            service.RecordExport(TelemetryFormat.Dxf, true, 1, TimeSpan.FromSeconds(1));

        Assert.False(service.TryCreateTransportBatch(out _));

        service.RecordExport(TelemetryFormat.Dxf, true, 1, TimeSpan.FromSeconds(1));

        Assert.True(service.TryCreateTransportBatch(out var batch));
        Assert.Equal(TelemetryService.MinimumTransportEventCount, batch.EventCount);
    }

    [Fact]
    public async Task SuccessfulTransportClearsDeliveredAggregates()
    {
        var transport = new FakeTransport(TelemetryTransportResult.Delivered);
        var service = CreateService(TelemetryLevel.EssentialAnonymous, transport);
        RecordMinimumBatch(service);

        var result = await service.FlushAsync();

        Assert.Equal(TelemetryTransportResult.Delivered, result);
        Assert.Equal(1, transport.Calls);
        Assert.Equal(0, service.EventCount);
    }

    [Fact]
    public async Task SuccessfulTransportClearsIdempotencyKey()
    {
        var transport = new FakeTransport(TelemetryTransportResult.Delivered);
        var service = CreateService(TelemetryLevel.EssentialAnonymous, transport);
        RecordMinimumBatch(service);

        await service.FlushAsync();

        Assert.NotNull(transport.Keys[0]);
        Assert.Null(service.Snapshot().IdempotencyKey);
    }

    [Fact]
    public async Task FailedTransportReusesIdempotencyKeyAcrossRetries()
    {
        var transport = new FakeTransport(TelemetryTransportResult.Failed);
        var service = CreateService(TelemetryLevel.EssentialAnonymous, transport);
        RecordMinimumBatch(service);

        await service.FlushAsync();
        await service.FlushAsync();

        Assert.Equal(2, transport.Keys.Count);
        Assert.NotNull(transport.Keys[0]);
        Assert.Equal(transport.Keys[0], transport.Keys[1]);
        Assert.NotNull(service.Snapshot().IdempotencyKey);
    }

    [Fact]
    public async Task RejectedTransportClearsIdempotencyKey()
    {
        var transport = new FakeTransport(TelemetryTransportResult.Rejected);
        var service = CreateService(TelemetryLevel.EssentialAnonymous, transport);
        RecordMinimumBatch(service);

        await service.FlushAsync();

        Assert.NotNull(transport.Keys[0]);
        Assert.Null(service.Snapshot().IdempotencyKey);
    }

    [Fact]
    public async Task SuccessfulTransportSubtractsDeliveredBatchWhenNewEventsArrive()
    {
        TelemetryService? service = null;
        var transport = new FakeTransport(TelemetryTransportResult.Delivered, () =>
        {
            service!.RecordExport(TelemetryFormat.Step, true, 1, TimeSpan.FromSeconds(1));
        });
        service = CreateService(TelemetryLevel.EssentialAnonymous, transport);
        RecordMinimumBatch(service);

        var result = await service.FlushAsync();

        Assert.Equal(TelemetryTransportResult.Delivered, result);
        Assert.Equal(1, service.EventCount);
        Assert.Equal(1, service.Snapshot().FormatCounts[TelemetryFormat.Step]);
        Assert.DoesNotContain(TelemetryFormat.Dxf, service.Snapshot().FormatCounts.Keys);
    }

    [Fact]
    public async Task RejectedTransportConsumesBatchWithoutRetainingIt()
    {
        var transport = new FakeTransport(TelemetryTransportResult.Rejected);
        var service = CreateService(TelemetryLevel.EssentialAnonymous, transport);
        RecordMinimumBatch(service);

        var result = await service.FlushAsync();

        Assert.Equal(TelemetryTransportResult.Rejected, result);
        Assert.Equal(0, service.EventCount);
    }

    [Fact]
    public async Task FailedTransportRetainsAggregates()
    {
        var transport = new FakeTransport(TelemetryTransportResult.Failed);
        var service = CreateService(TelemetryLevel.EssentialAnonymous, transport);
        RecordMinimumBatch(service);

        var result = await service.FlushAsync();

        Assert.Equal(TelemetryTransportResult.Failed, result);
        Assert.Equal(TelemetryService.MinimumTransportEventCount, service.EventCount);
    }

    [Fact]
    public void ChangedEventNotifiesCollectorsAfterCrashAndClear()
    {
        var service = CreateService(TelemetryLevel.EssentialAnonymous);
        var notifications = 0;
        service.Changed += (_, _) => notifications++;

        service.RecordCrash();
        service.Clear();

        Assert.Equal(2, notifications);
    }

    [Fact]
    public void DisabledServiceDoesNotRaiseChangedForIgnoredEvents()
    {
        var service = CreateService(TelemetryLevel.Disabled);
        var notifications = 0;
        service.Changed += (_, _) => notifications++;

        service.RecordCrash();
        service.RecordExport(TelemetryFormat.Dxf, true, 1, TimeSpan.FromSeconds(1));

        Assert.Equal(0, notifications);
    }

    [Fact]
    public void ChangedObserverFailureIsContained()
    {
        var service = CreateService(TelemetryLevel.EssentialAnonymous);
        service.Changed += (_, _) => throw new IOException("observer failure");

        service.RecordCrash();

        Assert.Equal(1, service.Snapshot().CrashCount);
    }

    [Fact]
    public void CrashCountsTowardMinimumTransportBatch()
    {
        var service = CreateService(TelemetryLevel.EssentialAnonymous);
        for (var index = 0; index < TelemetryService.MinimumTransportEventCount - 1; index++)
            service.RecordExport(TelemetryFormat.Dxf, true, 1, TimeSpan.FromSeconds(1));

        Assert.False(service.TryCreateTransportBatch(out _));

        service.RecordCrash();

        Assert.True(service.TryCreateTransportBatch(out var batch));
        Assert.Equal(TelemetryService.MinimumTransportEventCount, batch.EventCount);
        Assert.Equal(1, batch.CrashCount);
    }

    [Fact]
    public void RecordCrashNormalizesNoneAndUndefinedCategoriesToOther()
    {
        var service = CreateService(TelemetryLevel.DetailedOptIn);

        service.RecordCrash(TelemetryErrorCategory.None);
        service.RecordCrash((TelemetryErrorCategory)999);

        var batch = service.Snapshot();
        Assert.Equal(2, batch.CrashCount);
        Assert.Equal(2, batch.ErrorCategoryCounts[TelemetryErrorCategory.Other]);
        Assert.DoesNotContain(TelemetryErrorCategory.None, batch.ErrorCategoryCounts.Keys);
    }

    [Fact]
    public void UndefinedFormatIsNormalizedToUnknown()
    {
        var service = CreateService(TelemetryLevel.EssentialAnonymous);

        service.RecordExport((TelemetryFormat)999, true, 1, TimeSpan.FromSeconds(1));

        var batch = service.Snapshot();
        Assert.Equal(1, batch.FormatCounts[TelemetryFormat.Unknown]);
        Assert.Single(batch.FormatCounts);
    }

    [Fact]
    public void UndefinedTelemetryLevelIsRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateService((TelemetryLevel)999));
        var service = CreateService(TelemetryLevel.EssentialAnonymous);
        Assert.Throws<ArgumentOutOfRangeException>(() => service.SetLevel((TelemetryLevel)999));
    }

    [Fact]
    public async Task TransportExceptionIsContainedAndRetainsAggregates()
    {
        var transport = new ThrowingTransport();
        var service = CreateService(TelemetryLevel.EssentialAnonymous, transport);
        RecordMinimumBatch(service);

        var result = await service.FlushAsync();

        Assert.Equal(TelemetryTransportResult.Failed, result);
        Assert.Equal(1, transport.Calls);
        Assert.Equal(TelemetryService.MinimumTransportEventCount, service.EventCount);
    }

    [Fact]
    public async Task RequestedCancellationFromTransportIsPropagated()
    {
        var transport = new ThrowingTransport(new OperationCanceledException());
        var service = CreateService(TelemetryLevel.EssentialAnonymous, transport);
        RecordMinimumBatch(service);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => service.FlushAsync(cancellation.Token));
        Assert.Equal(TelemetryService.MinimumTransportEventCount, service.EventCount);
    }

    [Fact]
    public void PrivacyFilterSerializesOnlyAllowlistedAggregateFields()
    {
        var service = CreateService(TelemetryLevel.DetailedOptIn);
        RecordMinimumBatch(service);
        service.RecordCrash(TelemetryErrorCategory.Other);

        var json = TelemetryPrivacyFilter.Serialize(service.Snapshot());

        Assert.Contains("\"schemaVersion\"", json, StringComparison.Ordinal);
        Assert.Contains("\"starts\"", json, StringComparison.Ordinal);
        Assert.Contains("\"eventCount\"", json, StringComparison.Ordinal);
        Assert.Contains("\"formatCounts\"", json, StringComparison.Ordinal);
        Assert.Contains("\"errorCategoryCounts\"", json, StringComparison.Ordinal);
        Assert.Contains("\"usage\"", json, StringComparison.Ordinal);
        Assert.Contains("\"featureCounts\"", json, StringComparison.Ordinal);
        Assert.Contains("\"optionCounts\"", json, StringComparison.Ordinal);
        Assert.Contains("\"optionValueCounts\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"path\"", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("\"documentName\"", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("\"exception\"", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("\"timestamp\"", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("\"machineId\"", json, StringComparison.OrdinalIgnoreCase);
        Assert.False(TelemetryPrivacyFilter.ContainsForbiddenPropertyNames(json));
    }

    [Fact]
    public void VersionSanitizationRejectsPathLikeAndFreeFormValues()
    {
        var sanitized = TelemetryEnvironment.SanitizeVersion("C:\\Users\\alice\\secret.txt");

        Assert.DoesNotContain("\\", sanitized, StringComparison.Ordinal);
        Assert.DoesNotContain(":", sanitized, StringComparison.Ordinal);
        Assert.DoesNotContain("alice", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.True(sanitized.Length <= TelemetryEnvironment.MaximumVersionLength);
    }

    [Fact]
    public void VersionSanitizationUsesReceiverSafeCharacters()
    {
        var sanitized = TelemetryEnvironment.SanitizeVersion("0.8.16+secret");

        Assert.Equal("0.8.16_secret", sanitized);
        Assert.DoesNotContain("?", sanitized, StringComparison.Ordinal);
    }

    [Fact]
    public void WindowsCoarseningUsesPrivacySafeFamily()
    {
        var family = TelemetryEnvironment.CoarsenWindowsVersion(new Version(10, 0));

        Assert.Equal("Windows 10-11", family);
        Assert.Equal(family, TelemetryEnvironment.SanitizeVersion(family));
    }

    [Theory]
    [InlineData(0, "0")]
    [InlineData(1, "1")]
    [InlineData(2, "2-5")]
    [InlineData(5, "2-5")]
    [InlineData(6, "6-20")]
    [InlineData(20, "6-20")]
    [InlineData(21, "21-100")]
    [InlineData(100, "21-100")]
    [InlineData(101, "101+")]
    public void DocumentCountBucketsAreCoarse(int count, string expected)
    {
        Assert.Equal(expected, TelemetryService.GetDocumentCountBucket(count));
    }

    [Theory]
    [InlineData(0, "<1s")]
    [InlineData(0.999, "<1s")]
    [InlineData(1, "1-10s")]
    [InlineData(9.999, "1-10s")]
    [InlineData(10, "10-60s")]
    [InlineData(59.999, "10-60s")]
    [InlineData(60, "1-5m")]
    [InlineData(299.999, "1-5m")]
    [InlineData(300, ">5m")]
    public void DurationBucketsAreCoarse(double seconds, string expected)
    {
        Assert.Equal(expected, TelemetryService.GetDurationBucket(TimeSpan.FromSeconds(seconds)));
    }

    [Fact]
    public async Task NullTransportNeverClaimsDelivery()
    {
        var service = CreateService(TelemetryLevel.EssentialAnonymous, new NullTelemetryTransport());
        RecordMinimumBatch(service);

        var result = await service.FlushAsync(CancellationToken.None);

        Assert.Equal(TelemetryTransportResult.NotConfigured, result);
        Assert.False(service.IsTransportConfigured);
        Assert.Equal(TelemetryService.MinimumTransportEventCount, service.EventCount);
    }

    [Fact]
    public void AllowlistedOptionValuesAreCollectedAsAggregates()
    {
        var service = CreateService(TelemetryLevel.EssentialAnonymous);

        service.RecordOptionValue(TelemetryOption.ExportFormat, "DXF");
        service.RecordOptionValue(TelemetryOption.ExportFormat, "dxf");
        service.RecordOptionValue(TelemetryOption.WorkspaceLevel, "Advanced");
        service.RecordOptionValue(TelemetryOption.ZipCompression, "Standard (Optimal)");

        var batch = service.Snapshot();
        Assert.Equal(4, batch.EventCount);
        Assert.Equal(4, batch.OptionValueUseCount);
        Assert.Equal(2, batch.OptionValueCounts[new TelemetryOptionValue("ExportFormat", "DXF")]);
        Assert.Equal(1, batch.OptionValueCounts[new TelemetryOptionValue("WorkspaceLevel", "Advanced")]);
        Assert.Equal(1, batch.OptionValueCounts[new TelemetryOptionValue("ZipCompression", "Standard (Optimal)")]);
        Assert.Empty(batch.OptionCounts);
    }

    [Fact]
    public void FreeFormAndUnknownOptionValuesAreIgnored()
    {
        var service = CreateService(TelemetryLevel.EssentialAnonymous);

        service.RecordOptionValue(TelemetryOption.ExportFormat, "C:\\secret\\file.dxf");
        service.RecordOptionValue(TelemetryOption.SourceMode, "Custom source");
        service.RecordOptionValue(TelemetryOption.Unknown, "DXF");
        service.RecordOptionValue((TelemetryOption)999, "DXF");
        service.RecordOptionValue(TelemetryOption.ExportFormat, null);

        Assert.Equal(0, service.EventCount);
        Assert.Empty(service.Snapshot().OptionValueCounts);
    }

    [Fact]
    public void OptionValueCountsTowardMinimumTransportBatch()
    {
        var service = CreateService(TelemetryLevel.EssentialAnonymous);
        for (var index = 0; index < TelemetryService.MinimumTransportEventCount - 1; index++)
            service.RecordOptionValue(TelemetryOption.ExportFormat, "DXF");

        Assert.False(service.TryCreateTransportBatch(out _));

        service.RecordOptionValue(TelemetryOption.WorkspaceLevel, "Basic");

        Assert.True(service.TryCreateTransportBatch(out var batch));
        Assert.Equal(TelemetryService.MinimumTransportEventCount, batch.EventCount);
        Assert.Equal(TelemetryService.MinimumTransportEventCount, batch.OptionValueUseCount);
    }

    [Fact]
    public void OptionValueCatalogRejectsMalformedKeys()
    {
        Assert.False(TelemetryOptionValueCatalog.TryParseKey("ExportFormat", out _));
        Assert.False(TelemetryOptionValueCatalog.TryParseKey("ExportFormat=DXF=extra", out _));
        Assert.False(TelemetryOptionValueCatalog.TryParseKey("Unknown=DXF", out _));
        Assert.False(TelemetryOptionValueCatalog.TryParseKey("ExportFormat=DOCX", out _));
        Assert.True(TelemetryOptionValueCatalog.TryParseKey("ExportFormat=DXF", out var normalized));
        Assert.Equal("ExportFormat=DXF", normalized.Key);
    }

    [Fact]
    public async Task SuccessfulTransportSubtractsOptionValueBatchWhenNewEventsArrive()
    {
        TelemetryService? service = null;
        var transport = new FakeTransport(TelemetryTransportResult.Delivered, () =>
        {
            service!.RecordOptionValue(TelemetryOption.WorkspaceLevel, "Advanced");
        });
        service = CreateService(TelemetryLevel.EssentialAnonymous, transport);
        for (var index = 0; index < TelemetryService.MinimumTransportEventCount; index++)
            service.RecordOptionValue(TelemetryOption.ExportFormat, "DXF");

        var result = await service.FlushAsync();

        Assert.Equal(TelemetryTransportResult.Delivered, result);
        Assert.Equal(1, service.EventCount);
        Assert.Equal(1, service.Snapshot().OptionValueCounts[new TelemetryOptionValue("WorkspaceLevel", "Advanced")]);
        Assert.DoesNotContain(new TelemetryOptionValue("ExportFormat", "DXF"), service.Snapshot().OptionValueCounts.Keys);
    }

    private static TelemetryService CreateService(TelemetryLevel level, ITelemetryTransport? transport = null)
    {
        return new TelemetryService(
            new TelemetryEnvironment("0.8.10", "2027", "Windows 10-11"),
            level,
            transport);
    }

    private static void RecordMinimumBatch(TelemetryService service)
    {
        for (var index = 0; index < TelemetryService.MinimumTransportEventCount; index++)
            service.RecordExport(TelemetryFormat.Dxf, true, 1, TimeSpan.FromSeconds(1));
    }

    private sealed class ThrowingTransport : ITelemetryTransport
    {
        private readonly Exception? _exception;

        public ThrowingTransport(Exception? exception = null)
        {
            _exception = exception;
        }

        public int Calls { get; private set; }

        public Task<TelemetryTransportResult> SendAsync(TelemetryBatch batch, CancellationToken cancellationToken)
        {
            Calls++;
            cancellationToken.ThrowIfCancellationRequested();
            if (_exception is not null)
                throw _exception;
            throw new IOException("transport failure");
        }
    }

    private sealed class FakeTransport : ITelemetryTransport
    {
        private readonly TelemetryTransportResult _result;
        private readonly Action? _onSend;

        public FakeTransport(TelemetryTransportResult result, Action? onSend = null)
        {
            _result = result;
            _onSend = onSend;
        }

        public int Calls { get; private set; }
        public List<Guid?> Keys { get; } = new();

        public Task<TelemetryTransportResult> SendAsync(TelemetryBatch batch, CancellationToken cancellationToken)
        {
            Calls++;
            Keys.Add(batch.IdempotencyKey);
            cancellationToken.ThrowIfCancellationRequested();
            _onSend?.Invoke();
            return Task.FromResult(_result);
        }
    }
}
