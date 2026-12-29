using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

[Collection("ExportDiagnosticsContext")]
public sealed class ExportWorkflowServiceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport_WorkflowTests_" + Guid.NewGuid().ToString("N"));
    private readonly string _output;

    public ExportWorkflowServiceTests()
    {
        ExportDiagnosticsContext.Clear();
        Directory.CreateDirectory(_root);
        _output = Path.Combine(_root, "part.dxf");
    }

    [Fact]
    public async Task SuccessReturnsWithoutRetry()
    {
        var engine = new FakeEngine((_, _, _) => Task.FromResult(ExportResult.Ok(_output)));
        var service = CreateService(engine);

        var result = await service.ExportAsync(CreateRequest(), CancellationToken.None);

        Assert.True(result.Result.Success);
        Assert.Equal(1, result.Attempts);
        Assert.Equal(1, engine.Calls);
        Assert.False(ExportDiagnosticsContext.Capture().HasFailure);
    }

    [Fact]
    public async Task TransientFailureIsRetriedWithBackoff()
    {
        var engine = new FakeEngine((attempt, _, _) => Task.FromResult(
            attempt == 1 ? ExportResult.Fail("E_IO_TRANSIENT", "busy") : ExportResult.Ok(_output)));
        var service = CreateService(engine);

        var result = await service.ExportAsync(CreateRequest(), CancellationToken.None);

        Assert.True(result.Result.Success);
        Assert.Equal(2, result.Attempts);
        Assert.Equal(2, engine.Calls);
    }

    [Fact]
    public async Task NonTransientFailureIsNotRetried()
    {
        var engine = new FakeEngine((_, _, _) => Task.FromResult(ExportResult.Fail("E_LICENSE", "invalid")));
        var service = CreateService(engine);

        var result = await service.ExportAsync(CreateRequest(), CancellationToken.None);

        Assert.False(result.Result.Success);
        Assert.Equal(ExportErrorCategory.Licensing, result.ErrorCategory);
        Assert.Equal(1, result.Attempts);
        Assert.Equal(1, engine.Calls);
        var diagnostics = ExportDiagnosticsContext.Capture();
        Assert.True(diagnostics.HasFailure);
        Assert.Equal(ExportErrorCategory.Licensing, diagnostics.Category);
        Assert.Equal(ExportRecoveryAction.Fail, diagnostics.RecoveryAction);
        Assert.Equal(1, diagnostics.Attempts);
    }

    [Fact]
    public async Task RetryCountIsBounded()
    {
        var engine = new FakeEngine((_, _, _) => Task.FromResult(ExportResult.Fail("E_IO_TRANSIENT", "busy")));
        var service = CreateService(engine);

        var result = await service.ExportAsync(CreateRequest(), CancellationToken.None);

        Assert.False(result.Result.Success);
        Assert.Equal(2, result.Attempts);
        Assert.Equal(2, engine.Calls);
    }

    [Fact]
    public async Task CancellationDoesNotCallEngine()
    {
        var engine = new FakeEngine((_, _, _) => Task.FromResult(ExportResult.Ok(_output)));
        var service = CreateService(engine);
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        var result = await service.ExportAsync(CreateRequest(), cts.Token);

        Assert.Equal(ExportErrorCategory.Cancelled, result.ErrorCategory);
        Assert.Equal(0, engine.Calls);
    }

    [Fact]
    public async Task ExceptionAndStackTraceArePreservedForLocalLog()
    {
        var failure = new InvalidOperationException("boom");
        var engine = new FakeEngine((_, _, _) => throw failure);
        var messages = new List<string>();
        Exception? logged = null;
        var service = new ExportWorkflowService(
            engine,
            new ExportRecoveryPolicy(2, TimeSpan.FromMilliseconds(1), TimeSpan.FromMilliseconds(2)),
            (message, exception) => { messages.Add(message); if (exception is not null) logged = exception; });

        var result = await service.ExportAsync(CreateRequest(), CancellationToken.None);

        Assert.Same(failure, result.Exception);
        Assert.Same(failure, logged);
        Assert.Contains(messages, message => message.Contains("ERROR", StringComparison.Ordinal));
    }

    [Fact]
    public async Task VerificationFailureRollsBackUnverifiedOutput()
    {
        File.WriteAllText(_output, "invalid");
        var engine = new FakeEngine((_, _, _) => Task.FromResult(ExportResult.Fail("E_VERIFY_DXF", "invalid")));
        var service = CreateService(engine);

        var result = await service.ExportAsync(CreateRequest(), CancellationToken.None);

        Assert.False(result.Result.Success);
        Assert.True(result.RolledBack);
        Assert.False(File.Exists(_output));
        Assert.True(ExportDiagnosticsContext.Capture().RolledBack);
    }

    private ExportWorkflowService CreateService(FakeEngine engine) =>
        new(engine,
            new ExportRecoveryPolicy(2, TimeSpan.FromMilliseconds(1), TimeSpan.FromMilliseconds(2)),
            (_, _) => { });

    private ExportRequest CreateRequest() => new()
    {
        FullName = Path.Combine(_root, "part.ipt"),
        OutputFolder = _root,
        OutputPath = _output,
        Format = ExportFormat.Dxf
    };

    public void Dispose()
    {
        ExportDiagnosticsContext.Clear();
        if (Directory.Exists(_root))
            Directory.Delete(_root, true);
    }

    private sealed class FakeEngine : IExportEngine
    {
        private readonly Func<int, ExportRequest, CancellationToken, Task<ExportResult>> _handler;

        public FakeEngine(Func<int, ExportRequest, CancellationToken, Task<ExportResult>> handler)
        {
            _handler = handler;
        }

        public int Calls { get; private set; }

        public Task<ExportResult> ExportAsync(ExportRequest request, CancellationToken cancellationToken)
        {
            Calls++;
            return _handler(Calls, request, cancellationToken);
        }
    }
}
