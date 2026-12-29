using System;

namespace InventorExport.Engines;

/// <summary>Local-first automation profile. All paths are explicit and user-controlled.</summary>
public sealed class AutomationProfile
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = string.Empty;
    public string InputFolder { get; set; } = string.Empty;
    public string OutputFolder { get; set; } = string.Empty;
    public bool IncludeSubfolders { get; set; }
    public string IncludePattern { get; set; } = "*";
    public string ExcludePattern { get; set; } = string.Empty;
    public string Format { get; set; } = "DXF";
    public string TargetLengthUnit { get; set; } = "Document units";
    public string FileNameTemplate { get; set; } = "{doc:Name}";
    public string DeliveryMode { get; set; } = "NONE";
    public string PackageName { get; set; } = "ExpertExport-Package";
    public bool PrioritySupport { get; set; }
    public DateTimeOffset CreatedUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedUtc { get; set; } = DateTimeOffset.UtcNow;

    public AutomationProfile Clone()
    {
        return (AutomationProfile)MemberwiseClone();
    }
}
