using System.Text;

internal static class ProfileInput
{
    public static bool Select(string directory, string profilesPath)
    {
        while (true)
        {
            Console.Write("Войти в существующий профиль? [y/n] ");
            string? mode = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (mode is null)
                return false;

            Profile? profile;
            if (mode == "y")
                profile = Login();
            else if (mode == "n")
                profile = Register(directory, profilesPath);
            else
            {
                Console.WriteLine("Введите y для входа или n для регистрации.");
                continue;
            }

            if (profile is null)
                continue;

            AppInfo.StartSession(profile, directory);
            Console.WriteLine($"Профиль {profile.Login} открыт.");
            return true;
        }
    }

    private static Profile? Login()
    {
        string? login = ReadField("Логин: ");
        string? password = login is null ? null : ReadPassword();
        if (password is null)
            return null;

        Profile? profile = AppInfo.Profiles.FirstOrDefault(p =>
            string.Equals(p.Login, login, StringComparison.OrdinalIgnoreCase));
        if (profile is not null && PasswordHash.Verify(password, profile.Password))
            return profile;

        Console.WriteLine("Неверный логин или пароль.");
        return null;
    }

    private static Profile? Register(string directory, string profilesPath)
    {
        string? login = ReadField("Новый логин: ");
        if (login is null)
            return null;
        if (string.IsNullOrWhiteSpace(login) || AppInfo.Profiles.Any(p =>
            string.Equals(p.Login, login, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("Логин пуст или уже занят.");
            return null;
        }

        string? password = ReadPassword();
        if (password is null)
            return null;
        if (string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine("Пароль должен содержать хотя бы один непробельный символ.");
            return null;
        }

        string? firstName = ReadField("Имя: ");
        if (firstName is null)
            return null;
        string? lastName = ReadField("Фамилия: ");
        if (lastName is null)
            return null;
        string? year = ReadField("Год рождения: ");
        if (year is null)
            return null;
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
            !int.TryParse(year, out int birthYear) || birthYear < 1 || birthYear > DateTime.Now.Year)
        {
            Console.WriteLine("Проверьте имя, фамилию и год рождения.");
            return null;
        }

        var profile = new Profile(Guid.NewGuid(), login, PasswordHash.Create(password), firstName, lastName, birthYear);
        if (AppInfo.Profiles.Count == 0 &&
            FileManager.MatchesLegacyProfile(Path.Combine(directory, "profile.txt"), profile))
        {
            TodoList oldTodos = FileManager.LoadTodos(Path.Combine(directory, "todo.csv"));
            FileManager.SaveTodos(oldTodos, Path.Combine(directory, $"todos_{profile.Id:D}.csv"));
        }

        FileManager.SaveProfiles(AppInfo.Profiles.Append(profile), profilesPath);
        AppInfo.Profiles.Add(profile);
        return profile;
    }

    private static string? ReadField(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim();
    }

    private static string? ReadPassword()
    {
        Console.Write("Пароль: ");
        if (Console.IsInputRedirected)
            return Console.ReadLine();

        var password = new StringBuilder();
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password.ToString();
            }

            if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                password.Length--;
            else if (!char.IsControl(key.KeyChar))
                password.Append(key.KeyChar);
        }
    }
}
