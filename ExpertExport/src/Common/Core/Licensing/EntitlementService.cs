using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace InventorExport.Core;

/// <summary>
/// Deterministic offline entitlement evaluation. Any licence failure falls back to FREE.
/// Pro checks are intentionally re-evaluated from the validated local licence state.
/// </summary>
public sealed class EntitlementService
{
    private static readonly TimeSpan ClockGracePeriod = TimeSpan.FromHours(72);
    private readonly LicenseStore _store;
    private readonly Func<DateTimeOffset> _clock;
    private readonly ECDsa[] _verificationKeys;
    private readonly string _machineHash;
    private readonly bool _enablePersistence;
    private LicensePayload? _license;
    private HashSet<string> _licensedFeatures = new(StringComparer.Ordinal);
    private LicenseStatus _status = LicenseStatus.Free;
    private string _statusMessage = "Free edition. Implemented free features are available.";

    public EntitlementService()
        : this(CreateDefaultOptions())
    {
    }

    public EntitlementService(EntitlementServiceOptions options)
    {
        if (options is null) throw new ArgumentNullException(nameof(options));
        var root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ExpertExport");
        _store = new LicenseStore(
            string.IsNullOrWhiteSpace(options.LicenseFilePath) ? Path.Combine(root, "license.key") : options.LicenseFilePath,
            string.IsNullOrWhiteSpace(options.StateFilePath) ? Path.Combine(root, ApplicationPaths.LicenseStateFileName) : options.StateFilePath);
        _clock = options.UtcNow ?? (() => DateTimeOffset.UtcNow);
        _machineHash = string.IsNullOrWhiteSpace(options.MachineHash) ? MachineIdentity.GetMachineHash() : options.MachineHash;
        _enablePersistence = options.EnablePersistence;
        if (options.VerificationKeys is { Count: > 0 })
        {
            _verificationKeys = options.VerificationKeys.ToArray();
        }
        else if (options.VerificationKey is not null)
        {
            _verificationKeys = new[] { options.VerificationKey };
        }
        else
        {
            _verificationKeys = LicensePublicKey.CreateAll().ToArray();
        }
        Refresh();
    }

    public event EventHandler? Changed;

    public Edition EffectiveEdition => _license is null || string.Equals(_license.Edition, "FREE", StringComparison.OrdinalIgnoreCase)
        ? Edition.Free
        : Edition.Paid;
    public LicenseStatus Status => _status;
    public string StatusMessage => _statusMessage;
    public string? LicenseId => _license?.LicenseId;
    public DateTimeOffset? UpdatesUntilUtc => _license?.UpdatesUntilUtc;
    public IReadOnlyCollection<string> LicensedFeatures => _licensedFeatures.ToArray();

    public void Refresh()
    {
        try
        {
            var key = _enablePersistence ? _store.LoadKey() : null;
            if (key is null || string.IsNullOrWhiteSpace(key))
            {
                ApplyFree(LicenseStatus.Free, "Free edition. Implemented free features are available.");
                return;
            }

            var result = Validate(key, persistClock: true);
            if (!result.IsValid || result.Payload is null)
            {
                ApplyFree(result.Status, result.Message);
                return;
            }

            _license = result.Payload;
            _licensedFeatures = new HashSet<string>(result.Payload.Features, StringComparer.Ordinal);
            _status = result.UpdatesExpired ? LicenseStatus.UpdatesExpired : LicenseStatus.Valid;
            _statusMessage = result.UpdatesExpired
                ? "Pro licence is valid. Included features remain active; updates are no longer included."
                : "Pro licence is valid.";
            Changed?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or CryptographicException)
        {
            ApplyFree(LicenseStatus.StorageError, "Licence storage is unavailable. Free features remain active.");
        }
    }

    public LicenseValidationResult Activate(string key)
    {
        var result = Validate(key, persistClock: false);
        if (!result.IsValid || result.Payload is null) return result;

        try
        {
            if (_enablePersistence) _store.SaveKey(key.Trim());
            var clockResult = Validate(key, persistClock: true);
            if (!clockResult.IsValid || clockResult.Payload is null) return clockResult;

            _license = clockResult.Payload;
            _licensedFeatures = new HashSet<string>(clockResult.Payload.Features, StringComparer.Ordinal);
            _status = clockResult.UpdatesExpired ? LicenseStatus.UpdatesExpired : LicenseStatus.Valid;
            _statusMessage = clockResult.UpdatesExpired
                ? "Pro licence is valid. Included features remain active; updates are no longer included."
                : "Pro licence is valid.";
            Changed?.Invoke(this, EventArgs.Empty);
            return clockResult;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or CryptographicException)
        {
            return LicenseValidationResult.Fail(LicenseStatus.StorageError, "Licence could not be saved. Free features remain active.");
        }
    }

    public void Deactivate()
    {
        try
        {
            if (_enablePersistence) _store.ClearKey();
            ApplyFree(LicenseStatus.Free, "Licence removed. Free features remain active.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _status = LicenseStatus.StorageError;
            _statusMessage = "Licence could not be removed. Free features remain active.";
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    public bool IsAvailable(Feature feature)
    {
        var definition = FeatureCatalog.Find(feature);
        if (definition is null || definition.Availability != FeatureAvailability.Implemented)
            return false;
        if (definition.RequiredEdition == Edition.Free)
            return true;
        return EffectiveEdition == Edition.Paid && _licensedFeatures.Contains(feature.ToString());
    }

    public string GetUnavailableReason(Feature feature)
    {
        var definition = FeatureCatalog.Find(feature);
        if (definition is null)
            return Enum.IsDefined(typeof(Feature), feature)
                ? "Feature is not available in Expert Export V1."
                : "Unknown feature.";
        if (definition.Availability != FeatureAvailability.Implemented)
            return "Feature is planned and not implemented.";
        if (IsAvailable(feature))
            return "Available.";
        if (definition.RequiredEdition == Edition.Free)
            return "Available.";
        if (EffectiveEdition != Edition.Paid)
            return "A valid Pro licence is required.";
        return "This feature is not included in the current licence.";
    }

    public string GetSupportSummary()
    {
        return "Edition=" + (EffectiveEdition == Edition.Paid ? "Pro" : "Free") +
               "; Status=" + Status +
               "; LicenseId=" + (string.IsNullOrWhiteSpace(LicenseId) ? "NONE" : LicenseId) +
               "; UpdatesUntil=" + (UpdatesUntilUtc?.ToString("O") ?? "NONE");
    }

    private LicenseValidationResult Validate(string? key, bool persistClock)
    {
        var parsed = LicenseKeyParser.Parse(key);
        if (!parsed.IsValid || parsed.Payload is null) return parsed;
        var payload = parsed.Payload;

        byte[] payloadBytes;
        byte[] signature;
        try
        {
            payloadBytes = LicenseKeyParser.GetPayloadBytes(key!);
            signature = LicenseKeyParser.GetSignatureBytes(key!);
        }
        catch (FormatException)
        {
            return LicenseValidationResult.Fail(LicenseStatus.InvalidFormat, "Licence key encoding is invalid.");
        }

        bool signatureValid;
        try
        {
            signatureValid = _verificationKeys.Any(key =>
            {
                try
                {
                    return key.VerifyData(payloadBytes, signature, HashAlgorithmName.SHA256);
                }
                catch (CryptographicException)
                {
                    return false;
                }
            });
        }
        catch (CryptographicException)
        {
            signatureValid = false;
        }
        if (!signatureValid)
            return LicenseValidationResult.Fail(LicenseStatus.InvalidSignature, "Licence signature is invalid.");

        // SEC-02: an unavailable machine identity must never validate a licence.
        if (string.IsNullOrWhiteSpace(_machineHash) ||
            !string.Equals(payload.MachineHash, _machineHash, StringComparison.OrdinalIgnoreCase))
            return LicenseValidationResult.Fail(LicenseStatus.MachineMismatch, "Licence is issued for a different machine.");

        var now = _clock();
        if (payload.IssuedAtUtc > now + ClockGracePeriod)
            return LicenseValidationResult.Fail(LicenseStatus.ClockRollback, "Licence issue date is ahead of the system clock.");

        DateTimeOffset? lastSeen = null;
        if (_enablePersistence)
        {
            try
            {
                lastSeen = _store.LoadLastSeenUtc();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or Newtonsoft.Json.JsonException)
            {
                return LicenseValidationResult.Fail(LicenseStatus.StorageError, "Licence clock state is unavailable. Free features remain active.");
            }
        }

        if (lastSeen.HasValue && now < lastSeen.Value)
        {
            if (lastSeen.Value - now > ClockGracePeriod)
                return LicenseValidationResult.Fail(LicenseStatus.ClockRollback, "System clock moved backwards beyond the allowed grace period.");
        }
        else if (persistClock && _enablePersistence && (!lastSeen.HasValue || now > lastSeen.Value))
        {
            _store.SaveLastSeenUtc(now);
        }

        var updatesExpired = payload.UpdatesUntilUtc.HasValue && payload.UpdatesUntilUtc.Value < now;
        return new LicenseValidationResult
        {
            IsValid = true,
            Status = updatesExpired ? LicenseStatus.UpdatesExpired : LicenseStatus.Valid,
            Message = updatesExpired ? "Licence is valid; updates are expired." : "Licence is valid.",
            Payload = payload,
            UpdatesExpired = updatesExpired
        };
    }

    private void ApplyFree(LicenseStatus status, string message)
    {
        _license = null;
        _licensedFeatures = new HashSet<string>(StringComparer.Ordinal);
        _status = status;
        _statusMessage = message;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private static EntitlementServiceOptions CreateDefaultOptions() => new()
    {
        LicenseFilePath = Environment.GetEnvironmentVariable("EXPERTEXPORT_LICENSE_PATH") ?? string.Empty,
        StateFilePath = Environment.GetEnvironmentVariable("EXPERTEXPORT_LICENSE_STATE_PATH") ?? string.Empty
    };
}
