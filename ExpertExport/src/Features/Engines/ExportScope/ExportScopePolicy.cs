using System;
using System.Collections.Generic;
using System.Linq;

namespace InventorExport.Engines.ExportScope
{
    public enum ExportRootKind
    {
        Unknown,
        ActiveDocument,
        ActiveAssemblyTree,
        OpenDocuments,
        SelectedDocuments,
        Folder,
        FolderAssemblyTrees,
        Project
    }

    public enum ExportExpansionKind
    {
        None,
        DirectComponents,
        RecursiveComponents
    }

    public enum ExportOccurrencePolicy
    {
        UniqueDocuments,
        EveryOccurrence
    }

    public enum ExportSuppressedPolicy
    {
        Exclude,
        Include
    }

    public sealed class ExportScopeRequest
    {
        public ExportRootKind RootKind { get; set; }
        public ExportExpansionKind Expansion { get; set; }
        public bool IncludeSubfolders { get; set; }
        public ExportOccurrencePolicy OccurrencePolicy { get; set; } = ExportOccurrencePolicy.UniqueDocuments;
        public ExportSuppressedPolicy SuppressedPolicy { get; set; } = ExportSuppressedPolicy.Exclude;
        public bool SheetMetalOnly { get; set; } = true;
        public bool ValidOnly { get; set; }
        public int MaxDepth { get; set; } = RuntimeLimits.DefaultMaxAssemblyDepth;
        public string ConfiguredFolder { get; set; } = string.Empty;
        public bool IncludeProjectLibraries { get; set; }
        public List<string> SelectedDocumentPaths { get; } = new List<string>();
        public double? ThicknessMin { get; set; }
        public double? ThicknessMax { get; set; }
        public string Material { get; set; } = string.Empty;
        public bool ExcludeExternalReferences { get; set; }
        public DateTime? ChangedOnlyAfterUtc { get; set; }
        public List<string> SelectedOccurrencePaths { get; } = new List<string>();
    }

    public sealed class ExportScopePlan
    {
        public bool IsValid { get; set; }
        public bool RequiresPreview { get; set; }
        public ExportRootKind RootKind { get; set; }
        public ExportExpansionKind Expansion { get; set; }
        public bool IncludeSubfolders { get; set; }
        public ExportOccurrencePolicy OccurrencePolicy { get; set; }
        public ExportSuppressedPolicy SuppressedPolicy { get; set; }
        public bool SheetMetalOnly { get; set; }
        public bool ValidOnly { get; set; }
        public string ConfiguredFolder { get; set; } = string.Empty;
        public bool IncludeProjectLibraries { get; set; }
        public bool StopAtExternalReferences { get; set; }
        public List<string> ReferenceRoots { get; } = new List<string>();
        public int MaxDepth { get; set; } = RuntimeLimits.DefaultMaxAssemblyDepth;
        public double? ThicknessMin { get; set; }
        public double? ThicknessMax { get; set; }
        public string Material { get; set; } = string.Empty;
        public bool ExcludeExternalReferences { get; set; }
        public DateTime? ChangedOnlyAfterUtc { get; set; }
        public List<string> SelectedOccurrencePaths { get; } = new List<string>();
        public List<string> Errors { get; } = new List<string>();
        public List<string> Warnings { get; } = new List<string>();
    }

    /// <summary>Validates and normalizes export-scope requests without touching Inventor.</summary>
    public static class ExportScopePolicy
    {
        /// <summary>Creates a validated plan, or an invalid plan containing actionable errors.</summary>
        public static ExportScopePlan CreatePlan(ExportScopeRequest? request)
        {
            var plan = new ExportScopePlan();
            if (request == null)
            {
                plan.Errors.Add("Export scope request is null.");
                return plan;
            }

            plan.RootKind = request.RootKind;
            plan.Expansion = request.Expansion;
            plan.IncludeSubfolders = request.IncludeSubfolders;
            plan.OccurrencePolicy = request.OccurrencePolicy;
            plan.SuppressedPolicy = request.SuppressedPolicy;
            plan.SheetMetalOnly = request.SheetMetalOnly;
            plan.ValidOnly = request.ValidOnly;
            plan.ConfiguredFolder = request.ConfiguredFolder ?? string.Empty;
            plan.IncludeProjectLibraries = request.IncludeProjectLibraries;
            plan.StopAtExternalReferences = request.RootKind == ExportRootKind.Project;
            plan.MaxDepth = request.MaxDepth;
            plan.ThicknessMin = request.ThicknessMin;
            plan.ThicknessMax = request.ThicknessMax;
            plan.Material = request.Material ?? string.Empty;
            plan.ExcludeExternalReferences = request.ExcludeExternalReferences;
            plan.ChangedOnlyAfterUtc = request.ChangedOnlyAfterUtc;
            plan.SelectedOccurrencePaths.AddRange(request.SelectedOccurrencePaths.Where(path => !string.IsNullOrWhiteSpace(path)));

            if (request.RootKind == ExportRootKind.Unknown)
            {
                plan.Errors.Add("Unknown export root kind.");
            }

            if (request.RootKind == ExportRootKind.ActiveDocument)
            {
                if (request.Expansion != ExportExpansionKind.None)
                {
                    plan.Errors.Add("ActiveDocument scope cannot use assembly expansion.");
                }
                if (request.IncludeSubfolders)
                {
                    plan.Errors.Add("ActiveDocument scope cannot use subfolder recursion.");
                }
                plan.Expansion = ExportExpansionKind.None;
                plan.IncludeSubfolders = false;
                plan.OccurrencePolicy = ExportOccurrencePolicy.UniqueDocuments;
                plan.SuppressedPolicy = ExportSuppressedPolicy.Exclude;
            }

            if (request.RootKind == ExportRootKind.ActiveAssemblyTree)
            {
                if (request.Expansion == ExportExpansionKind.None)
                {
                    plan.Expansion = ExportExpansionKind.RecursiveComponents;
                }
                if (request.IncludeSubfolders)
                {
                    plan.Errors.Add("ActiveAssemblyTree scope cannot use folder subfolder recursion.");
                }
            }

            if (request.RootKind == ExportRootKind.OpenDocuments || request.RootKind == ExportRootKind.SelectedDocuments)
            {
                if (request.IncludeSubfolders)
                {
                    plan.Errors.Add("Document-list scopes cannot use folder subfolder recursion.");
                }
            }

            if (request.RootKind == ExportRootKind.SelectedDocuments && request.SelectedDocumentPaths.Count == 0)
            {
                plan.Errors.Add("SelectedDocuments scope requires at least one selected document.");
            }

            if (request.RootKind == ExportRootKind.Folder)
            {
                if (string.IsNullOrWhiteSpace(request.ConfiguredFolder))
                {
                    plan.Errors.Add("Folder scope requires a configured folder.");
                }
                if (request.Expansion != ExportExpansionKind.None)
                {
                    plan.Errors.Add("Folder scope cannot use assembly expansion; use FolderAssemblyTrees.");
                }
            }

            if (request.RootKind == ExportRootKind.FolderAssemblyTrees)
            {
                if (string.IsNullOrWhiteSpace(request.ConfiguredFolder))
                {
                    plan.Errors.Add("FolderAssemblyTrees scope requires a configured folder.");
                }
                if (request.Expansion == ExportExpansionKind.None)
                {
                    plan.Expansion = ExportExpansionKind.RecursiveComponents;
                }
            }


            if (request.RootKind == ExportRootKind.Project)
            {
                if (request.IncludeSubfolders)
                {
                    plan.Errors.Add("Project scope always scans the active project paths recursively; folder subfolder recursion is not configurable.");
                }
            }

            if (plan.OccurrencePolicy == ExportOccurrencePolicy.EveryOccurrence && plan.Expansion == ExportExpansionKind.None)
            {
                plan.Errors.Add("EveryOccurrence requires assembly expansion.");
            }

            if (plan.SelectedOccurrencePaths.Count > 0 && plan.Expansion == ExportExpansionKind.None)
            {
                plan.Errors.Add("Selected occurrence paths require assembly expansion.");
            }

            if (plan.SuppressedPolicy == ExportSuppressedPolicy.Include && plan.Expansion == ExportExpansionKind.None)
            {
                plan.Errors.Add("Suppressed component policy requires assembly expansion.");
            }

            if (request.ThicknessMin.HasValue && request.ThicknessMax.HasValue && request.ThicknessMin.Value > request.ThicknessMax.Value)
            {
                plan.Errors.Add("Thickness minimum cannot be greater than thickness maximum.");
            }

            if (request.MaxDepth < 1)
            {
                plan.Errors.Add("Maximum assembly depth must be at least 1.");
            }

            plan.RequiresPreview = request.RootKind != ExportRootKind.ActiveDocument || plan.Expansion != ExportExpansionKind.None;
            plan.IsValid = plan.Errors.Count == 0;
            return plan;
        }
    }
}
