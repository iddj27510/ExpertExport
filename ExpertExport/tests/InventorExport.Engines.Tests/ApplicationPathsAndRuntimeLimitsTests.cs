using System;
using System.IO;
using InventorExport.Core;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ApplicationPathsAndRuntimeLimitsTests
{
    [Fact]
    public void RoamingPathsUseCanonicalProductFolder()
    {
        var roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var expectedFolder = Path.Combine(roaming, "ExpertExport");

        Assert.Equal("ExpertExport", ApplicationPaths.ProductFolderName);
        Assert.Equal(expectedFolder, ApplicationPaths.RoamingProductFolder);
        Assert.Equal(Path.Combine(expectedFolder, "settings.json"), ApplicationPaths.SettingsFilePath);
        Assert.Equal(Path.Combine(expectedFolder, "presets.json"), ApplicationPaths.PresetsFilePath);
        Assert.Equal(Path.Combine(expectedFolder, "local-insights.json"), ApplicationPaths.LocalInsightsFilePath);
        Assert.Equal(Path.Combine(expectedFolder, "history", "sessions.db"), ApplicationPaths.HistoryDatabaseFilePath);
    }

    [Fact]
    public void LocalPathsUseCanonicalProductFolder()
    {
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var expectedFolder = Path.Combine(local, "ExpertExport");

        Assert.Equal(expectedFolder, ApplicationPaths.LocalProductFolder);
        Assert.Equal(Path.Combine(expectedFolder, "logs"), ApplicationPaths.LogDirectoryPath);
        Assert.Equal(Path.Combine(expectedFolder, "theme-state.log"), ApplicationPaths.ThemeStateLogFilePath);
        Assert.Equal(Path.Combine(expectedFolder, "automation-jobs.db"), ApplicationPaths.AutomationJobsDatabaseFilePath);
        Assert.Equal(Path.Combine(expectedFolder, "automation-profiles.json"), ApplicationPaths.AutomationProfilesFilePath);
        Assert.Equal(Path.Combine(expectedFolder, "scheduled-exports.json"), ApplicationPaths.ScheduledExportsFilePath);
        Assert.Equal(Path.Combine(expectedFolder, "export-queue.json"), ApplicationPaths.ExportQueueFilePath);
    }

    [Fact]
    public void AutodeskPluginPathUsesCommonApplicationData()
    {
        var common = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);

        Assert.Equal(
            Path.Combine(common, "Autodesk", "ApplicationPlugins"),
            ApplicationPaths.AutodeskApplicationPluginsFolder);
    }

    [Fact]
    public void RuntimeLimitsKeepSafetyAndTimingValuesPositive()
    {
        Assert.True(RuntimeLimits.DefaultMaxAssemblyDepth > 0);
        Assert.True(RuntimeLimits.LongPathStagingThreshold > 0);
        Assert.True(RuntimeLimits.DependencyProbeMaxAttempts > 1);
        Assert.True(RuntimeLimits.DependencyProbeRetryDelayMilliseconds > 0);
        Assert.True(RuntimeLimits.WatchFolderPollingMilliseconds > 0);
        Assert.True(RuntimeLimits.SchedulePollingSeconds > 0);
        Assert.True(RuntimeLimits.VerificationMaxTextBytes > 0);
        Assert.True(RuntimeLimits.InitializationYieldDelayMilliseconds > 0);
        Assert.True(RuntimeLimits.ExportYieldDelayMilliseconds > 0);
    }
}
