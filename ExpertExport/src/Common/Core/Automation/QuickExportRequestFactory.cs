using System;
using System.IO;
using InventorExport.Core;

namespace InventorExport.Core.Automation;

/// <summary>Creates a normal automation job from the user's saved Quick Export settings.</summary>
public static class QuickExportRequestFactory
{
    public static AutomationJobRequest Create(UserSettings settings, string sourcePath)
    {
        if (settings is null)
            throw new ArgumentNullException(nameof(settings));
        if (string.IsNullOrWhiteSpace(sourcePath))
            throw new ArgumentException("A source document is required.", nameof(sourcePath));

        var fullPath = Path.GetFullPath(sourcePath.Trim().Trim('"'));
        if (!File.Exists(fullPath))
            throw new FileNotFoundException("Quick Export source document was not found.", fullPath);

        var outputFolder = settings.OutputFolder.Trim().Trim('"');
        if (string.IsNullOrWhiteSpace(outputFolder))
            throw new ArgumentException("Quick Export output folder is not configured.");

        var configuredFormat = settings.GetValue("ExportFormat", "DXF") ?? "DXF";
        var normalizedFormat = configuredFormat.Trim().ToUpperInvariant();
        var format = normalizedFormat switch
        {
            "STEP" or "STEP AP214" or "AP214" => "STEP",
            "PDF" => "PDF",
            "STL" => "STL",
            _ => "DXF"
        };
        var collisionMode = string.Equals(settings.CollisionMode, "SKIP", StringComparison.OrdinalIgnoreCase)
            ? "SKIP"
            : "VERSION";

        return new AutomationJobRequest
        {
            IdempotencyKey = "quick:" + Guid.NewGuid().ToString("N"),
            SourcePath = fullPath,
            OutputFolder = outputFolder,
            FileNameTemplate = settings.FileNameTemplate,
            Format = format,
            TargetLengthUnit = settings.GetValue("TargetLengthUnit", "Document units") ?? "Document units",
            CollisionMode = collisionMode,
            DxfVersion = settings.DxfVersion,
            KeepFlatPattern = settings.KeepFlatPattern,
            OuterProfileLayer = settings.OuterProfileLayer,
            InteriorProfilesLayer = settings.InteriorProfilesLayer,
            AutomationProfileId = "quick-export",
            DeliveryMode = "NONE"
        };
    }
}