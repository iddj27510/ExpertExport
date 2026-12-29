using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using InventorExport.Core;
using InventorExport.Core.Automation;
using InventorExport.Core.Platform;
using InventorExport.Engines;

namespace InventorExport.Automation.Cli;

public static class Program
{
    private static readonly string[] V1Commands = { "submit", "status", "cancel" };

    private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public static bool IsV1Command(string command)
    {
        return !string.IsNullOrWhiteSpace(command) &&
               Array.Exists(V1Commands, value => string.Equals(value, command.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public static int Main(string[] args)
    {
        try
        {
            return Execute(args, new EntitlementService(), Console.Out, Console.Error);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(JsonSerializer.Serialize(new { error = ex.Message }, JsonOptions));
            return 1;
        }
    }

    internal static int Execute(string[] args, EntitlementService entitlements, TextWriter output, TextWriter error)
    {
        if (args is null) throw new ArgumentNullException(nameof(args));
        if (entitlements is null) throw new ArgumentNullException(nameof(entitlements));
        if (output is null) throw new ArgumentNullException(nameof(output));
        if (error is null) throw new ArgumentNullException(nameof(error));

        if (args.Length == 0 || args[0] is "-h" or "--help" or "help" or "/?")
        {
            PrintHelp(output);
            return 0;
        }

        var command = args[0].ToLowerInvariant();
        if (!IsV1Command(command))
        {
            WriteError(error, "Unknown command: " + args[0]);
            return 2;
        }

        try
        {
            if (!entitlements.IsAvailable(Feature.ProAutomation))
            {
                WriteError(error, entitlements.GetUnavailableReason(Feature.ProAutomation));
                return 3;
            }

            var store = CreateStore(args);
            switch (command)
            {
                case "submit":
                    return Submit(store, args, output);
                case "status":
                    return Status(store, args, output);
                case "cancel":
                    return Cancel(store, args, output);
                default:
                    WriteError(error, "Unknown command: " + args[0]);
                    return 2;
            }
        }
        catch (Exception ex)
        {
            WriteError(error, ex.Message);
            return 1;
        }
    }

    private static int Submit(AutomationJobStore store, string[] args, TextWriter output)
    {
        var options = ParseOptions(args, 1);
        var source = Required(options, "source").Trim().Trim('"');
        var outputFolder = Required(options, "output").Trim().Trim('"');
        var format = Optional(options, "format", "DXF");
        var parsedFormat = ExportFormatExtensions.Parse(format);
        var targetLengthUnit = Optional(options, "target-unit", "Document units");
        var parsedTargetLengthUnit = ExportUnitPolicy.ParseTargetUnit(targetLengthUnit);
        if (parsedTargetLengthUnit == DocumentLengthUnit.Unknown)
            throw new ArgumentException("--target-unit must be Document units, Millimeter, Centimeter, Meter, Inch or Foot.");
        targetLengthUnit = parsedTargetLengthUnit?.ToString() ?? "Document units";
        var collision = Optional(options, "collision", "VERSION");
        if (!string.Equals(collision, "VERSION", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(collision, "SKIP", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("--collision must be VERSION or SKIP.");
        var outputLayout = Optional(options, "output-layout", "Flat");
        if (!string.Equals(outputLayout, "Flat", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(outputLayout, "Mirror source folders", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(outputLayout, "Per assembly folder", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("--output-layout must be Flat, Mirror source folders or Per assembly folder.");
        var request = new AutomationJobRequest
        {
            SourcePath = source,
            DisplayName = Optional(options, "display-name", string.Empty),
            OccurrencePath = Optional(options, "occurrence-path", string.Empty),
            ScopeRoot = Optional(options, "scope-root", string.Empty),
            OutputFolder = outputFolder,
            OutputLayout = outputLayout,
            FileNameTemplate = Optional(options, "template", "{doc:Name}"),
            Format = parsedFormat.ToString().ToUpperInvariant(),
            TargetLengthUnit = targetLengthUnit,
            CollisionMode = collision.ToUpperInvariant(),
            DxfVersion = Optional(options, "dxf-version", "2018"),
            KeepFlatPattern = ReadBooleanOption(options, "keep-flat-pattern", false),
            OuterProfileLayer = Optional(options, "outer-profile-layer", "0"),
            InteriorProfilesLayer = Optional(options, "interior-profiles-layer", "0"),
            ModelState = Optional(options, "model-state", string.Empty),
            IdempotencyKey = Optional(options, "idempotency-key", string.Empty)
        };
        if (File.Exists(source))
        {
            var id = store.Submit(request);
            WriteJson(output, store.Get(id) ?? throw new InvalidOperationException("Submitted job was not found: " + id));
            return 0;
        }

        if (!Directory.Exists(source))
            throw new FileNotFoundException("Source file or folder was not found.", source);

        var sourceRoot = Path.GetFullPath(source.Trim().Trim('"'));
        var files = SafeFileEnumeration.EnumerateFiles(sourceRoot, "*", recursive: true)
            .Where(DocumentExtensions.IsPartOrAssembly)
            .Take(RuntimeDefaults.AutomationMaxSubmissionJobs + 1)
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        if (files.Length > RuntimeDefaults.AutomationMaxSubmissionJobs)
            throw new InvalidOperationException($"Folder submission is limited to {RuntimeDefaults.AutomationMaxSubmissionJobs} jobs. Narrow the source folder or submit fewer files.");
        if (files.Length == 0)
            throw new ArgumentException("No supported Inventor part or assembly files were found in source folder: " + sourceRoot);

        var jobs = new List<AutomationJob>();
        var idempotencyKey = Optional(options, "idempotency-key", string.Empty);
        foreach (var file in files)
        {
            request.SourcePath = file;
            if (string.IsNullOrWhiteSpace(request.ScopeRoot)) request.ScopeRoot = sourceRoot;
            if (!string.IsNullOrWhiteSpace(idempotencyKey))
            {
                var relative = Path.GetRelativePath(sourceRoot, file)
                    .Replace(Path.DirectorySeparatorChar, '/')
                    .Replace(Path.AltDirectorySeparatorChar, '/');
                request.IdempotencyKey = idempotencyKey + ":" + relative;
            }
            var id = store.Submit(request);
            jobs.Add(store.Get(id) ?? throw new InvalidOperationException("Submitted job was not found: " + id));
        }
        WriteJson(output, jobs);
        return 0;
    }

    private static AutomationJobStore CreateStore(string[] args)
    {
        var queueDirectory = Optional(ParseOptions(args, 1), "queue-directory", string.Empty);
        if (string.IsNullOrWhiteSpace(queueDirectory)) return new AutomationJobStore();
        var fullPath = Path.GetFullPath(queueDirectory.Trim().Trim('"'));
        return new AutomationJobStore(Path.Combine(fullPath, ApplicationPaths.AutomationJobsDatabaseFileName));
    }

    private static int Status(AutomationJobStore store, string[] args, TextWriter output)
    {
        var id = Required(ParseOptions(args, 1), "id");
        var job = store.Get(id) ?? throw new InvalidOperationException("Job was not found: " + id);
        WriteJson(output, job);
        return 0;
    }

    private static int Cancel(AutomationJobStore store, string[] args, TextWriter output)
    {
        var id = Required(ParseOptions(args, 1), "id");
        if (!store.RequestCancel(id)) throw new InvalidOperationException("Job cannot be cancelled or was not found: " + id);
        WriteJson(output, store.Get(id) ?? throw new InvalidOperationException("Cancelled job was not found: " + id));
        return 0;
    }

    private static bool ReadBooleanOption(Dictionary<string, string> options, string key, bool fallback)
    {
        if (!options.TryGetValue(key, out var value)) return fallback;
        if (bool.TryParse(value, out var parsed)) return parsed;
        throw new ArgumentException($"--{key} must be true or false.");
    }

    private static Dictionary<string, string> ParseOptions(string[] args, int start)
    {
        var options = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        for (var i = start; i < args.Length; i++)
        {
            var token = args[i];
            if (!token.StartsWith("--", StringComparison.Ordinal)) throw new ArgumentException("Invalid option: " + token);
            var body = token.Substring(2);
            var equals = body.IndexOf('=');
            if (equals >= 0)
            {
                options[body.Substring(0, equals)] = body.Substring(equals + 1);
                continue;
            }
            if (i + 1 >= args.Length || args[i + 1].StartsWith("--", StringComparison.Ordinal))
            {
                options[body] = "true";
                continue;
            }
            options[body] = args[++i];
        }
        return options;
    }

    private static string Required(Dictionary<string, string> options, string key)
    {
        if (!options.TryGetValue(key, out var value) || string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Required option: --" + key);
        return value;
    }

    private static string Optional(Dictionary<string, string> options, string key, string fallback)
    {
        return options.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value) ? value : fallback;
    }

    private static void WriteJson(TextWriter output, object value)
    {
        output.WriteLine(JsonSerializer.Serialize(value, JsonOptions));
    }

    private static void WriteError(TextWriter error, string message)
    {
        error.WriteLine(JsonSerializer.Serialize(new { error = message }, JsonOptions));
    }

    private static void PrintHelp(TextWriter output)
    {
        output.WriteLine(@"Expert Export Automation CLI

submit --source <file|folder> --output <folder> [--format DXF|STEP|STEP AP214|PDF|STL] [--template <template>] [--queue-directory <folder>]
       [--collision VERSION|SKIP] [--dxf-version <version>] [--output-layout <Flat|Mirror source folders|Per assembly folder>]
       [--display-name <name>] [--occurrence-path <path>] [--scope-root <path>]
       [--keep-flat-pattern true|false] [--outer-profile-layer <layer>] [--interior-profiles-layer <layer>]
       [--model-state <name>] [--target-unit <Document units|Millimeter|Centimeter|Meter|Inch|Foot>] [--idempotency-key <key>]
status --id <job-id> [--queue-directory <folder>]
cancel --id <job-id> [--queue-directory <folder>]

Folder sources are scanned recursively for Inventor part and assembly files and produce one job per document.
Pro automation commands require a valid local Pro licence. Jobs are processed by the running Expert Export add-in. Data stays in the local automation inbox.");
    }
}