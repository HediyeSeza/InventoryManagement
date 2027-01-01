namespace InventoryManagement.BLL.Categories;

public sealed record CategoryDto(
    int CategoryId,
    string CategoryName,
    string? Description,
    bool IsActive,
    DateTime CreatedAt);
