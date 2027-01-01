namespace InventoryManagement.DAL.Models;

public sealed record Unit(
    int UnitId,
    string UnitName,
    string UnitSymbol,
    bool IsActive,
    DateTime CreatedAt);
