namespace InventoryManagement.DAL.Models;

/// <summary>
/// Outcome of the first administrator setup. The SQL command returns these names as text.
/// </summary>
public enum FirstAdminResult
{
    Success,
    AlreadyCompleted,
    SeedMissing
}
