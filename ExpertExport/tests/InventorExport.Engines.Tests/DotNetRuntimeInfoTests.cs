using System;
using InventorExport.Core.Platform;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class DotNetRuntimeInfoTests
{
    [Theory]
    [InlineData(null, "Not exposed")]
    [InlineData(1, "Release 1")]
    [InlineData(378389, ".NET Framework 4.5")]
    [InlineData(378675, ".NET Framework 4.5.1")]
    [InlineData(379893, ".NET Framework 4.5.2")]
    [InlineData(393295, ".NET Framework 4.6")]
    [InlineData(394254, ".NET Framework 4.6.1")]
    [InlineData(394802, ".NET Framework 4.6.2")]
    [InlineData(460798, ".NET Framework 4.7")]
    [InlineData(461308, ".NET Framework 4.7.1")]
    [InlineData(461808, ".NET Framework 4.7.2")]
    [InlineData(528040, ".NET Framework 4.8")]
    [InlineData(533320, ".NET Framework 4.8.1 or later")]
    [InlineData(999999, ".NET Framework 4.8.1 or later")]
    public void DescribeFrameworkReleaseMapsKnownThresholds(int? release, string expected)
    {
        Assert.Equal(expected, DotNetRuntimeInfo.DescribeFrameworkRelease(release));
    }

    [Fact]
    public void MemoryInfoConvertsBytesToGiB()
    {
        var info = new MemoryInfo
        {
            TotalBytes = 1073741824,
            AvailableBytes = 536870912
        };

        Assert.Equal(1d, info.TotalGiB);
        Assert.Equal(0.5d, info.AvailableGiB);
    }

    [Theory]
    [InlineData(false, false, "NOT_INSTALLED")]
    [InlineData(true, false, "REGISTERED_BUT_UNAVAILABLE")]
    [InlineData(true, true, "AVAILABLE")]
    public void ApprenticeStatusTextReflectsRegistrationAndAvailability(bool registered, bool available, string expected)
    {
        var info = new ApprenticeServerInfo
        {
            IsRegistered = registered,
            IsAvailable = available
        };

        Assert.Equal(expected, info.StatusText);
    }

    [Fact]
    public void UnknownSnapshotIsPopulatedWithInventorDefaults()
    {
        var snapshot = SystemEnvironmentSnapshot.Unknown();

        Assert.NotEqual(DateTimeOffset.MinValue, snapshot.CapturedUtc);
        Assert.NotNull(snapshot.InventorVersion);
        Assert.NotNull(snapshot.Capabilities);
        Assert.NotNull(snapshot.DotNet);
        Assert.NotNull(snapshot.Apprentice);
    }
}
