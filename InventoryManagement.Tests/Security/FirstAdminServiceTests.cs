using InventoryManagement.BLL.Common;
using InventoryManagement.BLL.Security;
using InventoryManagement.DAL.Models;

namespace InventoryManagement.Tests.Security;

public sealed class FirstAdminServiceTests
{
    private const string Password = "Test-Password-1";

    private static readonly FirstAdminInput ValidInput = new("Test", "Admin", "admin", Password, Password);

    [Fact]
    public async Task CreateAsync_ValidInput_SendsNormalizedDataAndValidHash()
    {
        var repository = new FakeFirstAdminRepository();
        // U+064A and U+0643 are the Arabic Yeh and Kaf. They must be saved as the Persian letters.
        var input = ValidInput with { FirstName = "  \u0643\u064A ", Username = " admin " };

        await new FirstAdminService(repository).CreateAsync(input);

        Assert.Equal(1, repository.CallCount);
        Assert.Equal("\u06A9\u06CC", repository.SavedData!.FirstName);
        Assert.Equal("Admin", repository.SavedData.LastName);
        Assert.Equal("admin", repository.SavedData.Username);
        Assert.DoesNotContain(Password, repository.SavedData.PasswordHash);
        Assert.True(PasswordHasher.Verify(Password, repository.SavedData.PasswordHash));
    }

    public static TheoryData<string, FirstAdminInput> InvalidInputs => new()
    {
        { "first name missing", ValidInput with { FirstName = " " } },
        { "first name too long", ValidInput with { FirstName = new string('a', 101) } },
        { "last name missing", ValidInput with { LastName = "" } },
        { "last name too long", ValidInput with { LastName = new string('a', 101) } },
        { "username missing", ValidInput with { Username = " " } },
        { "username too long", ValidInput with { Username = new string('a', 51) } },
        { "password missing", ValidInput with { Password = "", ConfirmPassword = "" } },
        { "password too short", ValidInput with { Password = "short", ConfirmPassword = "short" } },
        { "password equals username", ValidInput with { Username = Password } },
        { "confirmation differs", ValidInput with { ConfirmPassword = "test-password-1" } }
    };

    [Theory]
    [MemberData(nameof(InvalidInputs), DisableDiscoveryEnumeration = true)]
    public async Task CreateAsync_InvalidInput_IsRejectedBeforeDatabase(string caseName, FirstAdminInput input)
    {
        var repository = new FakeFirstAdminRepository();

        await Assert.ThrowsAsync<BusinessRuleException>(() => new FirstAdminService(repository).CreateAsync(input));

        Assert.True(repository.CallCount == 0, caseName);
    }

    [Theory]
    [InlineData(FirstAdminResult.AlreadyCompleted, "قبلاً")]
    [InlineData(FirstAdminResult.SeedMissing, "مجوزهای لازم")]
    public async Task CreateAsync_FailedResult_GivesSpecificMessage(FirstAdminResult result, string expectedText)
    {
        var service = new FirstAdminService(new FakeFirstAdminRepository { Result = result });

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() => service.CreateAsync(ValidInput));

        Assert.Contains(expectedText, exception.Message);
    }

    [Fact]
    public async Task CreateAsync_DatabaseError_HidesDetails()
    {
        const string secret = "server-name-and-login";
        var service = new FirstAdminService(new FakeFirstAdminRepository { Error = new FakeDbException(secret) });

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() => service.CreateAsync(ValidInput));

        Assert.DoesNotContain(secret, exception.ToString());
    }

    [Fact]
    public void Records_DoNotPrintSecrets()
    {
        var data = new FirstAdminData("Test", "Admin", "admin", "stored-hash");

        Assert.DoesNotContain(Password, ValidInput.ToString());
        Assert.DoesNotContain("stored-hash", data.ToString());
    }
}
