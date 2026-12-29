using System;
using System.Collections.Generic;
using System.Linq;

namespace InventorExport.Engines;

/// <summary>Pure due-schedule evaluation and recurrence advancement.</summary>
public sealed class ScheduledExportService
{
    public IReadOnlyList<ScheduledExportDefinition> GetDue(ScheduledExportStore store, DateTimeOffset now)
    {
        if (store is null) throw new ArgumentNullException(nameof(store));
        return store.GetSchedules()
            .Where(schedule => schedule.Enabled && schedule.RunAtUtc <= now)
            .OrderBy(schedule => schedule.RunAtUtc)
            .ToArray();
    }

    public ScheduledExportDefinition Advance(ScheduledExportDefinition schedule, DateTimeOffset now)
    {
        if (schedule is null) throw new ArgumentNullException(nameof(schedule));
        var copy = schedule.Clone();
        copy.LastRunUtc = now;
        copy.LastError = string.Empty;
        copy.UpdatedUtc = now;
        switch ((schedule.Recurrence ?? "ONCE").ToUpperInvariant())
        {
            case "DAILY":
                copy.RunAtUtc = schedule.RunAtUtc.AddDays(1);
                while (copy.RunAtUtc <= now) copy.RunAtUtc = copy.RunAtUtc.AddDays(1);
                break;
            case "WEEKLY":
                copy.RunAtUtc = schedule.RunAtUtc.AddDays(7);
                while (copy.RunAtUtc <= now) copy.RunAtUtc = copy.RunAtUtc.AddDays(7);
                break;
            default:
                copy.Enabled = false;
                break;
        }
        return copy;
    }
}
