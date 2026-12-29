using System;
using System.IO;
using System.Linq;

namespace InventorExport.Core;

/// <summary>Serializable export preset. Paths and templates are user-controlled values.</summary>
public sealed class ExportPreset
{
    public string Name { get; set; } = string.Empty;
    public string OutputFolder { get; set; } = string.Empty;
    public string FileNameTemplate { get; set; } = "{doc:Name}";
    public string CollisionMode { get; set; } = "VERSION";
    public string DxfVersion { get; set; } = "2018";
    public string ExportFormat { get; set; } = "DXF";
    public string TargetLengthUnit { get; set; } = "Document units";
    public string ZipCompression { get; set; } = "OPTIMAL";

    public string OuterProfileLayer { get; set; } = "0";

    public string InteriorProfilesLayer { get; set; } = "0";
    public bool KeepFlatPattern { get; set; }
    public string SourceMode { get; set; } = "SMART";
    public string SourceFolder { get; set; } = string.Empty;
    public bool IncludeSubfolders { get; set; }
    public bool IncludeAssemblies { get; set; }
    public bool AutoCollect { get; set; } = true;
    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>Returns an isolated copy so callers cannot mutate stored state.</summary>
    public ExportPreset Clone() => (ExportPreset)MemberwiseClone();

    public override string ToString() => Name ?? string.Empty;

    /// <summary>Validates values that are unsafe or ambiguous when a preset is applied.</summary>
    public void Validate()
    {
        Name = (Name ?? string.Empty).Trim();
        if (Name.Length is < 1 or > 64)
            throw new ArgumentException("Preset name must contain 1 to 64 characters.", nameof(Name));
        if (Name.IndexOfAny(new[] { '<', '>', ':', '"', '/', '\\', '|', '?', '*' }) >= 0 ||
            Name.Any(char.IsControl))
            throw new ArgumentException("Preset name contains invalid filename characters.", nameof(Name));

        FileNameTemplate = (FileNameTemplate ?? string.Empty).Trim();
        if (FileNameTemplate.Length is < 1 or > 512)
            throw new ArgumentException("Filename template must contain 1 to 512 characters.", nameof(FileNameTemplate));

        CollisionMode = (CollisionMode ?? string.Empty).Trim().ToUpperInvariant();
        if (CollisionMode is not ("VERSION" or "SKIP"))
            throw new ArgumentException("Collision mode must be VERSION or SKIP.", nameof(CollisionMode));

        SourceMode = (SourceMode ?? string.Empty).Trim().ToUpperInvariant();
        if (SourceMode is not ("SMART" or "ACTIVE" or "FOLDER"))
            throw new ArgumentException("Source mode must be SMART, ACTIVE or FOLDER.", nameof(SourceMode));

        DxfVersion = (DxfVersion ?? string.Empty).Trim().ToUpperInvariant();
        if (DxfVersion.Length is < 1 or > 16)
            throw new ArgumentException("DXF version must contain 1 to 16 characters.", nameof(DxfVersion));
        ExportFormat = (ExportFormat ?? string.Empty).Trim().ToUpperInvariant();
        if (ExportFormat is not ("DXF" or "STEP" or "PDF" or "STL"))
            throw new ArgumentException("Export format must be DXF, STEP, PDF or STL.", nameof(ExportFormat));

        TargetLengthUnit = (TargetLengthUnit ?? string.Empty).Trim();
        if (TargetLengthUnit.Length == 0)
            TargetLengthUnit = "Document units";
        if (TargetLengthUnit is not ("Document units" or "Millimeter" or "Centimeter" or "Meter" or "Inch" or "Foot"))
            throw new ArgumentException("Target length unit is not supported.", nameof(TargetLengthUnit));

        ZipCompression = (ZipCompression ?? string.Empty).Trim().ToUpperInvariant();
        if (ZipCompression is not ("OPTIMAL" or "FASTEST" or "NONE"))
            throw new ArgumentException("ZIP compression must be OPTIMAL, FASTEST or NONE.", nameof(ZipCompression));

        OuterProfileLayer = NormalizeLayerName(OuterProfileLayer, nameof(OuterProfileLayer));
        InteriorProfilesLayer = NormalizeLayerName(InteriorProfilesLayer, nameof(InteriorProfilesLayer));

        OutputFolder = (OutputFolder ?? string.Empty).Trim().Trim('"');
        SourceFolder = (SourceFolder ?? string.Empty).Trim().Trim('"');
        if (UpdatedAtUtc == default)
            UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    private static string NormalizeLayerName(string? value, string propertyName)
    {
        var trimmed = (value ?? string.Empty).Trim();
        if (trimmed.Length == 0)
            return "0";
        if (trimmed.Length > 64)
            throw new ArgumentException($"{propertyName} must contain at most 64 characters.", propertyName);
        foreach (var character in trimmed)
        {
            if (!char.IsLetterOrDigit(character) && character is not ('_' or '-' or '.' or ' '))
                throw new ArgumentException($"{propertyName} contains unsupported characters.", propertyName);
        }
        return trimmed;
    }
}