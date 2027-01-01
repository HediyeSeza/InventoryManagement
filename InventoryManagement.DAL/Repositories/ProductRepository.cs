using System.Data;
using InventoryManagement.DAL.Infrastructure;
using InventoryManagement.DAL.Models;
using Microsoft.Data.SqlClient;

namespace InventoryManagement.DAL.Repositories;

public sealed class ProductRepository : IProductRepository
{
    private const string ProductSelect = """
        SELECT
            p.ProductId,
            p.ProductCode,
            p.ProductName,
            p.CategoryId,
            c.CategoryName,
            p.UnitId,
            u.UnitName,
            p.Description,
            p.MinStockLevel,
            p.IsActive,
            p.CreatedAt
        FROM dbo.Products AS p
        INNER JOIN dbo.Categories AS c ON c.CategoryId = p.CategoryId
        INNER JOIN dbo.Units AS u ON u.UnitId = p.UnitId
        """;

    private readonly SqlConnectionFactory _connectionFactory;

    public ProductRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var sql = $"{ProductSelect} ORDER BY p.ProductName, p.ProductCode;";
        return await QueryAsync(sql, command => { }, cancellationToken);
    }

    public async Task<Product?> GetByIdAsync(
        int productId,
        CancellationToken cancellationToken = default)
    {
        const string sql = ProductSelect + " WHERE p.ProductId = @ProductId;";
        var products = await QueryAsync(
            sql,
            command => command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId,
            cancellationToken);

        return products.Count == 0 ? null : products[0];
    }

    public async Task<IReadOnlyList<Product>> SearchAsync(
        string searchText,
        CancellationToken cancellationToken = default)
    {
        var sql = ProductSelect + """

            WHERE CHARINDEX(@SearchText, p.ProductName) > 0
               OR CHARINDEX(@SearchText, p.ProductCode) > 0
            ORDER BY p.ProductName, p.ProductCode;
            """;

        return await QueryAsync(
            sql,
            command => command.Parameters.Add("@SearchText", SqlDbType.NVarChar, 150).Value = searchText,
            cancellationToken);
    }

    public async Task<int> AddAsync(
        ProductData product,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);

        const string sql = """
            INSERT INTO dbo.Products
                (ProductCode, ProductName, CategoryId, UnitId, Description, MinStockLevel)
            VALUES
                (@ProductCode, @ProductName, @CategoryId, @UnitId, @Description, @MinStockLevel);

            SELECT CONVERT(INT, SCOPE_IDENTITY());
            """;

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        AddProductParameters(command, product);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(
        int productId,
        ProductData product,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);

        const string sql = """
            UPDATE dbo.Products
            SET ProductCode = @ProductCode,
                ProductName = @ProductName,
                CategoryId = @CategoryId,
                UnitId = @UnitId,
                Description = @Description,
                MinStockLevel = @MinStockLevel
            WHERE ProductId = @ProductId;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        AddProductParameters(command, product);
        command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;

        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<bool> DeactivateAsync(
        int productId,
        CancellationToken cancellationToken = default)
    {
        const string sql = "UPDATE dbo.Products SET IsActive = 0 WHERE ProductId = @ProductId;";

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;

        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    private async Task<IReadOnlyList<Product>> QueryAsync(
        string sql,
        Action<SqlCommand> addParameters,
        CancellationToken cancellationToken)
    {
        var products = new List<Product>();

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        addParameters(command);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            products.Add(new Product(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetInt32(3),
                reader.GetString(4),
                reader.GetInt32(5),
                reader.GetString(6),
                reader.IsDBNull(7) ? null : reader.GetString(7),
                reader.GetDecimal(8),
                reader.GetBoolean(9),
                reader.GetDateTime(10)));
        }

        return products;
    }

    private static void AddProductParameters(SqlCommand command, ProductData product)
    {
        command.Parameters.Add("@ProductCode", SqlDbType.NVarChar, 50).Value = product.ProductCode;
        command.Parameters.Add("@ProductName", SqlDbType.NVarChar, 150).Value = product.ProductName;
        command.Parameters.Add("@CategoryId", SqlDbType.Int).Value = product.CategoryId;
        command.Parameters.Add("@UnitId", SqlDbType.Int).Value = product.UnitId;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value =
            (object?)product.Description ?? DBNull.Value;

        var minStockLevel = command.Parameters.Add("@MinStockLevel", SqlDbType.Decimal);
        minStockLevel.Precision = 18;
        minStockLevel.Scale = 3;
        minStockLevel.Value = product.MinStockLevel;
    }
}
