using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using InventorExport.AddIn;
using InventorExport.Engines;
using InventorExport.Engines.Verification;
using Xunit;

namespace InventorExport.UI.Tests;

[CollectionDefinition("Inventor runtime", DisableParallelization = true)]
public sealed class InventorRuntimeCollection : ICollectionFixture<InventorRuntimeFixture>
{
}

/// <summary>
/// Real Inventor COM integration tests. They are opt-in and remain development-only. When Inventor or
/// the sample document is unavailable, the custom fact attribute skips them and the Group 5 runner
/// reports the skipped count as PENDING rather than PASS.
/// </summary>
[Collection("Inventor runtime")]
[Trait("Category", "InventorRuntime")]
public sealed class InventorRuntimeIntegrationTests
{
    internal const string DefaultSamplePath = @"D:\projects\Autodesk\- samples\Autodesk\autodesk_inventor_2022_samples\Models\Sheet Metal\Mounting Bracket\Mounting Bracket.ipt";

    private readonly InventorRuntimeFixture _fixture;

    public InventorRuntimeIntegrationTests(InventorRuntimeFixture fixture)
    {
        _fixture = fixture;
    }

    [InventorRuntimeFact]
    public void InventorApplicationActivatesOnStaThread()
    {
        var threadId = _fixture.Run(() =>
        {
            var application = _fixture.GetApplication();
            Assert.NotNull(application);
            Assert.NotNull(application.Documents);
            Assert.Equal(ApartmentState.STA, Thread.CurrentThread.GetApartmentState());
            return Environment.CurrentManagedThreadId;
        });

        Assert.True(threadId > 0);
    }

    [InventorRuntimeFact]
    public void SampleDocumentCanBeOpenedAndCollected()
    {
        var samplePath = InventorRuntimeTestEnvironment.SamplePath!;
        var result = _fixture.Run(() =>
        {
            var application = _fixture.GetApplication();
            var document = _fixture.OpenDocument(samplePath);
            try
            {
                var collector = new InventorDocumentCollector(application);
                return collector.CollectDocumentByPath(samplePath, new CandidateCollectionOptions());
            }
            finally
            {
                _fixture.CloseDocument(document);
            }
        });

        var candidate = Assert.Single(result.Candidates);
        Assert.Equal(samplePath, candidate.FullPath, ignoreCase: true);
        Assert.Equal(1, candidate.Qty);
        Assert.Empty(result.Issues);
    }

    [InventorRuntimeFact]
    public void DrawingSampleCollectsSheetMetadataAndNamingPreview()
    {
        var samplePath = InventorRuntimeTestEnvironment.DrawingSamplePath;
        if (string.IsNullOrWhiteSpace(samplePath))
            return;

        var result = _fixture.Run(() =>
        {
            var application = _fixture.GetApplication();
            var document = _fixture.OpenDocument(samplePath);
            try
            {
                var collector = new InventorDocumentCollector(application);
                return collector.CollectDocumentByPath(samplePath, new CandidateCollectionOptions());
            }
            finally
            {
                _fixture.CloseDocument(document);
            }
        });

        var candidate = Assert.Single(result.Candidates);
        Assert.Equal(InventorDocumentKind.Drawing, candidate.Kind);
        Assert.False(string.IsNullOrWhiteSpace(candidate.SheetNumber));
        Assert.False(string.IsNullOrWhiteSpace(candidate.SheetName));
        Assert.Empty(result.Issues);

        var output = Path.Combine(Path.GetTempPath(), "ExpertExport-DrawingRuntimeNaming-" + Guid.NewGuid().ToString("N"));
        var naming = new NamingPreviewService().Build(output, "{sheet:Number}_{sheet:Name}",
            CollisionMode.Version, new[] { candidate }, null, ExportFormat.Pdf);
        var item = Assert.Single(naming);
        Assert.False(item.HasError);
        Assert.DoesNotContain("{", item.OutputPath, StringComparison.Ordinal);
    }

    [InventorRuntimeFact]
    public void StlUnitOverrideScalesCoordinatesWithoutChangingSource()
    {
        var samplePath = InventorRuntimeTestEnvironment.SamplePath!;
        var sourceHashBefore = HashFile(samplePath);
        var outputFolder = Path.Combine(Path.GetTempPath(), "ExpertExport-InventorUnitTest-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        try
        {
            var millimetrePath = Path.Combine(outputFolder, "unit-mm.stl");
            var inchPath = Path.Combine(outputFolder, "unit-inch.stl");
            var results = _fixture.Run(() =>
            {
                var application = _fixture.GetApplication();
                var engine = new FormatExportEngine(application);
                var mm = engine.ExportAsync(new ExportRequest
                {
                    FullName = samplePath,
                    OutputFolder = outputFolder,
                    OutputPath = millimetrePath,
                    Format = ExportFormat.Stl,
                    TargetLengthUnit = DocumentLengthUnit.Millimeter
                }, CancellationToken.None).GetAwaiter().GetResult();
                var inch = engine.ExportAsync(new ExportRequest
                {
                    FullName = samplePath,
                    OutputFolder = outputFolder,
                    OutputPath = inchPath,
                    Format = ExportFormat.Stl,
                    TargetLengthUnit = DocumentLengthUnit.Inch
                }, CancellationToken.None).GetAwaiter().GetResult();
                return (mm, inch);
            });

            Assert.True(results.mm.Success, $"{results.mm.ErrorCode}: {results.mm.ErrorMessage}");
            Assert.True(results.inch.Success, $"{results.inch.ErrorCode}: {results.inch.ErrorMessage}");
            var mmReport = IndependentStlParser.ParseFile(millimetrePath, CancellationToken.None);
            var inchReport = IndependentStlParser.ParseFile(inchPath, CancellationToken.None);
            Assert.True(mmReport.IsValid, string.Join(" ", mmReport.Errors));
            Assert.True(inchReport.IsValid, string.Join(" ", inchReport.Errors));
            Assert.Equal(25.4, MaxExtent(mmReport.BoundingBox) / MaxExtent(inchReport.BoundingBox), 3);
            Assert.Equal(sourceHashBefore, HashFile(samplePath));
        }
        finally
        {
            try { Directory.Delete(outputFolder, recursive: true); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    private static double MaxExtent(IndependentStlBoundingBox box) =>
        Math.Max(Math.Max(box.MaxX - box.MinX, box.MaxY - box.MinY), box.MaxZ - box.MinZ);

    private static string HashFile(string path)
    {
        using var stream = File.OpenRead(path);
        using var sha = SHA256.Create();
        return Convert.ToHexString(sha.ComputeHash(stream));
    }

    [InventorRuntimeFact]
    public void SupportedDocumentKindsProduceVerifiedGoldenOutputs()
    {
        var cases = new[]
        {
            (Kind: "Part", Path: InventorRuntimeTestEnvironment.SamplePath, Formats: new[] { ExportFormat.Dxf, ExportFormat.Step, ExportFormat.Stl, ExportFormat.Pdf }),
            (Kind: "Assembly", Path: InventorRuntimeTestEnvironment.AssemblySamplePath, Formats: new[] { ExportFormat.Step, ExportFormat.Stl, ExportFormat.Pdf }),
            (Kind: "Drawing", Path: InventorRuntimeTestEnvironment.DrawingSamplePath, Formats: new[] { ExportFormat.Pdf }),
            (Kind: "Presentation", Path: InventorRuntimeTestEnvironment.PresentationSamplePath, Formats: new[] { ExportFormat.Pdf })
        };
        var outputRoot = InventorRuntimeTestEnvironment.GoldenOutputRoot;
        var outputFolder = Path.Combine(Path.GetTempPath(), "ExpertExport-InventorGolden-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);
        var evidence = new List<string>();

        try
        {
            foreach (var testCase in cases)
            {
                Assert.False(
                    string.IsNullOrWhiteSpace(testCase.Path),
                    testCase.Kind + " sample was not found. Set EXPERTEXPORT_INVENTOR_" + testCase.Kind.ToUpperInvariant() + "_SAMPLE to a valid Inventor file.");
                var sourcePath = testCase.Path!;
                var sourceHashBefore = HashFile(sourcePath);
                var extension = Path.GetExtension(sourcePath).ToLowerInvariant();
                var actualKind = extension switch
                {
                    ".ipt" => "Part",
                    ".iam" => "Assembly",
                    ".idw" or ".dwg" => "Drawing",
                    ".ipn" => "Presentation",
                    _ => "Unknown"
                };
                Assert.Equal(testCase.Kind, actualKind);

                foreach (var format in testCase.Formats)
                {
                    var outputPath = Path.Combine(outputFolder, testCase.Kind + "." + format.ToString().ToLowerInvariant());
                    var result = _fixture.Run(() =>
                    {
                        var application = _fixture.GetApplication();
                        var engine = new FormatExportEngine(application);
                        return engine.ExportAsync(new ExportRequest
                        {
                            FullName = sourcePath,
                            OutputFolder = outputFolder,
                            OutputPath = outputPath,
                            Format = format
                        }, CancellationToken.None).GetAwaiter().GetResult();
                    });

                    Assert.True(result.Success, $"{testCase.Kind}/{format}: {result.ErrorCode}: {result.ErrorMessage}");
                    Assert.False(string.IsNullOrWhiteSpace(result.OutputPath));
                    var verification = new ExportFileVerifier()
                        .VerifyAsync(result.OutputPath!, format, CancellationToken.None)
                        .GetAwaiter().GetResult();
                    Assert.True(verification.Success, $"{testCase.Kind}/{format}: {verification.ErrorCode}: {verification.ErrorMessage}");

                    var outputHash = HashFile(result.OutputPath!);
                    evidence.Add($"{testCase.Kind}|{format}|source={sourcePath}|sourceSha256={sourceHashBefore}|output={result.OutputPath}|outputSha256={outputHash}|verify=PASS");

                    if (!string.IsNullOrWhiteSpace(outputRoot))
                    {
                        var kindFolder = Directory.CreateDirectory(Path.Combine(outputRoot!, testCase.Kind)).FullName;
                        File.Copy(result.OutputPath!, Path.Combine(kindFolder, Path.GetFileName(result.OutputPath!)), overwrite: true);
                    }
                }

                Assert.Equal(sourceHashBefore, HashFile(sourcePath));
            }

            if (!string.IsNullOrWhiteSpace(outputRoot))
            {
                Directory.CreateDirectory(outputRoot!);
                File.WriteAllLines(Path.Combine(outputRoot!, "runtime-manifest.txt"), evidence);
            }
        }
        finally
        {
            try { Directory.Delete(outputFolder, recursive: true); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    [InventorRuntimeFact]
    public void SampleSheetMetalCanBeExportedToDxf()
    {
        var samplePath = InventorRuntimeTestEnvironment.SamplePath!;
        var outputFolder = Path.Combine(Path.GetTempPath(), "ExpertExport-InventorTest-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        try
        {
            var outputPath = Path.Combine(outputFolder, "integration.dxf");
            var result = _fixture.Run(() =>
            {
                var application = _fixture.GetApplication();
                var engine = new FormatExportEngine(application);
                var request = new ExportRequest
                {
                    FullName = samplePath,
                    OutputFolder = outputFolder,
                    OutputPath = outputPath,
                    Format = ExportFormat.Dxf,
                    DxfVersion = "2018",
                    OuterProfileLayer = "OUTER_RT",
                    InteriorProfilesLayer = "INNER_RT"
                };

                return engine.ExportAsync(request, CancellationToken.None).GetAwaiter().GetResult();
            });

            Assert.True(result.Success, $"{result.ErrorCode}: {result.ErrorMessage}");
            Assert.False(string.IsNullOrWhiteSpace(result.OutputPath));
            Assert.True(File.Exists(result.OutputPath));
            Assert.True(new FileInfo(result.OutputPath!).Length > 0);

            var dxf = File.ReadAllText(result.OutputPath!);
            Assert.Contains("OUTER_RT", dxf, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("INNER_RT", dxf, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            try { Directory.Delete(outputFolder, recursive: true); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}

internal static class InventorRuntimeTestEnvironment
{
    public static string? SamplePath { get; } = ResolveSamplePath();
    public static string? AssemblySamplePath { get; } = ResolveAdditionalSamplePath("EXPERTEXPORT_INVENTOR_ASSEMBLY_SAMPLE", ".iam", "Assembly");
    public static string? DrawingSamplePath { get; } = ResolveAdditionalSamplePath("EXPERTEXPORT_INVENTOR_DRAWING_SAMPLE", ".idw", "Drawing");
    public static string? PresentationSamplePath { get; } = ResolveAdditionalSamplePath("EXPERTEXPORT_INVENTOR_PRESENTATION_SAMPLE", ".ipn", "Presentation");
    public static string? GoldenOutputRoot { get; } = ResolveGoldenOutputRoot();

    public static bool IsInventorRegistered
    {
        get
        {
            try { return Type.GetTypeFromProgID("Inventor.Application") is not null; }
            catch (Exception ex) when (ex is COMException or PlatformNotSupportedException or NotSupportedException)
            {
                return false;
            }
        }
    }

    private static string? ResolveGoldenOutputRoot()
    {
        var configured = Environment.GetEnvironmentVariable("EXPERTEXPORT_GOLDEN_OUTPUT_ROOT");
        return string.IsNullOrWhiteSpace(configured) ? null : Path.GetFullPath(configured);
    }

    private static string? ResolveAdditionalSamplePath(string environmentVariable, string extension, string keyword)
    {
        var configured = Environment.GetEnvironmentVariable(environmentVariable);
        if (!string.IsNullOrWhiteSpace(configured) && File.Exists(configured))
            return Path.GetFullPath(configured);

        var defaultDirectory = Path.GetDirectoryName(InventorRuntimeIntegrationTests.DefaultSamplePath);
        if (string.IsNullOrWhiteSpace(defaultDirectory))
            return null;
        var sampleRoot = Path.GetFullPath(Path.Combine(defaultDirectory, "..", "..", ".."));
        if (!Directory.Exists(sampleRoot))
            return null;

        try
        {
            return Directory.EnumerateFiles(sampleRoot, "*" + extension, SearchOption.AllDirectories)
                .OrderBy(path => SampleScore(path, keyword))
                .ThenBy(path => path, StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            return null;
        }
    }

    private static int SampleScore(string path, string keyword)
    {
        var name = Path.GetFileNameWithoutExtension(path) ?? string.Empty;
        if (name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            return 0;
        if (name.Contains("sample", StringComparison.OrdinalIgnoreCase))
            return 1;
        return 2;
    }

    private static string? ResolveSamplePath()
    {
        var configured = Environment.GetEnvironmentVariable("EXPERTEXPORT_INVENTOR_SAMPLE");
        if (!string.IsNullOrWhiteSpace(configured) && File.Exists(configured))
            return Path.GetFullPath(configured);

        return File.Exists(InventorRuntimeIntegrationTests.DefaultSamplePath)
            ? Path.GetFullPath(InventorRuntimeIntegrationTests.DefaultSamplePath)
            : null;
    }
}

/// <summary>Owns one STA thread and one Inventor COM instance for the real runtime test collection.</summary>
public sealed class InventorRuntimeFixture : IDisposable
{
    private readonly BlockingCollection<Action> _work = new();
    private readonly List<dynamic> _openedDocuments = new();
    private readonly Thread _thread;
    private dynamic? _application;
    private bool _startedApplication;
    private bool _disposed;

    public InventorRuntimeFixture()
    {
        _thread = new Thread(ExecuteWork)
        {
            IsBackground = true,
            Name = "ExpertExport Inventor runtime STA"
        };
        _thread.SetApartmentState(ApartmentState.STA);
        _thread.Start();
    }

    public T Run<T>(Func<T> action)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(InventorRuntimeFixture));

        var completion = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        _work.Add(() =>
        {
            try { completion.SetResult(action()); }
            catch (Exception ex) { completion.SetException(ex); }
        });
        return completion.Task.GetAwaiter().GetResult();
    }

    public dynamic GetApplication()
    {
        if (_application is not null)
            return _application;

        object? application = null;
        var type = Type.GetTypeFromProgID("Inventor.Application")
            ?? throw new InvalidOperationException("Inventor.Application COM server is not registered.");
        application = Activator.CreateInstance(type)
            ?? throw new InvalidOperationException("Inventor.Application could not be activated.");
        _startedApplication = true;

        _application = application;
        _application.Visible = true;
        return _application;
    }

    public dynamic OpenDocument(string path)
    {
        var application = GetApplication();
        var document = application.Documents.Open(path, true);
        _openedDocuments.Add(document);
        return document;
    }

    public void CloseDocument(dynamic document)
    {
        try { document.Close(false); }
        finally
        {
            _openedDocuments.Remove(document);
            Release(document);
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        _work.CompleteAdding();
        _thread.Join(TimeSpan.FromSeconds(30));
        _work.Dispose();
    }

    private void ExecuteWork()
    {
        // The fake Inventor contract tests also exercise InventorThreadGuard on their own STA thread.
        // Reset the test-process owner before the real runtime collection starts on its dedicated STA thread.
        typeof(InventorThreadGuard).GetField("_ownerThreadId", BindingFlags.Static | BindingFlags.NonPublic)?.SetValue(null, null);

        foreach (var action in _work.GetConsumingEnumerable())
            action();

        Cleanup();
    }

    private void Cleanup()
    {
        foreach (var document in _openedDocuments.ToArray())
        {
            try { document.Close(false); }
            catch { }
            Release(document);
        }
        _openedDocuments.Clear();

        if (_application is null)
            return;

        if (_startedApplication)
        {
            try { _application.Quit(); }
            catch { }
        }

        Release(_application);
        _application = null;
        typeof(InventorThreadGuard).GetField("_ownerThreadId", BindingFlags.Static | BindingFlags.NonPublic)?.SetValue(null, null);
    }

    private static void Release(object? value)
    {
        if (value is null)
            return;

        try { Marshal.FinalReleaseComObject(value); }
        catch (ArgumentException) { }
        catch (COMException) { }
    }
}
