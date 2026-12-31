using InventoryManagement.DAL.Infrastructure;
using InventoryManagement.DAL.Repositories;

namespace InventoryManagement.BLL.Products;

public sealed class ProductLookupService : IProductLookupService
{
    private readonly IProductLookupRepository _lookupRepository;

    public ProductLookupService()
        : this(new ProductLookupRepository(new SqlConnectionFactory()))
    {
    }

    public ProductLookupService(IProductLookupRepository lookupRepository)
    {
        _lookupRepository = lookupRepository ?? throw new ArgumentNullException(nameof(lookupRepository));
    }

    public async Task<IReadOnlyList<CategoryOption>> GetCategoriesAsync(
        CancellationToken cancellationToken = default)
    {
        var categories = await _lookupRepository.GetCategoriesAsync(cancellationToken);
        return categories.Select(category => new CategoryOption(category.CategoryId, category.CategoryName)).ToArray();
    }

    public async Task<IReadOnlyList<UnitOption>> GetUnitsAsync(
        CancellationToken cancellationToken = default)
    {
        var units = await _lookupRepository.GetUnitsAsync(cancellationToken);
        return units.Select(unit => new UnitOption(unit.UnitId, unit.UnitName, unit.UnitSymbol)).ToArray();
    }
}
