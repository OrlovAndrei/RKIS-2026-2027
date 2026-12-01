using System;
using System.IO;
using TodoListApp.Commands;

namespace TodoListApp;

internal static class Program
{
    private const int MinBirthYear = 1900;

    private static void Main()
    {
        Console.WriteLine("TodoListApp");
        Console.WriteLine("Работу выполнила Лагай Аделина.");
        Console.WriteLine();

        FileManager.EnsureDataDirectory(DataPaths.DataDirectory);
        LoadProfiles();

        while (true)
        {
            Profile? profile = SelectProfile();

            if (profile is null)
            {
                return;
            }

            AppInfo.SetCurrentProfile(profile);

            Console.WriteLine();
            Console.WriteLine($"Вы вошли в профиль {profile.Login}.");
            Console.WriteLine("Введите help, чтобы увидеть список команд.");

            if (RunCommandLoop())
            {
                return;
            }
        }
    }

    private static void LoadProfiles()
    {
        if (!File.Exists(DataPaths.ProfileFilePath))
        {
            File.WriteAllText(DataPaths.ProfileFilePath, string.Empty);
            return;
        }

        foreach (Profile profile in FileManager.LoadProfiles(DataPaths.ProfileFilePath))
        {
            AppInfo.Profiles.Add(profile);
        }
    }

    private static Profile? SelectProfile()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Войти в существующий профиль? [y/n]");
            Console.Write("> ");
            string? answer = Console.ReadLine()?.Trim().ToLowerInvariant();

            switch (answer)
            {
                case "y":
                    Profile? profile = Login();

                    if (profile is not null)
                    {
                        return profile;
                    }

                    break;

                case "n":
                    return CreateProfile();

                case "exit":
                    return null;

                default:
                    Console.WriteLine("Введите y или n (exit — выход из программы).");
                    break;
            }
        }
    }

    private static Profile? Login()
    {
        if (AppInfo.Profiles.Count == 0)
        {
            Console.WriteLine("Сохранённых профилей нет. Создайте новый профиль.");
            return null;
        }

        string login = ReadNonEmptyString("Логин: ");
        string password = ReadNonEmptyString("Пароль: ");

        Profile? profile = AppInfo.Profiles.FirstOrDefault(
            item => string.Equals(item.Login, login, StringComparison.Ordinal) && item.Password == password);

        if (profile is null)
        {
            Console.WriteLine("Неверный логин или пароль.");
        }

        return profile;
    }

    private static Profile CreateProfile()
    {
        string login = ReadUniqueLogin();
        string password = ReadNonEmptyString("Пароль: ");
        string firstName = ReadNonEmptyString("Введите имя: ");
        string lastName = ReadNonEmptyString("Введите фамилию: ");
        int birthYear = ReadBirthYear("Введите год рождения: ");

        Profile profile = new(Guid.NewGuid(), login, password, firstName, lastName, birthYear);
        AppInfo.Profiles.Add(profile);
        FileManager.SaveProfiles(AppInfo.Profiles, DataPaths.ProfileFilePath);

        return profile;
    }

    private static string ReadUniqueLogin()
    {
        while (true)
        {
            string login = ReadNonEmptyString("Логин: ");

            if (!AppInfo.Profiles.Any(item => string.Equals(item.Login, login, StringComparison.Ordinal)))
            {
                return login;
            }

            Console.WriteLine("Такой логин уже существует.");
        }
    }

    private static bool RunCommandLoop()
    {
        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();

            if (input is null)
            {
                return true;
            }

            if (string.IsNullOrWhiteSpace(input))
            {
                continue;
            }

            ICommand command = CommandParser.Parse(input);

            if (command is ExitCommand)
            {
                return true;
            }

            if (command is ProfileOutCommand)
            {
                AppInfo.ClearCurrentProfile();
                Console.WriteLine("Вы вышли из профиля.");
                return false;
            }

            command.Execute();

            if (command is IUndoableCommand)
            {
                AppInfo.UndoStack.Push(command);
                AppInfo.RedoStack.Clear();
            }
        }
    }

    private static string ReadNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            Console.WriteLine("Ошибка: значение не может быть пустым.");
        }
    }

    private static int ReadBirthYear(string prompt)
    {
        int currentYear = DateTime.Now.Year;

        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine();

            if (int.TryParse(value, out int birthYear) && birthYear >= MinBirthYear && birthYear <= currentYear)
            {
                return birthYear;
            }

            Console.WriteLine($"Ошибка: введите целое число от {MinBirthYear} до {currentYear}.");
        }
    }
}