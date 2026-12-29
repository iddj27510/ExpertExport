using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace InventorExport.Engines;

/// <summary>
/// Builds the same ordered path reservations used by export without creating files or folders.
/// A single shared reservation set guarantees unique names inside one preview or export run.
/// </summary>
public sealed class NamingPreviewService
{
    private readonly OutputPathPlanner _planner = new();
    private readonly BatchRenameService _batchRename = new();

    public IReadOnlyList<NamingPreviewItem> Build(string outputFolder, string? template,
        CollisionMode collisionMode, IEnumerable<ExportCandidate> candidates)
    {
        return Build(outputFolder, template, collisionMode, candidates, null, ExportFormat.Dxf);
    }

    public IReadOnlyList<NamingPreviewItem> Build(string outputFolder, string? template,
        CollisionMode collisionMode, IEnumerable<ExportCandidate> candidates, BatchRenameOptions? batchRename)
    {
        return Build(outputFolder, template, collisionMode, candidates, batchRename, ExportFormat.Dxf);
    }

    public IReadOnlyList<NamingPreviewItem> Build(string outputFolder, string? template,
        CollisionMode collisionMode, IEnumerable<ExportCandidate> candidates, BatchRenameOptions? batchRename,
        ExportFormat format, OutputLayoutMode outputLayoutMode = OutputLayoutMode.Flat)
    {
        if (string.IsNullOrWhiteSpace(outputFolder))
            throw new ArgumentException("Output folder is required.", nameof(outputFolder));
        if (candidates is null)
            throw new ArgumentNullException(nameof(candidates));

        var reservedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var originalReservedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var timestamp = DateTimeOffset.Now;
        var results = new List<NamingPreviewItem>();
        var counter = 0;
        var originalTemplate = template ?? "{doc:Name}";
        var templateResult = batchRename is { IsActive: true, ApplyToOutputTemplate: true }
            ? _batchRename.Apply(originalTemplate, batchRename)
            : new BatchRenameResult(originalTemplate, originalTemplate, 0);
        var effectiveTemplate = templateResult.Value;

        foreach (var candidate in candidates)
        {
            counter++;
            var nameResult = batchRename is { IsActive: true, ApplyToCandidateNames: true }
                ? _batchRename.Apply(candidate.DisplayName, batchRename)
                : new BatchRenameResult(candidate.DisplayName, candidate.DisplayName, 0);
            var item = new NamingPreviewItem
            {
                SourcePath = candidate.FullPath,
                OriginalDisplayName = candidate.DisplayName,
                DisplayName = nameResult.Value,
                OriginalTemplate = originalTemplate,
                EffectiveTemplate = effectiveTemplate,
                MatchCount = nameResult.MatchCount + templateResult.MatchCount,
                WasRenamed = nameResult.Changed || templateResult.Changed
            };

            try
            {
                var candidateOutputFolder = OutputLayoutPlanner.Resolve(outputFolder, candidate, outputLayoutMode);
                var originalContext = CreateContext(candidate.DisplayName, candidate, counter, timestamp, format);
                item.OriginalOutputPath = _planner.Reserve(originalContext, candidateOutputFolder, originalTemplate,
                    format, collisionMode, originalReservedPaths, createOutputDirectory: false) ?? string.Empty;

                var context = CreateContext(nameResult.Value, candidate, counter, timestamp, format);
                var outputPath = _planner.Reserve(context, candidateOutputFolder, effectiveTemplate,
                    format, collisionMode, reservedPaths, createOutputDirectory: false);
                if (outputPath is null)
                {
                    item.IsSkipped = true;
                    item.Message = "Filename collision; Skip mode is active.";
                }
                else
                {
                    item.OutputPath = outputPath;
                    item.DiffKind = ExportDiffService.Classify(candidate.FullPath, outputPath);
                }
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or
                                       PathTooLongException or IOException or UnauthorizedAccessException or
                                       InvalidOperationException)
            {
                item.ErrorMessage = ex.Message;
            }

            results.Add(item);
        }

        return results.ToArray();
    }

    private static DocumentTemplateContext CreateContext(string documentName, ExportCandidate candidate,
        int counter, DateTimeOffset timestamp, ExportFormat format)
    {
        var context = new DocumentTemplateContext(documentName)
        {
            Counter = counter,
            UtcNow = timestamp,
            Format = format.ToString().ToUpperInvariant(),
            Thickness = candidate.ThicknessValue > 0 ? candidate.ThicknessDisplay : string.Empty,
            SheetNumber = candidate.SheetNumber,
            SheetName = candidate.SheetName,
            OccurrencePath = candidate.OccurrencePath,
            OccurrenceName = candidate.OccurrenceName,
            ScopeRoot = candidate.ScopeRoot,
            Quantity = candidate.Qty
        };
        foreach (var pair in candidate.Properties)
            context.Properties[pair.Key] = pair.Value;
        foreach (var pair in candidate.CustomProperties)
            context.CustomProperties[pair.Key] = pair.Value;
        return context;
    }
}