using InventorExport.Core;
using InventorExport.Engines.Support;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class RuntimeDefaultsTests
{
    [Fact]
    public void ByteUnitsRemainStable()
    {
        Assert.Equal(1024L, RuntimeDefaults.BytesPerKilobyte);
        Assert.Equal(1024L * 1024L, RuntimeDefaults.BytesPerMegabyte);
    }

    [Fact]
    public void AutomationLimitsRemainStable()
    {
        Assert.Equal(100, RuntimeDefaults.AutomationDefaultRecentJobLimit);
        Assert.Equal(1000, RuntimeDefaults.AutomationMaxRecentJobLimit);
        Assert.Equal(1000, RuntimeDefaults.AutomationMaxWorkflowFolderJobs);
        Assert.Equal(5000, RuntimeDefaults.AutomationBusyTimeoutMilliseconds);
        Assert.Equal(3000, RuntimeDefaults.SessionHistoryBusyTimeoutMilliseconds);
    }

    [Fact]
    public void SupportBundleDefaultsRemainStable()
    {
        var options = new SupportBundleOptions();

        Assert.Equal(2L * 1024L * 1024L, options.MaxLogBytesPerFile);
        Assert.Equal(10L * 1024L * 1024L, options.MaxTotalLogBytes);
        Assert.Equal(RuntimeDefaults.DefaultMaxLogBytesPerFile, options.MaxLogBytesPerFile);
        Assert.Equal(RuntimeDefaults.DefaultMaxTotalLogBytes, options.MaxTotalLogBytes);
    }

    [Fact]
    public void ApplicationPathFileNamesRemainStable()
    {
        Assert.Equal("settings.json", ApplicationPaths.SettingsFileName);
        Assert.Equal("license-state.json", ApplicationPaths.LicenseStateFileName);
        Assert.Equal(ApplicationPaths.SettingsFileName, System.IO.Path.GetFileName(ApplicationPaths.SettingsFilePath));
    }
}
