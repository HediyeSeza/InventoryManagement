namespace InventoryManagement.DAL.Models;

public sealed record Category(
    int CategoryId,
    string CategoryName,
    string? Description,
    bool IsActive,
    DateTime CreatedAt);
