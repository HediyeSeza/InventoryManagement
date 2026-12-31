namespace InventoryManagement.BLL.Products;

public sealed record CategoryOption(int CategoryId, string CategoryName);

public sealed record UnitOption(int UnitId, string UnitName, string UnitSymbol)
{
    public string DisplayName => string.IsNullOrWhiteSpace(UnitSymbol)
        ? UnitName
        : $"{UnitName} ({UnitSymbol})";
}
