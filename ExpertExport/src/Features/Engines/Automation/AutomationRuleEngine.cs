using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using InventorExport.Core;
using InventorExport.Core.Platform;

namespace InventorExport.Engines;

/// <summary>Deterministic include/exclude rules for local automation profiles.</summary>
public static class AutomationRuleEngine
{
    public static IReadOnlyList<AutomationMatch> EvaluateFolder(AutomationProfile profile)
    {
        if (profile is null) throw new ArgumentNullException(nameof(profile));
        if (string.IsNullOrWhiteSpace(profile.InputFolder))
            return Array.Empty<AutomationMatch>();
        if (!Directory.Exists(profile.InputFolder))
            throw new DirectoryNotFoundException("Automation input folder does not exist: " + profile.InputFolder);

        return SafeFileEnumeration.EnumerateFiles(profile.InputFolder, "*", profile.IncludeSubfolders)
            .Where(IsSupported)
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .Select(path => new AutomationMatch
            {
                SourcePath = path,
                Matched = IsMatch(path, profile),
                Reason = IsMatch(path, profile) ? "Matched automation rules." : "Excluded by automation rules."
            })
            .ToArray();
    }

    // SEC-11 follow-up: bound enumeration before sorting so a huge folder cannot
    // allocate an unbounded match list. Returns maxMatches + 1 entries when truncated.
    public static IReadOnlyList<AutomationMatch> EvaluateFolder(AutomationProfile profile, int maxMatches)
    {
        if (profile is null) throw new ArgumentNullException(nameof(profile));
        if (maxMatches < 0) throw new ArgumentOutOfRangeException(nameof(maxMatches));
        if (string.IsNullOrWhiteSpace(profile.InputFolder))
            return Array.Empty<AutomationMatch>();
        if (!Directory.Exists(profile.InputFolder))
            throw new DirectoryNotFoundException("Automation input folder does not exist: " + profile.InputFolder);

        var take = maxMatches == int.MaxValue ? int.MaxValue : maxMatches + 1;
        return SafeFileEnumeration.EnumerateFiles(profile.InputFolder, "*", profile.IncludeSubfolders)
            .Where(path => IsSupported(path) && IsMatch(path, profile))
            .Take(take)
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .Select(path => new AutomationMatch
            {
                SourcePath = path,
                Matched = true,
                Reason = "Matched automation rules."
            })
            .ToArray();
    }

    public static bool IsMatch(string path, AutomationProfile profile)
    {
        if (profile is null) throw new ArgumentNullException(nameof(profile));
        if (!IsSupported(path)) return false;
        var include = string.IsNullOrWhiteSpace(profile.IncludePattern) ? "*" : profile.IncludePattern.Trim();
        var exclude = string.IsNullOrWhiteSpace(profile.ExcludePattern) ? string.Empty : profile.ExcludePattern.Trim();
        if (!WildcardMatch(Path.GetFileName(path), include)) return false;
        if (!string.IsNullOrEmpty(exclude) && WildcardMatch(Path.GetFileName(path), exclude)) return false;
        return true;
    }

    public static bool IsSupported(string path)
    {
        return DocumentExtensions.IsPartOrAssembly(path);
    }

    private static bool WildcardMatch(string input, string pattern)
    {
        if (string.IsNullOrEmpty(pattern) || pattern == "*") return true;
        var regex = "^" + Regex.Escape(pattern).Replace("\\*", ".*").Replace("\\?", ".") + "$";
        return Regex.IsMatch(input ?? string.Empty, regex, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }
}

public sealed class AutomationMatch
{
    public string SourcePath { get; set; } = string.Empty;
    public bool Matched { get; set; }
    public string Reason { get; set; } = string.Empty;
}
