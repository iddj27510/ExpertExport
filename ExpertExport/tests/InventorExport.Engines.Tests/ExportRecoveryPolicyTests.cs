using System;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ExportRecoveryPolicyTests
{
    [Fact]
    public void RetryIsBoundedAndLimitedToTransientCategories()
    {
        var policy = new ExportRecoveryPolicy(3, TimeSpan.FromMilliseconds(10), TimeSpan.FromMilliseconds(25));

        Assert.True(policy.ShouldRetry(ExportErrorCategory.FileSystem, 1));
        Assert.True(policy.ShouldRetry(ExportErrorCategory.Network, 2));
        Assert.False(policy.ShouldRetry(ExportErrorCategory.FileSystem, 3));
        Assert.False(policy.ShouldRetry(ExportErrorCategory.Licensing, 1));
    }

    [Fact]
    public void BackoffGrowsAndIsCapped()
    {
        var policy = new ExportRecoveryPolicy(5, TimeSpan.FromMilliseconds(10), TimeSpan.FromMilliseconds(25));

        Assert.Equal(TimeSpan.FromMilliseconds(10), policy.GetDelay(1));
        Assert.Equal(TimeSpan.FromMilliseconds(20), policy.GetDelay(2));
        Assert.Equal(TimeSpan.FromMilliseconds(25), policy.GetDelay(3));
        Assert.Equal(TimeSpan.FromMilliseconds(25), policy.GetDelay(4));
    }

    [Fact]
    public void InvalidLimitsAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ExportRecoveryPolicy(0, TimeSpan.Zero, TimeSpan.Zero));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ExportRecoveryPolicy(2, TimeSpan.FromMilliseconds(2), TimeSpan.FromMilliseconds(1)));
    }
}
