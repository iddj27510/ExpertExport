using System;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class FilenameSanitizationTests
{
    [Theory]
    [InlineData("CON", "_CON")]
    [InlineData("prn", "_prn")]
    [InlineData("COM1", "_COM1")]
    [InlineData("LPT9", "_LPT9")]
    [InlineData("CON.txt", "_CON.txt")]
    [InlineData("COM1.final", "_COM1.final")]
    public void ReservedDeviceNamesAreMadeSafe(string input, string expected)
    {
        var context = new DocumentTemplateContext(input + ".ipt");
        Assert.Equal(expected, new FilenameTemplateEngine().ResolveWithDiagnostics("{doc:Name}", context).FileName);
    }

    [Theory]
    [InlineData("bad:name", "bad_name")]
    [InlineData("bad/name", "bad_name")]
    [InlineData("bad\\name", "bad_name")]
    [InlineData("bad?name*", "bad_name")]
    public void InvalidFilenameCharactersAreReplaced(string input, string expected)
    {
        var context = new DocumentTemplateContext("Part.ipt");
        context.Properties["PartNumber"] = input;
        Assert.Equal(expected, new FilenameTemplateEngine().ResolveWithDiagnostics("{prop:PartNumber}", context).FileName);
    }

    [Fact]
    public void TraversalLikeDocumentNameCannotEscapeOutputFolder()
    {
        var context = new DocumentTemplateContext(@"..\..\evil.ipt");
        var result = new FilenameTemplateEngine().ResolveWithDiagnostics("{doc:Name}", context).FileName;
        Assert.DoesNotContain("/", result);
        Assert.DoesNotContain("\\", result);
        Assert.False(result.StartsWith("..", StringComparison.Ordinal));
    }

    [Fact]
    public void VeryLongNamesAreBounded()
    {
        var context = new DocumentTemplateContext(new string('a', 400) + ".ipt");
        var result = new FilenameTemplateEngine().ResolveWithDiagnostics("{doc:Name}", context).FileName;
        Assert.Equal(180, result.Length);
    }
}