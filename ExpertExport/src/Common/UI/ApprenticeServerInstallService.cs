using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Win32;

namespace InventorExport.UI;

/// <summary>
/// Assisted installation support for the optional Autodesk Inventor Apprentice Server.
/// Expert Export never bundles the Autodesk installer and never bypasses its EULA or UAC.
/// </summary>
public static class ApprenticeServerInstallService
{
    public const int MinimumSupportedYear = 2022;
    public const int MaximumSupportedYear = 2027;
    public const long RecommendedFreeBytes = 5L * 1024 * 1024 * 1024;

    private static readonly IReadOnlyDictionary<int, string> DownloadPages =
        new Dictionary<int, string>
        {
            [2022] = "https://www.autodesk.com/support/technical/article/caas/tsarticles/ts/1mEGM3fEESw2c0dNlXzkAU.html",
            [2023] = "https://www.autodesk.com/support/technical/article/caas/tsarticles/ts/5wv1NUBMVSEMnwEoN1pnVp.html",
            [2024] = "https://www.autodesk.com/support/technical/article/caas/tsarticles/ts/4Z2hAUN97WC806e6p7qok7.html",
            [2025] = "https://www.autodesk.com/support/technical/article/caas/tsarticles/ts/7vKcwE5KANyKIPrzcxdLvf.html",
            [2026] = "https://www.autodesk.com/support/technical/article/caas/tsarticles/ts/7E5yOOlf0n3RxRfXa3F1to.html",
            [2027] = "https://www.autodesk.com/support/technical/article/caas/tsarticles/ts/1Jv1CnjIh0gkbOhwCkGF11.html"
        };

    public static IReadOnlyList<int> SupportedYears { get; } =
        Enumerable.Range(MinimumSupportedYear, MaximumSupportedYear - MinimumSupportedYear + 1).ToArray();

    public sealed class InstallerSignatureInfo
    {
        public bool Exists { get; set; }
        public bool IsSigned { get; set; }
        public bool IsTrusted { get; set; }
        public bool IsAutodeskPublisher { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Thumbprint { get; set; } = string.Empty;
        public string Status { get; set; } = "NOT_CHECKED";
        public string Error { get; set; } = string.Empty;

        public bool IsValid => Exists && IsSigned && IsTrusted && IsAutodeskPublisher;
    }

    public sealed class RegistrationResult
    {
        public bool Started { get; set; }
        public bool Succeeded { get; set; }
        public int ExitCode { get; set; }
        public string ToolPath { get; set; } = string.Empty;
        public string Error { get; set; } = string.Empty;
    }

    public static bool IsSupportedYear(int year) =>
        year >= MinimumSupportedYear && year <= MaximumSupportedYear;

    public static string GetDownloadPage(int year)
    {
        if (DownloadPages.TryGetValue(year, out var page)) return page;
        return "https://www.autodesk.com/support/technical/search?query=" +
               Uri.EscapeDataString("Inventor Apprentice Server " + year.ToString(CultureInfo.InvariantCulture));
    }

    public static string GetRequirements(int year)
    {
        if (year >= 2027)
        {
            return "Windows 11 64-bit, latest updates and administrator rights. " +
                   "Autodesk lists 2.2 GB installed, including 1.0 GB on the system drive. " +
                   "Allow 4-5 GB free for the download and temporary files. A restart may be required.";
        }

        return "Windows 10 or Windows 11 64-bit, latest updates and administrator rights. " +
               "Installed size varies by version. Allow 4-5 GB free for the download and temporary files. " +
               "A restart may be required.";
    }

    public static string GetDownloadInstructions(int year)
    {
        return "1. Open the official Autodesk page for Apprentice Server " + year.ToString(CultureInfo.InvariantCulture) + "." + Environment.NewLine +
               "2. Download the official Autodesk installer." + Environment.NewLine +
               "3. Select the downloaded .exe file below." + Environment.NewLine +
               "4. Verify its Autodesk signature, then run the installer." + Environment.NewLine +
               "Expert Export does not bundle or silently download the Autodesk installer.";
    }

    public static void OpenOfficialDownloadPage(int year)
    {
        Process.Start(new ProcessStartInfo(GetDownloadPage(year))
        {
            UseShellExecute = true
        });
    }

    public static InstallerSignatureInfo InspectInstallerSignature(string? installerPath)
    {
        var result = new InstallerSignatureInfo();
        if (string.IsNullOrWhiteSpace(installerPath) || !File.Exists(installerPath))
        {
            result.Status = "MISSING";
            result.Error = "The installer file does not exist.";
            return result;
        }

        result.Exists = true;
        try
        {
            // Authenticode extraction has no X509CertificateLoader equivalent.
#if NET10_0_OR_GREATER
#pragma warning disable SYSLIB0057
#endif
            using var certificate = new X509Certificate2(installerPath);
#if NET10_0_OR_GREATER
#pragma warning restore SYSLIB0057
#endif
            result.IsSigned = true;
            result.Subject = certificate.Subject;
            result.Issuer = certificate.Issuer;
            result.Thumbprint = certificate.Thumbprint;
            var publisher = certificate.GetNameInfo(X509NameType.SimpleName, forIssuer: false) ?? string.Empty;
            result.IsAutodeskPublisher = publisher.IndexOf("Autodesk", StringComparison.OrdinalIgnoreCase) >= 0;

            using var chain = new X509Chain();
            chain.ChainPolicy.RevocationMode = X509RevocationMode.Online;
            chain.ChainPolicy.RevocationFlag = X509RevocationFlag.ExcludeRoot;
            result.IsTrusted = chain.Build(certificate);

            result.Status = result.IsValid
                ? "VALID_AUTODESK_SIGNATURE"
                : !result.IsAutodeskPublisher
                    ? "SIGNED_NON_AUTODESK"
                    : "SIGNED_NOT_TRUSTED";
            if (!result.IsTrusted)
            {
                result.Error = string.Join("; ", chain.ChainStatus.Select(status =>
                    status.StatusInformation?.Trim()).Where(value => !string.IsNullOrWhiteSpace(value)));
            }
        }
        catch (Exception ex)
        {
            result.IsSigned = false;
            result.IsTrusted = false;
            result.IsAutodeskPublisher = false;
            result.Status = "UNSIGNED_OR_INVALID";
            result.Error = ex.GetType().Name + ": " + ex.Message;
        }
        return result;
    }

    public static string FindRegistrationTool(int year)
    {
        if (!IsSupportedYear(year)) return string.Empty;

        foreach (var root in GetProgramRoots())
        {
            var candidates = new[]
            {
                Path.Combine(root, "Autodesk", "Apprentice Server " + Year(year), "Bin", "ApprenticeRegSvr.exe"),
                Path.Combine(root, "Autodesk", "Inventor Apprentice Server " + Year(year), "Bin", "ApprenticeRegSvr.exe"),
                Path.Combine(root, "Autodesk", "Inventor " + Year(year), "Bin", "ApprenticeRegSvr.exe"),
                Path.Combine(root, "Autodesk", "Inventor", Year(year), "Bin", "ApprenticeRegSvr.exe")
            };
            foreach (var candidate in candidates)
            {
                if (File.Exists(candidate)) return candidate;
            }
        }

        return FindRegistrationToolInRegistry(year);
    }

    public static string FindInstallRoot(int year)
    {
        var tool = FindRegistrationTool(year);
        return string.IsNullOrWhiteSpace(tool) ? string.Empty : Path.GetDirectoryName(Path.GetDirectoryName(tool)) ?? string.Empty;
    }

    public static ProcessStartInfo CreateInstallerStartInfo(string installerPath)
    {
        if (string.IsNullOrWhiteSpace(installerPath)) throw new ArgumentException("Installer path is required.", nameof(installerPath));
        return new ProcessStartInfo(installerPath)
        {
            UseShellExecute = true,
            Verb = "runas",
            WorkingDirectory = Path.GetDirectoryName(installerPath) ?? string.Empty
        };
    }

    public static ProcessStartInfo CreateRegistrationStartInfo(int year)
    {
        var tool = FindRegistrationTool(year);
        if (string.IsNullOrWhiteSpace(tool))
            throw new FileNotFoundException("ApprenticeRegSvr.exe was not found for Inventor " + year.ToString(CultureInfo.InvariantCulture) + ".");
        return new ProcessStartInfo(tool)
        {
            Arguments = "/install",
            UseShellExecute = true,
            Verb = "runas",
            WorkingDirectory = Path.GetDirectoryName(tool) ?? string.Empty
        };
    }

    public static RegistrationResult Register(int year)
    {
        var result = new RegistrationResult { ToolPath = FindRegistrationTool(year) };
        if (string.IsNullOrWhiteSpace(result.ToolPath))
        {
            result.Error = "ApprenticeRegSvr.exe was not found. Install Apprentice Server first.";
            return result;
        }

        try
        {
            using var process = Process.Start(CreateRegistrationStartInfo(year));
            if (process is null)
            {
                result.Error = "The registration process did not start.";
                return result;
            }
            result.Started = true;
            process.WaitForExit();
            result.ExitCode = process.ExitCode;
            result.Succeeded = result.ExitCode == 0;
            if (!result.Succeeded) result.Error = "ApprenticeRegSvr.exe /install returned exit code " + result.ExitCode.ToString(CultureInfo.InvariantCulture) + ".";
            return result;
        }
        catch (Exception ex)
        {
            result.Error = ex.GetType().Name + ": " + ex.Message;
            return result;
        }
    }

    public static string BuildGuidance(int year)
    {
        var tool = FindRegistrationTool(year);
        var builder = new System.Text.StringBuilder();
        builder.AppendLine("Inventor Apprentice Server is optional. Expert Export continues to work without it.");
        builder.AppendLine("It provides read-only, headless access to Inventor files without an Inventor licence.");
        builder.AppendLine("It does not provide editing, the Inventor UI, sheet-metal unfold or DXF export.");
        builder.AppendLine(GetRequirements(year));
        builder.AppendLine("Official Autodesk page: " + GetDownloadPage(year));
        builder.AppendLine("Registration tool: " + (string.IsNullOrWhiteSpace(tool) ? "NOT_FOUND" : tool));
        builder.AppendLine("Use the Apprentice Server assistant to verify the installer, run it with UAC, register and verify the result.");
        return builder.ToString().TrimEnd();
    }

    private static string FindRegistrationToolInRegistry(int year)
    {
        foreach (var view in new[] { RegistryView.Registry64, RegistryView.Registry32 })
        {
            try
            {
                using var root = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
                using var uninstall = root.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall");
                if (uninstall is null) continue;
                foreach (var name in uninstall.GetSubKeyNames())
                {
                    try
                    {
                        using var key = uninstall.OpenSubKey(name);
                        if (key is null) continue;
                        var displayName = Convert.ToString(key.GetValue("DisplayName"), CultureInfo.InvariantCulture) ?? string.Empty;
                        if (displayName.IndexOf("Apprentice Server", StringComparison.OrdinalIgnoreCase) < 0 ||
                            displayName.IndexOf(year.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal) < 0)
                            continue;
                        var location = Convert.ToString(key.GetValue("InstallLocation"), CultureInfo.InvariantCulture) ?? string.Empty;
                        if (string.IsNullOrWhiteSpace(location)) continue;
                        var candidate = Path.Combine(location.Trim().Trim('"'), "Bin", "ApprenticeRegSvr.exe");
                        if (File.Exists(candidate)) return candidate;
                    }
                    catch (Exception ex) when (ex is System.Security.SecurityException or UnauthorizedAccessException or IOException)
                    {
                        // Continue with other uninstall entries.
                    }
                }
            }
            catch (Exception ex) when (ex is System.Security.SecurityException or UnauthorizedAccessException or IOException)
            {
                // Try the other registry view.
            }
        }
        return string.Empty;
    }

    private static IEnumerable<string> GetProgramRoots()
    {
        yield return Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        var programFilesX86 = Environment.GetEnvironmentVariable("ProgramFiles(x86)");
        if (!string.IsNullOrWhiteSpace(programFilesX86)) yield return programFilesX86!;
    }

    private static string Year(int year) => year.ToString(CultureInfo.InvariantCulture);
}
