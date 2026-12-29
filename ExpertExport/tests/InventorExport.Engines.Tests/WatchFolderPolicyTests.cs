using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class WatchFolderPolicyTests
{
    [Theory]
    [InlineData("Part.ipt", true)]
    [InlineData("Assembly.iam", true)]
    [InlineData("Drawing.idw", false)]
    [InlineData("Part.step", false)]
    public void EligibleInputsArePartsAndAssemblies(string path, bool expected)
    {
        Assert.Equal(expected, WatchFolderPolicy.IsEligible(path));
    }
}