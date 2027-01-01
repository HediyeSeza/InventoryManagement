using System.Globalization;
using System.Security.Cryptography;

namespace InventoryManagement.BLL.Security;

/// <summary>
/// Hashes passwords with PBKDF2-HMAC-SHA256.
/// Stored format: PBKDF2-SHA256$iterations$salt$hash, with the salt and hash in Base64.
/// </summary>
public static class PasswordHasher
{
    private const string AlgorithmName = "PBKDF2-SHA256";
    private const int Iterations = 600_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;

    // Limits for stored values, so a damaged record cannot weaken the check or block the application.
    private const int MinimumStoredIterations = 100_000;
    private const int MaximumStoredIterations = 10_000_000;

    public static string Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);

        // A new random salt gives equal passwords different hashes.
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = DeriveHash(password, salt, Iterations);

        return string.Join(
            '$',
            AlgorithmName,
            Iterations.ToString(CultureInfo.InvariantCulture),
            Convert.ToBase64String(salt),
            Convert.ToBase64String(hash));
    }

    /// <summary>
    /// Returns false for a wrong password and for a missing or malformed stored hash.
    /// </summary>
    public static bool Verify(string? password, string? storedHash)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
        {
            return false;
        }

        var parts = storedHash.Split('$');
        if (parts.Length != 4
            || parts[0] != AlgorithmName
            || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var iterations)
            || iterations is < MinimumStoredIterations or > MaximumStoredIterations
            || !TryDecode(parts[2], SaltSize, out var salt)
            || !TryDecode(parts[3], HashSize, out var expectedHash))
        {
            return false;
        }

        // FixedTimeEquals takes the same time wherever the first difference is.
        return CryptographicOperations.FixedTimeEquals(
            DeriveHash(password, salt, iterations),
            expectedHash);
    }

    private static byte[] DeriveHash(string password, byte[] salt, int iterations) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, HashSize);

    private static bool TryDecode(string text, int expectedSize, out byte[] bytes)
    {
        bytes = new byte[expectedSize];
        return Convert.TryFromBase64String(text, bytes, out var written) && written == expectedSize;
    }
}
