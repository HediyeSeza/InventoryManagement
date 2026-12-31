namespace InventoryManagement.BLL.Products;

public interface IProductService
{
    Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<ProductDto?> GetByIdAsync(int productId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductDto>> SearchAsync(
        string searchText,
        CancellationToken cancellationToken = default);

    Task<int> AddAsync(ProductInput product, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(
        int productId,
        ProductInput product,
        CancellationToken cancellationToken = default);

    Task<bool> DeactivateAsync(int productId, CancellationToken cancellationToken = default);
}
