using Microsoft.Data.SqlClient;

namespace InventoryManagement.DAL.Infrastructure;

/// <summary>
/// Creates independent SQL Server connections from the configured environment variable.
/// </summary>
public sealed class SqlConnectionFactory
{
    public const string ConnectionStringEnvironmentVariable =
        "INVENTORYMANAGEMENT_SQLSERVER_CONNECTION_STRING";

    private readonly string? _connectionString;

    public SqlConnectionFactory()
        : this(Environment.GetEnvironmentVariable(ConnectionStringEnvironmentVariable))
    {
    }

    public SqlConnectionFactory(string? connectionString)
    {
        _connectionString = connectionString;
    }

    public SqlConnection CreateConnection()
    {
        if (string.IsNullOrWhiteSpace(_connectionString))
        {
            throw new InvalidOperationException(
                $"Set the {ConnectionStringEnvironmentVariable} environment variable before using the SQL Server data access layer.");
        }

        var builder = new SqlConnectionStringBuilder(_connectionString)
        {
            PersistSecurityInfo = false
        };

        return new SqlConnection(builder.ConnectionString);
    }
}
