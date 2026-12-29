namespace InventorExport.Core;

/// <summary>Stable, non-sensitive licence validation status.</summary>
public enum LicenseStatus
{
    Free,
    Valid,
    UpdatesExpired,
    InvalidFormat,
    InvalidSignature,
    MachineMismatch,
    ClockRollback,
    UnknownSchema,
    StorageError
}
