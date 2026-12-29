using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using InventorExport.Core;
using Newtonsoft.Json;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class EntitlementServiceTests
{
    [Fact]
    public void FeatureCatalogContainsOnlyImplementedV1Capabilities()
    {
        var definitions = FeatureCatalog.All;

        Assert.NotEmpty(definitions);
        Assert.Equal(definitions.Count, definitions.Select(item => item.Id).Distinct(StringComparer.Ordinal).Count());
        Assert.All(definitions, definition =>
        {
            Assert.Equal(FeatureAvailability.Implemented, definition.Availability);
            Assert.Equal("EE-" + definition.Feature, definition.AcceptanceTestId);
        });
        var paidDefinition = Assert.Single(definitions, item => item.RequiredEdition == Edition.Paid);
        Assert.Equal(Feature.ProAutomation, paidDefinition.Feature);
    }
    [Fact]
    public void FreeEditionKeepsImplementedFreeFeaturesAvailable()
    {
        using var fixture = new LicenseFixture();

        foreach (var definition in FeatureCatalog.All.Where(item => item.Availability == FeatureAvailability.Implemented && item.RequiredEdition == Edition.Free))
            Assert.True(fixture.Service.IsAvailable(definition.Feature), definition.Feature.ToString());

        Assert.Equal(Edition.Free, fixture.Service.EffectiveEdition);
        Assert.False(fixture.Service.IsAvailable(Feature.ProAutomation));
    }

    [Fact]
    public void ValidProKeyEnablesOnlyProAutomation()
    {
        using var fixture = new LicenseFixture();
        var key = fixture.CreateKey(Edition.Paid, Feature.ProAutomation, Feature.WatchFolder);

        var result = fixture.Service.Activate(key);

        Assert.True(result.IsValid);
        Assert.Equal(Edition.Paid, fixture.Service.EffectiveEdition);
        Assert.True(fixture.Service.IsAvailable(Feature.ProAutomation));
        Assert.Equal("Available.", fixture.Service.GetUnavailableReason(Feature.ProAutomation));
        Assert.False(fixture.Service.IsAvailable(Feature.WatchFolder));
        Assert.False(fixture.Service.IsAvailable(Feature.AutomationProfiles));
        Assert.Contains("not available in Expert Export V1", fixture.Service.GetUnavailableReason(Feature.WatchFolder));
        Assert.Contains("Edition=Pro", fixture.Service.GetSupportSummary(), StringComparison.Ordinal);
        Assert.DoesNotContain(key, fixture.Service.GetSupportSummary(), StringComparison.Ordinal);
    }

    [Fact]
    public void FreeFeaturesRemainAvailableWithPaidLicense()
    {
        using var fixture = new LicenseFixture();
        fixture.Service.Activate(fixture.CreateKey(Edition.Paid, Feature.ProAutomation));

        Assert.True(fixture.Service.IsAvailable(Feature.DxfExport));
        Assert.True(fixture.Service.IsAvailable(Feature.Collect));
    }

    [Fact]
    public void ModifiedPayloadIsRejectedAndFallsBackToFree()
    {
        using var fixture = new LicenseFixture();
        var key = fixture.CreateKey(Edition.Paid, Feature.ProAutomation);
        var parts = key.Split('.');
        var payload = LicenseKeyParser.GetPayloadBytes(key);
        var changed = Encoding.UTF8.GetString(payload).Replace("ProAutomation", "WatchFolder", StringComparison.Ordinal);
        var modified = parts[0] + "." + LicenseKeyParser.EncodeBase64Url(Encoding.UTF8.GetBytes(changed)) + "." + parts[2];

        var result = fixture.Service.Activate(modified);

        Assert.False(result.IsValid);
        Assert.Equal(LicenseStatus.InvalidSignature, result.Status);
        Assert.Equal(Edition.Free, fixture.Service.EffectiveEdition);
    }

    [Fact]
    public void WrongSignatureIsRejectedWithoutCrash()
    {
        using var fixture = new LicenseFixture();
        var key = fixture.CreateKey(Edition.Paid, Feature.ProAutomation);
        var parts = key.Split('.');
        var signature = LicenseKeyParser.GetSignatureBytes(key);
        signature[0] ^= 0xFF;
        var modified = parts[0] + "." + parts[1] + "." + LicenseKeyParser.EncodeBase64Url(signature);

        var result = fixture.Service.Activate(modified);

        Assert.False(result.IsValid);
        Assert.Equal(LicenseStatus.InvalidSignature, result.Status);
    }

    [Fact]
    public void DifferentMachineIsRejected()
    {
        using var fixture = new LicenseFixture();
        var key = fixture.CreateKey(Edition.Paid, DateTimeOffset.UtcNow, null, new string('A', 64), Feature.ProAutomation);

        var result = fixture.Service.Activate(key);

        Assert.False(result.IsValid);
        Assert.Equal(LicenseStatus.MachineMismatch, result.Status);
    }

    [Fact]
    public void ClockRollbackBeyondGraceIsRejected()
    {
        using var fixture = new LicenseFixture();
        var now = new DateTimeOffset(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);
        var key = fixture.CreateKey(Edition.Paid, now, null, new string('B', 64), Feature.ProAutomation);
        Assert.True(fixture.Service.Activate(key).IsValid);

        fixture.SetNow(now.AddHours(-73));
        fixture.Service.Refresh();

        Assert.Equal(LicenseStatus.ClockRollback, fixture.Service.Status);
        Assert.Equal(Edition.Free, fixture.Service.EffectiveEdition);
    }

    [Fact]
    public void ExpiredUpdatesDoNotDisablePurchasedFeatures()
    {
        using var fixture = new LicenseFixture();
        var now = new DateTimeOffset(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);
        var key = fixture.CreateKey(Edition.Paid, now.AddDays(-10), now.AddDays(-1), new string('B', 64), Feature.ProAutomation);

        var result = fixture.Service.Activate(key);

        Assert.True(result.IsValid);
        Assert.True(result.UpdatesExpired);
        Assert.Equal(LicenseStatus.UpdatesExpired, fixture.Service.Status);
        Assert.True(fixture.Service.IsAvailable(Feature.ProAutomation));
    }

    [Fact]
    public void RemovingKeyReturnsToFreeWithoutDeletingOtherData()
    {
        using var fixture = new LicenseFixture();
        var marker = Path.Combine(fixture.Root, "user-data.txt");
        File.WriteAllText(marker, "keep");
        Assert.True(fixture.Service.Activate(fixture.CreateKey(Edition.Paid, Feature.ProAutomation)).IsValid);

        fixture.Service.Deactivate();

        Assert.Equal(Edition.Free, fixture.Service.EffectiveEdition);
        Assert.False(fixture.Service.IsAvailable(Feature.ProAutomation));
        Assert.Equal("keep", File.ReadAllText(marker));
        Assert.False(File.Exists(fixture.LicensePath));
    }

    [Fact]
    public void UnknownAndReservedFeaturesAreDeniedEvenWithProLicense()
    {
        using var fixture = new LicenseFixture();
        fixture.Service.Activate(fixture.CreateKey(Edition.Paid, Feature.WatchFolder));

        Assert.False(fixture.Service.IsAvailable((Feature)int.MaxValue));
        Assert.False(fixture.Service.IsAvailable(Feature.ProAutomation));
        Assert.False(fixture.Service.IsAvailable(Feature.WatchFolder));
        Assert.Contains("not available in Expert Export V1", fixture.Service.GetUnavailableReason(Feature.WatchFolder));
    }

    [Fact]
    public void MalformedKeyReturnsInvalidFormat()
    {
        using var fixture = new LicenseFixture();

        var result = fixture.Service.Activate("not-a-license");

        Assert.False(result.IsValid);
        Assert.Equal(LicenseStatus.InvalidFormat, result.Status);
    }

    [Fact]
    public void SecondIssuerKeyIsAcceptedWhileFirstRemainsValid()
    {
        using var signer = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        using var wrong = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        using var verifier = ECDsa.Create();
        verifier.ImportParameters(signer.ExportParameters(false));
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-DualKeyTests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var payload = new LicensePayload
            {
                SchemaVersion = 1,
                LicenseId = "LIC-DUAL-" + Guid.NewGuid().ToString("N"),
                Edition = "PAID",
                IssuedAtUtc = DateTimeOffset.UtcNow,
                UpdatesUntilUtc = DateTimeOffset.UtcNow.AddYears(1),
                Features = new[] { nameof(Feature.ProAutomation) }.ToList(),
                MachineHash = new string('B', 64),
                Nonce = Guid.NewGuid().ToString("N")
            };
            var bytes = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(payload, Formatting.None));
            var signature = signer.SignData(bytes, HashAlgorithmName.SHA256);
            var key = "EE1." + LicenseKeyParser.EncodeBase64Url(bytes) + "." + LicenseKeyParser.EncodeBase64Url(signature);
            var service = new EntitlementService(new EntitlementServiceOptions
            {
                LicenseFilePath = Path.Combine(root, "license.key"),
                StateFilePath = Path.Combine(root, "license-state.json"),
                MachineHash = new string('B', 64),
                VerificationKeys = new[] { wrong, verifier },
                EnablePersistence = true
            });

            var result = service.Activate(key);

            Assert.True(result.IsValid);
            Assert.Equal(Edition.Paid, service.EffectiveEdition);
            Assert.True(service.IsAvailable(Feature.ProAutomation));
        }
        finally
        {
            try { Directory.Delete(root, true); } catch { }
        }
    }
    [Fact]
    public void ActivationPersistsAndReloadsPaidState()
    {
        using var fixture = new LicenseFixture();
        var key = fixture.CreateKey(Edition.Paid, Feature.ProAutomation);
        Assert.True(fixture.Service.Activate(key).IsValid);

        var reloaded = fixture.CreateService(DateTimeOffset.UtcNow, new LicenseStore(fixture.LicensePath, fixture.StatePath));

        Assert.Equal(Edition.Paid, reloaded.EffectiveEdition);
        Assert.Equal(LicenseStatus.Valid, reloaded.Status);
        Assert.True(reloaded.IsAvailable(Feature.ProAutomation));
    }

    [Fact]
    public void FutureIssueDateBeyondGraceIsRejected()
    {
        using var fixture = new LicenseFixture();
        var now = new DateTimeOffset(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);
        var key = fixture.CreateKey(Edition.Paid, now.AddHours(73), null, new string('B', 64), Feature.ProAutomation);

        var result = fixture.Service.Activate(key);

        Assert.False(result.IsValid);
        Assert.Equal(LicenseStatus.ClockRollback, result.Status);
        Assert.Equal(Edition.Free, fixture.Service.EffectiveEdition);
    }

    [Fact]
    public void ClockRollbackWithinGraceRemainsValid()
    {
        using var fixture = new LicenseFixture();
        var now = new DateTimeOffset(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);
        var key = fixture.CreateKey(Edition.Paid, now, null, new string('B', 64), Feature.ProAutomation);
        Assert.True(fixture.Service.Activate(key).IsValid);

        fixture.SetNow(now.AddHours(-71));
        fixture.Service.Refresh();

        Assert.Equal(LicenseStatus.Valid, fixture.Service.Status);
        Assert.Equal(Edition.Paid, fixture.Service.EffectiveEdition);
    }

    [Fact]
    public void ChangedEventFiresOnActivationAndDeactivation()
    {
        using var fixture = new LicenseFixture();
        var changed = 0;
        fixture.Service.Changed += (_, _) => changed++;

        Assert.True(fixture.Service.Activate(fixture.CreateKey(Edition.Paid, Feature.ProAutomation)).IsValid);
        fixture.Service.Deactivate();

        Assert.Equal(2, changed);
    }

    [Fact]
    public void StorageFailureFallsBackToFree()
    {
        using var fixture = new LicenseFixture();
        var key = fixture.CreateKey(Edition.Paid, Feature.ProAutomation);
        Directory.CreateDirectory(fixture.LicensePath);

        var result = fixture.Service.Activate(key);

        Assert.False(result.IsValid);
        Assert.Equal(LicenseStatus.StorageError, result.Status);
        Assert.Equal(Edition.Free, fixture.Service.EffectiveEdition);
    }

    [Fact]
    public void UnknownFeatureReasonIsClear()
    {
        using var fixture = new LicenseFixture();

        Assert.Equal("Unknown feature.", fixture.Service.GetUnavailableReason((Feature)int.MaxValue));
    }

    [Fact]
    public void PaidFeatureWithoutLicenseReturnsClearReason()
    {
        using var fixture = new LicenseFixture();

        Assert.Equal("A valid Pro licence is required.", fixture.Service.GetUnavailableReason(Feature.ProAutomation));
    }
    private sealed class LicenseFixture : IDisposable
    {
        private readonly ECDsa _signingKey;
        private readonly ECDsa _verificationKey;
        private DateTimeOffset _now = new(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);

        public LicenseFixture()
        {
            Root = Path.Combine(Path.GetTempPath(), "ExpertExport-LicenseTests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Root);
            LicensePath = Path.Combine(Root, "license.key");
            StatePath = Path.Combine(Root, "license-state.json");
            _signingKey = ECDsa.Create(ECCurve.NamedCurves.nistP256);
            _verificationKey = ECDsa.Create();
            _verificationKey.ImportParameters(_signingKey.ExportParameters(false));
            Service = CreateService(_now, new LicenseStore(LicensePath, StatePath));
        }

        public string Root { get; }
        public string LicensePath { get; }
        public string StatePath { get; }
        public EntitlementService Service { get; }

        public string CreateKey(
            Edition edition,
            params Feature[] features)
            => CreateKey(edition, _now, null, new string('B', 64), features);

        public string CreateKey(
            Edition edition,
            DateTimeOffset issuedAt,
            DateTimeOffset? updatesUntil,
            string machineHash,
            params Feature[] features)
        {
            var payload = new LicensePayload
            {
                SchemaVersion = 1,
                LicenseId = "LIC-" + Guid.NewGuid().ToString("N"),
                Edition = edition.ToString().ToUpperInvariant(),
                IssuedAtUtc = issuedAt,
                UpdatesUntilUtc = updatesUntil,
                Features = features.Select(feature => feature.ToString()).ToList(),
                MachineHash = machineHash,
                Nonce = Guid.NewGuid().ToString("N")
            };
            var bytes = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(payload, Formatting.None));
            var signature = _signingKey.SignData(bytes, HashAlgorithmName.SHA256);
            return "EE1." + LicenseKeyParser.EncodeBase64Url(bytes) + "." + LicenseKeyParser.EncodeBase64Url(signature);
        }

        public EntitlementService CreateService(DateTimeOffset now, LicenseStore store) =>
            new(new EntitlementServiceOptions
            {
                LicenseFilePath = store.LicenseFilePath,
                StateFilePath = store.StateFilePath,
                MachineHash = new string('B', 64),
                UtcNow = () => _now,
                VerificationKey = _verificationKey,
                EnablePersistence = true
            });

        public void SetNow(DateTimeOffset now) => _now = now;

        public void Dispose()
        {
            _signingKey.Dispose();
            _verificationKey.Dispose();
            try { Directory.Delete(Root, true); } catch { }
        }
    }
}
