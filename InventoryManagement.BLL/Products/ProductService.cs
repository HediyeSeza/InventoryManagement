using InventoryManagement.DAL.Infrastructure;
using InventoryManagement.DAL.Repositories;
using ProductData = InventoryManagement.DAL.Models.ProductData;
using ProductEntity = InventoryManagement.DAL.Models.Product;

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

    public async Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await _productRepository.GetAllAsync(cancellationToken);
        return products.Select(ToDto).ToArray();
    }

    public async Task<ProductDto?> GetByIdAsync(
        int productId,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(productId);
        var product = await _productRepository.GetByIdAsync(productId, cancellationToken);
        return product is null ? null : ToDto(product);
    }

    public async Task<IReadOnlyList<ProductDto>> SearchAsync(
        string searchText,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return Array.Empty<ProductDto>();
        }

        var products = await _productRepository.SearchAsync(searchText.Trim(), cancellationToken);
        return products.Select(ToDto).ToArray();
    }

    public Task<int> AddAsync(ProductInput product, CancellationToken cancellationToken = default)
    {
        ValidateProduct(product);
        return _productRepository.AddAsync(ToData(product), cancellationToken);
    }

    public Task<bool> UpdateAsync(
        int productId,
        ProductInput product,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(productId);
        ValidateProduct(product);
        return _productRepository.UpdateAsync(productId, ToData(product), cancellationToken);
    }

    public Task<bool> DeactivateAsync(int productId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(productId);
        return _productRepository.DeactivateAsync(productId, cancellationToken);
    }

    private static ProductDto ToDto(ProductEntity product) => new(
        product.ProductId,
        product.ProductCode,
        product.ProductName,
        product.CategoryId,
        product.CategoryName,
        product.UnitId,
        product.UnitName,
        product.Description,
        product.MinStockLevel,
        product.IsActive,
        product.CreatedAt);

    private static ProductData ToData(ProductInput product) => new(
        product.ProductCode.Trim(),
        product.ProductName.Trim(),
        product.CategoryId,
        product.UnitId,
        string.IsNullOrWhiteSpace(product.Description) ? null : product.Description.Trim(),
        product.MinStockLevel);

    private static void ValidateProduct(ProductInput product)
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
