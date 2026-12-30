using System;
using System.IO;

namespace InventorExport.Core;

/// <summary>Canonical local application folders and file paths.</summary>
public static class ApplicationPaths
{
    public const string ProductFolderName = "ExpertExport";
    public const string AutodeskFolderName = "Autodesk";
    public const string ApplicationPluginsFolderName = "ApplicationPlugins";
    public const string SettingsFileName = "settings.json";
    public const string PresetsFileName = "presets.json";
    public const string LocalInsightsFileName = "local-insights.json";
    public const string LicenseStateFileName = "license-state.json";
    public const string HistoryDirectoryName = "history";
    public const string LogsDirectoryName = "logs";
    public const string CrashReportsDirectoryName = "crash-reports";
    public const string TelemetryDirectoryName = "telemetry";
    public const string TelemetryStateFileName = "aggregate-state.json";
    public const string HistoryDatabaseFileName = "sessions.db";
    public const string ThemeCacheFileName = "inventor-appearance.cache";
    public const string ThemeStateLogFileName = "theme-state.log";
    public const string AutomationJobsDatabaseFileName = "automation-jobs.db";
    public const string AutomationProfilesFileName = "automation-profiles.json";
    public const string ScheduledExportsFileName = "scheduled-exports.json";
    public const string ExportQueueFileName = "export-queue.json";

    public static string RoamingProductFolder =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ProductFolderName);

    public static string LocalProductFolder =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), ProductFolderName);

    public static string SettingsFilePath => Path.Combine(RoamingProductFolder, SettingsFileName);
    public static string PresetsFilePath => Path.Combine(RoamingProductFolder, PresetsFileName);
    public static string LocalInsightsFilePath => Path.Combine(RoamingProductFolder, LocalInsightsFileName);
    public static string HistoryDatabaseFilePath => Path.Combine(RoamingProductFolder, HistoryDirectoryName, HistoryDatabaseFileName);
    public static string LogDirectoryPath => Path.Combine(LocalProductFolder, LogsDirectoryName);
    public static string CrashReportsDirectoryPath => Path.Combine(LocalProductFolder, CrashReportsDirectoryName);
    public static string TelemetryDirectoryPath => Path.Combine(LocalProductFolder, TelemetryDirectoryName);
    public static string TelemetryStateFilePath => Path.Combine(TelemetryDirectoryPath, TelemetryStateFileName);
    public static string ThemeCacheFilePath => Path.Combine(RoamingProductFolder, ThemeCacheFileName);
    public static string ThemeStateLogFilePath => Path.Combine(LocalProductFolder, ThemeStateLogFileName);
    public static string AutomationJobsDatabaseFilePath => Path.Combine(LocalProductFolder, AutomationJobsDatabaseFileName);
    public static string AutomationProfilesFilePath => Path.Combine(LocalProductFolder, AutomationProfilesFileName);
    public static string ScheduledExportsFilePath => Path.Combine(LocalProductFolder, ScheduledExportsFileName);
    public static string ExportQueueFilePath => Path.Combine(LocalProductFolder, ExportQueueFileName);

    public static string AutodeskApplicationPluginsFolder =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            AutodeskFolderName,
            ApplicationPluginsFolderName);
}
