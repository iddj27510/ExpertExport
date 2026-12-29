using System;
using System.IO;

namespace InventorExport.Engines;

/// <summary>Creates queue snapshots from automation profiles without Inventor dependencies.</summary>
public static class AutomationJobFactory
{
    public static ExportQueueItem Create(AutomationProfile profile, string sourcePath)
    {
        if (profile is null) throw new ArgumentNullException(nameof(profile));
        if (string.IsNullOrWhiteSpace(sourcePath)) throw new ArgumentException("Source path is required.", nameof(sourcePath));
        var normalizedFormat = profile.Format?.Trim().ToUpperInvariant();
        var format = normalizedFormat switch
        {
            "STEP" or "STEP AP214" => "STEP",
            "PDF" => "PDF",
            "STL" => "STL",
            _ => "DXF"
        };
        return new ExportQueueItem
        {
            SourcePath = sourcePath,
            DisplayName = Path.GetFileNameWithoutExtension(sourcePath),
            OutputFolder = profile.OutputFolder.Trim().Trim('"'),
            FileNameTemplate = string.IsNullOrWhiteSpace(profile.FileNameTemplate) ? "{doc:Name}" : profile.FileNameTemplate,
            Format = format,
            TargetLengthUnit = string.IsNullOrWhiteSpace(profile.TargetLengthUnit) ? "Document units" : profile.TargetLengthUnit,
            CollisionMode = "VERSION",
            DxfVersion = "2018",
            KeepFlatPattern = false,
            OuterProfileLayer = "0",
            InteriorProfilesLayer = "0",
            ModelState = string.Empty,
            AutomationProfileId = profile.Id,
            DeliveryMode = string.Equals(profile.DeliveryMode, "ZIP", StringComparison.OrdinalIgnoreCase) ? "ZIP" : "NONE",
            PackageName = profile.PackageName,
            DeliveryGroupId = profile.Id
        };
    }
}
