using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace InventorExport.Core.Telemetry;

/// <summary>
/// Strict parser for the fixed anonymous aggregate schema. It is used only for the local durable
/// telemetry state and rejects unknown or identifying fields before they can enter memory.
/// </summary>
public static class TelemetryPrivacyParser
{
    private static readonly HashSet<string> RootRequired = new(StringComparer.Ordinal)
    {
        "schemaVersion", "level", "eventCount", "environment", "exports", "crashes"
    };
    private static readonly HashSet<string> RootRequiredV3 = new(
        RootRequired.Concat(new[] { "starts" }), StringComparer.Ordinal);
    private static readonly HashSet<string> RootOptional = new(StringComparer.Ordinal)
    {
        "errorCategoryCounts", "usage", "idempotencyKey"
    };
    private static readonly HashSet<string> EnvironmentRequired = new(StringComparer.Ordinal)
    {
        "appVersion", "inventorVersion", "osVersion"
    };
    private static readonly HashSet<string> ExportsRequired = new(StringComparer.Ordinal)
    {
        "count",
        "successCount",
        "failureCount",
        "cancelledCount",
        "documentCountTotal",
        "durationTotalMilliseconds",
        "formatCounts",
        "documentCountBuckets",
        "durationBuckets"
    };
    private static readonly HashSet<string> CrashesRequired = new(StringComparer.Ordinal) { "count" };
    private static readonly HashSet<string> StartsRequired = new(StringComparer.Ordinal) { "count" };
    private static readonly HashSet<string> UsageRequired = new(StringComparer.Ordinal)
    {
        "featureCounts", "optionCounts"
    };
    private static readonly HashSet<string> UsageRequiredV4 = new(StringComparer.Ordinal)
    {
        "featureCounts", "optionCounts", "optionValueCounts"
    };
    private static readonly HashSet<string> FormatKeys = new(StringComparer.Ordinal)
    {
        nameof(TelemetryFormat.Unknown), nameof(TelemetryFormat.Dxf), nameof(TelemetryFormat.Step),
        nameof(TelemetryFormat.Pdf), nameof(TelemetryFormat.Stl)
    };
    private static readonly HashSet<string> DocumentBucketKeys = new(StringComparer.Ordinal)
    {
        "0", "1", "2-5", "6-20", "21-100", "101+"
    };
    private static readonly HashSet<string> DurationBucketKeys = new(StringComparer.Ordinal)
    {
        "<1s", "1-10s", "10-60s", "1-5m", ">5m"
    };
    private static readonly HashSet<string> ErrorCategoryKeys = new(StringComparer.Ordinal)
    {
        nameof(TelemetryErrorCategory.Export), nameof(TelemetryErrorCategory.Verification),
        nameof(TelemetryErrorCategory.Cancelled), nameof(TelemetryErrorCategory.Other)
    };
    private static readonly HashSet<string> FeatureKeys = new(
        Enum.GetNames(typeof(TelemetryFeature)), StringComparer.Ordinal);
    private static readonly HashSet<string> OptionKeys = new(
        Enum.GetNames(typeof(TelemetryOption)), StringComparer.Ordinal);

    public static TelemetryBatch Parse(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            throw new FormatException("Telemetry state is empty.");

        var root = JObject.Parse(json, new JsonLoadSettings
        {
            DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error
        });
        var schemaVersion = ReadInteger(root, "schemaVersion");
        if (schemaVersion is not (1 or 2 or 3 or 4))
            throw new FormatException("Unsupported telemetry schema version.");
        EnsureProperties(root, schemaVersion is 3 or 4 ? RootRequiredV3 : RootRequired, RootOptional);
        if (schemaVersion == 1 && root["usage"] is not null)
            throw new FormatException("Schema version 1 must not contain usage counters.");
        if (schemaVersion is 2 or 3 or 4 && root["usage"] is null)
            throw new FormatException($"Schema version {schemaVersion} is missing usage counters.");

        var level = ReadLevel(root);
        var eventCount = ReadInteger(root, "eventCount");
        var environmentObject = ReadObject(root["environment"], "environment");
        EnsureProperties(environmentObject, EnvironmentRequired);
        var environment = new TelemetryEnvironment(
            ReadVersion(environmentObject, "appVersion"),
            ReadVersion(environmentObject, "inventorVersion"),
            ReadVersion(environmentObject, "osVersion"));

        var exports = ReadObject(root["exports"], "exports");
        EnsureProperties(exports, ExportsRequired);
        var exportCount = ReadInteger(exports, "count");
        var successCount = ReadInteger(exports, "successCount");
        var failureCount = ReadInteger(exports, "failureCount");
        var cancelledCount = ReadInteger(exports, "cancelledCount");
        var documentCountTotal = ReadInteger(exports, "documentCountTotal");
        var durationTotalMilliseconds = ReadInteger(exports, "durationTotalMilliseconds");
        if (successCount + failureCount + cancelledCount != exportCount)
            throw new FormatException("Telemetry export outcomes are inconsistent.");
        if (eventCount < exportCount)
            throw new FormatException("Telemetry event count is inconsistent.");

        var formatCounts = ReadFormatCounts(exports["formatCounts"]);
        var documentCountBuckets = ReadCountMap(exports["documentCountBuckets"], DocumentBucketKeys, "documentCountBuckets");
        var durationBuckets = ReadCountMap(exports["durationBuckets"], DurationBucketKeys, "durationBuckets");
        if (formatCounts.Values.Sum() != exportCount ||
            documentCountBuckets.Values.Sum() != exportCount ||
            durationBuckets.Values.Sum() != exportCount)
            throw new FormatException("Telemetry export buckets are inconsistent.");

        var crashes = ReadObject(root["crashes"], "crashes");
        EnsureProperties(crashes, CrashesRequired);
        var crashCount = ReadInteger(crashes, "count");

        long startCount = 0;
        if (schemaVersion is 3 or 4)
        {
            var starts = ReadObject(root["starts"], "starts");
            EnsureProperties(starts, StartsRequired);
            startCount = ReadInteger(starts, "count");
        }

        Dictionary<TelemetryFeature, long> featureCounts = new();
        Dictionary<TelemetryOption, long> optionCounts = new();
        Dictionary<TelemetryOptionValue, long> optionValueCounts = new();
        if (schemaVersion is 2 or 3 or 4)
        {
            var usage = ReadObject(root["usage"], "usage");
            EnsureProperties(usage, schemaVersion == 4 ? UsageRequiredV4 : UsageRequired);
            featureCounts = ReadEnumCountMap<TelemetryFeature>(usage["featureCounts"], FeatureKeys, typeof(TelemetryFeature), "featureCounts");
            optionCounts = ReadEnumCountMap<TelemetryOption>(usage["optionCounts"], OptionKeys, typeof(TelemetryOption), "optionCounts");
            if (schemaVersion == 4)
                optionValueCounts = ReadOptionValueCountMap(usage["optionValueCounts"]);
        }

        var usageEventCount = featureCounts.Values.Sum() + optionCounts.Values.Sum() + optionValueCounts.Values.Sum();
        if (eventCount != exportCount + crashCount + startCount + usageEventCount)
            throw new FormatException("Telemetry event count is inconsistent.");

        Dictionary<TelemetryErrorCategory, long> errorCategoryCounts = new();
        if (level == TelemetryLevel.DetailedOptIn)
        {
            if (root["errorCategoryCounts"] is null)
                throw new FormatException("Detailed telemetry state is missing error categories.");
            errorCategoryCounts = ReadErrorCategoryCounts(root["errorCategoryCounts"]);
        }
        else if (root["errorCategoryCounts"] is not null)
        {
            throw new FormatException("Essential telemetry state must not contain error categories.");
        }

        Guid? idempotencyKey = null;
        if (root["idempotencyKey"] is JToken idempotencyToken)
        {
            if (idempotencyToken.Type != JTokenType.String ||
                idempotencyToken.Value<string>() is not string idempotencyValue ||
                !Guid.TryParse(idempotencyValue, out var parsedKey))
                throw new FormatException("Telemetry idempotency key is invalid.");
            idempotencyKey = parsedKey;
        }

        return new TelemetryBatch(
            level,
            environment,
            exportCount,
            successCount,
            failureCount,
            cancelledCount,
            crashCount,
            startCount,
            documentCountTotal,
            durationTotalMilliseconds,
            formatCounts,
            documentCountBuckets,
            durationBuckets,
            errorCategoryCounts,
            featureCounts,
            optionCounts,
            optionValueCounts,
            idempotencyKey);
    }

    private static TelemetryLevel ReadLevel(JObject root)
    {
        var token = root["level"];
        if (token?.Type != JTokenType.String)
            throw new FormatException("Telemetry level is invalid.");
        return token.Value<string>() switch
        {
            "essential-anonymous" => TelemetryLevel.EssentialAnonymous,
            "detailed-opt-in" => TelemetryLevel.DetailedOptIn,
            _ => throw new FormatException("Telemetry level is invalid.")
        };
    }

    private static JObject ReadObject(JToken? token, string name)
    {
        if (token is not JObject value)
            throw new FormatException($"{name} must be an object.");
        return value;
    }

    private static void EnsureProperties(JObject value, HashSet<string> required, IReadOnlyCollection<string>? optional = null)
    {
        var allowed = new HashSet<string>(required, StringComparer.Ordinal);
        if (optional is not null)
            allowed.UnionWith(optional);
        foreach (var property in value.Properties())
        {
            if (!allowed.Contains(property.Name))
                throw new FormatException($"Unknown telemetry property: {property.Name}");
        }
        foreach (var name in required)
        {
            if (value[name] is null)
                throw new FormatException($"Missing telemetry property: {name}");
        }
    }

    private static long ReadInteger(JObject value, string name)
    {
        var token = value[name];
        if (token is null || token.Type != JTokenType.Integer || token.Value<long>() < 0)
            throw new FormatException($"Telemetry counter is invalid: {name}");
        return token.Value<long>();
    }

    private static string ReadVersion(JObject value, string name)
    {
        var token = value[name];
        if (token is null || token.Type != JTokenType.String)
            throw new FormatException($"Telemetry version is invalid: {name}");
        var version = token.Value<string>()!;
        if (version.Length == 0 || version.Length > TelemetryEnvironment.MaximumVersionLength ||
            TelemetryEnvironment.SanitizeVersion(version) != version)
            throw new FormatException($"Telemetry version is invalid: {name}");
        return version;
    }

    private static Dictionary<TelemetryFormat, long> ReadFormatCounts(JToken? token)
    {
        var source = ReadObject(token, "formatCounts");
        var result = new Dictionary<TelemetryFormat, long>();
        foreach (var property in source.Properties())
        {
            if (!FormatKeys.Contains(property.Name) ||
                !Enum.TryParse(property.Name, out TelemetryFormat format) ||
                !Enum.IsDefined(typeof(TelemetryFormat), format))
                throw new FormatException("Telemetry format is invalid.");
            result[format] = ReadPositiveCount(property.Value, "formatCounts");
        }
        return result;
    }

    private static Dictionary<string, long> ReadCountMap(JToken? token, HashSet<string> allowedKeys, string name)
    {
        var source = ReadObject(token, name);
        var result = new Dictionary<string, long>(StringComparer.Ordinal);
        foreach (var property in source.Properties())
        {
            if (!allowedKeys.Contains(property.Name))
                throw new FormatException($"Telemetry bucket is invalid: {name}");
            result[property.Name] = ReadPositiveCount(property.Value, name);
        }
        return result;
    }

    private static Dictionary<TEnum, long> ReadEnumCountMap<TEnum>(JToken? token, HashSet<string> allowedKeys, Type enumType, string name)
        where TEnum : struct, Enum
    {
        var source = ReadObject(token, name);
        var result = new Dictionary<TEnum, long>();
        foreach (var property in source.Properties())
        {
            if (!allowedKeys.Contains(property.Name) ||
                !Enum.TryParse(property.Name, out TEnum value) ||
                !Enum.IsDefined(enumType, value))
                throw new FormatException($"Telemetry usage key is invalid: {name}");
            result[value] = ReadPositiveCount(property.Value, name);
        }
        return result;
    }

    private static Dictionary<TelemetryOptionValue, long> ReadOptionValueCountMap(JToken? token)
    {
        var source = ReadObject(token, "optionValueCounts");
        var result = new Dictionary<TelemetryOptionValue, long>();
        foreach (var property in source.Properties())
        {
            if (!TelemetryOptionValueCatalog.TryParseKey(property.Name, out var optionValue))
                throw new FormatException("Telemetry option value key is invalid.");
            result[optionValue] = ReadPositiveCount(property.Value, "optionValueCounts");
        }
        return result;
    }

    private static Dictionary<TelemetryErrorCategory, long> ReadErrorCategoryCounts(JToken? token)
    {
        var source = ReadObject(token, "errorCategoryCounts");
        var result = new Dictionary<TelemetryErrorCategory, long>();
        foreach (var property in source.Properties())
        {
            if (!ErrorCategoryKeys.Contains(property.Name) ||
                !Enum.TryParse(property.Name, out TelemetryErrorCategory category) ||
                !Enum.IsDefined(typeof(TelemetryErrorCategory), category))
                throw new FormatException("Telemetry error category is invalid.");
            result[category] = ReadPositiveCount(property.Value, "errorCategoryCounts");
        }
        return result;
    }

    private static long ReadPositiveCount(JToken? token, string name)
    {
        if (token is null || token.Type != JTokenType.Integer || token.Value<long>() <= 0)
            throw new FormatException($"Telemetry count is invalid: {name}");
        return token.Value<long>();
    }
}
