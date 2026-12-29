using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace InventorExport.UI;

public static class HelpService
{
    public const string HelpVersion = "v1.0.0";
    private const string ResourceName = "ExpertExport.Help.index.html";

    public static void Open(string topic = "")
    {
        var uri = GetHelpLaunchUri(GetDefaultHelpRoot(), topic);
        var startInfo = new ProcessStartInfo(uri)
        {
            UseShellExecute = true
        };
        Process.Start(startInfo);
    }

    internal static string GetDefaultHelpRoot()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (string.IsNullOrWhiteSpace(localAppData))
            localAppData = Path.GetTempPath();
        return Path.Combine(localAppData, "ExpertExport", "help", HelpVersion);
    }

    internal static string GetHelpLaunchUri(string helpRoot, string topic)
    {
        var path = MaterializeHelp(helpRoot);
        var normalized = NormalizeTopic(topic);
        var uri = new Uri(path).AbsoluteUri;
        if (!string.IsNullOrEmpty(normalized))
            uri += "#" + Uri.EscapeDataString(normalized);
        return uri;
    }
    internal static string GetHelpUri(string helpRoot, string topic)
    {
        var path = MaterializeHelp(helpRoot);
        var normalized = NormalizeTopic(topic);
        return string.IsNullOrEmpty(normalized)
            ? path
            : path + "#" + Uri.EscapeDataString(normalized);
    }

    internal static string MaterializeHelp(string helpRoot)
    {
        if (string.IsNullOrWhiteSpace(helpRoot))
            throw new ArgumentException("Help root is required.", nameof(helpRoot));

        var assembly = typeof(HelpService).Assembly;
        using var stream = assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException("Embedded help content was not found.");
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var content = reader.ReadToEnd();

        Directory.CreateDirectory(helpRoot);
        var path = Path.Combine(helpRoot, "index.html");
        if (!File.Exists(path) || !string.Equals(File.ReadAllText(path), content, StringComparison.Ordinal))
            File.WriteAllText(path, content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        return path;
    }

    internal static string NormalizeTopic(string? topic)
    {
        var value = (topic ?? string.Empty).Trim().ToLowerInvariant();
        return value switch
        {
            "" or "fullhelp" or "full-help" or "quickstart" or "quick-start" => "quick-start",
            "shortcuts" or "shortcut" => "shortcuts",
            "troubleshooting" or "trouble" => "troubleshooting",
            "naming" or "names" => "naming",
            "formats" or "format" => "formats",
            "presets" or "preset" or "settings" => "presets",
            "faq" or "questions" => "faq",
            "privacy" or "offline" => "privacy",
            "evidence" or "limits" => "evidence",
            _ => "quick-start"
        };
    }
}
