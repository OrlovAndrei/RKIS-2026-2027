using System.Security.Cryptography;
using System.Text;

namespace TodoListApp;

internal static class ProfileSession
{
    private const int Iterations = 600_000;
    private const int KeyLength = 32;

    public static bool ChooseProfile()
    {
        while (true)
        {
            string choice = CommandInput.Read("Войти в существующий профиль? [y/n] ").Trim();
            if (choice.Equals("exit", StringComparison.OrdinalIgnoreCase))
                return false;

            try
            {
                Profile profile = choice.ToLowerInvariant() switch
                {
                    "y" => Authenticate(),
                    "n" => CreateProfile(),
                    _ => throw new FormatException("Введите y для входа, n для регистрации или exit для выхода.")
                };
                AppInfo.SignIn(profile);
                Console.WriteLine($"Вход выполнен: {profile.Login}. Введите help для списка команд.");
                return true;
            }
            catch (FormatException exception)
            {
                Console.WriteLine(exception.Message);
            }
        }
    }

    private static Profile Authenticate()
    {
        string login = CommandInput.Read("Логин: ").Trim();
        string password = ReadPassword();
        Profile? profile = AppInfo.Profiles.FirstOrDefault(existing =>
            existing.Login.Equals(login, StringComparison.OrdinalIgnoreCase));

        if (profile is null || !MatchesPassword(password, profile.Password))
            throw new FormatException("Неверный логин или пароль.");

        return profile;
    }

    private static Profile CreateProfile()
    {
        string login = CommandInput.Read("Логин: ").Trim();
        if (login.Length == 0)
            throw new FormatException("Введите непустой логин.");

        string password = ReadPassword();
        if (password.Length == 0)
            throw new FormatException("Введите непустой пароль.");

        Profile profile = CommandInput.ReadProfile(Guid.NewGuid(), login, EncodePassword(password));
        AppInfo.Register(profile);
        return profile;
    }

    private static string EncodePassword(string value)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] key = Rfc2898DeriveBytes.Pbkdf2(value, salt, Iterations, HashAlgorithmName.SHA256, KeyLength);
        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(key)}";
    }

    private static bool MatchesPassword(string value, string encoded)
    {
        string[] parts = encoded.Split(':');
        if (parts.Length != 2)
            return false;

        byte[] salt = Convert.FromBase64String(parts[0]);
        byte[] expected = Convert.FromBase64String(parts[1]);
        byte[] key = Rfc2898DeriveBytes.Pbkdf2(value, salt, Iterations, HashAlgorithmName.SHA256, KeyLength);
        return CryptographicOperations.FixedTimeEquals(key, expected);
    }

    private static string ReadPassword()
    {
        if (Console.IsInputRedirected)
            return CommandInput.Read("Пароль: ");

        Console.Write("Пароль: ");
        var password = new StringBuilder();
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(intercept: true);
            switch (key.Key)
            {
                case ConsoleKey.Enter:
                    Console.WriteLine();
                    return password.ToString();
                case ConsoleKey.Backspace when password.Length > 0:
                    password.Length--;
                    break;
                default:
                    if (!char.IsControl(key.KeyChar))
                        password.Append(key.KeyChar);
                    break;
            }
        }
    }
}
