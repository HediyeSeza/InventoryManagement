using InventoryManagement.BLL.Common;

namespace InventoryManagement.BLL.Units;

/// <summary>
/// Manages units. Write methods throw <see cref="BusinessRuleException"/> when a rule is broken.
/// </summary>
public interface IUnitService
{
    Task<IReadOnlyList<UnitDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UnitDto>> SearchAsync(
        string searchText,
        CancellationToken cancellationToken = default);

    Task AddAsync(UnitInput unit, CancellationToken cancellationToken = default);

    Task UpdateAsync(
        int unitId,
        UnitInput unit,
        CancellationToken cancellationToken = default);

    Task DeactivateAsync(int unitId, CancellationToken cancellationToken = default);

    Task ActivateAsync(int unitId, CancellationToken cancellationToken = default);
}
