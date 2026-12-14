static class ProfileMenu
{
    public static Profile Choose()
    {
        while (true)
        {
            string choice = ConsoleInput.Required("Войти в существующий профиль? [y/n] ").ToLowerInvariant();
            if (choice is not ("y" or "n")) continue;
            string login = ConsoleInput.Required("Логин: ");
            Profile? existing = AppInfo.Profiles.Find(p => p.Login.Equals(login, StringComparison.OrdinalIgnoreCase));
            if (choice == "y")
            {
                string password = ConsoleInput.Required("Пароль: ");
                if (existing != null && existing.MatchesPassword(password)) return existing;
                Console.WriteLine("Неверный логин или пароль.");
                continue;
            }
            if (existing != null)
            {
                Console.WriteLine("Логин уже занят.");
                continue;
            }
            return Register(login);
        }
    }

    private static Profile Register(string login)
    {
        string password = ConsoleInput.Required("Пароль: ");
        string firstName = ConsoleInput.Required("Имя: ");
        string lastName = ConsoleInput.Required("Фамилия: ");
        int year = ConsoleInput.BirthYear();
        var profile = Profile.Create(login, password, firstName, lastName, year);
        FileManager.SaveProfiles(AppInfo.Profiles.Append(profile));
        AppInfo.Profiles.Add(profile);
        Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {DateTime.Today.Year - year}");
        return profile;
    }
}
