using System;
using System.IO;
using InventorExport.Core;

namespace InventorExport.Core.History;

public sealed class SessionHistoryOptions
{
    public SessionHistoryOptions(string? databasePath = null, int retentionDays = 90, int maxSessions = 500)
    {
        if (retentionDays <= 0) throw new ArgumentOutOfRangeException(nameof(retentionDays));
        if (maxSessions <= 0) throw new ArgumentOutOfRangeException(nameof(maxSessions));
        DatabasePath = Path.GetFullPath(databasePath ?? ApplicationPaths.HistoryDatabaseFilePath);
        RetentionDays = retentionDays;
        MaxSessions = maxSessions;
    }

    public string DatabasePath { get; }
    public int RetentionDays { get; }
    public int MaxSessions { get; }
}
