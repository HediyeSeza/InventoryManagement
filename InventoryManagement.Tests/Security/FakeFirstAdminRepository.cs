using System.Data.Common;
using InventoryManagement.DAL.Models;
using InventoryManagement.DAL.Repositories;

namespace InventoryManagement.Tests.Security;

/// <summary>
/// Replaces the database, so these tests never connect to SQL Server.
/// </summary>
internal sealed class FakeFirstAdminRepository : IFirstAdminRepository
{
    public FirstAdminResult Result { get; init; } = FirstAdminResult.Success;

    public Exception? Error { get; init; }

    public int CallCount { get; private set; }

    public FirstAdminData? SavedData { get; private set; }

    public Task<FirstAdminResult> CreateAsync(
        FirstAdminData admin,
        CancellationToken cancellationToken = default)
    {
        CallCount++;
        SavedData = admin;
        return Error is null ? Task.FromResult(Result) : Task.FromException<FirstAdminResult>(Error);
    }
}

internal sealed class FakeDbException(string message) : DbException(message);
