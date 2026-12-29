using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json.Linq;
using InventorExport.Core;
using InventorExport.Core.Platform;

namespace InventorExport.Core.Automation;

public sealed class AutomationWorkflow
{
    public string Id { get; set; } = string.Empty;
    public List<AutomationWorkflowAction> Actions { get; set; } = new();
    public bool Wait { get; set; }
    public bool Verify { get; set; }
    public int TimeoutSeconds { get; set; } = 600;
}

public sealed class AutomationWorkflowAction
{
    public string Type { get; set; } = "export";
    public string Source { get; set; } = string.Empty;
    public string Output { get; set; } = string.Empty;
    public string Format { get; set; } = "DXF";
    public string TargetLengthUnit { get; set; } = "Document units";
    public string FileNameTemplate { get; set; } = "{doc:Name}";
    public string CollisionMode { get; set; } = "VERSION";
    public string DxfVersion { get; set; } = "2018";
    public bool Recursive { get; set; }
    public string? IdempotencyKey { get; set; }
}

public sealed class AutomationWorkflowPlannedJob
{
    public string WorkflowId { get; set; } = string.Empty;
    public int ActionIndex { get; set; }
    public AutomationJobRequest Request { get; set; } = new();
}

public static class AutomationWorkflowParser
{
    public static AutomationWorkflow Parse(string json)
    {
        if (string.IsNullOrWhiteSpace(json)) throw new ArgumentException("Workflow JSON is required.", nameof(json));
        if (Encoding.UTF8.GetByteCount(json) > RuntimeDefaults.AutomationMaxWorkflowJsonBytes)
            throw new ArgumentException($"Workflow JSON may not exceed {RuntimeDefaults.AutomationMaxWorkflowJsonBytes} bytes.", nameof(json));
        var root = JObject.Parse(json);
        var id = root.Value<string?>("id")?.Trim();
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Workflow id is required.");
        var actionsToken = root["actions"] as JArray;
        if (actionsToken is null || actionsToken.Count == 0)
            throw new ArgumentException("Workflow actions must be a non-empty array.");
        if (actionsToken.Count > RuntimeDefaults.AutomationMaxWorkflowActions)
            throw new ArgumentException($"A workflow may contain at most {RuntimeDefaults.AutomationMaxWorkflowActions} actions.");

        var workflow = new AutomationWorkflow
        {
            Id = id!,
            Wait = ReadBool(root["wait"], false),
            Verify = ReadBool(root["verify"], false),
            TimeoutSeconds = root["timeoutSeconds"] is null ? 600 : root.Value<int>("timeoutSeconds")
        };
        if (workflow.TimeoutSeconds < 1 || workflow.TimeoutSeconds > 3600)
            throw new ArgumentException("timeoutSeconds must be between 1 and 3600.");

        foreach (var token in actionsToken)
        {
            if (token is not JObject action)
                throw new ArgumentException("Each workflow action must be an object.");
            var type = action.Value<string?>("type") ?? "export";
            if (!string.Equals(type, "export", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException($"Unsupported workflow action type: {type}");
            var source = action.Value<string?>("source")?.Trim();
            var output = action.Value<string?>("output")?.Trim();
            if (string.IsNullOrWhiteSpace(source)) throw new ArgumentException("Workflow export action source is required.");
            if (string.IsNullOrWhiteSpace(output)) throw new ArgumentException("Workflow export action output is required.");
            var format = action.Value<string?>("format")?.Trim() ?? "DXF";
            if (!string.Equals(format, "DXF", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(format, "STEP", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(format, "STEP AP214", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(format, "PDF", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(format, "STL", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException($"Unsupported workflow format: {format}");
            var targetLengthUnit = action.Value<string?>("targetLengthUnit")?.Trim() ?? "Document units";
            if (targetLengthUnit is not ("Document units" or "Millimeter" or "Centimeter" or "Meter" or "Inch" or "Foot"))
                throw new ArgumentException($"Unsupported target length unit: {targetLengthUnit}");
            var collision = action.Value<string?>("collisionMode")?.Trim() ?? "VERSION";
            if (!string.Equals(collision, "VERSION", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(collision, "SKIP", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException($"Unsupported collision mode: {collision}");
            workflow.Actions.Add(new AutomationWorkflowAction
            {
                Type = "export",
                Source = source!,
                Output = output!,
                TargetLengthUnit = targetLengthUnit,
                Format = string.Equals(format, "PDF", StringComparison.OrdinalIgnoreCase)
                    ? "PDF"
                    : string.Equals(format, "STL", StringComparison.OrdinalIgnoreCase)
                        ? "STL"
                        : string.Equals(format, "DXF", StringComparison.OrdinalIgnoreCase) ? "DXF" : "STEP",
                FileNameTemplate = action.Value<string?>("fileNameTemplate") ?? "{doc:Name}",
                CollisionMode = collision.ToUpperInvariant(),
                DxfVersion = action.Value<string?>("dxfVersion") ?? "2018",
                Recursive = ReadBool(action["recursive"], false),
                IdempotencyKey = action.Value<string?>("idempotencyKey")
            });
        }
        return workflow;
    }

    public static IReadOnlyList<AutomationWorkflowPlannedJob> Plan(AutomationWorkflow workflow)
    {
        if (workflow is null) throw new ArgumentNullException(nameof(workflow));
        if (string.IsNullOrWhiteSpace(workflow.Id)) throw new ArgumentException("Workflow id is required.", nameof(workflow));
        if (workflow.Actions.Count == 0) throw new ArgumentException("Workflow actions are required.", nameof(workflow));
        if (workflow.Actions.Count > RuntimeDefaults.AutomationMaxWorkflowActions)
            throw new ArgumentException($"A workflow may contain at most {RuntimeDefaults.AutomationMaxWorkflowActions} actions.", nameof(workflow));
        var planned = new List<AutomationWorkflowPlannedJob>();
        for (var index = 0; index < workflow.Actions.Count; index++)
        {
            var action = workflow.Actions[index];
            var source = Path.GetFullPath(action.Source.Trim().Trim('"'));
            var output = Path.GetFullPath(action.Output.Trim().Trim('"'));
            string[] files;
            var expanded = Directory.Exists(source);
            if (File.Exists(source))
            {
                files = new[] { source };
            }
            else if (expanded)
            {
                files = SafeFileEnumeration.EnumerateFiles(source, "*", action.Recursive)
                    .Where(DocumentExtensions.IsPartOrAssembly)
                    .Take(RuntimeDefaults.AutomationMaxWorkflowFolderJobs + 1)
                    .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
                    .ToArray();
                if (files.Length > RuntimeDefaults.AutomationMaxWorkflowFolderJobs)
                    throw new InvalidOperationException($"A workflow folder action may expand to at most {RuntimeDefaults.AutomationMaxWorkflowFolderJobs} jobs.");
            }
            else
            {
                throw new FileNotFoundException("Workflow source was not found.", source);
            }
            if (files.Length == 0) throw new InvalidOperationException($"Workflow source contains no Inventor documents: {source}");
            foreach (var file in files)
            {
                var full = Path.GetFullPath(file);
                var key = string.IsNullOrWhiteSpace(action.IdempotencyKey)
                    ? $"workflow:{workflow.Id}:{index}:{Hash(full)}"
                    : expanded ? $"{action.IdempotencyKey}:{Hash(full)}" : action.IdempotencyKey!;
                planned.Add(new AutomationWorkflowPlannedJob
                {
                    WorkflowId = workflow.Id,
                    ActionIndex = index,
                    Request = new AutomationJobRequest
                    {
                        IdempotencyKey = key,
                        SourcePath = full,
                        OutputFolder = output,
                        FileNameTemplate = string.IsNullOrWhiteSpace(action.FileNameTemplate) ? "{doc:Name}" : action.FileNameTemplate,
                        Format = action.Format,
                        TargetLengthUnit = action.TargetLengthUnit,
                        CollisionMode = action.CollisionMode,
                        DxfVersion = action.DxfVersion,
                        AutomationProfileId = workflow.Id
                    }
                });
            }
        }
        return planned;
    }

    private static bool ReadBool(JToken? token, bool fallback)
    {
        if (token is null) return fallback;
        if (token.Type == JTokenType.Boolean) return token.Value<bool>();
        if (bool.TryParse(token.ToString(), out var value)) return value;
        throw new ArgumentException("Workflow boolean values must be true or false.");
    }

    private static string Hash(string value)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(value));
        return BitConverter.ToString(bytes).Replace("-", string.Empty).Substring(0, 24).ToLowerInvariant();
    }
}