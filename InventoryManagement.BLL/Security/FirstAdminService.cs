using System.Data.Common;
using InventoryManagement.BLL.Common;
using InventoryManagement.DAL.Infrastructure;
using InventoryManagement.DAL.Models;
using InventoryManagement.DAL.Repositories;

namespace InventoryManagement.BLL.Security;

public sealed class FirstAdminService : IFirstAdminService
{
    private readonly IFirstAdminRepository _firstAdminRepository;

    /// <summary>
    /// Creates the first administrator service using the SQL Server connection string environment variable.
    /// </summary>
    public FirstAdminService()
        : this(new FirstAdminRepository(new SqlConnectionFactory()))
    {
    }

    public FirstAdminService(IFirstAdminRepository firstAdminRepository)
    {
        _firstAdminRepository = firstAdminRepository ?? throw new ArgumentNullException(nameof(firstAdminRepository));
    }

    public async Task CreateAsync(FirstAdminInput admin, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(admin);

        var firstName = ValidateText(admin.FirstName, 100, "نام");
        var lastName = ValidateText(admin.LastName, 100, "نام خانوادگی");
        var username = ValidateText(admin.Username, 50, "نام کاربری");
        PasswordPolicy.Validate(admin.Password, username);
        if (!string.Equals(admin.Password, admin.ConfirmPassword, StringComparison.Ordinal))
        {
            throw new BusinessRuleException("رمز عبور و تکرار آن یکسان نیستند.");
        }

        // Hashing is slow by design. It runs outside the UI thread and before the database transaction starts.
        var passwordHash = await Task.Run(() => PasswordHasher.Hash(admin.Password), cancellationToken);
        var data = new FirstAdminData(firstName, lastName, username, passwordHash);

        EnsureSuccess(await SaveAsync(data, cancellationToken));
    }

    private async Task<FirstAdminResult> SaveAsync(FirstAdminData data, CancellationToken cancellationToken)
    {
        try
        {
            return await _firstAdminRepository.CreateAsync(data, cancellationToken);
        }
        catch (DbException)
        {
            // Database details stay out of the UI. If the connection was lost during the commit,
            // the next attempt reports that the administrator already exists.
            throw new BusinessRuleException(
                "ساخت مدیر سیستم کامل نشد. اتصال SQL Server و اجرای اسکریپت‌های پایگاه‌داده را بررسی کنید و دوباره تلاش کنید.");
        }
    }

    private static string ValidateText(string? text, int maxLength, string fieldName)
    {
        var value = TextNormalizer.Normalize(text);
        if (value.Length == 0)
        {
            throw new BusinessRuleException($"{fieldName} را وارد کنید.");
        }

        if (value.Length > maxLength)
        {
            throw new BusinessRuleException($"{fieldName} نباید بیشتر از {maxLength} نویسه باشد.");
        }

        return value;
    }

    private static void EnsureSuccess(FirstAdminResult result)
    {
        if (result == FirstAdminResult.Success)
        {
            return;
        }

        throw new BusinessRuleException(result switch
        {
            FirstAdminResult.AlreadyCompleted =>
                "راه‌اندازی اولیه قبلاً انجام شده است و مدیر اولیهٔ دیگری ساخته نمی‌شود.",
            FirstAdminResult.SeedMissing =>
                "نقش مدیر سیستم یا مجوزهای لازم آن آماده نیست. اسکریپت نقش‌ها و مجوزها را بررسی کنید.",
            _ => throw new InvalidOperationException($"Unexpected result: {result}.")
        });
    }
}
