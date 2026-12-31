using System;
using System.Collections.Generic;
using System.Linq;

namespace InventorExport.Core.Telemetry;

/// <summary>
/// One normalized, allowlisted option value. Free-form values never enter telemetry.
/// </summary>
public sealed class TelemetryOptionValue : IEquatable<TelemetryOptionValue>
{
    public TelemetryOptionValue(string option, string value)
    {
        Option = option ?? throw new ArgumentNullException(nameof(option));
        Value = value ?? throw new ArgumentNullException(nameof(value));
    }

    public string Option { get; }

    public string Value { get; }

    public string Key => Option + "=" + Value;

    public bool Equals(TelemetryOptionValue? other)
        => other is not null &&
           StringComparer.Ordinal.Equals(Option, other.Option) &&
           StringComparer.Ordinal.Equals(Value, other.Value);

    public override bool Equals(object? obj) => obj is TelemetryOptionValue other && Equals(other);

    public override int GetHashCode()
    {
        unchecked
        {
            return (StringComparer.Ordinal.GetHashCode(Option) * 397) ^
                   StringComparer.Ordinal.GetHashCode(Value);
        }
    }

    public static bool operator ==(TelemetryOptionValue? left, TelemetryOptionValue? right)
        => Equals(left, right);

    public static bool operator !=(TelemetryOptionValue? left, TelemetryOptionValue? right)
        => !Equals(left, right);
}

/// <summary>
/// Closed allowlist of option values that may be counted anonymously.
/// </summary>
public static class TelemetryOptionValueCatalog
{
    private static readonly string[] BooleanValues = { "True", "False" };

    private static readonly Dictionary<TelemetryOption, string[]> AllowedValues = new()
    {
        [TelemetryOption.WorkspaceLevel] = new[] { "Basic", "Standard", "Advanced" },
        [TelemetryOption.SourceMode] = new[] { "Smart", "Active Document", "Folder Scan" },
        [TelemetryOption.IncludeSubfolders] = BooleanValues,
        [TelemetryOption.IncludeAssemblies] = BooleanValues,
        [TelemetryOption.AutoCollect] = BooleanValues,
        [TelemetryOption.OutputLayout] = new[] { "Flat", "Mirror source folders", "Per assembly folder" },
        [TelemetryOption.CollisionMode] = new[] { "Version", "Skip" },
        [TelemetryOption.DxfVersion] = new[] { "R12", "2000", "2004", "2007", "2010", "2013", "2018" },
        [TelemetryOption.ExportFormat] = new[] { "DXF", "STEP AP214", "PDF", "STL" },
        [TelemetryOption.TargetLengthUnit] = new[] { "Document units", "Millimeter", "Centimeter", "Meter", "Inch", "Foot" },
        [TelemetryOption.ZipCompression] = new[] { "Standard (Optimal)", "Fast", "No compression" },
        [TelemetryOption.KeepFlatPattern] = BooleanValues,
        [TelemetryOption.ShowCanonicalThickness] = BooleanValues,
        [TelemetryOption.BatchApplyToCandidateNames] = BooleanValues,
        [TelemetryOption.BatchApplyToOutputTemplate] = BooleanValues,
        [TelemetryOption.BatchCaseSensitive] = BooleanValues,
        [TelemetryOption.WatchIncludeSubfolders] = BooleanValues,
        [TelemetryOption.QueuePaused] = BooleanValues,
        [TelemetryOption.HistoryEnabled] = BooleanValues,
        [TelemetryOption.LocalInsightsEnabled] = BooleanValues,
        [TelemetryOption.LoggingEnabled] = BooleanValues,
        [TelemetryOption.LogLevel] = new[] { "DEBUG", "INFO", "WARN", "ERROR", "FATAL" },
        [TelemetryOption.Language] = new[]
        {
            "en", "cs", "fr", "de", "it", "ja", "ko", "pl", "pt-BR", "ru", "zh-CN", "zh-TW", "es"
        }
    };

    public static IReadOnlyDictionary<TelemetryOption, IReadOnlyList<string>> Values =>
        AllowedValues.ToDictionary(
            pair => pair.Key,
            pair => (IReadOnlyList<string>)Array.AsReadOnly(pair.Value),
            EqualityComparer<TelemetryOption>.Default);

    public static bool TryNormalize(TelemetryOption option, string? value, out TelemetryOptionValue normalized)
    {
        normalized = null!;
        if (value is null || string.IsNullOrWhiteSpace(value) || value.Length > 64 ||
            value.Any(character => char.IsControl(character)))
        {
            return false;
        }
        if (option == TelemetryOption.Unknown ||
            !Enum.IsDefined(typeof(TelemetryOption), option) ||
            !AllowedValues.TryGetValue(option, out var allowed))
        {
            return false;
        }

        var match = allowed.FirstOrDefault(candidate =>
            string.Equals(candidate, value, StringComparison.OrdinalIgnoreCase));
        if (match is null)
            return false;

        normalized = new TelemetryOptionValue(option.ToString(), match);
        return true;
    }

    public static bool TryParseKey(string? key, out TelemetryOptionValue normalized)
    {
        normalized = null!;
        if (key is null || string.IsNullOrWhiteSpace(key) || key.Length > 128)
            return false;
        var separator = key.IndexOf('=');
        if (separator <= 0 || separator == key.Length - 1 || key.IndexOf('=', separator + 1) >= 0)
            return false;

        var optionName = key.Substring(0, separator);
        if (!Enum.TryParse(optionName, out TelemetryOption option) ||
            !Enum.IsDefined(typeof(TelemetryOption), option))
        {
            return false;
        }

        return TryNormalize(option, key.Substring(separator + 1), out normalized);
    }
}
