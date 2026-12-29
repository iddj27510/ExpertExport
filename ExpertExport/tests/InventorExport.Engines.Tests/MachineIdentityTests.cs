using System;
using System.Security.Cryptography;
using System.Text;
using InventorExport.Core;
using Microsoft.Win32;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class MachineIdentityTests
{
    [Fact]
    public void MissingMachineGuidFailsClosed()
    {
        var method = typeof(MachineIdentity).GetMethod("ComputeMachineHash",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        Assert.NotNull(method);
        var result = method!.Invoke(null, new object?[] { null });
        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public void WhitespaceMachineGuidFailsClosed()
    {
        var method = typeof(MachineIdentity).GetMethod("ComputeMachineHash",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        Assert.NotNull(method);
        var result = method!.Invoke(null, new object?[] { "   " });
        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public void MachineGuidHashUsesExpectedAlgorithm()
    {
        const string machineGuid = "TEST-MACHINE-GUID";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes("ExpertExport|license-binding|v1|" + machineGuid));
        var expected = BitConverter.ToString(bytes).Replace("-", string.Empty);
        var method = typeof(MachineIdentity).GetMethod("ComputeMachineHash",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        Assert.NotNull(method);
        var result = method!.Invoke(null, new object?[] { machineGuid });
        Assert.Equal(expected, result);
    }

    [Fact]
    public void WindowsMachineHashUsesMachineGuid()
    {
        if (!OperatingSystem.IsWindows()) return;

        using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Cryptography");
        var machineGuid = key?.GetValue("MachineGuid") as string;
        Assert.False(string.IsNullOrWhiteSpace(machineGuid));

        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(
            "ExpertExport|license-binding|v1|" + machineGuid.Trim().ToUpperInvariant()));
        var expected = BitConverter.ToString(bytes).Replace("-", string.Empty);

        Assert.Equal(expected, MachineIdentity.GetMachineHash());
    }
}
