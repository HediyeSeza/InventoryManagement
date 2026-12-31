using InventoryManagement.DAL.Models;

namespace InventoryManagement.DAL.Repositories;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(int productId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Product>> SearchAsync(
        string searchText,
        CancellationToken cancellationToken = default);

    Task<int> AddAsync(ProductData product, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(
        int productId,
        ProductData product,
        CancellationToken cancellationToken = default);

    Task<bool> DeactivateAsync(int productId, CancellationToken cancellationToken = default);
}
