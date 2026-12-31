namespace InventoryManagement.BLL.Products;

public sealed record ProductDto(
    int ProductId,
    string ProductCode,
    string ProductName,
    int CategoryId,
    string CategoryName,
    int UnitId,
    string UnitName,
    string? Description,
    decimal MinStockLevel,
    bool IsActive,
    DateTime CreatedAt);
