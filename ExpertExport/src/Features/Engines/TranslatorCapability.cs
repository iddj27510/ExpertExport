using System;
using System.Collections.Generic;
using System.Linq;

namespace InventorExport.Engines;

/// <summary>Truthful runtime state for one export format.</summary>
public enum CapabilityState
{
    Unknown,
    Available,
    Unavailable
}

/// <summary>Runtime capability result for one export format.</summary>
public sealed class ExportFormatCapability
{
    public ExportFormat Format { get; set; }
    public CapabilityState State { get; set; } = CapabilityState.Unknown;
    public string Reason { get; set; } = "Capability has not been probed.";
    public string TranslatorAddInId { get; set; } = string.Empty;
    public IReadOnlyList<string> FileExtensions { get; set; } = Array.Empty<string>();
    public string DetectionSource { get; set; } = string.Empty;
}

/// <summary>Immutable snapshot of translator capabilities captured from the live Inventor host.</summary>
public sealed class TranslatorCapabilitySnapshot
{
    public DateTimeOffset CapturedUtc { get; set; }
    public bool IsCaptured { get; set; }
    public IReadOnlyList<TranslatorAddInInfo> Translators { get; set; } = Array.Empty<TranslatorAddInInfo>();
    public IReadOnlyList<ExportFormatCapability> Formats { get; set; } = Array.Empty<ExportFormatCapability>();
    public IReadOnlyList<string> Warnings { get; set; } = Array.Empty<string>();

    public static TranslatorCapabilitySnapshot Unknown()
    {
        return new TranslatorCapabilitySnapshot
        {
            Formats = new[] { ExportFormat.Pdf, ExportFormat.Dxf, ExportFormat.Step, ExportFormat.Stl }
                .Select(format => new ExportFormatCapability { Format = format })
                .ToArray()
        };
    }

    public ExportFormatCapability? Find(ExportFormat format) =>
        Formats.FirstOrDefault(item => item.Format == format);

    public bool IsAvailable(ExportFormat format) => Find(format)?.State == CapabilityState.Available;

    public string GetReason(ExportFormat format) =>
        Find(format)?.Reason ?? "Format capability is unknown.";

    public IReadOnlyList<ExportFormat> GetAvailableFormats() =>
        Formats.Where(item => item.State == CapabilityState.Available).Select(item => item.Format).ToArray();

    public string GetReport()
    {
        var lines = new List<string>
        {
            "TRANSLATOR CAPABILITIES",
            "Captured UTC: " + (CapturedUtc == default ? "UNKNOWN" : CapturedUtc.ToString("O")),
            "Runtime enumeration: " + (IsCaptured ? "CAPTURED" : "NOT_CAPTURED")
        };
        foreach (var format in Formats)
        {
            lines.Add(format.Format + ": " + format.State +
                      " | source=" + (string.IsNullOrWhiteSpace(format.DetectionSource) ? "UNKNOWN" : format.DetectionSource) +
                      " | translator=" + (string.IsNullOrWhiteSpace(format.TranslatorAddInId) ? "NONE" : format.TranslatorAddInId) +
                      " | extensions=" + (format.FileExtensions.Count == 0 ? "NONE" : string.Join(",", format.FileExtensions)) +
                      " | reason=" + format.Reason);
        }
        foreach (var warning in Warnings)
            lines.Add("WARNING: " + warning);
        return string.Join(Environment.NewLine, lines);
    }
}

/// <summary>Non-sensitive information about one Inventor TranslatorAddIn.</summary>
public sealed class TranslatorAddInInfo
{
    public string AddInId { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public IReadOnlyList<string> FileExtensions { get; set; } = Array.Empty<string>();
    public bool HasSaveCopyAsOptionsMember { get; set; }
}
