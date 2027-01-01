namespace InventoryManagement.BLL.Units;

public sealed record UnitDto(
    int UnitId,
    string UnitName,
    string UnitSymbol,
    bool IsActive,
    DateTime CreatedAt);
