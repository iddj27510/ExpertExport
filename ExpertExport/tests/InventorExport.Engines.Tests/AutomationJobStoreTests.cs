using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using InventorExport.Core.Automation;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class AutomationJobStoreTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport-Automation", Guid.NewGuid().ToString("N"));
    private readonly string _dbPath;

    public AutomationJobStoreTests()
    {
        Directory.CreateDirectory(_root);
        _dbPath = Path.Combine(_root, "jobs.db");
    }

    [Fact]
    public void SubmitAndGetRoundTrip()
    {
        var store = CreateStore();
        var id = store.Submit(Request("key-1"));
        var job = store.Get(id);
        Assert.NotNull(job);
        Assert.Equal("Pending", job!.Status);
        Assert.Equal("DXF", job.Format);
        Assert.Equal(Path.GetFullPath("out"), job.OutputFolder);
    }

    [Fact]
    public void TargetLengthUnitRoundTripsThroughAutomationInbox()
    {
        var store = CreateStore();
        var request = Request("target-unit");
        request.TargetLengthUnit = "Inch";
        var id = store.Submit(request);

        Assert.Equal("Inch", store.Get(id)!.TargetLengthUnit);
        Assert.Equal("Inch", new AutomationJobStore(_dbPath).Get(id)!.TargetLengthUnit);
    }

    [Fact]
    public void InvalidTargetLengthUnitIsRejected()
    {
        var store = CreateStore();
        var request = Request("bad-target-unit");
        request.TargetLengthUnit = "Yard";

        Assert.Throws<ArgumentException>(() => store.Submit(request));
    }

    [Fact]
    public void PdfFormatRoundTripsAsPdf()
    {
        var store = CreateStore();
        var request = Request("pdf-format");
        request.Format = "PDF";

        var id = store.Submit(request);

        Assert.Equal("PDF", store.Get(id)!.Format);
    }

    [Fact]
    public void StlFormatRoundTripsAsStl()
    {
        var store = CreateStore();
        var request = Request("stl-format");
        request.Format = "STL";

        var id = store.Submit(request);

        Assert.Equal("STL", store.Get(id)!.Format);
    }
    [Fact]
    public void UiSnapshotFieldsRoundTrip()
    {
        var store = CreateStore();
        var request = Request("ui-fields");
        request.DisplayName = "Part";
        request.OccurrencePath = "/Root/One";
        request.ScopeRoot = "/Root";
        request.OutputLayout = "Per assembly folder";
        var id = store.Submit(request);
        var job = store.Get(id)!;
        Assert.Equal("Part", job.DisplayName);
        Assert.Equal("/Root/One", job.OccurrencePath);
        Assert.Equal("/Root", job.ScopeRoot);
        Assert.Equal("Per assembly folder", job.OutputLayout);
    }

    [Fact]
    public void IdempotencyKeyReturnsSameJob()
    {
        var store = CreateStore();
        var first = store.Submit(Request("same-key"));
        var second = store.Submit(Request("same-key"));
        Assert.Equal(first, second);
        Assert.Single(store.GetRecent());
    }

    [Fact]
    public void StatusCountsGroupJobsByState()
    {
        var store = CreateStore();
        store.Submit(Request("counts-pending"));
        var processing = store.Submit(Request("counts-processing"));
        store.Claim(processing);
        var failed = store.Submit(Request("counts-failed"));
        store.Claim(failed);
        store.MarkFailed(failed, "test failure");

        var counts = store.GetStatusCounts();

        Assert.Equal(1, counts["Pending"]);
        Assert.Equal(1, counts["Processing"]);
        Assert.Equal(1, counts["Failed"]);
    }

    [Fact]
    public void ClaimNextMovesPendingToProcessing()
    {
        var store = CreateStore();
        var id = store.Submit(Request("claim"));
        var job = store.ClaimNext();
        Assert.NotNull(job);
        Assert.Equal(id, job!.Id);
        Assert.Equal("Processing", job.Status);
        Assert.Equal(1, job.Attempts);
        Assert.Null(store.ClaimNext());
    }

    [Fact]
    public void ReparsePointSourceIsRejectedAtSubmitAndClaimTime()
    {
        var target = Path.Combine(_root, "target.ipt");
        var source = Path.Combine(_root, "linked.ipt");
        File.WriteAllText(target, "x");
        try
        {
            File.CreateSymbolicLink(source, target);
        }
        catch (UnauthorizedAccessException)
        {
            // Windows can deny symlink creation without Developer Mode or elevation.
            return;
        }

        var store = CreateStore();
        var request = Request("reparse-source");
        request.SourcePath = source;
        Assert.Throws<InvalidOperationException>(() => store.Submit(request));

        File.Delete(source);
        File.WriteAllText(source, "x");
        var claimRequest = Request("reparse-after-submit");
        claimRequest.SourcePath = source;
        var id = store.Submit(claimRequest);
        File.Delete(source);
        File.CreateSymbolicLink(source, target);

        Assert.Null(store.ClaimNext());
        Assert.Equal("Failed", store.Get(id)!.Status);
        Assert.Contains("Path validation failed", store.Get(id)!.LastError, StringComparison.Ordinal);
    }

    [Fact]
    public void CancelPendingMovesToCancelled()
    {
        var store = CreateStore();
        var id = store.Submit(Request("cancel-pending"));
        Assert.True(store.RequestCancel(id));
        Assert.Equal("Cancelled", store.Get(id)!.Status);
    }

    [Fact]
    public void CancelProcessingRequestsCooperativeCancellation()
    {
        var store = CreateStore();
        var id = store.Submit(Request("cancel-processing"));
        store.ClaimNext();
        Assert.True(store.RequestCancel(id));
        Assert.Equal("CancelRequested", store.Get(id)!.Status);
        Assert.True(store.MarkCancelled(id));
        Assert.Equal("Cancelled", store.Get(id)!.Status);
    }

    [Fact]
    public void ResultAndVerificationStateRoundTrip()
    {
        var store = CreateStore();
        var id = store.Submit(Request("result"));
        store.ClaimNext();
        Assert.True(store.MarkSucceeded(id, Path.GetFullPath("out\\part.dxf")));
        Assert.True(store.MarkVerified(id, true, "Geometric sanity PASS"));
        var job = store.Get(id)!;
        Assert.Equal("Succeeded", job.Status);
        Assert.Equal("Passed", job.VerifyStatus);
        Assert.Contains("PASS", job.VerifyMessage);
    }

    [Fact]
    public void VerificationFailurePreservesOutputPathAndMessage()
    {
        var store = CreateStore();
        var id = store.Submit(Request("verify-failure"));
        store.ClaimNext();
        var output = Path.GetFullPath("out\\invalid.dxf");
        Assert.True(store.MarkSucceeded(id, output));
        Assert.True(store.MarkVerified(id, false, "E_VERIFY_DXF: invalid"));
        Assert.True(store.MarkVerificationFailed(id, output, "Output verification failed: E_VERIFY_DXF: invalid"));

        var job = store.Get(id)!;
        Assert.Equal("Failed", job.Status);
        Assert.Equal(output, job.LastOutputPath);
        Assert.Equal("Failed", job.VerifyStatus);
        Assert.Contains("E_VERIFY_DXF", job.VerifyMessage);
        Assert.Contains("Output verification failed", job.LastError);
    }

    [Fact]
    public void RecoverInterruptedMovesProcessingToFailedAndCancelRequestedToCancelled()
    {
        var store = CreateStore();
        var processingId = store.Submit(Request("recover-processing"));
        store.ClaimNext();
        var cancelId = store.Submit(Request("recover-cancel"));
        store.ClaimNext();
        store.RequestCancel(cancelId);
        var recovered = store.RecoverInterrupted();
        Assert.Equal(2, recovered);
        Assert.Equal("Failed", store.Get(processingId)!.Status);
        Assert.Equal("Cancelled", store.Get(cancelId)!.Status);
    }

    [Fact]
    public void ConcurrentSubmitWithSameIdempotencyKeyReturnsOneJob()
    {
        var store = CreateStore();
        var ids = new string[16];
        Parallel.For(0, ids.Length, index => ids[index] = store.Submit(Request("concurrent-same")));

        Assert.Single(ids.Distinct(StringComparer.Ordinal));
        Assert.Single(store.GetRecent());
    }

    [Fact]
    public void ConcurrentDifferentSubmissionsPreserveAllJobs()
    {
        var ids = new string[16];
        Parallel.For(0, ids.Length, index =>
        {
            var store = new AutomationJobStore(_dbPath);
            ids[index] = store.Submit(Request("concurrent-" + index.ToString(System.Globalization.CultureInfo.InvariantCulture)));
        });

        Assert.Equal(ids.Length, ids.Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(ids.Length, new AutomationJobStore(_dbPath).GetRecent(100).Count);
    }

    [Fact]
    public void ConcurrentClaimReturnsJobOnlyOnce()
    {
        var store = CreateStore();
        store.Submit(Request("claim-once"));
        var claimed = new AutomationJob?[8];
        Parallel.For(0, claimed.Length, index => claimed[index] = store.ClaimNext());

        Assert.Equal(1, claimed.Count(job => job is not null));
        Assert.Equal("Processing", Assert.Single(store.GetRecent()).Status);
    }

    [Fact]
    public void RecoverInterruptedAfterStoreReopenOnlyRecoversActiveJobs()
    {
        var processingId = CreateStore().Submit(Request("reopen-processing"));
        var first = CreateStore();
        first.Claim(processingId);
        var pendingId = first.Submit(Request("reopen-pending"));

        var reopened = CreateStore();
        Assert.Equal(1, reopened.RecoverInterrupted());
        Assert.Equal("Failed", reopened.Get(processingId)!.Status);
        Assert.Equal("Pending", reopened.Get(pendingId)!.Status);
        Assert.Equal(0, reopened.RecoverInterrupted());
    }

    [Fact]
    public void RecoverInterruptedAfterStoreReopenCompletesCooperativeCancellation()
    {
        var cancelId = CreateStore().Submit(Request("reopen-cancel"));
        var first = CreateStore();
        first.Claim(cancelId);
        Assert.True(first.RequestCancel(cancelId));

        var reopened = CreateStore();
        Assert.Equal(1, reopened.RecoverInterrupted());
        Assert.Equal("Cancelled", reopened.Get(cancelId)!.Status);
    }
    private AutomationJobStore CreateStore() => new AutomationJobStore(_dbPath);

    private static AutomationJobRequest Request(string key) => new AutomationJobRequest
    {
        IdempotencyKey = key,
        SourcePath = Path.GetFullPath("part.ipt"),
        OutputFolder = Path.GetFullPath("out"),
        Format = "DXF"
    };

    public void Dispose()
    {
        try
        {
            foreach (var suffix in new[] { "", "-wal", "-shm" })
            {
                var path = _dbPath + suffix;
                if (File.Exists(path)) File.Delete(path);
            }
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}