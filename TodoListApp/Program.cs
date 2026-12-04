using System;
using System.Collections.Generic;
using System.IO;

namespace TodoListApp
{
    class Program
    {
        private const string CommandPrefix = "> ";

        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили, Погиба и Гуляев!");

            string dataDirPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
            string profilePath = Path.Combine(dataDirPath, "profile.csv");

            FileManager.EnsureDataDirectory(dataDirPath);
            if (!File.Exists(profilePath))
                File.WriteAllText(profilePath, "");

            AppInfo.DataDirPath = dataDirPath;
            AppInfo.ProfileFilePath = profilePath;
            AppInfo.Profiles = FileManager.LoadProfiles(profilePath);
            AppInfo.TodosByUser = new Dictionary<Guid, List<TodoItem>>();

            while (true)
            {
                if (AppInfo.CurrentProfileId == null)
                {
                    if (!SelectOrCreateProfile())
                        return;
                }

                while (AppInfo.CurrentProfileId != null)
                {
                    Console.Write(CommandPrefix);
                    string input = Console.ReadLine();
                    if (input == null)
                        return;

                    ICommand command = CommandParser.Parse(input);
                    command.Execute();

                    if (command is AddCommand || command is DeleteCommand || command is UpdateCommand || command is StatusCommand)
                    {
                        AppInfo.UndoStack.Push(command);
                        AppInfo.RedoStack.Clear();
                    }

                    if (command is ExitCommand)
                        return;
                }
            }
        }

        static bool SelectOrCreateProfile()
        {
            while (true)
            {
                Console.Write("Войти в существующий профиль? [y/n]: ");
                string choice = Console.ReadLine();
                if (choice == null)
                    return false;

                choice = choice.Trim().ToLower();
                if (choice == "y")
                {
                    string login = ReadUserInput("Введите логин: ");
                    string password = ReadUserInput("Введите пароль: ");

                    Profile found = null;
                    foreach (Profile p in AppInfo.Profiles)
                    {
                        if (p.Login == login && p.Password == password)
                        {
                            found = p;
                            break;
                        }
                    }

                    if (found == null)
                    {
                        Console.WriteLine("Неверный логин или пароль.");
                        continue;
                    }

                    ActivateProfile(found);
                    Console.WriteLine($"Выполнен вход: {found.GetInfo()}.");
                    if (AppInfo.Todos.Count > 0)
                        Console.WriteLine($"Загружено задач: {AppInfo.Todos.Count}.");
                    return true;
                }

                if (choice == "n")
                {
                    string login = ReadUserInput("Введите логин: ");
                    if (string.IsNullOrWhiteSpace(login))
                    {
                        Console.WriteLine("Логин не может быть пустым.");
                        continue;
                    }

                    bool exists = false;
                    foreach (Profile p in AppInfo.Profiles)
                    {
                        if (p.Login == login)
                        {
                            exists = true;
                            break;
                        }
                    }

                    if (exists)
                    {
                        Console.WriteLine("Пользователь с таким логином уже существует.");
                        continue;
                    }

                    string password = ReadUserInput("Введите пароль: ");
                    string firstName = ReadUserInput("Введите свое имя: ");
                    string lastName = ReadUserInput("Введите свою фамилию: ");
                    int birthYear = ReadIntInput("Введите год рождения: ");

                    var newProfile = new Profile(login, password, firstName, lastName, birthYear);
                    AppInfo.Profiles.Add(newProfile);
                    FileManager.SaveProfiles(AppInfo.Profiles, AppInfo.ProfileFilePath);

                    ActivateProfile(newProfile);
                    Console.WriteLine($"Добавлен пользователь {newProfile.GetInfo()}.");
                    return true;
                }

                Console.WriteLine("Введите y или n.");
            }
        }

        static void ActivateProfile(Profile profile)
        {
            AppInfo.CurrentProfileId = profile.Id;
            AppInfo.ClearHistory();

            string todoPath = AppInfo.TodoFilePath;
            if (!File.Exists(todoPath))
                File.WriteAllText(todoPath, "");

            TodoList loaded = FileManager.LoadTodos(todoPath);
            var list = new List<TodoItem>();
            foreach (TodoItem item in loaded)
            {
                list.Add(item);
            }

            AppInfo.TodosByUser[profile.Id] = list;
            AppInfo.Todos = new TodoList(list);
            AppInfo.Todos.OnTodoAdded += FileManager.SaveTodoList;
            AppInfo.Todos.OnTodoDeleted += FileManager.SaveTodoList;
            AppInfo.Todos.OnTodoUpdated += FileManager.SaveTodoList;
            AppInfo.Todos.OnStatusChanged += FileManager.SaveTodoList;
        }

        static string ReadUserInput(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine() ?? string.Empty;
        }

        static int ReadIntInput(string prompt)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (input != null && int.TryParse(input, out int result))
                return result;

            Console.WriteLine("Некорректный ввод. Попробуйте снова.");
            return ReadIntInput(prompt);
        }
    }
}
