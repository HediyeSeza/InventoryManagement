using System.Data;
using InventoryManagement.DAL.Infrastructure;
using InventoryManagement.DAL.Models;
using Microsoft.Data.SqlClient;

namespace InventoryManagement.DAL.Repositories;

public sealed class UnitRepository : IUnitRepository
{
    private const string UnitSelect = """
        SELECT UnitId, UnitName, UnitSymbol, IsActive, CreatedAt
        FROM dbo.Units
        """;

    private static readonly string NormalizedName = PersianTextSql.Normalize("UnitName");
    private static readonly string NormalizedSymbol = PersianTextSql.Normalize("UnitSymbol");

    private readonly SqlConnectionFactory _connectionFactory;

    public UnitRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public Task<IReadOnlyList<Unit>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        const string sql = UnitSelect + " ORDER BY UnitName;";
        return QueryAsync(sql, command => { }, cancellationToken);
    }

    public Task<IReadOnlyList<Unit>> SearchAsync(
        string searchText,
        CancellationToken cancellationToken = default)
    {
        var sql = $"""
            {UnitSelect}
            WHERE CHARINDEX(@SearchText, {NormalizedName}) > 0
               OR CHARINDEX(@SearchText, {NormalizedSymbol}) > 0
            ORDER BY UnitName;
            """;

        return QueryAsync(
            sql,
            command => command.Parameters.Add("@SearchText", SqlDbType.NVarChar, 100).Value = searchText,
            cancellationToken);
    }

    public Task<RecordChangeResult> AddAsync(
        UnitData unit,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(unit);

        // The duplicate check and the insert run in one statement, so two users cannot add the same value together.
        var sql = $"""
            INSERT INTO dbo.Units (UnitName, UnitSymbol)
            SELECT @UnitName, @UnitSymbol
            WHERE NOT EXISTS
            (
                SELECT 1
                FROM dbo.Units WITH (UPDLOCK, HOLDLOCK)
                WHERE {NormalizedName} = @UnitName
                   OR {NormalizedSymbol} = @UnitSymbol
            );

            IF @@ROWCOUNT > 0
                SELECT N'Success';
            ELSE IF EXISTS (SELECT 1 FROM dbo.Units WHERE {NormalizedName} = @UnitName)
                SELECT N'DuplicateName';
            ELSE
                SELECT N'DuplicateSymbol';
            """;

        return ExecuteChangeAsync(sql, command => AddUnitParameters(command, unit), cancellationToken);
    }

    public Task<RecordChangeResult> UpdateAsync(
        int unitId,
        UnitData unit,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(unit);

        var sql = $"""
            UPDATE dbo.Units
            SET UnitName = @UnitName,
                UnitSymbol = @UnitSymbol
            WHERE UnitId = @UnitId
              AND NOT EXISTS
              (
                  SELECT 1
                  FROM dbo.Units WITH (UPDLOCK, HOLDLOCK)
                  WHERE UnitId <> @UnitId
                    AND ({NormalizedName} = @UnitName OR {NormalizedSymbol} = @UnitSymbol)
              );

            IF @@ROWCOUNT > 0
                SELECT N'Success';
            ELSE IF NOT EXISTS (SELECT 1 FROM dbo.Units WHERE UnitId = @UnitId)
                SELECT N'NotFound';
            ELSE IF EXISTS (SELECT 1 FROM dbo.Units WHERE UnitId <> @UnitId AND {NormalizedName} = @UnitName)
                SELECT N'DuplicateName';
            ELSE
                SELECT N'DuplicateSymbol';
            """;

        return ExecuteChangeAsync(
            sql,
            command =>
            {
                AddUnitParameters(command, unit);
                AddUnitId(command, unitId);
            },
            cancellationToken);
    }

    public Task<RecordChangeResult> DeactivateAsync(
        int unitId,
        CancellationToken cancellationToken = default)
    {
        // Inactive products also count as usage because their history must stay valid.
        const string sql = """
            UPDATE dbo.Units
            SET IsActive = 0
            WHERE UnitId = @UnitId
              AND NOT EXISTS
              (
                  SELECT 1
                  FROM dbo.Products WITH (UPDLOCK, HOLDLOCK)
                  WHERE UnitId = @UnitId
              );

            IF @@ROWCOUNT > 0
                SELECT N'Success';
            ELSE IF NOT EXISTS (SELECT 1 FROM dbo.Units WHERE UnitId = @UnitId)
                SELECT N'NotFound';
            ELSE
                SELECT N'InUse';
            """;

        return ExecuteChangeAsync(sql, command => AddUnitId(command, unitId), cancellationToken);
    }

    public Task<RecordChangeResult> ActivateAsync(
        int unitId,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbo.Units SET IsActive = 1 WHERE UnitId = @UnitId;

            IF @@ROWCOUNT > 0
                SELECT N'Success';
            ELSE
                SELECT N'NotFound';
            """;

        return ExecuteChangeAsync(sql, command => AddUnitId(command, unitId), cancellationToken);
    }

    private async Task<IReadOnlyList<Unit>> QueryAsync(
        string sql,
        Action<SqlCommand> addParameters,
        CancellationToken cancellationToken)
    {
        var items = new List<Unit>();

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        addParameters(command);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new Unit(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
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

    private static void AddUnitId(SqlCommand command, int unitId) =>
        command.Parameters.Add("@UnitId", SqlDbType.Int).Value = unitId;

    private static void AddUnitParameters(SqlCommand command, UnitData unit)
    {
        command.Parameters.Add("@UnitName", SqlDbType.NVarChar, 50).Value = unit.UnitName;
        command.Parameters.Add("@UnitSymbol", SqlDbType.NVarChar, 20).Value = unit.UnitSymbol;
    }
}
