using System.Data;
using InventoryManagement.DAL.Infrastructure;
using InventoryManagement.DAL.Models;
using Microsoft.Data.SqlClient;

namespace InventoryManagement.DAL.Repositories;

public sealed class CategoryRepository : ICategoryRepository
{
    private const string CategorySelect = """
        SELECT CategoryId, CategoryName, Description, IsActive, CreatedAt
        FROM dbo.Categories
        """;

    private static readonly string NormalizedName = PersianTextSql.Normalize("CategoryName");
    private static readonly string NormalizedDescription = PersianTextSql.Normalize("Description");

    private readonly SqlConnectionFactory _connectionFactory;

    public CategoryRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        const string sql = CategorySelect + " ORDER BY CategoryName;";
        return QueryAsync(sql, command => { }, cancellationToken);
    }

    public Task<IReadOnlyList<Category>> SearchAsync(
        string searchText,
        CancellationToken cancellationToken = default)
    {
        var sql = $"""
            {CategorySelect}
            WHERE CHARINDEX(@SearchText, {NormalizedName}) > 0
               OR CHARINDEX(@SearchText, {NormalizedDescription}) > 0
            ORDER BY CategoryName;
            """;

        return QueryAsync(
            sql,
            command => command.Parameters.Add("@SearchText", SqlDbType.NVarChar, 100).Value = searchText,
            cancellationToken);
    }

    public Task<RecordChangeResult> AddAsync(
        CategoryData category,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(category);

        // The duplicate check and the insert run in one statement, so two users cannot add the same value together.
        var sql = $"""
            INSERT INTO dbo.Categories (CategoryName, Description)
            SELECT @CategoryName, @Description
            WHERE NOT EXISTS
            (
                SELECT 1
                FROM dbo.Categories WITH (UPDLOCK, HOLDLOCK)
                WHERE {NormalizedName} = @CategoryName
            );

            IF @@ROWCOUNT > 0
                SELECT N'Success';
            ELSE
                SELECT N'DuplicateName';
            """;

        return ExecuteChangeAsync(sql, command => AddCategoryParameters(command, category), cancellationToken);
    }

    public Task<RecordChangeResult> UpdateAsync(
        int categoryId,
        CategoryData category,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(category);

        var sql = $"""
            UPDATE dbo.Categories
            SET CategoryName = @CategoryName,
                Description = @Description
            WHERE CategoryId = @CategoryId
              AND NOT EXISTS
              (
                  SELECT 1
                  FROM dbo.Categories WITH (UPDLOCK, HOLDLOCK)
                  WHERE CategoryId <> @CategoryId
                    AND {NormalizedName} = @CategoryName
              );

            IF @@ROWCOUNT > 0
                SELECT N'Success';
            ELSE IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryId = @CategoryId)
                SELECT N'NotFound';
            ELSE
                SELECT N'DuplicateName';
            """;

        return ExecuteChangeAsync(
            sql,
            command =>
            {
                AddCategoryParameters(command, category);
                AddCategoryId(command, categoryId);
            },
            cancellationToken);
    }

    public Task<RecordChangeResult> DeactivateAsync(
        int categoryId,
        CancellationToken cancellationToken = default)
    {
        // Inactive products also count as usage because their history must stay valid.
        const string sql = """
            UPDATE dbo.Categories
            SET IsActive = 0
            WHERE CategoryId = @CategoryId
              AND NOT EXISTS
              (
                  SELECT 1
                  FROM dbo.Products WITH (UPDLOCK, HOLDLOCK)
                  WHERE CategoryId = @CategoryId
              );

            IF @@ROWCOUNT > 0
                SELECT N'Success';
            ELSE IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryId = @CategoryId)
                SELECT N'NotFound';
            ELSE
                SELECT N'InUse';
            """;

        return ExecuteChangeAsync(sql, command => AddCategoryId(command, categoryId), cancellationToken);
    }

    public Task<RecordChangeResult> ActivateAsync(
        int categoryId,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbo.Categories SET IsActive = 1 WHERE CategoryId = @CategoryId;

            IF @@ROWCOUNT > 0
                SELECT N'Success';
            ELSE
                SELECT N'NotFound';
            """;

        return ExecuteChangeAsync(sql, command => AddCategoryId(command, categoryId), cancellationToken);
    }

    private async Task<IReadOnlyList<Category>> QueryAsync(
        string sql,
        Action<SqlCommand> addParameters,
        CancellationToken cancellationToken)
    {
        var items = new List<Category>();

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        addParameters(command);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new Category(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.IsDBNull(2) ? null : reader.GetString(2),
                reader.GetBoolean(3),
                reader.GetDateTime(4)));
        }

        return items;
    }

    private async Task<RecordChangeResult> ExecuteChangeAsync(
        string sql,
        Action<SqlCommand> addParameters,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        addParameters(command);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return Enum.Parse<RecordChangeResult>((string)result!);
    }

    private static void AddCategoryId(SqlCommand command, int categoryId) =>
        command.Parameters.Add("@CategoryId", SqlDbType.Int).Value = categoryId;

    private static void AddCategoryParameters(SqlCommand command, CategoryData category)
    {
        command.Parameters.Add("@CategoryName", SqlDbType.NVarChar, 100).Value = category.CategoryName;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value =
            (object?)category.Description ?? DBNull.Value;
    }
}
