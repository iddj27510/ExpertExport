using System;
using System.Globalization;
using System.Text;

namespace InventorExport.Core.Telemetry;

/// <summary>
/// Coarse, non-identifying environment values allowed in a telemetry batch.
/// Values are sanitized to a small character set and never accept paths or machine names.
/// </summary>
public sealed class TelemetryEnvironment
{
    public const int MaximumVersionLength = 64;
    public const string UnknownValue = "Unknown";
    private const int Windows10MajorVersion = 10;
    private const string Windows10And11Family = "Windows 10-11";

    public string AppVersion { get; }
    public string InventorVersion { get; }
    public string OsVersion { get; }

    public TelemetryEnvironment(string? appVersion, string? inventorVersion, string? osVersion)
    {
        AppVersion = SanitizeVersion(appVersion);
        InventorVersion = SanitizeVersion(inventorVersion);
        OsVersion = SanitizeVersion(osVersion);
    }

    public static string SanitizeVersion(string? value)
    {
        var trimmed = (value ?? string.Empty).Trim();
        if (trimmed.Length == 0 || trimmed.IndexOfAny(new[] { '\\', '/', ':', '@' }) >= 0)
            return UnknownValue;

        var builder = new StringBuilder(Math.Min(trimmed.Length, MaximumVersionLength));
        foreach (var character in trimmed)
        {
            if (builder.Length >= MaximumVersionLength)
                break;

            var allowed = char.IsLetterOrDigit(character) ||
                          character is '.' or '-' or '_' or ' ' or '(' or ')';
            builder.Append(allowed ? character : '_');
        }

        var sanitized = builder.ToString().Trim();
        return sanitized.Length == 0 ? UnknownValue : sanitized;
    }

    public static string CoarsenWindowsVersion(Version version)
    {
        if (version is null)
            throw new ArgumentNullException(nameof(version));

        var major = version.Major;
        if (major >= Windows10MajorVersion)
            return Windows10And11Family;
        return "Windows " + major.ToString(CultureInfo.InvariantCulture);
    }
}
