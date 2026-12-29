using System;
using System.IO;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ExportErrorTaxonomyTests
{
    [Theory]
    [InlineData(ExportErrorCategory.InventorApi, true)]
    [InlineData(ExportErrorCategory.FileSystem, true)]
    [InlineData(ExportErrorCategory.Network, true)]
    [InlineData(ExportErrorCategory.Timeout, true)]
    [InlineData(ExportErrorCategory.Permission, false)]
    [InlineData(ExportErrorCategory.Licensing, false)]
    [InlineData(ExportErrorCategory.Translator, false)]
    [InlineData(ExportErrorCategory.OutOfMemory, false)]
    [InlineData(ExportErrorCategory.Verification, false)]
    [InlineData(ExportErrorCategory.Output, false)]
    [InlineData(ExportErrorCategory.Cancelled, false)]
    public void TransientCategoriesAreExplicit(ExportErrorCategory category, bool expected)
    {
        Assert.Equal(expected, ExportErrorTaxonomy.IsTransient(category));
    }

    [Fact]
    public void ExceptionTypesMapToStableCategories()
    {
        Assert.Equal(ExportErrorCategory.InventorApi, ExportErrorTaxonomy.Categorize(null, new COMException()));
        Assert.Equal(ExportErrorCategory.FileSystem, ExportErrorTaxonomy.Categorize(null, new IOException()));
        Assert.Equal(ExportErrorCategory.Permission, ExportErrorTaxonomy.Categorize(null, new UnauthorizedAccessException()));
        Assert.Equal(ExportErrorCategory.Network, ExportErrorTaxonomy.Categorize(null, new SocketException()));
        Assert.Equal(ExportErrorCategory.OutOfMemory, ExportErrorTaxonomy.Categorize(null, new OutOfMemoryException()));
        Assert.Equal(ExportErrorCategory.Timeout, ExportErrorTaxonomy.Categorize(null, new TimeoutException()));
        Assert.Equal(ExportErrorCategory.Cancelled, ExportErrorTaxonomy.Categorize(null, new OperationCanceledException()));
        Assert.Equal(ExportErrorCategory.Validation, ExportErrorTaxonomy.Categorize(null, new FileNotFoundException()));
    }

    [Theory]
    [InlineData("E_LICENSE", ExportErrorCategory.Licensing)]
    [InlineData("E_TRANSLATOR_MISSING", ExportErrorCategory.Translator)]
    [InlineData("E_VERIFY_DXF", ExportErrorCategory.Verification)]
    [InlineData("E_OUTPUT_PATH", ExportErrorCategory.Output)]
    [InlineData("E_NAMING", ExportErrorCategory.Validation)]
    [InlineData("E_IO_TRANSIENT", ExportErrorCategory.FileSystem)]
    [InlineData("E_USER_CANCEL", ExportErrorCategory.Cancelled)]
    [InlineData("E_CANCELLED", ExportErrorCategory.Cancelled)]
    public void ErrorCodesMapToStableCategories(string code, ExportErrorCategory expected)
    {
        Assert.Equal(expected, ExportErrorTaxonomy.Categorize(code));
    }
}
