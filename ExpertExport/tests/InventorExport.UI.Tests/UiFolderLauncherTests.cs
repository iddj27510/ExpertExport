using InventorExport.Core;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

public sealed class UiFolderLauncherTests
{
    [Fact]
    public void LogFolderAlwaysUsesCanonicalApplicationPath()
    {
        Assert.Equal(ApplicationPaths.LogDirectoryPath, UiFolderLauncher.LogFolder);
    }
}
