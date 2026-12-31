using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using InventorExport.Core.Telemetry;
using Newtonsoft.Json.Linq;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class TelemetryPersistenceTests
{
    [Fact]
    public async Task OfflineAggregateSurvivesRestartAndIsDelivered()
    {
        await WithTempStateAsync(async path =>
        {
            var first = new TelemetryService(
                Environment(),
                TelemetryLevel.EssentialAnonymous,
                new SequenceTransport(TelemetryTransportResult.Offline),
                new TelemetryStateStore(path));
            RecordMinimumBatch(first);

            var firstResult = await first.FlushAsync();

            Assert.Equal(TelemetryTransportResult.Offline, firstResult);
            Assert.Equal(TelemetryService.MinimumTransportEventCount, first.EventCount);
            Assert.True(File.Exists(path));
            var persistedJson = File.ReadAllText(path);
            Assert.False(TelemetryPrivacyFilter.ContainsForbiddenPropertyNames(persistedJson));
            Assert.DoesNotContain("timestamp", persistedJson, StringComparison.OrdinalIgnoreCase);

            var second = new TelemetryService(
                Environment(),
                TelemetryLevel.EssentialAnonymous,
                new SequenceTransport(TelemetryTransportResult.Delivered),
                new TelemetryStateStore(path));
            Assert.Equal(TelemetryService.MinimumTransportEventCount, second.EventCount);

            var secondResult = await second.FlushAsync();

            Assert.Equal(TelemetryTransportResult.Delivered, secondResult);
            Assert.Equal(0, second.EventCount);
            Assert.False(File.Exists(path));
        });
    }

    [Fact]
    public async Task StartupOnlyAggregateSurvivesRestartAndIsDelivered()
    {
        await WithTempStateAsync(async path =>
        {
            var first = new TelemetryService(
                Environment(),
                TelemetryLevel.EssentialAnonymous,
                new SequenceTransport(TelemetryTransportResult.Offline),
                new TelemetryStateStore(path));
            first.RecordStartup();

            var firstResult = await first.FlushAsync();

            Assert.Equal(TelemetryTransportResult.Offline, firstResult);
            Assert.Equal(1, first.EventCount);
            Assert.True(File.Exists(path));
            var persisted = new TelemetryStateStore(path).Load();
            Assert.NotNull(persisted);
            Assert.Equal(1, persisted!.StartCount);
            Assert.True(persisted.IsStartupOnly);

            var second = new TelemetryService(
                Environment(),
                TelemetryLevel.EssentialAnonymous,
                new SequenceTransport(TelemetryTransportResult.Delivered),
                new TelemetryStateStore(path));
            Assert.Equal(1, second.EventCount);
            Assert.Equal(1, second.Snapshot().StartCount);

            var secondResult = await second.FlushAsync();

            Assert.Equal(TelemetryTransportResult.Delivered, secondResult);
            Assert.Equal(0, second.EventCount);
            Assert.False(File.Exists(path));
        });
    }

    [Fact]
    public void ParserRejectsInconsistentStartupTotals()
    {
        var service = new TelemetryService(Environment(), TelemetryLevel.EssentialAnonymous);
        service.RecordStartup();
        var json = JObject.Parse(TelemetryPrivacyFilter.Serialize(service.Snapshot()));
        json["eventCount"] = 2;

        Assert.Throws<FormatException>(() => TelemetryPrivacyParser.Parse(json.ToString()));
    }

    [Fact]
    public void ParserLoadsLegacySchemaV2WithoutStartupCounters()
    {
        var service = new TelemetryService(Environment(), TelemetryLevel.EssentialAnonymous);
        RecordMinimumBatch(service);
        var json = JObject.Parse(TelemetryPrivacyFilter.Serialize(service.Snapshot()));
        json["schemaVersion"] = 2;
        json.Remove("starts");
        json["usage"]!["optionValueCounts"]!.Parent!.Remove();

        var parsed = TelemetryPrivacyParser.Parse(json.ToString());

        Assert.Equal(0, parsed.StartCount);
        Assert.Equal(TelemetryService.MinimumTransportEventCount, parsed.EventCount);
    }

    [Fact]
    public async Task OfflineFlushPersistsAndReusesIdempotencyKeyAfterRestart()
    {
        await WithTempStateAsync(async path =>
        {
            var first = new TelemetryService(
                Environment(),
                TelemetryLevel.EssentialAnonymous,
                new SequenceTransport(TelemetryTransportResult.Offline),
                new TelemetryStateStore(path));
            RecordMinimumBatch(first);

            var firstResult = await first.FlushAsync();

            Assert.Equal(TelemetryTransportResult.Offline, firstResult);
            var persisted = new TelemetryStateStore(path).Load();
            Assert.NotNull(persisted);
            Assert.NotNull(persisted!.IdempotencyKey);
            var persistedKey = persisted.IdempotencyKey;

            Guid? sentKey = null;
            var second = new TelemetryService(
                Environment(),
                TelemetryLevel.EssentialAnonymous,
                new CallbackTransport(() =>
                {
                    sentKey = new TelemetryStateStore(path).Load()!.IdempotencyKey;
                    return Task.FromResult(TelemetryTransportResult.Delivered);
                }),
                new TelemetryStateStore(path));

            var secondResult = await second.FlushAsync();

            Assert.Equal(TelemetryTransportResult.Delivered, secondResult);
            Assert.Equal(persistedKey, sentKey);
            Assert.False(File.Exists(path));
        });
    }

    [Fact]
    public async Task SuccessfulPartialSendPersistsANewIdempotencyKey()
    {
        await WithTempStateAsync(async path =>
        {
            Guid? firstKey = null;
            TelemetryService? service = null;
            var transport = new CallbackTransport(() =>
            {
                firstKey = new TelemetryStateStore(path).Load()!.IdempotencyKey;
                service!.RecordExport(TelemetryFormat.Dxf, true, 1, TimeSpan.FromSeconds(1));
                return Task.FromResult(TelemetryTransportResult.Delivered);
            });
            service = new TelemetryService(
                Environment(),
                TelemetryLevel.EssentialAnonymous,
                transport,
                new TelemetryStateStore(path));
            RecordMinimumBatch(service);

            var result = await service.FlushAsync();

            Assert.Equal(TelemetryTransportResult.Delivered, result);
            Assert.Equal(1, service.EventCount);
            var remaining = new TelemetryStateStore(path).Load();
            Assert.NotNull(remaining);
            Assert.NotNull(remaining!.IdempotencyKey);
            Assert.NotEqual(firstKey, remaining.IdempotencyKey);
        });
    }

    [Fact]
    public async Task IdempotencyKeyIsLocalOnlyAndNeverIncludedInNetworkJson()
    {
        await WithTempStateAsync(async path =>
        {
            var service = new TelemetryService(
                Environment(),
                TelemetryLevel.EssentialAnonymous,
                new SequenceTransport(TelemetryTransportResult.Offline),
                new TelemetryStateStore(path));
            RecordMinimumBatch(service);
            await service.FlushAsync();

            var localJson = File.ReadAllText(path);
            var batch = new TelemetryStateStore(path).Load()!;
            var networkJson = TelemetryPrivacyFilter.Serialize(batch);

            Assert.Contains("idempotencyKey", localJson, StringComparison.Ordinal);
            Assert.DoesNotContain("idempotencyKey", networkJson, StringComparison.OrdinalIgnoreCase);
        });
    }

    [Fact]
    public async Task PendingAggregateBelowMinimumSurvivesRestartAndAccumulates()
    {
        await WithTempStateAsync(async path =>
        {
            var first = new TelemetryService(
                Environment(),
                TelemetryLevel.EssentialAnonymous,
                new SequenceTransport(TelemetryTransportResult.Offline),
                new TelemetryStateStore(path));
            for (var index = 0; index < 4; index++)
                first.RecordExport(TelemetryFormat.Dxf, true, 1, TimeSpan.FromSeconds(1));
            Assert.True(File.Exists(path));

            var second = new TelemetryService(
                Environment(),
                TelemetryLevel.EssentialAnonymous,
                new SequenceTransport(TelemetryTransportResult.Delivered),
                new TelemetryStateStore(path));
            for (var index = 0; index < 6; index++)
                second.RecordExport(TelemetryFormat.Dxf, true, 1, TimeSpan.FromSeconds(1));

            Assert.Equal(TelemetryService.MinimumTransportEventCount, second.EventCount);
            var result = await second.FlushAsync();

            Assert.Equal(TelemetryTransportResult.Delivered, result);
            Assert.Equal(0, second.EventCount);
            Assert.False(File.Exists(path));
        });
    }

    [Fact]
    public void DisabledLevelClearsPersistedState()
    {
        WithTempState(path =>
        {
            var first = new TelemetryService(
                Environment(),
                TelemetryLevel.EssentialAnonymous,
                new SequenceTransport(TelemetryTransportResult.Offline),
                new TelemetryStateStore(path));
            RecordMinimumBatch(first);
            Assert.True(File.Exists(path));

            var disabled = new TelemetryService(
                Environment(),
                TelemetryLevel.Disabled,
                new SequenceTransport(TelemetryTransportResult.Offline),
                new TelemetryStateStore(path));

            Assert.Equal(0, disabled.EventCount);
            Assert.False(File.Exists(path));
        });
    }

    [Fact]
    public void CorruptStateIsIgnoredAndReplaced()
    {
        WithTempState(path =>
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, "{not-json");
            var store = new TelemetryStateStore(path);
            Assert.Null(store.Load());

            var service = new TelemetryService(
                Environment(),
                TelemetryLevel.EssentialAnonymous,
                new SequenceTransport(TelemetryTransportResult.Offline),
                store);
            service.RecordExport(TelemetryFormat.Dxf, true, 1, TimeSpan.FromSeconds(1));

            Assert.NotNull(store.Load());
            Assert.Equal(1, store.Load()!.EventCount);
        });
    }

    [Fact]
    public void ParserRejectsForbiddenFields()
    {
        var service = new TelemetryService(Environment(), TelemetryLevel.EssentialAnonymous);
        RecordMinimumBatch(service);
        var json = JObject.Parse(TelemetryPrivacyFilter.Serialize(service.Snapshot()));
        json["machineId"] = "secret";

        Assert.Throws<FormatException>(() => TelemetryPrivacyParser.Parse(json.ToString()));
    }

    [Fact]
    public async Task FeatureAndOptionUsageSurviveRestartAndPartialSend()
    {
        await WithTempStateAsync(async path =>
        {
            TelemetryService? service = null;
            var transport = new CallbackTransport(() =>
            {
                service!.RecordFeatureUse(TelemetryFeature.GenerateSummary);
                service.RecordOptionUse(TelemetryOption.OutputLayout);
                return Task.FromResult(TelemetryTransportResult.Delivered);
            });
            service = new TelemetryService(
                Environment(),
                TelemetryLevel.EssentialAnonymous,
                transport,
                new TelemetryStateStore(path));
            for (var index = 0; index < TelemetryService.MinimumTransportEventCount; index++)
                service.RecordFeatureUse(TelemetryFeature.ExportSelected);

            var result = await service.FlushAsync();

            Assert.Equal(TelemetryTransportResult.Delivered, result);
            Assert.Equal(2, service.EventCount);
            Assert.True(File.Exists(path));
            var restarted = new TelemetryService(
                Environment(),
                TelemetryLevel.EssentialAnonymous,
                new SequenceTransport(TelemetryTransportResult.Delivered),
                new TelemetryStateStore(path));
            Assert.Equal(2, restarted.EventCount);
            Assert.Equal(1, restarted.Snapshot().FeatureCounts[TelemetryFeature.GenerateSummary]);
            Assert.Equal(1, restarted.Snapshot().OptionCounts[TelemetryOption.OutputLayout]);
            Assert.DoesNotContain(TelemetryFeature.ExportSelected, restarted.Snapshot().FeatureCounts.Keys);
        });
    }

    [Fact]
    public async Task OptionValuesSurviveRestartAndPartialSend()
    {
        await WithTempStateAsync(async path =>
        {
            TelemetryService? service = null;
            var transport = new CallbackTransport(() =>
            {
                service!.RecordOptionValue(TelemetryOption.WorkspaceLevel, "Advanced");
                return Task.FromResult(TelemetryTransportResult.Delivered);
            });
            service = new TelemetryService(
                Environment(),
                TelemetryLevel.EssentialAnonymous,
                transport,
                new TelemetryStateStore(path));
            for (var index = 0; index < TelemetryService.MinimumTransportEventCount; index++)
                service.RecordOptionValue(TelemetryOption.ExportFormat, "DXF");

            var result = await service.FlushAsync();

            Assert.Equal(TelemetryTransportResult.Delivered, result);
            Assert.Equal(1, service.EventCount);
            Assert.True(File.Exists(path));
            var restarted = new TelemetryService(
                Environment(),
                TelemetryLevel.EssentialAnonymous,
                new SequenceTransport(TelemetryTransportResult.Delivered),
                new TelemetryStateStore(path));
            Assert.Equal(1, restarted.Snapshot().OptionValueCounts[new TelemetryOptionValue("WorkspaceLevel", "Advanced")]);
            Assert.DoesNotContain(new TelemetryOptionValue("ExportFormat", "DXF"), restarted.Snapshot().OptionValueCounts.Keys);
        });
    }

    [Fact]
    public void ParserRejectsUnknownOptionValueKeys()
    {
        var service = new TelemetryService(Environment(), TelemetryLevel.EssentialAnonymous);
        service.RecordOptionValue(TelemetryOption.ExportFormat, "DXF");
        var json = JObject.Parse(TelemetryPrivacyFilter.Serialize(service.Snapshot()));
        json["usage"]!["optionValueCounts"]!["ExportFormat=DOCX"] = 1;

        Assert.Throws<FormatException>(() => TelemetryPrivacyParser.Parse(json.ToString()));
    }

    [Fact]
    public void ParserLoadsLegacySchemaV3WithoutOptionValueCounters()
    {
        var service = new TelemetryService(Environment(), TelemetryLevel.EssentialAnonymous);
        RecordMinimumBatch(service);
        var json = JObject.Parse(TelemetryPrivacyFilter.Serialize(service.Snapshot()));
        json["schemaVersion"] = 3;
        json["usage"]!["optionValueCounts"]!.Parent!.Remove();

        var parsed = TelemetryPrivacyParser.Parse(json.ToString());

        Assert.Empty(parsed.OptionValueCounts);
        Assert.Equal(TelemetryService.MinimumTransportEventCount, parsed.EventCount);
    }

    [Fact]
    public void ParserRejectsMalformedIdempotencyKey()
    {
        var service = new TelemetryService(Environment(), TelemetryLevel.EssentialAnonymous);
        RecordMinimumBatch(service);
        var json = JObject.Parse(TelemetryPrivacyFilter.Serialize(service.Snapshot()));
        json["idempotencyKey"] = "not-a-guid";

        Assert.Throws<FormatException>(() => TelemetryPrivacyParser.Parse(json.ToString()));
    }

    [Fact]
    public void ParserRejectsUnknownUsageKeys()
    {
        var service = new TelemetryService(Environment(), TelemetryLevel.EssentialAnonymous);
        service.RecordFeatureUse(TelemetryFeature.ExportSelected);
        var json = JObject.Parse(TelemetryPrivacyFilter.Serialize(service.Snapshot()));
        json["usage"]!["featureCounts"]!["SecretClick"] = 1;

        Assert.Throws<FormatException>(() => TelemetryPrivacyParser.Parse(json.ToString()));
    }

    [Fact]
    public async Task SuccessfulPartialSendPersistsOnlyRemainingEvents()
    {
        await WithTempStateAsync(async path =>
        {
            TelemetryService? service = null;
            var transport = new CallbackTransport(() =>
            {
                service!.RecordExport(TelemetryFormat.Dxf, true, 1, TimeSpan.FromSeconds(1));
                return Task.FromResult(TelemetryTransportResult.Delivered);
            });
            service = new TelemetryService(
                Environment(),
                TelemetryLevel.EssentialAnonymous,
                transport,
                new TelemetryStateStore(path));
            RecordMinimumBatch(service);

            var result = await service.FlushAsync();

            Assert.Equal(TelemetryTransportResult.Delivered, result);
            Assert.Equal(1, service.EventCount);
            Assert.True(File.Exists(path));
            var restarted = new TelemetryService(
                Environment(),
                TelemetryLevel.EssentialAnonymous,
                new SequenceTransport(TelemetryTransportResult.Delivered),
                new TelemetryStateStore(path));
            Assert.Equal(1, restarted.EventCount);
        });
    }

    private static TelemetryEnvironment Environment()
        => new("0.8.16", "2027", "Windows 10-11");

    private static void RecordMinimumBatch(TelemetryService service)
    {
        for (var index = 0; index < TelemetryService.MinimumTransportEventCount; index++)
            service.RecordExport(TelemetryFormat.Dxf, true, 1, TimeSpan.FromSeconds(1));
    }

    private static void WithTempState(Action<string> action)
    {
        var directory = Path.Combine(Path.GetTempPath(), "ExpertExport-Telemetry-" + Guid.NewGuid().ToString("N"));
        var path = Path.Combine(directory, "aggregate-state.json");
        try { action(path); }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    private static async Task WithTempStateAsync(Func<string, Task> action)
    {
        var directory = Path.Combine(Path.GetTempPath(), "ExpertExport-Telemetry-" + Guid.NewGuid().ToString("N"));
        var path = Path.Combine(directory, "aggregate-state.json");
        try { await action(path); }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    private sealed class SequenceTransport : ITelemetryTransport
    {
        private readonly TelemetryTransportResult _result;

        public SequenceTransport(TelemetryTransportResult result)
        {
            _result = result;
        }

        public Task<TelemetryTransportResult> SendAsync(TelemetryBatch batch, CancellationToken cancellationToken)
            => Task.FromResult(_result);
    }

    private sealed class CallbackTransport : ITelemetryTransport
    {
        private readonly Func<Task<TelemetryTransportResult>> _send;

        public CallbackTransport(Func<Task<TelemetryTransportResult>> send)
        {
            _send = send;
        }

        public Task<TelemetryTransportResult> SendAsync(TelemetryBatch batch, CancellationToken cancellationToken)
            => _send();
    }
}
