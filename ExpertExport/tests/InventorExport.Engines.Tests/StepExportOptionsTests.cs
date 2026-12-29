using System;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class StepExportOptionsTests
{
    [Fact]
    public void Ap214UsesProtocolThree()
    {
        var options = StepExportOptions.Create(StepExportOptions.Ap214);
        Assert.Equal(3, options["ApplicationProtocolType"]);
    }

    [Fact]
    public void Ap203UsesProtocolTwo()
    {
        var options = StepExportOptions.Create(StepExportOptions.Ap203);
        Assert.Equal(2, options["ApplicationProtocolType"]);
    }

    [Fact]
    public void UnsupportedProtocolIsRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => StepExportOptions.Create(99));
    }
}