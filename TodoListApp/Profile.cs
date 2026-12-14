using System.Security.Cryptography;

class Profile(Guid id, string login, string password, string firstName, string lastName, int birthYear)
{
    public Guid Id { get; } = id;
    public string Login { get; } = login;
    public string Password { get; } = password;
    public string FirstName { get; } = firstName;
    public string LastName { get; } = lastName;
    public int BirthYear { get; } = birthYear;
    public string GetInfo() => $"{FirstName} {LastName}, возраст {DateTime.Today.Year - BirthYear}";

    public static Profile Create(string login, string password, string firstName, string lastName, int birthYear)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        string hash = Convert.ToBase64String(salt) + "." + Convert.ToBase64String(Hash(password, salt));
        return new Profile(Guid.NewGuid(), login, hash, firstName, lastName, birthYear);
    }

    public bool MatchesPassword(string value)
    {
        string[] parts = Password.Split('.');
        if (parts.Length != 2) return false;
        byte[] salt = Convert.FromBase64String(parts[0]);
        return CryptographicOperations.FixedTimeEquals(Hash(value, salt), Convert.FromBase64String(parts[1]));
    }

    private static byte[] Hash(string value, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(value, salt, 600000, HashAlgorithmName.SHA256, 32);
}
