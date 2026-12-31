namespace InventoryManagement.BLL.Products;

public sealed record ProductInput(
    string ProductCode,
    string ProductName,
    int CategoryId,
    int UnitId,
    string? Description,
    decimal MinStockLevel);
