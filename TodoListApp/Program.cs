using System;
using System.IO;
using System.Linq;

namespace TodoListApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили: Лукьяненко Даниил, Мироненко Данил, гр. 3831.9");

            AppInfo.DataDirPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
            AppInfo.ProfileCsvPath = Path.Combine(AppInfo.DataDirPath, "profile.csv");

            FileManager.EnsureDataDirectory(AppInfo.DataDirPath);
            AppInfo.Profiles = FileManager.LoadProfiles(AppInfo.ProfileCsvPath);

            while (true)
            {
                if (!AppInfo.CurrentProfileId.HasValue)
                {
                    if (!HandleProfileSelection())
                    {
                        break;
                    }
                    continue;
                }

                Console.Write($"[{AppInfo.CurrentProfile?.Login}]> ");
                string? input = Console.ReadLine();
                if (input == null)
                {
                    break;
                }
                if (string.IsNullOrWhiteSpace(input))
                {
                    continue;
                }

                ICommand command = CommandParser.Parse(input);
                command.Execute();

                if (command is UndoableCommand undoable && undoable.IsExecuted)
                {
                    AppInfo.UndoStack.Push(command);
                    AppInfo.RedoStack.Clear();
                }
            }
        }

        private static bool HandleProfileSelection()
        {
            Console.WriteLine("\n--- Управление профилями ---");
            Console.Write("Войти в существующий профиль? [y/n]: ");
            string? rawChoice = Console.ReadLine();
            if (rawChoice == null)
            {
                return false;
            }
            string choice = rawChoice.Trim('\uFEFF', ' ', '\t', '\r', '\n').ToLower();

            if (choice == "y")
            {
                if (AppInfo.Profiles.Count == 0)
                {
                    Console.WriteLine("Нет зарегистрированных профилей. Создайте новый профиль.");
                    return CreateNewProfile();
                }

                Console.Write("Введите логин: ");
                string? rawLogin = Console.ReadLine();
                if (rawLogin == null) return false;
                string login = rawLogin.Trim();

                Console.Write("Введите пароль: ");
                string? rawPassword = Console.ReadLine();
                if (rawPassword == null) return false;
                string password = rawPassword.Trim();

                var profile = AppInfo.Profiles.FirstOrDefault(p =>
                    p.Login.Equals(login, StringComparison.OrdinalIgnoreCase) && p.Password == password);

                if (profile != null)
                {
                    AppInfo.SwitchProfile(profile.Id);
                    Console.WriteLine($"Успешный вход! Текущий пользователь: {profile.GetInfo()}");
                }
                else
                {
                    Console.WriteLine("Ошибка: неверный логин или пароль.");
                }
            }
            else if (choice == "n")
            {
                return CreateNewProfile();
            }
            else
            {
                Console.WriteLine("Пожалуйста, введите 'y' или 'n'.");
            }
            return true;
        }

        private static bool CreateNewProfile()
        {
            Console.WriteLine("--- Регистрация нового профиля ---");
            Console.Write("Введите логин: ");
            string? rawLogin = Console.ReadLine();
            if (rawLogin == null) return false;
            string login = rawLogin.Trim();
            if (string.IsNullOrWhiteSpace(login))
            {
                Console.WriteLine("Ошибка: логин не может быть пустым.");
                return true;
            }

            if (AppInfo.Profiles.Any(p => p.Login.Equals(login, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Ошибка: пользователь с таким логином уже существует.");
                return true;
            }

            Console.Write("Введите пароль: ");
            string? rawPassword = Console.ReadLine();
            if (rawPassword == null) return false;
            string password = rawPassword.Trim();

            Console.Write("Введите имя: ");
            string? rawFirstName = Console.ReadLine();
            if (rawFirstName == null) return false;
            string firstName = rawFirstName.Trim();

            Console.Write("Введите фамилию: ");
            string? rawLastName = Console.ReadLine();
            if (rawLastName == null) return false;
            string lastName = rawLastName.Trim();

            Console.Write("Введите год рождения: ");
            string? rawBirthYear = Console.ReadLine();
            if (rawBirthYear == null) return false;
            if (!int.TryParse(rawBirthYear, out int birthYear) || birthYear < 1 || birthYear > DateTime.Now.Year)
            {
                Console.WriteLine("Ошибка: введите корректный год рождения.");
                return true;
            }

            Guid newId = Guid.NewGuid();
            var newProfile = new Profile(newId, login, password, firstName, lastName, birthYear);

            AppInfo.Profiles.Add(newProfile);
            FileManager.SaveProfiles(AppInfo.Profiles, AppInfo.ProfileCsvPath);

            AppInfo.SwitchProfile(newId);

            Console.WriteLine($"Профиль успешно создан! ID: {newId}");
            return true;
        }
    }
}
