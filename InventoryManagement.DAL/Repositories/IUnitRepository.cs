using InventoryManagement.DAL.Models;

namespace InventoryManagement.DAL.Repositories;

public interface IUnitRepository
{
    Task<IReadOnlyList<Unit>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Unit>> SearchAsync(
        string searchText,
        CancellationToken cancellationToken = default);

    Task<RecordChangeResult> AddAsync(
        UnitData unit,
        CancellationToken cancellationToken = default);

    Task<RecordChangeResult> UpdateAsync(
        int unitId,
        UnitData unit,
        CancellationToken cancellationToken = default);

    Task<RecordChangeResult> DeactivateAsync(
        int unitId,
        CancellationToken cancellationToken = default);

    Task<RecordChangeResult> ActivateAsync(
        int unitId,
        CancellationToken cancellationToken = default);
}
