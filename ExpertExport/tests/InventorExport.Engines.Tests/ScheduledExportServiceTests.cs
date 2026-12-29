using System;
using System.IO;
using System.Linq;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ScheduledExportServiceTests
{
    [Fact]
    public void GetDue_ReturnsOnlyEnabledSchedulesAtOrBeforeNow()
    {
        var path = Path.Combine(Path.GetTempPath(), "ExpertExport-Schedule-" + Guid.NewGuid().ToString("N") + ".json");
        try
        {
            var store = new ScheduledExportStore(path);
            var now = DateTimeOffset.UtcNow;
            store.Save(new ScheduledExportDefinition { Name = "Due", RunAtUtc = now.AddMinutes(-1) });
            store.Save(new ScheduledExportDefinition { Name = "Disabled", RunAtUtc = now.AddMinutes(-1), Enabled = false });
            store.Save(new ScheduledExportDefinition { Name = "Future", RunAtUtc = now.AddMinutes(10) });

            var due = new ScheduledExportService().GetDue(store, now);

            Assert.Equal("Due", Assert.Single(due).Name);
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

    [Theory]
    [InlineData("ONCE", false)]
    [InlineData("DAILY", true)]
    [InlineData("WEEKLY", true)]
    public void Advance_UpdatesRecurrence(string recurrence, bool remainsEnabled)
    {
        var now = DateTimeOffset.UtcNow;
        var schedule = new ScheduledExportDefinition { RunAtUtc = now.AddHours(-1), Recurrence = recurrence };

        var advanced = new ScheduledExportService().Advance(schedule, now);

        Assert.Equal(remainsEnabled, advanced.Enabled);
        Assert.Equal(now, advanced.LastRunUtc!.Value);
        if (remainsEnabled) Assert.True(advanced.RunAtUtc > now);
    }
}
