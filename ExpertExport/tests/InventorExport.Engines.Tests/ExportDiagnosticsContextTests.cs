using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

[CollectionDefinition("ExportDiagnosticsContext", DisableParallelization = true)]
public sealed class ExportDiagnosticsContextCollection
{
}
[Collection("ExportDiagnosticsContext")]
public sealed class ExportDiagnosticsContextTests
{
    [Fact]
    public void FailureSnapshotContainsOnlyCoarseOutcomeData()
    {
        ExportDiagnosticsContext.Clear();
        try
        {
            var result = ExportWorkflowResult.Failure(
                ExportResult.Fail("E_NETWORK", "private message"),
                ExportErrorCategory.Network,
                ExportRecoveryAction.Retry,
                3,
                null,
                false);

            ExportDiagnosticsContext.Record(result);
            var snapshot = ExportDiagnosticsContext.Capture();

            Assert.True(snapshot.HasFailure);
            Assert.Equal(ExportErrorCategory.Network, snapshot.Category);
            Assert.Equal(ExportRecoveryAction.Retry, snapshot.RecoveryAction);
            Assert.Equal(3, snapshot.Attempts);
            Assert.False(snapshot.RolledBack);
        }
        finally { ExportDiagnosticsContext.Clear(); }
    }

    [Fact]
    public void SuccessClearsPreviousFailureContext()
    {
        ExportDiagnosticsContext.Clear();
        try
        {
            ExportDiagnosticsContext.Record(ExportWorkflowResult.Failure(
                ExportResult.Fail("E_IO", "private message"),
                ExportErrorCategory.FileSystem,
                ExportRecoveryAction.Fail,
                1,
                null,
                false));
            ExportDiagnosticsContext.Record(ExportWorkflowResult.Success(ExportResult.Ok("output.dxf"), 2));

            Assert.False(ExportDiagnosticsContext.Capture().HasFailure);
            Assert.Equal(ExportErrorCategory.Unknown, ExportDiagnosticsContext.Capture().Category);
            Assert.Equal(ExportRecoveryAction.None, ExportDiagnosticsContext.Capture().RecoveryAction);
        }
        finally { ExportDiagnosticsContext.Clear(); }
    }
}
