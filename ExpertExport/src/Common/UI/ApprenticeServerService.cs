using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;

namespace InventorExport.UI;

/// <summary>
/// Optional, read-only Inventor Apprentice Server diagnostics. Apprentice is never
/// required for export and never replaces the full Inventor sheet-metal unfold path.
/// </summary>
public static class ApprenticeServerService
{
    public const string ProgId = "Inventor.ApprenticeServer";

    private static readonly string[] StatusProgIds =
    {
        ProgId,
        ProgId + ".1",
        "Inventor.ApprenticeServerAddIn",
        "Inventor.Apprentice",
        "Inventor.Apprentice.1"
    };

    public sealed class Snapshot
    {
        public bool IsRegistered { get; set; }
        public bool IsAvailable { get; set; }
        public string Version { get; set; } = "UNKNOWN";
        public string ProbeStatus { get; set; } = "NOT_REQUESTED";
        public int? FeatureCount { get; set; }
        public int? SurfaceBodyCount { get; set; }
        public string Error { get; set; } = string.Empty;
        public string SourcePath { get; set; } = string.Empty;

        public string StatusText => IsAvailable ? "AVAILABLE" : IsRegistered ? "REGISTERED_BUT_UNAVAILABLE" : "NOT_INSTALLED";
    }

    public static Snapshot GetStatus()
    {
        return new Snapshot
        {
            IsRegistered = IsRegisteredInRegistry(),
            IsAvailable = false,
            Version = "DISABLED",
            ProbeStatus = "DISABLED",
            Error = "Apprentice COM is disabled in Expert Export V1."
        };
    }

    public static Snapshot Inspect(string? sourcePath = null)
    {
        var snapshot = GetStatus();
        snapshot.SourcePath = sourcePath ?? string.Empty;
        return snapshot;
    }

    public static IReadOnlyList<string> GetReportLines()
    {
        var snapshot = Inspect();
        return new[]
        {
            "ApprenticeServer=" + snapshot.StatusText,
            "ApprenticeServerProgId=" + ProgId,
            "ApprenticeServerVersion=" + snapshot.Version,
            "ApprenticeServerProbe=" + snapshot.ProbeStatus,
            "ApprenticeServerFeatureCount=" + Format(snapshot.FeatureCount),
            "ApprenticeServerSurfaceBodyCount=" + Format(snapshot.SurfaceBodyCount),
            "ApprenticeServerError=" + Value(snapshot.Error),
            "ApprenticeServerRole=Optional read-only diagnostics; full Inventor remains required for unfold and DXF export.",
            "ApprenticeServerInstall=Open About > Apprentice Server > Install / repair assistant for official Autodesk download, Authenticode verification, UAC installation, registration and installation-status verification. Autodesk Access or Inventor installation media > Modify/Install Components remains an alternative. Component wording varies by Inventor version and licence. Expert Export V1 keeps Apprentice COM runtime probing disabled.",
            "ApprenticeServerPrivacy=Read-only local COM inspection; no document content is uploaded."
        };
    }

    public static string BuildGuidance()
    {
        return "Inventor Apprentice Server is not used by Expert Export V1. " +
               "Full Inventor is used for sheet-metal unfold and DXF export. " +
               "No Apprentice COM component is loaded in the Inventor add-in process.";
    }

    private static bool IsRegisteredInRegistry()
    {
        foreach (var progId in StatusProgIds)
        {
            foreach (var view in new[] { RegistryView.Registry64, RegistryView.Registry32 })
            {
                try
                {
                    using var root = RegistryKey.OpenBaseKey(RegistryHive.ClassesRoot, view);
                    using var key = root.OpenSubKey(progId);
                    if (key is null) continue;
                    using var clsid = key.OpenSubKey("CLSID");
                    if (clsid?.GetValue(null) is string value && !string.IsNullOrWhiteSpace(value)) return true;
                    if (key.GetValue(null) is string direct && !string.IsNullOrWhiteSpace(direct)) return true;
                }
                catch (Exception ex) when (ex is System.Security.SecurityException or UnauthorizedAccessException or System.IO.IOException)
                {
                    // Try the other registry view.
                }
            }
        }
        return false;
    }

    private static object? OpenDocument(object documents, string path)
    {
        try
        {
            return InvokeMember(documents, "Open", new object[] { path });
        }
        catch (TargetInvocationException ex) when (ex.InnerException is MissingMethodException or ArgumentException)
        {
            return InvokeMember(documents, "Open", new object[] { path, false });
        }
    }

    private static string ReadVersion(object server)
    {
        var softwareVersion = GetMember(server, "SoftwareVersion");
        if (softwareVersion is not null)
        {
            var display = Convert.ToString(GetMember(softwareVersion, "DisplayName"), CultureInfo.InvariantCulture);
            var version = Convert.ToString(GetMember(softwareVersion, "DisplayVersion"), CultureInfo.InvariantCulture);
            if (!string.IsNullOrWhiteSpace(display) || !string.IsNullOrWhiteSpace(version))
                return Value(display) + " " + Value(version);
            Release(softwareVersion);
        }
        return Value(Convert.ToString(GetMember(server, "Version"), CultureInfo.InvariantCulture));
    }

    private static int? ReadCount(object? collection)
    {
        if (collection is null) return null;
        var count = GetMember(collection, "Count");
        if (count is not null && int.TryParse(Convert.ToString(count, CultureInfo.InvariantCulture), out var parsed)) return parsed;
        if (collection is IEnumerable enumerable)
        {
            var total = 0;
            foreach (var item in enumerable) total++;
            return total;
        }
        return null;
    }

    private static object? GetMember(object instance, string name)
    {
        try
        {
            return instance.GetType().InvokeMember(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty, null, instance, null, CultureInfo.InvariantCulture);
        }
        catch (TargetInvocationException ex) when (ex.InnerException is MissingMethodException or ArgumentException or COMException)
        {
            return null;
        }
        catch (COMException)
        {
            return null;
        }
    }

    private static object? InvokeMember(object instance, string name, object[] args)
    {
        return instance.GetType().InvokeMember(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod, null, instance, args, CultureInfo.InvariantCulture);
    }

    private static void Release(params object?[] instances)
    {
        foreach (var instance in instances)
        {
            if (instance is null || !Marshal.IsComObject(instance)) continue;
            try { Marshal.FinalReleaseComObject(instance); }
            catch { }
        }
    }

    private static string Format(int? value) => value?.ToString(CultureInfo.InvariantCulture) ?? "UNKNOWN";
    private static string Value(string? value) => string.IsNullOrWhiteSpace(value) ? "UNKNOWN" : value!.Trim();
}