using System.Security.Cryptography;

internal static class PasswordHash
{
    private const int Iterations = 600_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;

    public static string Create(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] derived = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return $"{Convert.ToBase64String(salt)}${Convert.ToBase64String(derived)}";
    }

    public static bool Verify(string password, string stored)
    {
        string[] fields = stored.Split('$');
        if (fields.Length != 2)
            return false;

        Span<byte> salt = stackalloc byte[SaltSize];
        Span<byte> expected = stackalloc byte[HashSize];
        if (!Convert.TryFromBase64String(fields[0], salt, out int saltLength) || saltLength != SaltSize ||
            !Convert.TryFromBase64String(fields[1], expected, out int hashLength) || hashLength != HashSize)
            return false;

        byte[] derived = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return CryptographicOperations.FixedTimeEquals(derived, expected);
    }
}
