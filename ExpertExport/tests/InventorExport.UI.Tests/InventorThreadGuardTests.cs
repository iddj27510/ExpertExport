using System;
using System.Reflection;
using System.Threading;
using InventorExport.AddIn;
using Xunit;

namespace InventorExport.UI.Tests;

[CollectionDefinition("InventorThreadGuard", DisableParallelization = true)]
public sealed class InventorThreadGuardCollection
{
}

[Collection("InventorThreadGuard")]
public sealed class InventorThreadGuardTests
{
    [Fact]
    public void RepeatedCallsOnOwnerStaThreadAreAllowed()
    {
        ResetOwner();
        try
        {
            var error = RunOnThread(() =>
            {
                InventorThreadGuard.Assert();
                InventorThreadGuard.Assert();
            }, ApartmentState.STA);

            Assert.Null(error);
        }
        finally
        {
            ResetOwner();
        }
    }

    [Fact]
    public void CallsFromSecondStaThreadAreRejected()
    {
        ResetOwner();
        using var ownerReady = new ManualResetEventSlim();
        using var releaseOwner = new ManualResetEventSlim();
        Exception? ownerError = null;
        var owner = new Thread(() =>
        {
            try
            {
                InventorThreadGuard.Assert();
                ownerReady.Set();
                releaseOwner.Wait();
            }
            catch (Exception ex)
            {
                ownerError = ex;
                ownerReady.Set();
            }
        });
        owner.SetApartmentState(ApartmentState.STA);
        owner.Start();
        try
        {
            Assert.True(ownerReady.Wait(TimeSpan.FromSeconds(10)));
            Assert.Null(ownerError);

            var secondError = RunOnThread(() => InventorThreadGuard.Assert(), ApartmentState.STA);

            Assert.IsType<InvalidOperationException>(secondError);
        }
        finally
        {
            releaseOwner.Set();
            Assert.True(owner.Join(TimeSpan.FromSeconds(10)));
            ResetOwner();
        }
    }

    [Fact]
    public void CallsFromMtaThreadAreRejected()
    {
        ResetOwner();
        try
        {
            var error = RunOnThread(() => InventorThreadGuard.Assert(), ApartmentState.MTA);

            Assert.IsType<InvalidOperationException>(error);
        }
        finally
        {
            ResetOwner();
        }
    }

    private static Exception? RunOnThread(Action action, ApartmentState apartmentState)
    {
        Exception? error = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                error = ex;
            }
        });
        thread.SetApartmentState(apartmentState);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(10)));
        return error;
    }

    private static void ResetOwner()
    {
        typeof(InventorThreadGuard)
            .GetField("_ownerThreadId", BindingFlags.Static | BindingFlags.NonPublic)
            ?.SetValue(null, null);
    }
}
