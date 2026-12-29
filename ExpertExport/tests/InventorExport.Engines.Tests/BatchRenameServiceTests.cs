using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class BatchRenameServiceTests
{
    [Fact]
    public void ReplacesEveryNonOverlappingOccurrence()
    {
        var result = new BatchRenameService().Apply("Part-Part-Part",
            new BatchRenameOptions("Part", "Assembly", true, false, true));

        Assert.Equal("Assembly-Assembly-Assembly", result.Value);
        Assert.Equal(3, result.MatchCount);
        Assert.True(result.Changed);
    }

    [Fact]
    public void CaseSensitiveOptionIsHonored()
    {
        var service = new BatchRenameService();
        var sensitive = service.Apply("Part part PART",
            new BatchRenameOptions("Part", "X", true, false, true));
        var insensitive = service.Apply("Part part PART",
            new BatchRenameOptions("Part", "X", true, false, false));

        Assert.Equal("X part PART", sensitive.Value);
        Assert.Equal(1, sensitive.MatchCount);
        Assert.Equal("X X X", insensitive.Value);
        Assert.Equal(3, insensitive.MatchCount);
    }

    [Fact]
    public void SpecialCharactersAreLiteral()
    {
        var result = new BatchRenameService().Apply("A[B] + C?",
            new BatchRenameOptions("[B] +", "literal", true, false, true));

        Assert.Equal("Aliteral C?", result.Value);
        Assert.Equal(1, result.MatchCount);
    }

    [Fact]
    public void EmptyReplacementRemovesMatchedText()
    {
        var result = new BatchRenameService().Apply("Mounting Bracket",
            new BatchRenameOptions("Mounting ", string.Empty, true, false, true));

        Assert.Equal("Bracket", result.Value);
        Assert.Equal(1, result.MatchCount);
        Assert.True(result.Changed);
    }

    [Fact]
    public void EmptyFindIsANoOp()
    {
        var result = new BatchRenameService().Apply("Part",
            new BatchRenameOptions(string.Empty, "X", true, false, true));

        Assert.Equal("Part", result.Value);
        Assert.Equal(0, result.MatchCount);
        Assert.False(result.Changed);
    }

    [Fact]
    public void MissingMatchLeavesTextUnchanged()
    {
        var result = new BatchRenameService().Apply("Part",
            new BatchRenameOptions("Bracket", "X", true, false, true));

        Assert.Equal("Part", result.Value);
        Assert.Equal(0, result.MatchCount);
        Assert.False(result.Changed);
    }
}
