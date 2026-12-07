using System;
using System.IO;
using System.Linq;

namespace TodoListApp
{
    class Program
    {
        private const string HelpHintMessage = "Введите help для списка команд.";

        static void Main(string[] args)
        {
            PrintGreeting();
            InitializeStorage();
            LoadProfiles();

            try
            {
                while (SelectProfile())
                {
                    if (RunCommandLoop())
                    {
                        break;
                    }
                }
            }
            catch (EndOfStreamException)
            {
                // Ввод завершён (например, поток stdin закрыт) — выходим без ошибки.
            }
        }

        private static void PrintGreeting()
        {
            Console.WriteLine("TodoListApp");
            Console.WriteLine("Работу выполнили Левицкий и Лагай");
            Console.WriteLine();
        }

        /// <summary>Готовит папку data и файл профилей при первом запуске.</summary>
        private static void InitializeStorage()
        {
            FileManager.EnsureDataDirectory(FileManager.DataDirectory);

            if (!File.Exists(FileManager.ProfilesFilePath))
            {
                File.WriteAllText(FileManager.ProfilesFilePath, string.Empty);
            }
        }

        private static void LoadProfiles()
        {
            AppInfo.Profiles.Clear();
            AppInfo.Profiles.AddRange(FileManager.LoadProfiles(FileManager.ProfilesFilePath));
        }

        /// <summary>Выбор профиля: вход или регистрация. Возвращает false при завершении ввода.</summary>
        private static bool SelectProfile()
        {
            while (AppInfo.CurrentProfile == null)
            {
                Console.Write("Войти в существующий профиль? [y/n]: ");
                string answer = Console.ReadLine();

                if (answer == null)
                {
                    return false;
                }

                switch (answer.Trim().ToLower())
                {
                    case "y":
                        LoginExistingProfile();
                        break;
                    case "n":
                        CreateNewProfile();
                        break;
                    default:
                        Console.WriteLine("Введите y или n.");
                        break;
                }
            }

            return true;
        }

        private static void LoginExistingProfile()
        {
            string login = ReadRequired("Логин: ");
            string pass = ReadRequired("Пароль: ");

            Profile profile = AppInfo.Profiles.FirstOrDefault(candidate =>
                string.Equals(candidate.Login, login, StringComparison.OrdinalIgnoreCase) &&
                candidate.Password == pass);

            if (profile == null)
            {
                Console.WriteLine("Неверный логин или пароль.");
                return;
            }

            AppInfo.Login(profile);
            Console.WriteLine($"Вы вошли как {profile.GetInfo()}.");
        }

        private static void CreateNewProfile()
        {
            string login = ReadRequired("Логин: ");

            if (AppInfo.Profiles.Any(candidate =>
                    string.Equals(candidate.Login, login, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Пользователь с таким логином уже существует.");
                return;
            }

            string pass = ReadRequired("Пароль: ");
            string firstName = ReadRequired("Введите имя: ");
            string lastName = ReadRequired("Введите фамилию: ");
            int birthYear = ReadBirthYear();

            Profile profile = new Profile(login, pass, firstName, lastName, birthYear);
            AppInfo.Profiles.Add(profile);
            FileManager.SaveProfiles(AppInfo.Profiles, FileManager.ProfilesFilePath);
            AppInfo.Login(profile);
            Console.WriteLine($"Создан профиль: {profile.GetInfo()}.");
        }

        private static string ReadRequired(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string line = Console.ReadLine();

                if (line == null)
                {
                    throw new EndOfStreamException();
                }

                string value = line.Trim().Trim('\uFEFF');
                if (value.Length > 0)
                {
                    return value;
                }

                Console.WriteLine("Значение не может быть пустым.");
            }
        }

        private static int ReadBirthYear()
        {
            while (true)
            {
                Console.Write("Введите год рождения: ");
                string line = Console.ReadLine();

                if (line == null)
                {
                    throw new EndOfStreamException();
                }

                string raw = line.Trim().Trim('\uFEFF');
                if (int.TryParse(raw, out int year) && year >= 1900 && year <= DateTime.Now.Year)
                {
                    return year;
                }

                Console.WriteLine("Некорректный год рождения. Повторите ввод.");
            }
        }

        /// <summary>Командный цикл. Возвращает true, если нужно завершить программу.</summary>
        private static bool RunCommandLoop()
        {
            while (true)
            {
                Console.Write("> ");
                string input = Console.ReadLine();

                if (input == null)
                {
                    return true;
                }

                input = input.Trim();
                if (input.Length == 0)
                {
                    continue;
                }

                ICommand command = CommandParser.Parse(input);

                if (command is ExitCommand)
                {
                    return true;
                }

                AppInfo.ExecuteCommand(command);

                // Команда profile --out сбрасывает профиль — возвращаемся к выбору профиля.
                if (AppInfo.CurrentProfile == null)
                {
                    return false;
                }
            }
        }
    }
}