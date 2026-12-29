using System;
using System.Threading;

namespace InventorExport.AddIn;

internal static class InventorThreadGuard
{
    private static int? _ownerThreadId;

    public static void Assert()
    {
        if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
            throw new InvalidOperationException("Inventor API calls must run on the STA UI thread.");

        var currentThreadId = Environment.CurrentManagedThreadId;
        if (_ownerThreadId is null)
        {
            _ownerThreadId = currentThreadId;
            return;
        }

        if (_ownerThreadId != currentThreadId)
            throw new InvalidOperationException("Inventor API calls must remain on the activation STA thread.");
    }
}
