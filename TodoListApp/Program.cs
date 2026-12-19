class Program
{
    private static void Main()
    {
        try
        {
            FileManager.EnsureDataDirectory(FileManager.DataPath);
            AppInfo.Profiles.AddRange(FileManager.LoadProfiles());
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or FormatException or ArgumentException)
        {
            Console.WriteLine(error.Message);
            return;
        }

        while (true)
        {
            try
            {
                if (AppInfo.CurrentProfileId == null)
                {
                    if (!SelectProfile()) break;
                    continue;
                }

                string? input = Console.ReadLine();
                if (input == null || input.Trim() == "exit") break;
                if (string.IsNullOrWhiteSpace(input)) continue;
                ICommand command = CommandParser.Parse(input);
                command.Execute();
                if (command is ChangeCommand)
                {
                    AppInfo.UndoStack.Push(command);
                    AppInfo.RedoStack.Clear();
                }
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or FormatException or ArgumentException)
            {
                Console.WriteLine(error.Message);
            }
        }
    }

    private static bool SelectProfile()
    {
        Console.WriteLine("Войти в существующий профиль? [y/n]");
        string? choice = Console.ReadLine()?.Trim().ToLowerInvariant();
        if (choice == null || choice == "exit") return false;
        if (choice != "y" && choice != "n")
        {
            Console.WriteLine("Введите y или n.");
            return true;
        }

        string? login = ReadField("Логин: ");
        string? password = ReadField("Пароль: ");
        if (login == null || password == null) return false;

        Profile profile;
        if (choice == "y")
        {
            Profile? existing = AppInfo.Profiles.Find(p => p.Login == login && p.Password == password);
            if (existing == null)
            {
                Console.WriteLine("Неверный логин или пароль.");
                return true;
            }
            profile = existing;
        }
        else
        {
            if (AppInfo.Profiles.Any(p => p.Login == login))
                throw new ArgumentException("Логин уже занят.");
            string? firstName = ReadField("Имя: ");
            string? lastName = ReadField("Фамилия: ");
            string? year = ReadField("Год рождения: ");
            if (firstName == null || lastName == null || year == null) return false;
            if (!int.TryParse(year, out int birthYear))
                throw new ArgumentException("Некорректный год рождения.");
            profile = new Profile(Guid.NewGuid(), login, password, firstName, lastName, birthYear);
            FileManager.SaveProfiles(AppInfo.Profiles.Append(profile));
            AppInfo.Profiles.Add(profile);
        }

        AppInfo.Login(profile);
        Console.WriteLine("Вход выполнен. " + profile.GetInfo());
        return true;
    }

    private static string? ReadField(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine();
    }
}
