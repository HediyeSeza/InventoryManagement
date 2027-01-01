using InventoryManagement.DAL.Infrastructure;
using InventoryManagement.DAL.Models;
using Microsoft.Data.SqlClient;

namespace InventoryManagement.DAL.Repositories;

public sealed class ProductLookupRepository : IProductLookupRepository
{
    private readonly SqlConnectionFactory _connectionFactory;

    public ProductLookupRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task<IReadOnlyList<CategoryLookupItem>> GetCategoriesAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT CategoryId, CategoryName
            FROM dbo.Categories
            WHERE IsActive = 1
            ORDER BY CategoryName;
            """;

        var categories = new List<CategoryLookupItem>();
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            categories.Add(new CategoryLookupItem(reader.GetInt32(0), reader.GetString(1)));
        }

        return categories;
    }

    public async Task<IReadOnlyList<UnitLookupItem>> GetUnitsAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT UnitId, UnitName, UnitSymbol
            FROM dbo.Units
            WHERE IsActive = 1
            ORDER BY UnitName;
            """;

        var units = new List<UnitLookupItem>();
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            units.Add(new UnitLookupItem(reader.GetInt32(0), reader.GetString(1), reader.GetString(2)));
        }

        return units;
    }
}
