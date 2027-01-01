using InventoryManagement.DAL.Models;

namespace InventoryManagement.DAL.Repositories;

public interface IFirstAdminRepository
{
    Task<FirstAdminResult> CreateAsync(
        FirstAdminData admin,
        CancellationToken cancellationToken = default);
}
