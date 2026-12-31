using InventoryManagement.DAL.Infrastructure;
using InventoryManagement.DAL.Models;
using InventoryManagement.DAL.Repositories;

namespace InventoryManagement.BLL.Products;

public sealed class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    /// <summary>
    /// Creates the product service using the SQL Server connection string environment variable.
    /// </summary>
    public ProductService()
        : this(new ProductRepository(new SqlConnectionFactory()))
    {
    }

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
    }

    public Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _productRepository.GetAllAsync(cancellationToken);

    public Task<Product?> GetByIdAsync(
        int productId,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(productId);
        return _productRepository.GetByIdAsync(productId, cancellationToken);
    }

    public Task<IReadOnlyList<Product>> SearchAsync(
        string searchText,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return Task.FromResult<IReadOnlyList<Product>>(Array.Empty<Product>());
        }

        return _productRepository.SearchAsync(searchText.Trim(), cancellationToken);
    }

    public Task<int> AddAsync(ProductData product, CancellationToken cancellationToken = default)
    {
        ValidateProduct(product);
        return _productRepository.AddAsync(product, cancellationToken);
    }

    public Task<bool> UpdateAsync(
        int productId,
        ProductData product,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(productId);
        ValidateProduct(product);
        return _productRepository.UpdateAsync(productId, product, cancellationToken);
    }

    public Task<bool> DeactivateAsync(int productId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(productId);
        return _productRepository.DeactivateAsync(productId, cancellationToken);
    }

    private static void ValidateProduct(ProductData product)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (string.IsNullOrWhiteSpace(product.ProductCode) || product.ProductCode.Length > 50)
        {
            throw new ArgumentException("Product code is required and must not exceed 50 characters.", nameof(product));
        }

        if (string.IsNullOrWhiteSpace(product.ProductName) || product.ProductName.Length > 150)
        {
            throw new ArgumentException("Product name is required and must not exceed 150 characters.", nameof(product));
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(product.CategoryId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(product.UnitId);

        if (product.Description?.Length > 500)
        {
            throw new ArgumentException("Product description must not exceed 500 characters.", nameof(product));
        }

        if (product.MinStockLevel < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(product), "Minimum stock level cannot be negative.");
        }

        if (product.MinStockLevel > 999_999_999_999_999.999m
            || decimal.Round(product.MinStockLevel, 3) != product.MinStockLevel)
        {
            throw new ArgumentOutOfRangeException(
                nameof(product),
                "Minimum stock level must fit DECIMAL(18,3).");
        }
    }
}
