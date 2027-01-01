namespace InventoryManagement.DAL.Models;

/// <summary>
/// Outcome of a write operation. The SQL commands return these names as text.
/// </summary>
public enum RecordChangeResult
{
    Success,
    NotFound,
    DuplicateName,
    DuplicateSymbol,
    InUse
}
