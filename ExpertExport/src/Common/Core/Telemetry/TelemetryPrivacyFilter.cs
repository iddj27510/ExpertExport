using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace InventorExport.Core.Telemetry;

/// <summary>
/// Serializes only the fixed anonymous schema. The writer is intentionally allowlist-based so
/// future payload properties cannot leak paths, identifiers or free-form text by accident.
/// </summary>
public static class TelemetryPrivacyFilter
{
    private static readonly string[] ForbiddenPropertyNames =
    {
        "id", "user", "username", "userid", "machine", "machineid", "machineguid",
        "session", "sessionid", "installationid", "path", "sourcepath", "outputpath",
        "file", "filename", "fullname", "displayname", "document", "documentname",
        "content", "exception", "stacktrace", "timestamp", "ip", "email", "account",
        "license", "project", "folder"
    };

    public static string Serialize(TelemetryBatch batch)
    {
        if (batch is null)
            throw new System.ArgumentNullException(nameof(batch));

        var root = new JObject
        {
            ["schemaVersion"] = batch.SchemaVersion,
            ["level"] = GetLevelName(batch.Level),
            ["eventCount"] = batch.EventCount,
            ["environment"] = new JObject
            {
                ["appVersion"] = batch.Environment.AppVersion,
                ["inventorVersion"] = batch.Environment.InventorVersion,
                ["osVersion"] = batch.Environment.OsVersion
            },
            ["exports"] = new JObject
            {
                ["count"] = batch.ExportCount,
                ["successCount"] = batch.SuccessCount,
                ["failureCount"] = batch.FailureCount,
                ["cancelledCount"] = batch.CancelledCount,
                ["documentCountTotal"] = batch.DocumentCountTotal,
                ["durationTotalMilliseconds"] = batch.DurationTotalMilliseconds,
                ["formatCounts"] = ToJson(batch.FormatCounts, item => item.ToString()),
                ["documentCountBuckets"] = ToJson(batch.DocumentCountBucketCounts, item => item),
                ["durationBuckets"] = ToJson(batch.DurationBucketCounts, item => item)
            },
            ["crashes"] = new JObject
            {
                ["count"] = batch.CrashCount
            },
            ["starts"] = new JObject
            {
                ["count"] = batch.StartCount
            },
            ["usage"] = new JObject
            {
                ["featureCounts"] = ToJson(batch.FeatureCounts, item => item.ToString()),
                ["optionCounts"] = ToJson(batch.OptionCounts, item => item.ToString()),
                ["optionValueCounts"] = ToJson(batch.OptionValueCounts, item => item.Key)
            }
        };

        if (batch.Level == TelemetryLevel.DetailedOptIn)
        {
            root["errorCategoryCounts"] = ToJson(batch.ErrorCategoryCounts, item => item.ToString());
        }

        var json = root.ToString(Formatting.None);
        AssertNoForbiddenProperties(root);
        return json;
    }

    /// <summary>
    /// Serializes local durable state. Unlike the network payload, local state may contain the random
    /// one-time idempotency key so retries and restarts reuse the same key.
    /// </summary>
    public static string SerializeLocalState(TelemetryBatch batch)
    {
        var root = JObject.Parse(Serialize(batch));
        if (batch.IdempotencyKey is Guid key)
            root["idempotencyKey"] = key.ToString("D");
        return root.ToString(Formatting.None);
    }

    public static bool ContainsForbiddenPropertyNames(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return false;

        var root = JObject.Parse(json);
        return ContainsForbiddenPropertyNames(root);
    }

    private static bool ContainsForbiddenPropertyNames(JToken token)
    {
        if (token is JProperty property)
        {
            if (ForbiddenPropertyNames.Contains(property.Name, StringComparer.OrdinalIgnoreCase))
                return true;
            return ContainsForbiddenPropertyNames(property.Value);
        }

        if (token is JObject jsonObject)
            return jsonObject.Properties().Any(ContainsForbiddenPropertyNames);

        if (token is JArray array)
            return array.Any(ContainsForbiddenPropertyNames);

        return false;
    }

    private static void AssertNoForbiddenProperties(JToken token)
    {
        if (ContainsForbiddenPropertyNames(token))
            throw new InvalidOperationException("Telemetry payload contains a forbidden property name.");
    }

    private static JObject ToJson<TKey>(IReadOnlyDictionary<TKey, long> source, Func<TKey, string> keySelector)
    {
        var result = new JObject();
        foreach (var item in source)
        {
            if (item.Value <= 0)
                continue;
            result[keySelector(item.Key)] = item.Value;
        }
        return result;
    }

    private static string GetLevelName(TelemetryLevel level)
    {
        return level switch
        {
            TelemetryLevel.Disabled => "disabled",
            TelemetryLevel.EssentialAnonymous => "essential-anonymous",
            TelemetryLevel.DetailedOptIn => "detailed-opt-in",
            _ => "unknown"
        };
    }
}
