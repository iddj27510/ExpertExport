using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using InventorExport.Automation.Cli;
using InventorExport.Core;
using InventorExport.Core.Automation;
using Newtonsoft.Json;
using Xunit;

namespace InventorExport.Engines.Tests;

[Collection("Automation environment")]
public sealed class AutomationCliContractTests
{
    [Theory]
    [InlineData("submit", true)]
    [InlineData("STATUS", true)]
    [InlineData(" cancel ", true)]
    [InlineData("list", false)]
    [InlineData("verify", false)]
    [InlineData("recover", false)]
    [InlineData("doctor", false)]
    [InlineData("workflow", false)]
    [InlineData("", false)]
    public void IsV1CommandUsesTheCanonicalAllowlist(string command, bool expected)
    {
        Assert.Equal(expected, Program.IsV1Command(command));
    }

    [Theory]
    [InlineData("--help")]
    [InlineData("-h")]
    [InlineData("help")]
    [InlineData("/?")]
    public void HelpExposesOnlyV1Commands(string argument)
    {
        var output = new StringWriter();
        var error = new StringWriter();

        var exitCode = Program.Execute(new[] { argument }, FreeEntitlements(), output, error);

        Assert.Equal(0, exitCode);
        Assert.Empty(error.ToString());
        Assert.Contains("submit --source <file|folder>", output.ToString(), StringComparison.Ordinal);
        Assert.Contains("--queue-directory <folder>", output.ToString(), StringComparison.Ordinal);
        Assert.Contains("status --id", output.ToString(), StringComparison.Ordinal);
        Assert.Contains("cancel --id", output.ToString(), StringComparison.Ordinal);
        Assert.DoesNotMatch("(?m)^(list|verify|recover|doctor|workflow)\\b", output.ToString());
    }

    [Fact]
    public void UnknownCommandReturnsTwoBeforeEntitlementCheck()
    {
        var output = new StringWriter();
        var error = new StringWriter();

        var exitCode = Program.Execute(new[] { "doctor" }, FreeEntitlements(), output, error);

        Assert.Equal(2, exitCode);
        Assert.Empty(output.ToString());
        Assert.Contains("Unknown command", error.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void FreeEditionReturnsThreeForV1Commands()
    {
        var output = new StringWriter();
        var error = new StringWriter();

        var exitCode = Program.Execute(new[] { "status", "--id", "missing" }, FreeEntitlements(), output, error);

        Assert.Equal(3, exitCode);
        Assert.Empty(output.ToString());
        Assert.Contains("Pro licence", error.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ProcessHelpAndUnknownCommandContractsAreStable()
    {
        var root = NewTempRoot();
        try
        {
            foreach (var helpArgument in new[] { "--help", "-h", "help", "/?" })
            {
                var help = await RunProcessAsync(root, helpArgument);
                Assert.Equal(0, help.ExitCode);
                Assert.Contains("submit --source <file|folder>", help.Output, StringComparison.Ordinal);
                Assert.Contains("--queue-directory <folder>", help.Output, StringComparison.Ordinal);
                Assert.Contains("status --id", help.Output, StringComparison.Ordinal);
                Assert.Contains("cancel --id", help.Output, StringComparison.Ordinal);
                Assert.DoesNotMatch("(?m)^(list|verify|recover|doctor|workflow)\\b", help.Output);
            }

            var unknown = await RunProcessAsync(root, "doctor");
            Assert.Equal(2, unknown.ExitCode);
            Assert.Contains("Unknown command", unknown.Error, StringComparison.Ordinal);
        }
        finally
        {
            DeleteTempRoot(root);
        }
    }

    [Fact]
    public async Task ProcessSubmitStatusCancelRequireProAtProcessBoundary()
    {
        var root = NewTempRoot();
        try
        {
            var source = Path.Combine(root, "part.ipt");
            File.WriteAllText(source, "test fixture");
            var commands = new[]
            {
                new[] { "submit", "--source", source, "--output", Path.Combine(root, "out") },
                new[] { "status", "--id", "missing" },
                new[] { "cancel", "--id", "missing" }
            };

            foreach (var command in commands)
            {
                var result = await RunProcessAsync(root, command);
                Assert.Equal(3, result.ExitCode);
                Assert.Empty(result.Output);
                Assert.Contains("Pro licence", result.Error, StringComparison.OrdinalIgnoreCase);
            }
        }
        finally
        {
            DeleteTempRoot(root);
        }
    }

    [Fact]
    public void SubmitStatusCancelUseTheSharedLocalQueue()
    {
        var root = NewTempRoot();
        var oldDatabase = Environment.GetEnvironmentVariable("EXPERTEXPORT_AUTOMATION_DB");
        var oldQueue = Environment.GetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH");
        try
        {
            var database = Path.Combine(root, "automation-jobs.db");
            Environment.SetEnvironmentVariable("EXPERTEXPORT_AUTOMATION_DB", database);
            Environment.SetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH", null);

            var source = Path.Combine(root, "part.ipt");
            var outputFolder = Path.Combine(root, "out");
            File.WriteAllText(source, "test fixture");
            var entitlements = ProEntitlements(root);

            var submitOutput = new StringWriter();
            var submitError = new StringWriter();
            var submitExit = Program.Execute(new[]
            {
                "submit", "--source", source, "--output", outputFolder,
                "--format", "DXF", "--idempotency-key", "cli-contract-1"
            }, entitlements, submitOutput, submitError);

            Assert.Equal(0, submitExit);
            Assert.Empty(submitError.ToString());
            var submitted = JsonConvert.DeserializeObject<AutomationJob>(submitOutput.ToString());
            Assert.NotNull(submitted);
            Assert.False(string.IsNullOrWhiteSpace(submitted.Id));
            Assert.Equal("Pending", submitted.Status);

            var store = new AutomationJobStore();
            Assert.NotNull(store.Get(submitted.Id));

            var statusOutput = new StringWriter();
            var statusError = new StringWriter();
            var statusExit = Program.Execute(new[] { "status", "--id", submitted.Id }, entitlements, statusOutput, statusError);
            Assert.Equal(0, statusExit);
            Assert.Empty(statusError.ToString());
            var status = JsonConvert.DeserializeObject<AutomationJob>(statusOutput.ToString());
            Assert.NotNull(status);
            Assert.Equal(submitted.Id, status.Id);
            Assert.Equal("Pending", status.Status);

            var cancelOutput = new StringWriter();
            var cancelError = new StringWriter();
            var cancelExit = Program.Execute(new[] { "cancel", "--id", submitted.Id }, entitlements, cancelOutput, cancelError);
            Assert.Equal(0, cancelExit);
            Assert.Empty(cancelError.ToString());
            var cancelled = JsonConvert.DeserializeObject<AutomationJob>(cancelOutput.ToString());
            Assert.NotNull(cancelled);
            Assert.Equal("Cancelled", cancelled.Status);
            Assert.Equal("Cancelled", store.Get(submitted.Id)?.Status);
        }
        finally
        {
            Environment.SetEnvironmentVariable("EXPERTEXPORT_AUTOMATION_DB", oldDatabase);
            Environment.SetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH", oldQueue);
            DeleteTempRoot(root);
        }
    }

    [Fact]
    public void SubmitStatusCancelHonorQueueDirectoryOption()
    {
        var root = NewTempRoot();
        var oldDatabase = Environment.GetEnvironmentVariable("EXPERTEXPORT_AUTOMATION_DB");
        var oldQueue = Environment.GetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH");
        try
        {
            var queueDirectory = Path.Combine(root, "custom-queue");
            var ignoredDatabase = Path.Combine(root, "ignored.db");
            Environment.SetEnvironmentVariable("EXPERTEXPORT_AUTOMATION_DB", ignoredDatabase);
            Environment.SetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH", null);

            var source = Path.Combine(root, "part.ipt");
            var outputFolder = Path.Combine(root, "out");
            File.WriteAllText(source, "test fixture");
            var entitlements = ProEntitlements(root);

            var submitOutput = new StringWriter();
            var submitError = new StringWriter();
            var submitExit = Program.Execute(new[]
            {
                "submit", "--source", source, "--output", outputFolder,
                "--queue-directory", queueDirectory, "--idempotency-key", "queue-directory-1"
            }, entitlements, submitOutput, submitError);

            Assert.Equal(0, submitExit);
            Assert.Empty(submitError.ToString());
            var submitted = JsonConvert.DeserializeObject<AutomationJob>(submitOutput.ToString());
            Assert.NotNull(submitted);
            Assert.True(File.Exists(Path.Combine(queueDirectory, ApplicationPaths.AutomationJobsDatabaseFileName)));
            Assert.False(File.Exists(ignoredDatabase));

            var statusOutput = new StringWriter();
            var statusError = new StringWriter();
            var statusExit = Program.Execute(new[]
            {
                "status", "--id", submitted.Id, "--queue-directory", queueDirectory
            }, entitlements, statusOutput, statusError);
            Assert.Equal(0, statusExit);
            Assert.Empty(statusError.ToString());
            var status = JsonConvert.DeserializeObject<AutomationJob>(statusOutput.ToString());
            Assert.NotNull(status);
            Assert.Equal(submitted.Id, status.Id);

            var cancelOutput = new StringWriter();
            var cancelError = new StringWriter();
            var cancelExit = Program.Execute(new[]
            {
                "cancel", "--id", submitted.Id, "--queue-directory", queueDirectory
            }, entitlements, cancelOutput, cancelError);
            Assert.Equal(0, cancelExit);
            Assert.Empty(cancelError.ToString());
            var cancelled = JsonConvert.DeserializeObject<AutomationJob>(cancelOutput.ToString());
            Assert.NotNull(cancelled);
            Assert.Equal("Cancelled", cancelled.Status);
        }
        finally
        {
            Environment.SetEnvironmentVariable("EXPERTEXPORT_AUTOMATION_DB", oldDatabase);
            Environment.SetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH", oldQueue);
            DeleteTempRoot(root);
        }
    }

    [Fact]
    public void FolderSourceCreatesOneJobPerEligibleDocument()
    {
        var root = NewTempRoot();
        var oldDatabase = Environment.GetEnvironmentVariable("EXPERTEXPORT_AUTOMATION_DB");
        var oldQueue = Environment.GetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH");
        try
        {
            var sourceFolder = Path.Combine(root, "source");
            var nestedFolder = Path.Combine(sourceFolder, "nested");
            Directory.CreateDirectory(nestedFolder);
            var part = Path.Combine(sourceFolder, "part.ipt");
            var assembly = Path.Combine(sourceFolder, "assembly.iam");
            var nestedPart = Path.Combine(nestedFolder, "bracket.ipt");
            File.WriteAllText(part, "part fixture");
            File.WriteAllText(assembly, "assembly fixture");
            File.WriteAllText(nestedPart, "nested fixture");
            File.WriteAllText(Path.Combine(sourceFolder, "drawing.idw"), "drawing fixture");
            File.WriteAllText(Path.Combine(sourceFolder, "notes.txt"), "notes");

            var database = Path.Combine(root, "folder-jobs.db");
            Environment.SetEnvironmentVariable("EXPERTEXPORT_AUTOMATION_DB", database);
            Environment.SetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH", null);
            var entitlements = ProEntitlements(root);

            var submitOutput = new StringWriter();
            var submitError = new StringWriter();
            var submitExit = Program.Execute(new[]
            {
                "submit", "--source", sourceFolder, "--output", Path.Combine(root, "out"),
                "--output-layout", "Mirror source folders", "--idempotency-key", "folder-key"
            }, entitlements, submitOutput, submitError);

            Assert.Equal(0, submitExit);
            Assert.Empty(submitError.ToString());
            var jobs = JsonConvert.DeserializeObject<List<AutomationJob>>(submitOutput.ToString());
            Assert.NotNull(jobs);
            Assert.Equal(3, jobs.Count);
            Assert.All(jobs, job => Assert.Equal("Pending", job.Status));
            Assert.All(jobs, job => Assert.Equal(sourceFolder, job.ScopeRoot));
            Assert.All(jobs, job => Assert.StartsWith("folder-key:", job.IdempotencyKey, StringComparison.Ordinal));
            Assert.Equal(3, jobs.Select(job => job.IdempotencyKey).Distinct(StringComparer.OrdinalIgnoreCase).Count());
            Assert.Contains(jobs, job => job.SourcePath == part);
            Assert.Contains(jobs, job => job.SourcePath == assembly);
            Assert.Contains(jobs, job => job.SourcePath == nestedPart);

            var repeatOutput = new StringWriter();
            var repeatError = new StringWriter();
            var repeatExit = Program.Execute(new[]
            {
                "submit", "--source", sourceFolder, "--output", Path.Combine(root, "out"),
                "--output-layout", "Mirror source folders", "--idempotency-key", "folder-key"
            }, entitlements, repeatOutput, repeatError);
            Assert.Equal(0, repeatExit);
            Assert.Empty(repeatError.ToString());
            var repeated = JsonConvert.DeserializeObject<List<AutomationJob>>(repeatOutput.ToString());
            Assert.NotNull(repeated);
            Assert.Equal(jobs.Select(job => job.Id).OrderBy(id => id).ToArray(), repeated.Select(job => job.Id).OrderBy(id => id).ToArray());
        }
        finally
        {
            Environment.SetEnvironmentVariable("EXPERTEXPORT_AUTOMATION_DB", oldDatabase);
            Environment.SetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH", oldQueue);
            DeleteTempRoot(root);
        }
    }

    private static EntitlementService FreeEntitlements() => new(new EntitlementServiceOptions
    {
        EnablePersistence = false,
        MachineHash = "CLI-FREE-TEST"
    });

    private static EntitlementService ProEntitlements(string root)
    {
        using var signer = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var verifier = ECDsa.Create();
        verifier.ImportParameters(signer.ExportParameters(false));
        var payload = new LicensePayload
        {
            SchemaVersion = 1,
            LicenseId = "CLI-TEST-" + Guid.NewGuid().ToString("N"),
            Edition = "PAID",
            IssuedAtUtc = DateTimeOffset.UtcNow,
            UpdatesUntilUtc = DateTimeOffset.UtcNow.AddYears(1),
            Features = new List<string> { nameof(Feature.ProAutomation) },
            MachineHash = "CLI-PRO-TEST",
            Nonce = Guid.NewGuid().ToString("N")
        };
        var bytes = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(payload, Formatting.None));
        var signature = signer.SignData(bytes, HashAlgorithmName.SHA256);
        var key = "EE1." + LicenseKeyParser.EncodeBase64Url(bytes) + "." + LicenseKeyParser.EncodeBase64Url(signature);
        var service = new EntitlementService(new EntitlementServiceOptions
        {
            EnablePersistence = false,
            MachineHash = "CLI-PRO-TEST",
            VerificationKeys = new[] { verifier },
            LicenseFilePath = Path.Combine(root, "license.key"),
            StateFilePath = Path.Combine(root, "license-state.json")
        });
        Assert.True(service.Activate(key).IsValid);
        return service;
    }

    private static async Task<ProcessResult> RunProcessAsync(string root, params string[] arguments)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        startInfo.ArgumentList.Add("exec");
        var testAssembly = typeof(AutomationCliContractTests).Assembly.Location;
        var runtimeConfig = Path.ChangeExtension(testAssembly, ".runtimeconfig.json");
        var depsFile = Path.ChangeExtension(testAssembly, ".deps.json");
        if (File.Exists(runtimeConfig))
        {
            startInfo.ArgumentList.Add("--runtimeconfig");
            startInfo.ArgumentList.Add(runtimeConfig);
        }
        if (File.Exists(depsFile))
        {
            startInfo.ArgumentList.Add("--depsfile");
            startInfo.ArgumentList.Add(depsFile);
        }
        startInfo.ArgumentList.Add(typeof(Program).Assembly.Location);
        foreach (var argument in arguments) startInfo.ArgumentList.Add(argument);
        startInfo.Environment["EXPERTEXPORT_AUTOMATION_DB"] = Path.Combine(root, "process-jobs.db");
        startInfo.Environment["EXPERTEXPORT_LICENSE_PATH"] = Path.Combine(root, "missing-license.key");
        startInfo.Environment["EXPERTEXPORT_LICENSE_STATE_PATH"] = Path.Combine(root, "license-state.json");
        startInfo.Environment.Remove("EXPERTEXPORT_QUEUE_PATH");

        using var process = new Process { StartInfo = startInfo };
        Assert.True(process.Start());
        var outputTask = process.StandardOutput.ReadToEndAsync();
        var errorTask = process.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await process.WaitForExitAsync(timeout.Token);
        return new ProcessResult(process.ExitCode, await outputTask, await errorTask);
    }

    private static string NewTempRoot()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-CliContract-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        return root;
    }

    private static void DeleteTempRoot(string root)
    {
        try
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    private sealed record ProcessResult(int ExitCode, string Output, string Error);
}
