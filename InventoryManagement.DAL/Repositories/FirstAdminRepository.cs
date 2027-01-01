using System.Data;
using InventoryManagement.DAL.Infrastructure;
using InventoryManagement.DAL.Models;
using Microsoft.Data.SqlClient;

namespace InventoryManagement.DAL.Repositories;

public sealed class FirstAdminRepository : IFirstAdminRepository
{
    private readonly SqlConnectionFactory _connectionFactory;

    public FirstAdminRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task<FirstAdminResult> CreateAsync(
        FirstAdminData admin,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(admin);

        // The exclusive table lock makes a simultaneous request wait until this transaction ends.
        // MustChangePassword is 0 because the first administrator chooses the password personally.
        const string sql = """
            SET XACT_ABORT ON;
            BEGIN TRY
                BEGIN TRANSACTION;

                DECLARE @SetupCount INT =
                    (SELECT COUNT(*) FROM dbo.SystemSetup WITH (TABLOCKX, HOLDLOCK));

                IF @SetupCount > 0 OR EXISTS (SELECT 1 FROM dbo.Users)
                BEGIN
                    ROLLBACK TRANSACTION;
                    SELECT N'AlreadyCompleted';
                    RETURN;
                END;

                DECLARE @RoleId INT =
                    (SELECT RoleId FROM dbo.Roles WHERE RoleName = N'SystemAdmin' AND IsActive = 1);

                IF @RoleId IS NULL OR
                   (SELECT COUNT(*)
                    FROM dbo.RolePermissions AS rp
                    INNER JOIN dbo.Permissions AS p ON p.PermissionId = rp.PermissionId
                    WHERE rp.RoleId = @RoleId
                      AND p.PermissionCode IN (N'users.manage', N'roles.manage', N'permissions.manage')) < 3
                BEGIN
                    ROLLBACK TRANSACTION;
                    SELECT N'SeedMissing';
                    RETURN;
                END;

                INSERT INTO dbo.Users (Username, PasswordHash, FirstName, LastName, MustChangePassword)
                VALUES (@Username, @PasswordHash, @FirstName, @LastName, 0);

                DECLARE @UserId INT = CONVERT(INT, SCOPE_IDENTITY());

                INSERT INTO dbo.UserRoles (UserId, RoleId) VALUES (@UserId, @RoleId);
                INSERT INTO dbo.SystemSetup (SetupId, FirstAdminUserId) VALUES (1, @UserId);
                INSERT INTO dbo.AuditLogs (ActorUserId, ActorUsername, Action, Succeeded, EntityType, EntityId)
                VALUES (@UserId, @Username, @AuditAction, 1, N'User', @UserId);

                COMMIT TRANSACTION;
                SELECT N'Success';
            END TRY
            BEGIN CATCH
                IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
                THROW;
            END CATCH;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = admin.Username;
        command.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 500).Value = admin.PasswordHash;
        command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 100).Value = admin.FirstName;
        command.Parameters.Add("@LastName", SqlDbType.NVarChar, 100).Value = admin.LastName;
        command.Parameters.Add("@AuditAction", SqlDbType.NVarChar, 50).Value = AuditActions.FirstAdminCreated;

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return Enum.Parse<FirstAdminResult>((string)result!);
    }
}
