using InventoryManagement.BLL.Common;

namespace InventoryManagement.BLL.Categories;

/// <summary>
/// Manages categories. Write methods throw <see cref="BusinessRuleException"/> when a rule is broken.
/// </summary>
public interface ICategoryService
{
    Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CategoryDto>> SearchAsync(
        string searchText,
        CancellationToken cancellationToken = default);

    Task AddAsync(CategoryInput category, CancellationToken cancellationToken = default);

    Task UpdateAsync(
        int categoryId,
        CategoryInput category,
        CancellationToken cancellationToken = default);

    Task DeactivateAsync(int categoryId, CancellationToken cancellationToken = default);

    Task ActivateAsync(int categoryId, CancellationToken cancellationToken = default);
}
