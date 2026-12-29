using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace InventorExport.Engines;

public sealed class ExportPlanPreviewItem
{
    public string SourcePath { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string OutputPath { get; set; } = string.Empty;
    public string Status { get; set; } = "Planned";
    public string Message { get; set; } = string.Empty;
    public ExportDiffKind DiffKind { get; set; }
    public bool ExistingOutput { get; set; }
    public string ExistingOutputAction { get; set; } = string.Empty;
}

public sealed class ExportPlanPreview
{
    public string OutputFolder { get; set; } = string.Empty;
    public string FileNameTemplate { get; set; } = string.Empty;
    public ExportFormat Format { get; set; }
    public CollisionMode CollisionMode { get; set; }
    public OutputLayoutMode OutputLayout { get; set; }
    public DocumentLengthUnit? TargetLengthUnit { get; set; }
    public string TargetLengthUnitDisplay => TargetLengthUnit?.ToString() ?? "Document units";
    public bool KeepFlatPattern { get; set; }
    public string DxfVersion { get; set; } = string.Empty;
    public string OuterProfileLayer { get; set; } = string.Empty;
    public string InteriorProfilesLayer { get; set; } = string.Empty;
    public IReadOnlyList<ExportPlanPreviewItem> Items { get; set; } = Array.Empty<ExportPlanPreviewItem>();
    public int PlannedCount => Items.Count(item => item.Status == "Planned");
    public int SkippedCount => Items.Count(item => item.Status == "Skipped");
    public int ErrorCount => Items.Count(item => item.Status == "Error");
    public int ExistingOutputCount => Items.Count(item => item.ExistingOutput);
    public bool CanContinue => ErrorCount == 0 && PlannedCount > 0;
    public string SizeEstimate => "Not available before export.";
    public string TimeEstimate => "Not available before export.";
}

public static class ExportPlanPreviewBuilder
{
    public static ExportPlanPreview Build(IReadOnlyList<NamingPreviewItem> namingPlan,
        string outputFolder, string? fileNameTemplate, ExportFormat format, CollisionMode collisionMode,
        OutputLayoutMode outputLayoutMode, DocumentLengthUnit? targetLengthUnit, bool keepFlatPattern,
        string dxfVersion, string outerProfileLayer, string interiorProfilesLayer)
    {
        if (namingPlan is null) throw new ArgumentNullException(nameof(namingPlan));
        if (string.IsNullOrWhiteSpace(outputFolder)) throw new ArgumentException("Output folder is required.", nameof(outputFolder));

        var items = namingPlan.Select(item =>
        {
            var status = item.HasError ? "Error" : item.IsSkipped ? "Skipped" : "Planned";
            var existingOutput = !item.HasError && !item.IsSkipped &&
                                 !string.IsNullOrWhiteSpace(item.OutputPath) && File.Exists(item.OutputPath);
            var action = item.HasError
                ? "Fix naming error"
                : item.IsSkipped
                    ? "Skip existing file"
                    : !existingOutput
                        ? "New file"
                        : collisionMode == CollisionMode.Skip
                            ? "Skip existing file"
                            : "Create version";
            return new ExportPlanPreviewItem
            {
                SourcePath = item.SourcePath,
                DisplayName = item.OriginalDisplayName,
                OutputPath = item.OutputPath,
                Status = status,
                Message = item.HasError ? item.ErrorMessage : item.Message,
                DiffKind = item.DiffKind,
                ExistingOutput = existingOutput,
                ExistingOutputAction = action
            };
        }).ToArray();

        return new ExportPlanPreview
        {
            OutputFolder = outputFolder,
            FileNameTemplate = fileNameTemplate ?? "{doc:Name}",
            Format = format,
            CollisionMode = collisionMode,
            OutputLayout = outputLayoutMode,
            TargetLengthUnit = targetLengthUnit,
            KeepFlatPattern = keepFlatPattern,
            DxfVersion = dxfVersion,
            OuterProfileLayer = outerProfileLayer,
            InteriorProfilesLayer = interiorProfilesLayer,
            Items = items
        };
    }
}