using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InventorExport.Core;
using InventorExport.Core.Diagnostics;
using InventorExport.Core.History;

using Microsoft.Win32;
using System.Windows;
using InventorExport.Engines;
using InventorExport.Engines.Diagnostics;
using InventorExport.UI.Localization;
using InventorExport.UI.Automation;

namespace InventorExport.UI;

public sealed partial class MainViewModel
{
    private string BuildSessionSummary()
    {
        var selected = Candidates.Count(candidate => candidate.IsSelected);
        var exported = Candidates.Count(candidate =>
            string.Equals(candidate.ExportStatus, "Success", StringComparison.OrdinalIgnoreCase));
        var verified = Candidates.Count(candidate =>
            string.Equals(candidate.VerifyStatus, "Verified", StringComparison.OrdinalIgnoreCase));
        var skipped = Candidates.Count(candidate =>
            string.Equals(candidate.ExportStatus, "Skipped", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(candidate.VerifyStatus, "Skipped", StringComparison.OrdinalIgnoreCase));
        var failed = Candidates.Count(candidate =>
            string.Equals(candidate.ExportStatus, "Failed", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(candidate.VerifyStatus, "Failed", StringComparison.OrdinalIgnoreCase));
        var bom = BomReportService.Build(Candidates.Select(candidate => new BomReportInput
        {
            Candidate = candidate.Model,
            OutputPath = candidate.OutputPath,
            ExportStatus = candidate.ExportStatus,
            VerifyStatus = candidate.VerifyStatus
        }));

        var builder = new StringBuilder();
        builder.AppendLine(LocalizationService.Translate("EXPERT EXPORT - SESSION SUMMARY"));
        builder.AppendLine(LocalizationService.Format("Generated: {0}", DateTime.Now.ToString("O")));
        builder.AppendLine(LocalizationService.Format("Candidates: {0}", Candidates.Count));
        builder.AppendLine(LocalizationService.Format("Selected: {0}", selected));
        builder.AppendLine(LocalizationService.Format("Exported: {0}", exported));
        builder.AppendLine(LocalizationService.Format("Verified: {0}", verified));
        builder.AppendLine(LocalizationService.Format("Skipped: {0}", skipped));
        builder.AppendLine(LocalizationService.Format("Failed: {0}", failed));
        builder.AppendLine(LocalizationService.Format("BOM total quantity: {0}", bom.TotalQuantity));
        builder.AppendLine(LocalizationService.Format("Export result: {0}", ExportSummary));
        builder.AppendLine(LocalizationService.Format("Verify result: {0}", VerifySummary));
        if (!string.IsNullOrWhiteSpace(LastExportManifestPath))
            builder.AppendLine(LocalizationService.Format("Export manifest: {0}", LastExportManifestPath));
        if (_lastExportDuration is not null)
            builder.AppendLine(LocalizationService.Format("Export duration: {0}", _lastExportDuration.Value));
        if (_lastVerifyDuration is not null)
            builder.AppendLine(LocalizationService.Format("Verify duration: {0}", _lastVerifyDuration.Value));
        builder.AppendLine();
        AppendBomGroups(builder, LocalizationService.Translate("BY SCOPE ROOT"), bom.ByScopeRoot);
        builder.AppendLine();
        AppendBomGroups(builder, LocalizationService.Translate("BY SOURCE FOLDER"), bom.BySourceFolder);
        builder.AppendLine();
        AppendBomGroups(builder, LocalizationService.Translate("BY MATERIAL"), bom.ByMaterial);
        builder.AppendLine();
        builder.AppendLine(LocalizationService.Translate("OUTPUT FILES"));
        var outputs = Candidates.Where(candidate => !string.IsNullOrWhiteSpace(candidate.OutputPath)).ToList();
        if (outputs.Count == 0)
        {
            builder.AppendLine(LocalizationService.Translate("(none)"));
        }
        else
        {
            foreach (var row in outputs)
                builder.AppendLine($"[{row.ExportStatus}/{row.VerifyStatus}] {row.OutputPath}");
        }
        return builder.ToString().TrimEnd();
    }

    private static void AppendBomGroups(StringBuilder builder, string title,
        IReadOnlyList<BomReportSummaryGroup> groups)
    {
        builder.AppendLine(title);
        if (groups.Count == 0)
        {
            builder.AppendLine(LocalizationService.Translate("(none)"));
            return;
        }
        foreach (var group in groups)
            builder.AppendLine(LocalizationService.Format("{0} | candidates={1} | quantity={2}", group.Key, group.CandidateCount, group.TotalQuantity));
    }

    private void OpenExportManifest()
    {
        if (string.IsNullOrWhiteSpace(LastExportManifestPath) || !File.Exists(LastExportManifestPath))
            return;
        try
        {
            Process.Start(new ProcessStartInfo("explorer.exe", "/select,\"" + LastExportManifestPath + "\"")
            {
                UseShellExecute = true
            });
            StatusText = LocalizationService.Translate("Export manifest opened in File Explorer.");
            StatusTone = "Info";
        }
        catch (Exception ex)
        {
            StatusText = LocalizationService.Format("Export manifest could not be opened: {0}", ex.Message);
            StatusTone = "Error";
        }
    }

    private void SaveBomReport(bool json)
    {
        if (Candidates.Count == 0)
        {
            StatusText = LocalizationService.Translate("BOM report: no candidates.");
            StatusTone = "Warning";
            return;
        }
        var folder = OutputFolder.Trim().Trim('"');
        if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
        {
            StatusText = LocalizationService.Translate("BOM report: choose an existing output folder before saving.");
            StatusTone = "Warning";
            return;
        }

        try
        {
            var report = BomReportService.Build(Candidates.Select(candidate => new BomReportInput
            {
                Candidate = candidate.Model,
                OutputPath = candidate.OutputPath,
                ExportStatus = candidate.ExportStatus,
                VerifyStatus = candidate.VerifyStatus
            }));
            var extension = json ? "json" : "csv";
            var path = Path.Combine(folder, $"{LogNames.BomExportPrefix}-{DateTime.Now:yyyyMMdd-HHmmss-fff}.{extension}");
            File.WriteAllText(path, json ? report.ToJson() : report.ToCsv(), new UTF8Encoding(false));
            LastBomPath = path;
            StatusText = LocalizationService.Format("BOM report saved: {0}", path);
            StatusTone = "Success";
            SafeLog($"BOM_SAVED | format={extension} | candidates={report.TotalCandidates} | quantity={report.TotalQuantity} | {path}");
        }
        catch (Exception ex)
        {
            StatusText = LocalizationService.Format("BOM report save failed: {0}", ex.Message);
            StatusTone = "Error";
        }
    }

    private void UpdateSelectedCount()
    {
        SelectedCount = Candidates.Count(candidate => candidate.IsSelected);
    }

    private void SetAllSelections(bool selected)
    {
        foreach (var candidate in Candidates)
            candidate.IsSelected = selected;
        UpdateSelectedCount();
    }

    private void ValidateSelection()
    {
        var selected = Candidates.Where(candidate => candidate.IsSelected).ToList();
        if (selected.Count == 0)
        {
            StatusText = LocalizationService.Translate("Pre-Flight: select at least one candidate.");
            StatusTone = "Warning";
            return;
        }

        var invalid = selected
            .Where(candidate => !File.Exists(candidate.FullPath) || candidate.ThicknessMm <= 0)
            .ToList();
        if (invalid.Count > 0)
        {
            StatusText = LocalizationService.Format("Pre-Flight: {0} selected candidate(s) failed validation.", invalid.Count);
            StatusTone = "Error";
            return;
        }

        StatusText = LocalizationService.Format("Pre-Flight: {0} candidate(s) valid and ready for DXF export.", selected.Count);
        StatusTone = "Success";
    }

    private CandidateCollectionResult CollectSmart()
    {
        var mode = SelectedSourceMode;
        var folder = SourceFolder.Trim().Trim('"');
        var options = CreateCandidateCollectionOptions();

        SafeLog($"START | mode={mode} | folder={folder}");
        if (mode == "Smart")
        {
            var result = _collector.CollectSmart(options, _settings.RecentFolders);
            SafeLog($"SMART_DECISION | code={result.Decision?.ReasonCode} | source={result.Decision?.SourceMode} | document={result.Decision?.DocumentPath} | folder={result.Decision?.FolderPath} | recent={result.Decision?.UsedRecentFolder}");
            return result;
        }
        return _collector.Collect(options);
    }

    private CandidateCollectionOptions CreateCandidateCollectionOptions() => new()
    {
        SourceMode = SelectedSourceMode == "Folder Scan" ? SourceMode.FolderScan : SourceMode.ActiveDocument,
        SourceFolder = SourceFolder.Trim().Trim('"'),
        IncludeSubfolders = IncludeSubfolders,
        IncludeAssemblies = IncludeAssemblies,
        MaxDepth = RuntimeLimits.DefaultMaxAssemblyDepth
    };

    private string ResolveSmartFolder(string configuredFolder)
    {
        if (!string.IsNullOrWhiteSpace(configuredFolder) && Directory.Exists(configuredFolder))
            return configuredFolder;

        foreach (var recent in _settings.RecentFolders)
        {
            if (Directory.Exists(recent))
                return recent;
        }
        return string.Empty;
    }

    private void PersistSourceSettings()
    {
        _settings.SetValue("User", "SourceMode", SelectedSourceMode switch
        {
            "Folder Scan" => "FOLDER",
            "Active Document" => "ACTIVE",
            _ => "SMART"
        });
        var normalizedFolder = SourceFolder.Trim().Trim('"');
        _settings.SetValue("User", "SourceFolder", normalizedFolder);
        if (Directory.Exists(normalizedFolder))
            _settings.AddRecentFolder(normalizedFolder);
        _settings.SetValue("User", "IncludeSubfolders", IncludeSubfolders);
        _settings.SetValue("User", "IncludeAssemblies", IncludeAssemblies);
        _settings.SetValue("User", "AutoCollect", AutoCollectEnabled);
        _settings.SetValue("User", "OutputFolder", OutputFolder.Trim().Trim('"'));
        _settings.SetValue("User", "OutputLayoutMode", SelectedOutputLayout);
        if (Directory.Exists(OutputFolder.Trim().Trim('"')))
            _settings.AddRecentFolder(OutputFolder.Trim().Trim('"'));
        _settings.SetValue("User", "FileNameTemplate", FileNameTemplate);
        _settings.SetValue("User", "CollisionMode", SelectedCollisionMode.ToUpperInvariant());
        _settings.SetValue("User", "DxfVersion", SelectedDxfVersion);
        _settings.SetValue("User", "ExportFormat", ExportFormatExtensions.Parse(SelectedExportFormat).ToString().ToUpperInvariant());
        _settings.SetValue("User", "TargetLengthUnit", SelectedTargetLengthUnit);
        _settings.SetValue("User", "ZipCompression", SelectedZipCompressionMode.ToStorageValue());
        _settings.SetValue("User", "OuterProfileLayer", OuterProfileLayer);
        _settings.SetValue("User", "InteriorProfilesLayer", InteriorProfilesLayer);
        _settings.SetValue("User", "KeepFlatPattern", KeepFlatPattern);
        _settings.SetValue("User", "WatchFolder", WatchFolder.Trim().Trim('"'));
        _settings.SetValue("User", "WatchSubfolders", IncludeWatchSubfolders);
        _settings.SetValue("User", "QueuePaused", IsQueuePaused);
        _settings.Save();
    }

    private static int ReadTestExportDelayMs()
{
    var raw = Environment.GetEnvironmentVariable("EXPERTEXPORT_TEST_EXPORT_DELAY_MS");
    return int.TryParse(raw, out var milliseconds) && milliseconds >= 0 && milliseconds <= 30000
        ? milliseconds
        : 0;
}

    private static void SafeLog(string message)
    {
        try
        {
            LocalLog.Write(LocalLogLevel.Info, message);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Logging must never change the export result.
        }
    }
}
