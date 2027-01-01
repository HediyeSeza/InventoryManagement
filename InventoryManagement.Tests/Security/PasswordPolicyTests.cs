using InventoryManagement.BLL.Common;
using InventoryManagement.BLL.Security;

namespace InventoryManagement.Tests.Security;

public sealed class PasswordPolicyTests
{
    [Theory]
    [InlineData(10)]
    [InlineData(128)]
    public void Validate_LengthAtLimit_IsAccepted(int length)
    {
        PasswordPolicy.Validate(new string('a', length), "admin");
    }

    [Theory]
    [InlineData(9)]
    [InlineData(129)]
    public void Validate_LengthOutsideLimit_IsRejected(int length)
    {
        Assert.Throws<BusinessRuleException>(() => PasswordPolicy.Validate(new string('a', length), "admin"));
    }

    [Theory]
    [InlineData((string?)null)]
    [InlineData("")]
    [InlineData("            ")]
    public void Validate_MissingPassword_IsRejected(string? password)
    {
        Assert.Throws<BusinessRuleException>(() => PasswordPolicy.Validate(password, "admin"));
    }

    [Theory]
    [InlineData("administrator")]
    [InlineData("ADMINISTRATOR")]
    [InlineData(" administrator ")]
    public void Validate_PasswordEqualToUsername_IsRejected(string password)
    {
        Assert.Throws<BusinessRuleException>(() => PasswordPolicy.Validate(password, "administrator"));
    }
}
