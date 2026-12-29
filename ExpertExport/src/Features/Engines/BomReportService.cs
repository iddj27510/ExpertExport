using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using InventorExport.Core.Platform;

namespace InventorExport.Engines;

public sealed class BomReportInput
{
    public ExportCandidate Candidate { get; set; } = new();

    public string OutputPath { get; set; } = string.Empty;

    public string ExportStatus { get; set; } = "Ready";

    public string VerifyStatus { get; set; } = "Not verified";
}

public sealed class BomReportRow
{
    public string SourcePath { get; set; } = string.Empty;
    public string OutputPath { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Material { get; set; } = string.Empty;
    public double ThicknessMm { get; set; }
    public string ThicknessDisplay { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
    public string ModelState { get; set; } = string.Empty;
    public string OccurrencePath { get; set; } = string.Empty;
    public string OccurrenceName { get; set; } = string.Empty;
    public string ParentAssemblyPath { get; set; } = string.Empty;
    public bool IsExternalReference { get; set; }
    public string ScopeRoot { get; set; } = string.Empty;
    public string ExportStatus { get; set; } = "Ready";
    public string VerifyStatus { get; set; } = "Not verified";
}

public sealed class BomReportSummaryGroup
{
    public BomReportSummaryGroup(string key, int candidateCount, int totalQuantity)
    {
        Key = key;
        CandidateCount = candidateCount;
        TotalQuantity = totalQuantity;
    }

    public string Key { get; }
    public int CandidateCount { get; }
    public int TotalQuantity { get; }
}

public sealed class BomReport
{
    private static readonly string[] CsvHeaders =
    {
        "SourcePath", "OutputPath", "DisplayName", "Material", "ThicknessMm", "ThicknessDisplay",
        "Quantity", "ModelState", "OccurrencePath", "OccurrenceName", "ParentAssemblyPath",
        "IsExternalReference", "ScopeRoot", "ExportStatus", "VerifyStatus"
    };

    public BomReport(IEnumerable<BomReportRow> rows, DateTimeOffset generatedUtc)
    {
        Rows = rows.ToList().AsReadOnly();
        GeneratedUtc = generatedUtc;
        ByScopeRoot = Group(Rows, row => row.ScopeRoot);
        BySourceFolder = Group(Rows, row => SourceFolder(row.SourcePath));
        ByMaterial = Group(Rows, row => row.Material);
    }

    public IReadOnlyList<BomReportRow> Rows { get; }
    public DateTimeOffset GeneratedUtc { get; }
    public int TotalCandidates => Rows.Count;
    public int TotalQuantity => Rows.Sum(row => row.Quantity);
    public IReadOnlyList<BomReportSummaryGroup> ByScopeRoot { get; }
    public IReadOnlyList<BomReportSummaryGroup> BySourceFolder { get; }
    public IReadOnlyList<BomReportSummaryGroup> ByMaterial { get; }

    public string ToCsv()
    {
        var builder = new StringBuilder();
        builder.AppendLine(string.Join(",", CsvHeaders));
        foreach (var row in Rows)
        {
            builder.AppendLine(string.Join(",",
                Csv(row.SourcePath), Csv(row.OutputPath), Csv(row.DisplayName), Csv(row.Material),
                row.ThicknessMm.ToString("0.###", CultureInfo.InvariantCulture), Csv(row.ThicknessDisplay),
                row.Quantity.ToString(CultureInfo.InvariantCulture), Csv(row.ModelState),
                Csv(row.OccurrencePath), Csv(row.OccurrenceName), Csv(row.ParentAssemblyPath),
                row.IsExternalReference ? "True" : "False", Csv(row.ScopeRoot),
                Csv(row.ExportStatus), Csv(row.VerifyStatus)));
        }
        return builder.ToString();
    }

    public string ToJson()
    {
        var builder = new StringBuilder();
        builder.AppendLine("{");
        builder.AppendLine("  \"generatedUtc\": \"" + Json(GeneratedUtc.ToString("O")) + "\",");
        builder.AppendLine("  \"totalCandidates\": " + TotalCandidates.ToString(CultureInfo.InvariantCulture) + ",");
        builder.AppendLine("  \"totalQuantity\": " + TotalQuantity.ToString(CultureInfo.InvariantCulture) + ",");
        AppendGroups(builder, "byScopeRoot", ByScopeRoot);
        builder.AppendLine(",");
        AppendGroups(builder, "bySourceFolder", BySourceFolder);
        builder.AppendLine(",");
        AppendGroups(builder, "byMaterial", ByMaterial);
        builder.AppendLine(",");
        builder.AppendLine("  \"rows\": [");
        for (var index = 0; index < Rows.Count; index++)
        {
            var row = Rows[index];
            builder.AppendLine("    {");
            builder.AppendLine("      \"sourcePath\": \"" + Json(row.SourcePath) + "\",");
            builder.AppendLine("      \"outputPath\": \"" + Json(row.OutputPath) + "\",");
            builder.AppendLine("      \"displayName\": \"" + Json(row.DisplayName) + "\",");
            builder.AppendLine("      \"material\": \"" + Json(row.Material) + "\",");
            builder.AppendLine("      \"thicknessMm\": " + row.ThicknessMm.ToString("0.###", CultureInfo.InvariantCulture) + ",");
            builder.AppendLine("      \"thicknessDisplay\": \"" + Json(row.ThicknessDisplay) + "\",");
            builder.AppendLine("      \"quantity\": " + row.Quantity.ToString(CultureInfo.InvariantCulture) + ",");
            builder.AppendLine("      \"modelState\": \"" + Json(row.ModelState) + "\",");
            builder.AppendLine("      \"occurrencePath\": \"" + Json(row.OccurrencePath) + "\",");
            builder.AppendLine("      \"occurrenceName\": \"" + Json(row.OccurrenceName) + "\",");
            builder.AppendLine("      \"parentAssemblyPath\": \"" + Json(row.ParentAssemblyPath) + "\",");
            builder.AppendLine("      \"isExternalReference\": " + (row.IsExternalReference ? "true" : "false") + ",");
            builder.AppendLine("      \"scopeRoot\": \"" + Json(row.ScopeRoot) + "\",");
            builder.AppendLine("      \"exportStatus\": \"" + Json(row.ExportStatus) + "\",");
            builder.AppendLine("      \"verifyStatus\": \"" + Json(row.VerifyStatus) + "\"");
            builder.Append("    }");
            if (index < Rows.Count - 1) builder.Append(',');
            builder.AppendLine();
        }
        builder.AppendLine("  ]");
        builder.Append('}');
        return builder.ToString();
    }

    private static IReadOnlyList<BomReportSummaryGroup> Group(IEnumerable<BomReportRow> rows,
        Func<BomReportRow, string> keySelector)
    {
        return rows
            .GroupBy(row => string.IsNullOrWhiteSpace(keySelector(row)) ? "(none)" : keySelector(row),
                StringComparer.OrdinalIgnoreCase)
            .OrderBy(group => group.Key, StringComparer.OrdinalIgnoreCase)
            .Select(group => new BomReportSummaryGroup(group.Key, group.Count(), group.Sum(row => row.Quantity)))
            .ToArray();
    }

    private static string SourceFolder(string sourcePath)
    {
        if (string.IsNullOrWhiteSpace(sourcePath))
            return string.Empty;
        try { return PortablePath.GetDirectoryName(sourcePath); }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return string.Empty;
        }
    }

    private static void AppendGroups(StringBuilder builder, string propertyName,
        IReadOnlyList<BomReportSummaryGroup> groups)
    {
        builder.Append("  \"" + propertyName + "\": [");
        for (var index = 0; index < groups.Count; index++)
        {
            var group = groups[index];
            builder.Append("{\"key\":\"" + Json(group.Key) + "\",\"candidateCount\":" +
                           group.CandidateCount.ToString(CultureInfo.InvariantCulture) + ",\"totalQuantity\":" +
                           group.TotalQuantity.ToString(CultureInfo.InvariantCulture) + "}");
            if (index < groups.Count - 1) builder.Append(',');
        }
        builder.Append(']');
    }

    private static string Csv(string value)
    {
        var text = value ?? string.Empty;
        return text.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0
            ? "\"" + text.Replace("\"", "\"\"") + "\""
            : text;
    }

    private static string Json(string value)
    {
        var builder = new StringBuilder((value ?? string.Empty).Length);
        foreach (var character in value ?? string.Empty)
        {
            switch (character)
            {
                case '"': builder.Append("\\\""); break;
                case '\\': builder.Append("\\\\"); break;
                case '\b': builder.Append("\\b"); break;
                case '\f': builder.Append("\\f"); break;
                case '\n': builder.Append("\\n"); break;
                case '\r': builder.Append("\\r"); break;
                case '\t': builder.Append("\\t"); break;
                default:
                    builder.Append(character < 0x20
                        ? "\\u" + ((int)character).ToString("x4", CultureInfo.InvariantCulture)
                        : character.ToString());
                    break;
            }
        }
        return builder.ToString();
    }
}

public static class BomReportService
{
    public static BomReport Build(IEnumerable<BomReportInput> inputs, DateTimeOffset? generatedUtc = null)
    {
        if (inputs is null)
            throw new ArgumentNullException(nameof(inputs));
        var rows = inputs.Select(input =>
        {
            if (input?.Candidate is null)
                throw new ArgumentException("BOM input and candidate are required.", nameof(inputs));
            var candidate = input.Candidate;
            return new BomReportRow
            {
                SourcePath = candidate.FullPath,
                OutputPath = input.OutputPath,
                DisplayName = candidate.DisplayName,
                Material = candidate.Material,
                ThicknessMm = candidate.ThicknessMm,
                ThicknessDisplay = candidate.ThicknessDisplay,
                Quantity = candidate.Qty,
                ModelState = candidate.ModelState,
                OccurrencePath = candidate.OccurrencePath,
                OccurrenceName = candidate.OccurrenceName,
                ParentAssemblyPath = candidate.ParentAssemblyPath,
                IsExternalReference = candidate.IsExternalReference,
                ScopeRoot = candidate.ScopeRoot,
                ExportStatus = input.ExportStatus,
                VerifyStatus = input.VerifyStatus
            };
        }).ToArray();
        return new BomReport(rows, generatedUtc ?? DateTimeOffset.UtcNow);
    }
}
