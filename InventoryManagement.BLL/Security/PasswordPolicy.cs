using InventoryManagement.BLL.Common;

namespace InventoryManagement.BLL.Security;

public static class PasswordPolicy
{
    public const int MinimumLength = 10;
    public const int MaximumLength = 128;

    /// <summary>
    /// Throws <see cref="BusinessRuleException"/> when the password does not follow the policy.
    /// </summary>
    public static void Validate(string? password, string username)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new BusinessRuleException("رمز عبور را وارد کنید.");
        }

        if (password.Length < MinimumLength)
        {
            throw new BusinessRuleException("رمز عبور باید حداقل ۱۰ نویسه باشد.");
        }

        if (password.Length > MaximumLength)
        {
            throw new BusinessRuleException("رمز عبور نباید بیشتر از ۱۲۸ نویسه باشد.");
        }

        if (string.Equals(TextNormalizer.Normalize(password), username, StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessRuleException("رمز عبور نباید با نام کاربری یکسان باشد.");
        }
    }
}
