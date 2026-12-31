namespace InventoryManagement.DAL.Models;

public sealed record Product(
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
