using InventoryManagement.DAL.Models;

namespace InventoryManagement.DAL.Repositories;

public interface ICategoryRepository
{
    Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Category>> SearchAsync(
        string searchText,
        CancellationToken cancellationToken = default);

    Task<RecordChangeResult> AddAsync(
        CategoryData category,
        CancellationToken cancellationToken = default);

    Task<RecordChangeResult> UpdateAsync(
        int categoryId,
        CategoryData category,
        CancellationToken cancellationToken = default);

    Task<RecordChangeResult> DeactivateAsync(
        int categoryId,
        CancellationToken cancellationToken = default);

    Task<RecordChangeResult> ActivateAsync(
        int categoryId,
        CancellationToken cancellationToken = default);
}
