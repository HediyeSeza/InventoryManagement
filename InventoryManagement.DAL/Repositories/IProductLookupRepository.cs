using InventoryManagement.DAL.Models;

namespace InventoryManagement.DAL.Repositories;

public interface IProductLookupRepository
{
    Task<IReadOnlyList<CategoryLookupItem>> GetCategoriesAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UnitLookupItem>> GetUnitsAsync(
        CancellationToken cancellationToken = default);
}
