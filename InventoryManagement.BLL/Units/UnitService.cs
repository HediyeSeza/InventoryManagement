using InventoryManagement.BLL.Common;
using InventoryManagement.DAL.Infrastructure;
using InventoryManagement.DAL.Models;
using InventoryManagement.DAL.Repositories;

namespace InventoryManagement.BLL.Units;

public sealed class UnitService : IUnitService
{
    private readonly IUnitRepository _unitRepository;

    /// <summary>
    /// Creates the unit service using the SQL Server connection string environment variable.
    /// </summary>
    public UnitService()
        : this(new UnitRepository(new SqlConnectionFactory()))
    {
    }

    public UnitService(IUnitRepository unitRepository)
    {
        _unitRepository = unitRepository ?? throw new ArgumentNullException(nameof(unitRepository));
    }

    public async Task<IReadOnlyList<UnitDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _unitRepository.GetAllAsync(cancellationToken);
        return items.Select(ToDto).ToArray();
    }

    public async Task<IReadOnlyList<UnitDto>> SearchAsync(
        string searchText,
        CancellationToken cancellationToken = default)
    {
        var normalizedText = TextNormalizer.Normalize(searchText);
        if (normalizedText.Length == 0)
        {
            return Array.Empty<UnitDto>();
        }

        var items = await _unitRepository.SearchAsync(normalizedText, cancellationToken);
        return items.Select(ToDto).ToArray();
    }

    public async Task AddAsync(UnitInput unit, CancellationToken cancellationToken = default)
    {
        var data = ToValidData(unit);
        EnsureSuccess(await _unitRepository.AddAsync(data, cancellationToken));
    }

    public async Task UpdateAsync(
        int unitId,
        UnitInput unit,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(unitId);
        var data = ToValidData(unit);
        EnsureSuccess(await _unitRepository.UpdateAsync(unitId, data, cancellationToken));
    }

    public async Task DeactivateAsync(int unitId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(unitId);
        EnsureSuccess(await _unitRepository.DeactivateAsync(unitId, cancellationToken));
    }

    public async Task ActivateAsync(int unitId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(unitId);
        EnsureSuccess(await _unitRepository.ActivateAsync(unitId, cancellationToken));
    }

    private static UnitDto ToDto(Unit unit) => new(
        unit.UnitId,
        unit.UnitName,
        unit.UnitSymbol,
        unit.IsActive,
        unit.CreatedAt);

    private static UnitData ToValidData(UnitInput unit)
    {
        ArgumentNullException.ThrowIfNull(unit);

        var name = TextNormalizer.Normalize(unit.UnitName);
        if (name.Length is 0 or > 50)
        {
            throw new BusinessRuleException("نام واحد الزامی است و نباید بیشتر از ۵۰ نویسه باشد.");
        }

        var symbol = TextNormalizer.Normalize(unit.UnitSymbol);
        if (symbol.Length is 0 or > 20)
        {
            throw new BusinessRuleException("نماد واحد الزامی است و نباید بیشتر از ۲۰ نویسه باشد.");
        }

        return new UnitData(name, symbol);
    }

    private static void EnsureSuccess(RecordChangeResult result)
    {
        if (result == RecordChangeResult.Success)
        {
            return;
        }

        throw new BusinessRuleException(result switch
        {
            RecordChangeResult.NotFound => "واحد انتخاب‌شده پیدا نشد. فهرست را تازه‌سازی کنید.",
            RecordChangeResult.DuplicateName =>
                "واحد دیگری با همین نام وجود دارد. موارد غیرفعال را هم بررسی کنید.",
            RecordChangeResult.DuplicateSymbol =>
                "واحد دیگری با همین نماد وجود دارد. موارد غیرفعال را هم بررسی کنید.",
            RecordChangeResult.InUse => "این واحد در کالاها استفاده شده است و نمی‌توان آن را غیرفعال کرد.",
            _ => throw new InvalidOperationException($"Unexpected result: {result}.")
        });
    }
}
