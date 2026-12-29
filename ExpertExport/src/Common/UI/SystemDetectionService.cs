using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using System.Windows.Threading;
using InventorExport.Core.Platform;
using Microsoft.Win32;

namespace InventorExport.UI;

/// <summary>
/// Captures a local, read-only system snapshot once during add-in activation and keeps it
/// available for the whole Inventor session. Every probe is optional and failure-isolated.
/// </summary>
public static class SystemDetectionService
{
    private static readonly object Sync = new();
    private static SystemEnvironmentSnapshot _current = SystemEnvironmentSnapshot.Unknown();
    private static int _generation;

    public static SystemEnvironmentSnapshot Current
    {
        get { lock (Sync) return _current; }
    }

    public static SystemEnvironmentSnapshot Capture(object? application = null)
    {
        var snapshot = CaptureEssential(application, probeCapabilities: true);
        var optional = CaptureOptional();
        snapshot.VaultClient = optional.VaultClient;
        snapshot.OperatingSystem = optional.OperatingSystem;
        snapshot.DotNet = optional.DotNet;
        snapshot.Memory = optional.Memory;
        snapshot.Apprentice = optional.Apprentice;
        snapshot.Source = "INVENTOR_COM_OR_PROCESS+WINDOWS_RUNTIME";
        snapshot.Confidence = snapshot.InventorVersion.IsKnown
            ? (optional.OperatingSystem.IsAvailable && optional.Memory.IsAvailable ? EnvironmentSnapshotConfidence.High : EnvironmentSnapshotConfidence.Medium)
            : EnvironmentSnapshotConfidence.Low;
        return snapshot;
    }

    public static async Task InitializeAsync(object application)
    {
        SystemEnvironmentSnapshot snapshot;
        var essentialCaptured = true;
        try
        {
            snapshot = CaptureEssential(application, probeCapabilities: false);
        }
        catch
        {
            essentialCaptured = false;
            snapshot = SystemEnvironmentSnapshot.Unknown();
        }

        int generation;
        var dispatcher = Dispatcher.CurrentDispatcher;
        lock (Sync)
        {
            _generation++;
            generation = _generation;
            _current = snapshot;
        }

        try
        {
            if (application is not null && !dispatcher.HasShutdownStarted)
            {
                _ = dispatcher.BeginInvoke(new Action(() =>
                {
                    try
                    {
                        var capabilities = ProbeCapabilities(application, snapshot.InventorVersion);
                        lock (Sync)
                        {
                            if (generation == _generation) snapshot.Capabilities = capabilities;
                        }
                    }
                    catch
                    {
                        // Version-derived capabilities remain usable when live COM probing fails.
                    }
                }), DispatcherPriority.Background);
            }

            var optional = await Task.Run(() => CaptureOptional()).ConfigureAwait(false);
            lock (Sync)
            {
                if (generation != _generation) return;
                snapshot.VaultClient = optional.VaultClient;
                snapshot.OperatingSystem = optional.OperatingSystem;
                snapshot.DotNet = optional.DotNet;
                snapshot.Memory = optional.Memory;
                snapshot.Source = essentialCaptured ? "INVENTOR_COM_OR_PROCESS+WINDOWS_RUNTIME" : "WINDOWS_RUNTIME";
                snapshot.Confidence = essentialCaptured
                    ? (snapshot.InventorVersion.IsKnown
                        ? (optional.OperatingSystem.IsAvailable && optional.Memory.IsAvailable ? EnvironmentSnapshotConfidence.High : EnvironmentSnapshotConfidence.Medium)
                        : EnvironmentSnapshotConfidence.Low)
                    : (optional.OperatingSystem.IsAvailable && optional.Memory.IsAvailable ? EnvironmentSnapshotConfidence.Medium : EnvironmentSnapshotConfidence.Low);
            }
        }
        catch
        {
            // The essential Inventor snapshot remains usable when optional diagnostics fail.
        }
    }

    public static void Initialize(object application)
    {
        var snapshot = Capture(application);
        lock (Sync)
        {
            _generation++;
            _current = snapshot;
        }
    }

    public static SystemEnvironmentSnapshot Refresh(object? application = null)
    {
        var snapshot = Capture(application);
        lock (Sync)
        {
            _generation++;
            _current = snapshot;
        }
        return snapshot;
    }

    private static SystemEnvironmentSnapshot CaptureEssential(object? application, bool probeCapabilities)
    {
        var snapshot = new SystemEnvironmentSnapshot { CapturedUtc = DateTimeOffset.UtcNow };
        object? activeInventor = null;
        var releaseInventor = false;
        try
        {
            if (application is null)
            {
                try
                {
                    activeInventor = GetActiveInventor();
                    application = activeInventor;
                    releaseInventor = activeInventor is not null;
                }
                catch
                {
                    // Inventor COM may be unavailable during diagnostics outside the host.
                }
            }

            snapshot.InventorVersion = ReadInventorVersion(application);
            snapshot.Capabilities = probeCapabilities
                ? ProbeCapabilities(application, snapshot.InventorVersion)
                : InventorCapabilities.ForVersion(snapshot.InventorVersion);
            snapshot.Source = "INVENTOR_COM_OR_PROCESS";
            snapshot.Confidence = snapshot.InventorVersion.IsKnown ? EnvironmentSnapshotConfidence.High : EnvironmentSnapshotConfidence.Low;
            return snapshot;
        }
        finally
        {
            if (releaseInventor && activeInventor is not null) Release(activeInventor);
        }
    }

    private static SystemEnvironmentSnapshot CaptureOptional()
    {
        var snapshot = new SystemEnvironmentSnapshot
        {
            CapturedUtc = DateTimeOffset.UtcNow,
            Source = "WINDOWS_REGISTRY_OR_RUNTIME",
            VaultClient = ReadVaultClient(),
            OperatingSystem = ReadOperatingSystem(),
            DotNet = ReadDotNet(),
            Memory = ReadMemory(),
            Apprentice = new()
        };
        snapshot.Confidence = snapshot.OperatingSystem.IsAvailable && snapshot.Memory.IsAvailable
            ? EnvironmentSnapshotConfidence.High
            : EnvironmentSnapshotConfidence.Medium;
        return snapshot;
    }

    private static InventorVersionInfo ReadInventorVersionFromProcess()
    {
        Process? current = null;
        Process[]? inventorProcesses = null;
        try
        {
            current = Process.GetCurrentProcess();
            if (string.Equals(current.ProcessName, "Inventor", StringComparison.OrdinalIgnoreCase))
                return ReadProcessVersion(current);

            inventorProcesses = Process.GetProcessesByName("Inventor");
            if (inventorProcesses.Length != 1) return InventorVersionInfo.Parse();
            return ReadProcessVersion(inventorProcesses[0]);
        }
        catch
        {
            return InventorVersionInfo.Parse();
        }
        finally
        {
            current?.Dispose();
            if (inventorProcesses is not null)
            {
                foreach (var process in inventorProcesses) process.Dispose();
            }
        }
    }

    private static InventorVersionInfo ReadProcessVersion(Process process)
    {
        try
        {
            var info = process.MainModule?.FileVersionInfo;
            if (info is null || info.FileMajorPart is < 20 or > 40) return InventorVersionInfo.Parse();
            var raw = string.IsNullOrWhiteSpace(info.FileVersion)
                ? info.FileMajorPart + "." + info.FileMinorPart + "." + info.FileBuildPart + "." + info.FilePrivatePart
                : info.FileVersion;
            return InventorVersionInfo.Parse("Autodesk Inventor", info.FileMajorPart, info.FileMinorPart, raw);
        }
        catch
        {
            return InventorVersionInfo.Parse();
        }
    }

    private static InventorVersionInfo ReadInventorVersion(object? application)
    {
        var processVersion = ReadInventorVersionFromProcess();
        if (processVersion.IsKnown) return processVersion;

        var caption = GetString(application, "Caption");
        var versionText = GetString(application, "Version");
        var fast = InventorVersionInfo.Parse(caption, null, null, versionText);
        if (fast.IsKnown) return fast;

        var displayName = string.Empty;
        var rawVersion = string.Empty;
        int? major = null;
        int? minor = null;
        object? softwareVersion = null;
        try
        {
            softwareVersion = TryGetMember(application, "SoftwareVersion");
            if (softwareVersion is not null)
            {
                displayName = GetString(softwareVersion, "DisplayName");
                rawVersion = GetString(softwareVersion, "DisplayVersion");
                if (string.IsNullOrWhiteSpace(rawVersion)) rawVersion = GetString(softwareVersion, "VersionInfoLabel");
                major = GetInt(softwareVersion, "Major");
                minor = GetInt(softwareVersion, "Minor");
            }

            if (string.IsNullOrWhiteSpace(displayName))
                displayName = GetString(application, "Caption");
            if (string.IsNullOrWhiteSpace(rawVersion))
                rawVersion = GetString(application, "Version");
        }
        catch
        {
            // Process and display-name fallbacks below remain available.
        }
        finally
        {
            Release(softwareVersion);
        }

        var version = InventorVersionInfo.Parse(displayName, major, minor, rawVersion);
        if (version.IsKnown) return version;

        try
        {
            using var process = Process.GetCurrentProcess();
            var fileVersion = process.MainModule?.FileVersionInfo.FileVersion;
            if (!string.IsNullOrWhiteSpace(fileVersion))
                return InventorVersionInfo.Parse(displayName, null, null, fileVersion);
        }
        catch
        {
        }
        return version;
    }

    private static InventorCapabilities ProbeCapabilities(object? application, InventorVersionInfo version)
    {
        var capabilities = InventorCapabilities.ForVersion(version);
        capabilities.SoftwareVersionApi = HasMember(application, "SoftwareVersion");
        capabilities.ColorSchemeApi = HasMember(application, "ActiveColorScheme");
        capabilities.GeneralOptionsApi = HasMember(application, "GeneralOptions");

        object? themeManager = null;
        object? activeDocument = null;
        object? definition = null;
        object? modelStates = null;
        try
        {
            themeManager = TryGetMember(application, "ThemeManager");
            capabilities.ThemeApi = HasMethod(themeManager, "GetComponentThemeColor");

            activeDocument = TryGetMember(application, "ActiveDocument");
            if (activeDocument is not null)
            {
                capabilities.DocumentUpdate2Api = HasMethod(activeDocument, "Update2");
                capabilities.DocumentRebuild2Api = HasMethod(activeDocument, "Rebuild2");
                capabilities.AllReferencedDocumentsApi = HasMember(activeDocument, "AllReferencedDocuments");
                capabilities.MissingReferencesApi = HasMember(activeDocument, "HasReferencesMissing");
                capabilities.ReferencedFileDescriptorsApi = HasMember(activeDocument, "ReferencedFileDescriptors");
                capabilities.ReferencedDocumentDescriptorsApi = HasMember(activeDocument, "ReferencedDocumentDescriptors");

                definition = TryGetMember(activeDocument, "ComponentDefinition");
                modelStates = TryGetMember(definition, "ModelStates");
                capabilities.ModelStateApi = HasMember(activeDocument, "ModelStateName") && modelStates is not null;
                capabilities.ModelStateGenerateOnSaveApi = capabilities.ModelStateApi && HasMember(modelStates, "GenerateOnSaveStatus");
            }
        }
        catch
        {
            // Version-derived capabilities remain usable when an optional runtime probe fails.
        }
        finally
        {
            Release(modelStates);
            Release(definition);
            Release(activeDocument);
            Release(themeManager);
        }
        return capabilities;
    }

    private static VaultClientInfo ReadVaultClient()
    {
        var matches = new List<VaultClientInfo>();
        var uninstallRoots = new[]
        {
            (RegistryHive.LocalMachine, RegistryView.Registry64, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"),
            (RegistryHive.LocalMachine, RegistryView.Registry32, @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"),
            (RegistryHive.CurrentUser, RegistryView.Registry64, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"),
            (RegistryHive.CurrentUser, RegistryView.Registry32, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall")
        };

        foreach (var (hive, view, path) in uninstallRoots)
        {
            try
            {
                using var baseKey = RegistryKey.OpenBaseKey(hive, view);
                using var root = baseKey.OpenSubKey(path);
                if (root is null) continue;
                foreach (var subKeyName in root.GetSubKeyNames())
                {
                    using var key = root.OpenSubKey(subKeyName);
                    var displayName = key?.GetValue("DisplayName") as string;
                    if (!VaultClientInfo.IsVaultProduct(displayName)) continue;
                    matches.Add(new VaultClientInfo
                    {
                        IsInstalled = true,
                        DisplayName = displayName!.Trim(),
                        Version = Value(key?.GetValue("DisplayVersion")),
                        InstallLocation = Value(key?.GetValue("InstallLocation")),
                        DetectionSource = "Windows uninstall registry"
                    });
                }
            }
            catch (Exception ex) when (ex is System.Security.SecurityException or UnauthorizedAccessException or IOException)
            {
                // Try the next registry view.
            }
        }

        var selected = matches
            .OrderByDescending(item => item.Version, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault();
        if (selected is not null) return selected;

        var programRoots = new[]
        {
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)
        }
        .Where(path => !string.IsNullOrWhiteSpace(path))
        .Distinct(StringComparer.OrdinalIgnoreCase);

        foreach (var programRoot in programRoots)
        {
            try
            {
                var autodeskRoot = Path.Combine(programRoot, "Autodesk");
                if (!Directory.Exists(autodeskRoot)) continue;
                foreach (var directory in Directory.EnumerateDirectories(autodeskRoot))
                {
                    var name = Path.GetFileName(directory);
                    if (!VaultClientInfo.IsVaultClientDirectory(name)) continue;
                    var explorerRoot = Path.Combine(directory, "Explorer");
                    var connectivityExe = Path.Combine(explorerRoot, "Connectivity.Vault.exe");
                    if (!Directory.Exists(explorerRoot) && !File.Exists(connectivityExe)) continue;
                    matches.Add(new VaultClientInfo
                    {
                        IsInstalled = true,
                        DisplayName = name,
                        Version = VaultClientInfo.GetYearFromName(name),
                        InstallLocation = directory,
                        DetectionSource = "Program Files Vault Client directory"
                    });
                }
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
            {
                // Registry detection remains usable when a Program Files root cannot be read.
            }
        }

        selected = matches
            .OrderByDescending(item => item.Version, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault();
        if (selected is not null) return selected;

        return new VaultClientInfo { DetectionSource = "Registry and Program Files" };
    }

    private static OperatingSystemInfo ReadOperatingSystem()
    {
        var result = new OperatingSystemInfo
        {
            IsAvailable = true,
            Description = RuntimeInformation.OSDescription,
            Version = Environment.OSVersion.Version.ToString(),
            Is64Bit = Environment.Is64BitOperatingSystem
        };
        try
        {
            using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion");
            result.EditionId = Value(key?.GetValue("EditionID"));
            result.DisplayVersion = Value(key?.GetValue("DisplayVersion"));
            result.Build = Value(key?.GetValue("CurrentBuild"));
            if (!string.IsNullOrWhiteSpace(result.Build) && key?.GetValue("UBR") is object ubr)
                result.Build += "." + Value(ubr);
        }
        catch
        {
        }
        return result;
    }

    private static DotNetRuntimeInfo ReadDotNet()
    {
        var result = new DotNetRuntimeInfo
        {
            FrameworkDescription = RuntimeInformation.FrameworkDescription,
            ClrVersion = Environment.Version.ToString(),
            TargetFramework = typeof(SystemDetectionService).Assembly.GetCustomAttribute<TargetFrameworkAttribute>()?.FrameworkName
                ?? AppContext.TargetFrameworkName
                ?? "Not exposed"
        };
        try
        {
            using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full");
            result.NetFrameworkVersion = Value(key?.GetValue("Version"));
            result.NetFrameworkRelease = key?.GetValue("Release") as int?;
            result.NetFrameworkDescription = DotNetRuntimeInfo.DescribeFrameworkRelease(result.NetFrameworkRelease);
        }
        catch
        {
        }
        result.InstalledRuntimes = GetInstalledDotNetRuntimes();
        return result;
    }

    private static MemoryInfo ReadMemory()
    {
        try
        {
            var status = new MemoryStatusEx { dwLength = (uint)Marshal.SizeOf<MemoryStatusEx>() };
            if (!GlobalMemoryStatusEx(status)) return new MemoryInfo();
            return new MemoryInfo
            {
                IsAvailable = true,
                TotalBytes = status.ullTotalPhys,
                AvailableBytes = status.ullAvailPhys,
                LoadPercent = (byte)Math.Min(255UL, status.dwMemoryLoad)
            };
        }
        catch
        {
            return new MemoryInfo();
        }
    }

    private static IReadOnlyList<string> GetInstalledDotNetRuntimes()
    {
        var results = new List<string>();
        foreach (var root in new[]
                 {
                     Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "dotnet", "shared"),
                     Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "dotnet", "shared")
                 })
        {
            if (!Directory.Exists(root)) continue;
            try
            {
                foreach (var runtime in Directory.EnumerateDirectories(root).OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
                {
                    foreach (var version in Directory.EnumerateDirectories(runtime).OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
                        results.Add(Path.GetFileName(runtime) + " " + Path.GetFileName(version));
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
            }
        }
        return results.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    }

    private static object? GetActiveInventor()
    {
        var type = Type.GetTypeFromProgID("Inventor.Application")
            ?? throw new InvalidOperationException("Inventor.Application ProgID is not registered.");
        var classId = type.GUID;
        GetActiveObject(ref classId, IntPtr.Zero, out var inventor);
        return inventor;
    }

    private static object? TryGetMember(object? target, string member)
    {
        if (target is null) return null;
        try
        {
            return target.GetType().InvokeMember(member,
                BindingFlags.GetProperty | BindingFlags.InvokeMethod | BindingFlags.Public | BindingFlags.Instance,
                null, target, null, CultureInfo.InvariantCulture);
        }
        catch
        {
            return null;
        }
    }

    private static bool HasMethod(object? target, string member)
    {
        if (target is null) return false;
        try
        {
            return target.GetType().GetMethod(member, BindingFlags.GetProperty | BindingFlags.InvokeMethod | BindingFlags.Public | BindingFlags.Instance) is not null;
        }
        catch
        {
            return false;
        }
    }

    private static bool HasMember(object? target, string member)
    {
        if (target is null) return false;
        object? value = null;
        try
        {
            value = target.GetType().InvokeMember(member,
                BindingFlags.GetProperty | BindingFlags.InvokeMethod | BindingFlags.Public | BindingFlags.Instance,
                null, target, null, CultureInfo.InvariantCulture);
            return value is not null;
        }
        catch
        {
            return false;
        }
        finally
        {
            Release(value);
        }
    }

    private static string GetString(object? target, string member)
    {
        if (target is null) return string.Empty;
        try
        {
            var value = target.GetType().InvokeMember(member,
                BindingFlags.GetProperty | BindingFlags.InvokeMethod | BindingFlags.Public | BindingFlags.Instance,
                null, target, null, CultureInfo.InvariantCulture);
            return Value(value);
        }
        catch
        {
            return string.Empty;
        }
    }

    private static int? GetInt(object? target, string member)
    {
        var text = GetString(target, member);
        return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : null;
    }

    private static string Value(object? value)
    {
        if (value is null) return string.Empty;
        return Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
    }

    private static void Release(object? value)
    {
        if (value is null || !Marshal.IsComObject(value)) return;
        try { Marshal.ReleaseComObject(value); }
        catch
        {
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private sealed class MemoryStatusEx
    {
        public uint dwLength;
        public uint dwMemoryLoad;
        public ulong ullTotalPhys;
        public ulong ullAvailPhys;
        public ulong ullTotalPageFile;
        public ulong ullAvailPageFile;
        public ulong ullTotalVirtual;
        public ulong ullAvailVirtual;
        public ulong ullAvailExtendedVirtual;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx([In, Out] MemoryStatusEx buffer);

    [DllImport("oleaut32.dll", PreserveSig = false)]
    private static extern void GetActiveObject(ref Guid classId, IntPtr reserved, [MarshalAs(UnmanagedType.Interface)] out object activeObject);
}
