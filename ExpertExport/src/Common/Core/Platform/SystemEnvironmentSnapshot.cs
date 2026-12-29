using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace InventorExport.Core.Platform;

public sealed class InventorVersionInfo
{
    public string DisplayName { get; set; } = "Unknown";
    public string RawVersion { get; set; } = string.Empty;
    public int? Major { get; set; }
    public int? Minor { get; set; }
    public int? Year { get; set; }
    public bool IsKnown => Year.HasValue;
    public bool IsSupported => Year is >= 2022;

    public static InventorVersionInfo Parse(
        string? displayName = null,
        int? major = null,
        int? minor = null,
        string? rawVersion = null)
    {
        var result = new InventorVersionInfo
        {
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? "Unknown" : displayName!.Trim(),
            RawVersion = string.IsNullOrWhiteSpace(rawVersion) ? string.Empty : rawVersion!.Trim(),
            Major = major,
            Minor = minor
        };

        var candidates = new[]
        {
            result.DisplayName,
            result.RawVersion
        };
        foreach (var candidate in candidates)
        {
            var match = Regex.Match(candidate ?? string.Empty, @"(?<!\d)(20\d{2})(?!\d)", RegexOptions.CultureInvariant);
            if (!match.Success) continue;
            if (int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var year))
            {
                result.Year = year;
                break;
            }
        }

        if (!result.Year.HasValue && result.Major is >= 20 and <= 40)
            result.Year = 1996 + result.Major.Value;

        if (string.IsNullOrWhiteSpace(result.DisplayName) || string.Equals(result.DisplayName, "Unknown", StringComparison.OrdinalIgnoreCase))
            result.DisplayName = result.Year.HasValue ? "Autodesk Inventor " + result.Year.Value.ToString(CultureInfo.InvariantCulture) : "Unknown";

        return result;
    }
}

public sealed class InventorCapabilities
{
    public bool ModernCommandApi { get; set; }
    public bool LegacyButtonEvents { get; set; } = true;
    public bool SoftwareVersionApi { get; set; }
    public bool ThemeApi { get; set; }
    public bool ColorSchemeApi { get; set; }
    public bool GeneralOptionsApi { get; set; }
    public bool PdfTranslator { get; set; }
    public bool ModelStateApi { get; set; }
    public bool ModelStateGenerateOnSaveApi { get; set; }
    public bool DocumentUpdate2Api { get; set; }
    public bool DocumentRebuild2Api { get; set; }
    public bool AllReferencedDocumentsApi { get; set; }
    public bool MissingReferencesApi { get; set; }
    public bool ReferencedFileDescriptorsApi { get; set; }
    public bool ReferencedDocumentDescriptorsApi { get; set; }

    public static InventorCapabilities ForVersion(InventorVersionInfo version)
    {
        return new InventorCapabilities
        {
            ModernCommandApi = version.Year is >= 2027,
            LegacyButtonEvents = true,
            SoftwareVersionApi = version.IsKnown,
            ThemeApi = version.IsSupported,
            ColorSchemeApi = version.IsSupported,
            GeneralOptionsApi = version.IsSupported,
            PdfTranslator = version.IsSupported,
            ModelStateApi = version.IsSupported,
            // GenerateOnSaveStatus is an Inventor 2027 addition. Runtime probing must still confirm it.
            ModelStateGenerateOnSaveApi = version.Year is >= 2027,
            DocumentUpdate2Api = version.IsSupported,
            DocumentRebuild2Api = version.IsSupported,
            AllReferencedDocumentsApi = version.IsSupported,
            MissingReferencesApi = version.IsSupported,
            ReferencedFileDescriptorsApi = version.IsSupported,
            ReferencedDocumentDescriptorsApi = version.IsSupported
        };
    }
}

public sealed class VaultClientInfo
{
    public bool IsInstalled { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string InstallLocation { get; set; } = string.Empty;
    public string DetectionSource { get; set; } = string.Empty;

    public static bool IsVaultProduct(string? displayName)
    {
        if (string.IsNullOrWhiteSpace(displayName)) return false;
        return displayName!.IndexOf("Autodesk Vault", StringComparison.OrdinalIgnoreCase) >= 0 ||
               displayName!.IndexOf("Vault Client", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    public static bool IsVaultClientDirectory(string? directoryName)
    {
        if (string.IsNullOrWhiteSpace(directoryName)) return false;
        return directoryName!.IndexOf("Vault Client", StringComparison.OrdinalIgnoreCase) >= 0 &&
               directoryName.IndexOf("Vault Server", StringComparison.OrdinalIgnoreCase) < 0;
    }

    public static string GetYearFromName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return string.Empty;
        var match = Regex.Match(name!, @"\b(20\d{2})\b", RegexOptions.CultureInvariant);
        return match.Success ? match.Groups[1].Value : string.Empty;
    }
}

public sealed class OperatingSystemInfo
{
    public bool IsAvailable { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string EditionId { get; set; } = string.Empty;
    public string DisplayVersion { get; set; } = string.Empty;
    public string Build { get; set; } = string.Empty;
    public bool Is64Bit { get; set; }
}

public sealed class DotNetRuntimeInfo
{
    public string FrameworkDescription { get; set; } = string.Empty;
    public string ClrVersion { get; set; } = string.Empty;
    public string TargetFramework { get; set; } = string.Empty;
    public string NetFrameworkVersion { get; set; } = string.Empty;
    public int? NetFrameworkRelease { get; set; }
    public string NetFrameworkDescription { get; set; } = string.Empty;
    public IReadOnlyList<string> InstalledRuntimes { get; set; } = Array.Empty<string>();

    public static string DescribeFrameworkRelease(int? release)
    {
        return release switch
        {
            >= 533320 => ".NET Framework 4.8.1 or later",
            >= 528040 => ".NET Framework 4.8",
            >= 461808 => ".NET Framework 4.7.2",
            >= 461308 => ".NET Framework 4.7.1",
            >= 460798 => ".NET Framework 4.7",
            >= 394802 => ".NET Framework 4.6.2",
            >= 394254 => ".NET Framework 4.6.1",
            >= 393295 => ".NET Framework 4.6",
            >= 379893 => ".NET Framework 4.5.2",
            >= 378675 => ".NET Framework 4.5.1",
            >= 378389 => ".NET Framework 4.5",
            null => "Not exposed",
            _ => "Release " + release.Value.ToString(CultureInfo.InvariantCulture)
        };
    }
}

public sealed class MemoryInfo
{
    public bool IsAvailable { get; set; }
    public ulong TotalBytes { get; set; }
    public ulong AvailableBytes { get; set; }
    public byte LoadPercent { get; set; }
    public double TotalGiB => TotalBytes / 1073741824d;
    public double AvailableGiB => AvailableBytes / 1073741824d;
}

public sealed class ApprenticeServerInfo
{
    public bool IsRegistered { get; set; }
    public bool IsAvailable { get; set; }
    public string Version { get; set; } = "UNKNOWN";
    public string StatusText => IsAvailable ? "AVAILABLE" : IsRegistered ? "REGISTERED_BUT_UNAVAILABLE" : "NOT_INSTALLED";
    public string Error { get; set; } = string.Empty;
}

public enum EnvironmentSnapshotStatus
{
    Unknown,
    Pass,
    Fail,
    NotRun
}

public enum EnvironmentSnapshotConfidence
{
    Unknown,
    Low,
    Medium,
    High
}

public sealed class EnvironmentSnapshotItem
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public EnvironmentSnapshotStatus Status { get; set; } = EnvironmentSnapshotStatus.Unknown;
    public string Source { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}

public sealed class SystemEnvironmentSnapshot
{
    public const int CurrentSchemaVersion = 1;
    public int SchemaVersion => CurrentSchemaVersion;
    public string Source { get; set; } = "UNKNOWN";
    public EnvironmentSnapshotConfidence Confidence { get; set; } = EnvironmentSnapshotConfidence.Unknown;
    public IReadOnlyList<EnvironmentSnapshotItem> Items => BuildItems();
    public DateTimeOffset CapturedUtc { get; set; }
    public InventorVersionInfo InventorVersion { get; set; } = InventorVersionInfo.Parse();
    public InventorCapabilities Capabilities { get; set; } = InventorCapabilities.ForVersion(InventorVersionInfo.Parse());
    public VaultClientInfo VaultClient { get; set; } = new();
    public OperatingSystemInfo OperatingSystem { get; set; } = new();
    public DotNetRuntimeInfo DotNet { get; set; } = new();
    public MemoryInfo Memory { get; set; } = new();
    public ApprenticeServerInfo Apprentice { get; set; } = new();

    public static SystemEnvironmentSnapshot Unknown()
    {
        return new SystemEnvironmentSnapshot
        {
            CapturedUtc = DateTimeOffset.UtcNow,
            Source = "UNKNOWN",
            Confidence = EnvironmentSnapshotConfidence.Unknown,
            InventorVersion = InventorVersionInfo.Parse(),
            Capabilities = InventorCapabilities.ForVersion(InventorVersionInfo.Parse())
        };
    }

    public string ToLogLine()
    {
        var inventor = InventorVersion.Year?.ToString(CultureInfo.InvariantCulture) ?? "UNKNOWN";
        var vault = VaultClient.IsInstalled ? "INSTALLED" : "NOT_INSTALLED";
        var os = Safe(OperatingSystem.Description);
        var dotNet = Safe(DotNet.FrameworkDescription);
        var memory = Memory.IsAvailable ? Memory.AvailableGiB.ToString("0.0", CultureInfo.InvariantCulture) : "UNKNOWN";
        return "SystemDetection: Inventor=" + inventor +
               "; Supported=" + InventorVersion.IsSupported +
               "; Vault=" + vault +
               "; OS=" + os +
               "; DotNet=" + dotNet +
               "; MemoryAvailableGiB=" + memory +
               "; Apprentice=" + Apprentice.StatusText +
               "; Schema=" + SchemaVersion.ToString(CultureInfo.InvariantCulture) +
               "; Source=" + Safe(Source) +
               "; Confidence=" + Confidence;
    }

    public IReadOnlyList<string> ToItemLogLines()
    {
        return Items.Select(item => "EnvironmentSnapshotItem: " + item.Key + "=" + Safe(item.Value) +
            " | status=" + item.Status +
            " | source=" + Safe(item.Source) +
            " | reason=" + Safe(item.Reason)).ToArray();
    }

    public IReadOnlyList<string> GetReportLines()
    {
        var lines = new List<string>
        {
            "Captured UTC: " + CapturedUtc.ToString("O", CultureInfo.InvariantCulture),
            "Schema version: " + SchemaVersion.ToString(CultureInfo.InvariantCulture),
            "Source: " + Value(Source),
            "Confidence: " + Confidence,
            "Inventor: " + InventorVersion.DisplayName,
            "Inventor year: " + (InventorVersion.Year?.ToString(CultureInfo.InvariantCulture) ?? "UNKNOWN"),
            "Inventor supported: " + InventorVersion.IsSupported,
            "Inventor capabilities: modernCommands=" + Capabilities.ModernCommandApi +
                "; legacyButtonEvents=" + Capabilities.LegacyButtonEvents +
                "; softwareVersionApi=" + Capabilities.SoftwareVersionApi +
                "; themeApi=" + Capabilities.ThemeApi +
                "; colorSchemeApi=" + Capabilities.ColorSchemeApi +
                "; generalOptionsApi=" + Capabilities.GeneralOptionsApi +
                "; pdfTranslator=" + Capabilities.PdfTranslator +
                "; modelStateApi=" + Capabilities.ModelStateApi +
                "; modelStateGenerateOnSaveApi=" + Capabilities.ModelStateGenerateOnSaveApi +
                "; documentUpdate2Api=" + Capabilities.DocumentUpdate2Api +
                "; documentRebuild2Api=" + Capabilities.DocumentRebuild2Api +
                "; allReferencedDocumentsApi=" + Capabilities.AllReferencedDocumentsApi +
                "; missingReferencesApi=" + Capabilities.MissingReferencesApi +
                "; referencedFileDescriptorsApi=" + Capabilities.ReferencedFileDescriptorsApi +
                "; referencedDocumentDescriptorsApi=" + Capabilities.ReferencedDocumentDescriptorsApi,
            "Vault Client: " + (VaultClient.IsInstalled ? "INSTALLED" : "NOT_INSTALLED"),
            "Vault product: " + Value(VaultClient.DisplayName),
            "Vault version: " + Value(VaultClient.Version),
            "Vault location: " + Value(VaultClient.InstallLocation),
            "Vault detection source: " + Value(VaultClient.DetectionSource),
            "OS: " + Value(OperatingSystem.Description),
            "OS version: " + Value(OperatingSystem.Version),
            "OS display version: " + Value(OperatingSystem.DisplayVersion),
            "OS build: " + Value(OperatingSystem.Build),
            "OS edition ID: " + Value(OperatingSystem.EditionId),
            "OS 64-bit: " + OperatingSystem.Is64Bit,
            ".NET runtime: " + Value(DotNet.FrameworkDescription),
            ".NET CLR version: " + Value(DotNet.ClrVersion),
            ".NET target framework: " + Value(DotNet.TargetFramework),
            ".NET Framework version: " + Value(DotNet.NetFrameworkVersion),
            ".NET Framework release: " + (DotNet.NetFrameworkRelease?.ToString(CultureInfo.InvariantCulture) ?? "UNKNOWN"),
            ".NET Framework description: " + Value(DotNet.NetFrameworkDescription),
            "Installed .NET runtimes: " + (DotNet.InstalledRuntimes.Count == 0 ? "UNKNOWN" : string.Join("; ", DotNet.InstalledRuntimes)),
            "Memory available: " + Memory.IsAvailable,
            "Total RAM GiB: " + (Memory.IsAvailable ? Memory.TotalGiB.ToString("0.00", CultureInfo.InvariantCulture) : "UNKNOWN"),
            "Available RAM GiB: " + (Memory.IsAvailable ? Memory.AvailableGiB.ToString("0.00", CultureInfo.InvariantCulture) : "UNKNOWN"),
            "Memory load percent: " + (Memory.IsAvailable ? Memory.LoadPercent.ToString(CultureInfo.InvariantCulture) : "UNKNOWN"),
            "Apprentice Server: " + Apprentice.StatusText,
            "Apprentice version: " + Value(Apprentice.Version),
            "Apprentice error: " + Value(Apprentice.Error)
        };
        foreach (var item in Items)
        {
            lines.Add("Item: " + item.Key + "=" + Value(item.Value) +
                " | status=" + item.Status +
                " | source=" + Value(item.Source) +
                " | reason=" + Value(item.Reason));
        }
        return lines.ToArray();
    }

    private IReadOnlyList<EnvironmentSnapshotItem> BuildItems()
    {
        return new[]
        {
            new EnvironmentSnapshotItem
            {
                Key = "inventor.version",
                Value = InventorVersion.Year?.ToString(CultureInfo.InvariantCulture) ?? "UNKNOWN",
                Status = InventorVersion.IsKnown ? EnvironmentSnapshotStatus.Pass : EnvironmentSnapshotStatus.Unknown,
                Source = "COM/process",
                Reason = InventorVersion.IsKnown ? "Inventor version detected." : "Inventor version was not detected."
            },
            new EnvironmentSnapshotItem
            {
                Key = "inventor.supported",
                Value = InventorVersion.IsSupported.ToString(CultureInfo.InvariantCulture),
                Status = InventorVersion.IsKnown
                    ? (InventorVersion.IsSupported ? EnvironmentSnapshotStatus.Pass : EnvironmentSnapshotStatus.Fail)
                    : EnvironmentSnapshotStatus.Unknown,
                Source = "version policy",
                Reason = InventorVersion.IsKnown ? "Supported range is Inventor 2022+." : "Version is unknown."
            },
            new EnvironmentSnapshotItem
            {
                Key = "vault.client",
                Value = VaultClient.IsInstalled ? "INSTALLED" : "NOT_INSTALLED",
                Status = string.Equals(Source, "UNKNOWN", StringComparison.Ordinal)
                    ? EnvironmentSnapshotStatus.NotRun
                    : EnvironmentSnapshotStatus.Pass,
                Source = Value(VaultClient.DetectionSource),
                Reason = string.Equals(Source, "UNKNOWN", StringComparison.Ordinal)
                    ? "Vault detection was not run."
                    : (VaultClient.IsInstalled ? "Vault Client detected." : "Detection completed; Vault Client is not installed.")
            },
            new EnvironmentSnapshotItem
            {
                Key = "os",
                Value = Value(OperatingSystem.Description),
                Status = OperatingSystem.IsAvailable ? EnvironmentSnapshotStatus.Pass : EnvironmentSnapshotStatus.Unknown,
                Source = "Windows runtime",
                Reason = OperatingSystem.IsAvailable ? "Operating system information is available." : "Operating system information is unavailable."
            },
            new EnvironmentSnapshotItem
            {
                Key = "dotnet",
                Value = Value(DotNet.FrameworkDescription),
                Status = string.IsNullOrWhiteSpace(DotNet.FrameworkDescription) ? EnvironmentSnapshotStatus.Unknown : EnvironmentSnapshotStatus.Pass,
                Source = ".NET runtime",
                Reason = string.IsNullOrWhiteSpace(DotNet.FrameworkDescription) ? ".NET runtime information is unavailable." : ".NET runtime information is available."
            },
            new EnvironmentSnapshotItem
            {
                Key = "memory",
                Value = Memory.IsAvailable ? Memory.AvailableGiB.ToString("0.0", CultureInfo.InvariantCulture) + " GiB available" : "UNKNOWN",
                Status = Memory.IsAvailable ? EnvironmentSnapshotStatus.Pass : EnvironmentSnapshotStatus.Unknown,
                Source = "GlobalMemoryStatusEx",
                Reason = Memory.IsAvailable ? "Memory information is available." : "Memory information is unavailable."
            },
            new EnvironmentSnapshotItem
            {
                Key = "apprentice",
                Value = Apprentice.StatusText,
                Status = Apprentice.IsAvailable
                    ? EnvironmentSnapshotStatus.Pass
                    : (Apprentice.IsRegistered ? EnvironmentSnapshotStatus.Fail : EnvironmentSnapshotStatus.NotRun),
                Source = "registration probe",
                Reason = Apprentice.IsAvailable
                    ? "Apprentice Server is available."
                    : (Apprentice.IsRegistered ? "Apprentice Server is registered but unavailable." : "Apprentice detection was not run or Apprentice Server is not installed.")
            }
        };
    }

    private static string Safe(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? "UNKNOWN" : value!.Replace(';', ',').Replace('\r', ' ').Replace('\n', ' ');
    }

    private static string Value(string? value) => string.IsNullOrWhiteSpace(value) ? "UNKNOWN" : value!;
}
