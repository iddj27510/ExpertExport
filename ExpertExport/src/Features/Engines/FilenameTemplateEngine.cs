using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace InventorExport.Engines;

/// <summary>Resolves supported template tokens without Inventor types or geometry dependencies.</summary>
public sealed class FilenameTemplateEngine
{
    private static readonly Dictionary<string, string> Aliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["PartNumber"] = "Part Number",
        ["PartName"] = "Part Name",
        ["DocumentName"] = "Document Name",
        ["Revision"] = "Revision",
        ["DesignStatus"] = "Design Status",
        ["UserStatus"] = "User Status"
    };

    public FilenameResolution ResolveWithDiagnostics(string? template, DocumentTemplateContext context)
    {
        if (context is null)
            throw new ArgumentNullException(nameof(context));
        var resolved = ResolveCore(template, context, out var unresolved, out _);
        var fileName = SanitizeFileName(resolved);
        var fallback = string.IsNullOrWhiteSpace(fileName);
        if (fallback)
            fileName = SanitizeFileName(context.DocumentName);
        return new FilenameResolution(fileName, unresolved, fallback);
    }

    public string ResolveText(string? template, DocumentTemplateContext context)
    {
        if (context is null)
            throw new ArgumentNullException(nameof(context));
        return ResolveCore(template, context, out _, out _);
    }

    private static string ResolveCore(string? template, DocumentTemplateContext context,
        out int unresolved, out bool usedDocumentFallback)
    {
        unresolved = 0;
        usedDocumentFallback = false;
        template ??= "{doc:Name}";
        var result = new StringBuilder(template.Length);

        for (var index = 0; index < template.Length;)
        {
            var character = template[index];
            if (character == '{' && index + 1 < template.Length && template[index + 1] == '{')
            {
                result.Append('{');
                index += 2;
                continue;
            }
            if (character == '}' && index + 1 < template.Length && template[index + 1] == '}')
            {
                result.Append('}');
                index += 2;
                continue;
            }
            if (character != '{')
            {
                result.Append(character);
                index++;
                continue;
            }

            var close = template.IndexOf('}', index + 1);
            if (close < 0)
            {
                unresolved++;
                break;
            }

            var token = template.Substring(index + 1, close - index - 1).Trim();
            var separator = token.IndexOf(':');
            var name = (separator < 0 ? token : token.Substring(0, separator)).Trim();
            var argument = separator < 0 ? string.Empty : token.Substring(separator + 1).Trim();
            if (!TryResolveToken(name, argument, context, out var value))
                unresolved++;
            result.Append(value);
            index = close + 1;
        }
        return result.ToString();
    }

    private static bool TryResolveToken(string name, string argument, DocumentTemplateContext context, out string value)
    {
        value = string.Empty;
        if (string.Equals(name, "doc", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(argument, "Name", StringComparison.OrdinalIgnoreCase))
        {
            value = Path.GetFileNameWithoutExtension(context.DocumentName);
            return true;
        }
        if (string.Equals(name, "prop", StringComparison.OrdinalIgnoreCase))
            return TryResolveProperty(context.Properties, argument, out value);
        if (string.Equals(name, "custom", StringComparison.OrdinalIgnoreCase))
            return TryResolveProperty(context.CustomProperties, argument, out value);
        if (string.Equals(name, "user", StringComparison.OrdinalIgnoreCase))
        {
            value = context.UserName;
            return true;
        }
        if (string.Equals(name, "machine", StringComparison.OrdinalIgnoreCase))
        {
            value = context.MachineName;
            return true;
        }
        if (string.Equals(name, "counter", StringComparison.OrdinalIgnoreCase))
        {
            var format = string.IsNullOrWhiteSpace(argument) ? "000" : argument;
            value = context.Counter.ToString(format, CultureInfo.InvariantCulture);
            return true;
        }
        if (string.Equals(name, "date", StringComparison.OrdinalIgnoreCase))
        {
            var format = string.IsNullOrWhiteSpace(argument) || argument.Equals("iso", StringComparison.OrdinalIgnoreCase)
                ? "yyyy-MM-dd" : argument;
            value = context.UtcNow.ToString(format, CultureInfo.InvariantCulture);
            return true;
        }
        if (string.Equals(name, "time", StringComparison.OrdinalIgnoreCase))
        {
            var format = argument.Equals("hhmmss", StringComparison.OrdinalIgnoreCase)
                ? "HHmmss"
                : string.IsNullOrWhiteSpace(argument) || argument.Equals("iso", StringComparison.OrdinalIgnoreCase)
                    ? "HH-mm-ss" : argument;
            value = context.UtcNow.ToString(format, CultureInfo.InvariantCulture);
            return true;
        }
        if (string.Equals(name, "occ", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(name, "occurrence", StringComparison.OrdinalIgnoreCase))
        {
            if (string.Equals(argument, "Path", StringComparison.OrdinalIgnoreCase))
            {
                value = context.OccurrencePath;
                return true;
            }
            if (string.Equals(argument, "Name", StringComparison.OrdinalIgnoreCase))
            {
                value = string.IsNullOrWhiteSpace(context.OccurrenceName)
                    ? context.OccurrencePath
                    : context.OccurrenceName;
                return true;
            }
            return false;
        }
        if (string.Equals(name, "qty", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(name, "quantity", StringComparison.OrdinalIgnoreCase))
        {
            var format = string.IsNullOrWhiteSpace(argument) ? "0" : argument;
            value = context.Quantity.ToString(format, CultureInfo.InvariantCulture);
            return true;
        }
        if (string.Equals(name, "scope", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(argument, "Root", StringComparison.OrdinalIgnoreCase))
        {
            value = context.ScopeRoot;
            return true;
        }
        if (string.Equals(name, "format", StringComparison.OrdinalIgnoreCase) &&
            !string.IsNullOrWhiteSpace(context.Format))
        {
            value = context.Format;
            return true;
        }
        if (string.Equals(name, "thickness", StringComparison.OrdinalIgnoreCase) &&
            !string.IsNullOrWhiteSpace(context.Thickness))
        {
            value = context.Thickness;
            return true;
        }
        if (string.Equals(name, "sheet", StringComparison.OrdinalIgnoreCase))
        {
            if (string.Equals(argument, "Number", StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(context.SheetNumber))
            {
                value = context.SheetNumber;
                return true;
            }
            if (string.Equals(argument, "Name", StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(context.SheetName))
            {
                value = context.SheetName;
                return true;
            }
        }
        if (string.Equals(name, "SheetNumber", StringComparison.OrdinalIgnoreCase) &&
            !string.IsNullOrWhiteSpace(context.SheetNumber))
        {
            value = context.SheetNumber;
            return true;
        }
        if (string.Equals(name, "SheetName", StringComparison.OrdinalIgnoreCase) &&
            !string.IsNullOrWhiteSpace(context.SheetName))
        {
            value = context.SheetName;
            return true;
        }
        if (TryResolveProperty(context.Properties, name, out value))
            return true;
        if (TryResolveProperty(context.CustomProperties, name, out value))
            return true;
        return false;
    }

    private static bool TryResolveProperty(IDictionary<string, string> source, string requested, out string value)
    {
        value = string.Empty;
        if (string.IsNullOrWhiteSpace(requested))
            return false;

        // Resolution 1: exact, case-sensitive property name.
        foreach (var pair in source)
        {
            if (pair.Key != requested)
                continue;
            value = pair.Value ?? string.Empty;
            return true;
        }

        // Resolution 2: known alias.
        if (Aliases.TryGetValue(requested, out var alias) && source.TryGetValue(alias, out var aliasValue))
        {
            value = aliasValue ?? string.Empty;
            return true;
        }

        // Resolution 3: normalized comparison without spaces.
        var normalized = requested.Replace(" ", string.Empty);
        foreach (var pair in source)
        {
            if (!string.Equals(pair.Key.Replace(" ", string.Empty), normalized, StringComparison.OrdinalIgnoreCase))
                continue;
            value = pair.Value ?? string.Empty;
            return true;
        }
        return false;
    }

    private static string SanitizeFileName(string name)
    {
        var invalid = new[] { '<', '>', ':', '"', '/', '\\', '|', '?', '*' }
            .Concat(Enumerable.Range(0, 32).Select(value => (char)value)).Distinct().ToArray();
        var builder = new StringBuilder(name.Length);
        foreach (var character in name)
            builder.Append(invalid.Contains(character) ? '_' : character);

        var result = builder.ToString();
        while (result.IndexOf("__", StringComparison.Ordinal) >= 0)
            result = result.Replace("__", "_");
        result = result.Trim('_', '.', ' ');

        var reserved = new[] { "CON", "PRN", "AUX", "NUL" }
            .Concat(Enumerable.Range(1, 9).Select(number => "COM" + number.ToString(CultureInfo.InvariantCulture)))
            .Concat(Enumerable.Range(1, 9).Select(number => "LPT" + number.ToString(CultureInfo.InvariantCulture)));
        var reservedName = result.IndexOf('.') >= 0 ? result.Substring(0, result.IndexOf('.')) : result;
        if (reserved.Contains(reservedName, StringComparer.OrdinalIgnoreCase))
            result = "_" + result;
        return result.Length <= RuntimeLimits.MaxFileNameLength ? result : result.Substring(0, RuntimeLimits.MaxFileNameLength).TrimEnd('_', '.', ' ');
    }
}
