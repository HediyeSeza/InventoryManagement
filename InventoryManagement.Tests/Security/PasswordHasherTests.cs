using System.Security.Cryptography;
using InventoryManagement.BLL.Security;

namespace InventoryManagement.Tests.Security;

public sealed class PasswordHasherTests
{
    // Test-only value. The hash was calculated independently with Python hashlib.pbkdf2_hmac.
    private const string Password = "Test-Password-1";
    private const string Salt = "AAECAwQFBgcICQoLDA0ODw==";
    private const string HashText = "zBPB705iGXwmDEBFYI1GalAjRPufGXVcmJu2TkgxSog=";
    private const string StoredHash = $"PBKDF2-SHA256$600000${Salt}${HashText}";

    [Fact]
    public void Hash_SamePassword_GivesDifferentSaltAndHash()
    {
        var first = PasswordHasher.Hash(Password).Split('$');
        var second = PasswordHasher.Hash(Password).Split('$');

        Assert.NotEqual(first[2], second[2]);
        Assert.NotEqual(first[3], second[3]);
    }

    [Fact]
    public void Hash_UsesExpectedFormat()
    {
        var storedHash = PasswordHasher.Hash(Password);
        var parts = storedHash.Split('$');

        Assert.Equal(4, parts.Length);
        Assert.Equal("PBKDF2-SHA256", parts[0]);
        Assert.Equal("600000", parts[1]);
        Assert.Equal(16, Convert.FromBase64String(parts[2]).Length);
        Assert.Equal(32, Convert.FromBase64String(parts[3]).Length);
        Assert.DoesNotContain(Password, storedHash);
        Assert.True(storedHash.Length <= 500);
    }

    [Theory]
    [InlineData("")]
    [InlineData((string?)null)]
    public void Hash_MissingPassword_Throws(string? password)
    {
        Assert.ThrowsAny<ArgumentException>(() => PasswordHasher.Hash(password!));
    }

    [Theory]
    [InlineData(Password)]
    [InlineData("رمز-آزمایشی-۱۲۳")]
    public void Verify_CorrectPassword_ReturnsTrue(string password)
    {
        Assert.True(PasswordHasher.Verify(password, PasswordHasher.Hash(password)));
    }

    [Fact]
    public void Verify_HashFromAnotherImplementation_ReturnsTrue()
    {
        Assert.True(PasswordHasher.Verify(Password, StoredHash));
    }

    [Theory]
    [InlineData("Test-Password-2")]
    [InlineData("test-password-1")]
    [InlineData("Test-Password-1 ")]
    [InlineData("")]
    [InlineData((string?)null)]
    public void Verify_WrongPassword_ReturnsFalse(string? password)
    {
        Assert.False(PasswordHasher.Verify(password, StoredHash));
    }

    [Theory]
    [InlineData((string?)null)]
    [InlineData("")]
    [InlineData(Password)]
    [InlineData("$$$")]
    [InlineData($"PBKDF2-SHA256$600000${Salt}")]
    [InlineData($"{StoredHash}$extra")]
    [InlineData($"PBKDF2-SHA1$600000${Salt}${HashText}")]
    [InlineData($"PBKDF2-SHA256$text${Salt}${HashText}")]
    [InlineData($"PBKDF2-SHA256$-600000${Salt}${HashText}")]
    [InlineData($"PBKDF2-SHA256$ 600000${Salt}${HashText}")]
    [InlineData($"PBKDF2-SHA256$999999999${Salt}${HashText}")]
    [InlineData($"PBKDF2-SHA256$99999999999999${Salt}${HashText}")]
    [InlineData($"PBKDF2-SHA256$600000$not-base64!${HashText}")]
    [InlineData($"PBKDF2-SHA256$600000$AAAA${HashText}")]
    [InlineData($"PBKDF2-SHA256$600000${Salt}$")]
    [InlineData($"PBKDF2-SHA256$600000${Salt}$AAAA")]
    public void Verify_MalformedHash_ReturnsFalse(string? storedHash)
    {
        Assert.False(PasswordHasher.Verify(Password, storedHash));
    }

    [Fact]
    public void Verify_TooFewStoredIterations_ReturnsFalseEvenForMatchingHash()
    {
        var salt = Convert.FromBase64String(Salt);
        var weakHash = Rfc2898DeriveBytes.Pbkdf2(Password, salt, 1, HashAlgorithmName.SHA256, 32);

        Assert.False(PasswordHasher.Verify(
            Password,
            $"PBKDF2-SHA256$1${Salt}${Convert.ToBase64String(weakHash)}"));
    }
}
