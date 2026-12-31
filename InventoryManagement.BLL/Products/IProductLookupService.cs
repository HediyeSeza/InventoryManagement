namespace InventoryManagement.BLL.Products;

public interface IProductLookupService
{
    Task<IReadOnlyList<CategoryOption>> GetCategoriesAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UnitOption>> GetUnitsAsync(
        CancellationToken cancellationToken = default);
}
