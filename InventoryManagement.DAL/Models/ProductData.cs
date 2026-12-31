namespace InventoryManagement.DAL.Models;

public sealed record ProductData(
    string ProductCode,
    string ProductName,
    int CategoryId,
    int UnitId,
    string? Description,
    decimal MinStockLevel);
