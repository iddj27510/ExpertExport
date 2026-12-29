using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Microsoft.Data.Sqlite;

namespace InventorExport.Core.Automation;

public sealed class AutomationDoctorReport
{
    public bool Ready { get; set; }
    public bool InboxAccessible { get; set; }
    public string InboxPath { get; set; } = string.Empty;
    public bool InventorRunning { get; set; }
    public int PendingJobs { get; set; }
    public int ProcessingJobs { get; set; }
    public int FailedJobs { get; set; }
    public DateTimeOffset CheckedUtc { get; set; }
    public List<string> Warnings { get; } = new();
}

public static class AutomationDoctor
{
    public static AutomationDoctorReport Run(AutomationJobStore store, Func<bool>? inventorRunning = null)
    {
        if (store is null) throw new ArgumentNullException(nameof(store));
        var report = new AutomationDoctorReport
        {
            InboxPath = store.FilePath,
            CheckedUtc = DateTimeOffset.UtcNow
        };

        try
        {
            var counts = store.GetStatusCounts();
            report.InboxAccessible = true;
            counts.TryGetValue(AutomationJobStatuses.Pending, out var pending);
            counts.TryGetValue(AutomationJobStatuses.Processing, out var processing);
            counts.TryGetValue(AutomationJobStatuses.Failed, out var failed);
            report.PendingJobs = pending;
            report.ProcessingJobs = processing;
            report.FailedJobs = failed;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SqliteException)
        {
            report.Warnings.Add("Automation inbox is not accessible: " + ex.Message);
        }

        try
        {
            report.InventorRunning = inventorRunning?.Invoke() ?? IsInventorRunning();
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            report.InventorRunning = false;
            report.Warnings.Add("Inventor process state could not be checked: " + ex.Message);
        }

        if (!report.InventorRunning)
            report.Warnings.Add("Inventor is not running. Start Inventor and activate Expert Export before submitting jobs.");

        report.Ready = report.InboxAccessible && report.InventorRunning;
        return report;
    }

    private static bool IsInventorRunning()
    {
        var processes = Process.GetProcessesByName("Inventor");
        try
        {
            return processes.Length > 0;
        }
        finally
        {
            foreach (var process in processes) process.Dispose();
        }
    }
}
