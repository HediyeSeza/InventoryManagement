using InventoryManagement.BLL.Common;
using InventoryManagement.DAL.Infrastructure;
using InventoryManagement.DAL.Models;
using InventoryManagement.DAL.Repositories;

namespace InventoryManagement.BLL.Categories;

public sealed class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    /// <summary>
    /// Creates the category service using the SQL Server connection string environment variable.
    /// </summary>
    public CategoryService()
        : this(new CategoryRepository(new SqlConnectionFactory()))
    {
    }

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
    }

    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _categoryRepository.GetAllAsync(cancellationToken);
        return items.Select(ToDto).ToArray();
    }

    public async Task<IReadOnlyList<CategoryDto>> SearchAsync(
        string searchText,
        CancellationToken cancellationToken = default)
    {
        var normalizedText = TextNormalizer.Normalize(searchText);
        if (normalizedText.Length == 0)
        {
            return Array.Empty<CategoryDto>();
        }

        var items = await _categoryRepository.SearchAsync(normalizedText, cancellationToken);
        return items.Select(ToDto).ToArray();
    }

    public async Task AddAsync(CategoryInput category, CancellationToken cancellationToken = default)
    {
        var data = ToValidData(category);
        EnsureSuccess(await _categoryRepository.AddAsync(data, cancellationToken));
    }

    public async Task UpdateAsync(
        int categoryId,
        CategoryInput category,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(categoryId);
        var data = ToValidData(category);
        EnsureSuccess(await _categoryRepository.UpdateAsync(categoryId, data, cancellationToken));
    }

    public async Task DeactivateAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(categoryId);
        EnsureSuccess(await _categoryRepository.DeactivateAsync(categoryId, cancellationToken));
    }

    public async Task ActivateAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(categoryId);
        EnsureSuccess(await _categoryRepository.ActivateAsync(categoryId, cancellationToken));
    }

    private static CategoryDto ToDto(Category category) => new(
        category.CategoryId,
        category.CategoryName,
        category.Description,
        category.IsActive,
        category.CreatedAt);

    private static CategoryData ToValidData(CategoryInput category)
    {
        ArgumentNullException.ThrowIfNull(category);

        var name = TextNormalizer.Normalize(category.CategoryName);
        if (name.Length is 0 or > 100)
        {
            throw new BusinessRuleException("نام دسته‌بندی الزامی است و نباید بیشتر از ۱۰۰ نویسه باشد.");
        }

        var description = string.IsNullOrWhiteSpace(category.Description) ? null : category.Description.Trim();
        if (description?.Length > 500)
        {
            throw new BusinessRuleException("توضیحات نباید بیشتر از ۵۰۰ نویسه باشد.");
        }

        return new CategoryData(name, description);
    }

    private static void EnsureSuccess(RecordChangeResult result)
    {
        if (result == RecordChangeResult.Success)
        {
            return;
        }

        throw new BusinessRuleException(result switch
        {
            RecordChangeResult.NotFound => "دسته‌بندی انتخاب‌شده پیدا نشد. فهرست را تازه‌سازی کنید.",
            RecordChangeResult.DuplicateName =>
                "دسته‌بندی دیگری با همین نام وجود دارد. موارد غیرفعال را هم بررسی کنید.",
            RecordChangeResult.InUse => "این دسته‌بندی در کالاها استفاده شده است و نمی‌توان آن را غیرفعال کرد.",
            _ => throw new InvalidOperationException($"Unexpected result: {result}.")
        });
    }
}
