using System;
using System.IO;
using TodoListApp.Commands;

namespace TodoListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнил Матущенко Илья Станиславович, группа 3831.9");

            string dataDir = Path.Combine(AppContext.BaseDirectory, "data");
            string profilePath = Path.Combine(dataDir, "profile.csv");
            AppInfo.DataDir = dataDir;

            FileManager.EnsureDataDirectory(dataDir);
            if (!File.Exists(profilePath))
            {
                File.WriteAllText(profilePath, "");
            }
            AppInfo.Profiles = FileManager.LoadProfiles(profilePath);

            while (true)
            {
                if (!AppInfo.CurrentProfileId.HasValue)
                {
                    if (!SelectProfile(profilePath, dataDir))
                    {
                        break;
                    }
                }

                Console.Write("\nВведите команду: ");
                string input = Console.ReadLine();
                if (input == null) break;

                ICommand command = CommandParser.Parse(input);
                command.Execute();

                if ((command is AddCommand a && a.WasExecuted) ||
                    (command is DeleteCommand d && d.WasExecuted) ||
                    (command is UpdateCommand u && u.WasExecuted) ||
                    (command is StatusCommand s && s.WasExecuted))
                {
                    AppInfo.UndoStack.Push(command);
                    AppInfo.RedoStack.Clear();
                }
            }
        }

        static bool SelectProfile(string profilePath, string dataDir)
        {
            while (!AppInfo.CurrentProfileId.HasValue)
            {
                Console.Write("Войти в существующий профиль? [y/n] ");
                string answer = Console.ReadLine();
                if (answer == null) return false;
                answer = answer.Trim().ToLower();

                if (answer == "y")
                {
                    Console.Write("Введите логин: ");
                    string login = Console.ReadLine() ?? "";

                    Console.Write("Введите пароль: ");
                    string password = Console.ReadLine() ?? "";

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
                        Console.WriteLine("Неверный логин или пароль");
                        continue;
                    }

                    EnterProfile(found, dataDir);
                    Console.WriteLine($"Вход выполнен: {found.GetInfo()}");
                }
                else if (answer == "n")
                {
                    Console.Write("Введите логин: ");
                    string login = Console.ReadLine() ?? "";

                    Console.Write("Введите пароль: ");
                    string password = Console.ReadLine() ?? "";

                    Console.Write("Введите имя: ");
                    string firstName = Console.ReadLine() ?? "";

                    Console.Write("Введите фамилию: ");
                    string lastName = Console.ReadLine() ?? "";

                    int birthYear;
                    while (true)
                    {
                        Console.Write("Введите год рождения: ");
                        string yearInput = Console.ReadLine();
                        if (int.TryParse(yearInput, out birthYear))
                        {
                            break;
                        }
                        Console.WriteLine("Введите корректное число");
                    }

                    Profile created = new Profile(login, password, firstName, lastName, birthYear);
                    AppInfo.Profiles.Add(created);
                    FileManager.SaveProfiles(AppInfo.Profiles, profilePath);

                    EnterProfile(created, dataDir);
                    Console.WriteLine($"Добавлен пользователь {created.GetInfo()}");
                }
                else
                {
                    Console.WriteLine("Введите y или n");
                }
            }
            return true;
        }

        static void EnterProfile(Profile profile, string dataDir)
        {
            AppInfo.CurrentProfileId = profile.Id;
            AppInfo.UndoStack.Clear();
            AppInfo.RedoStack.Clear();

            string userTodoPath = FileManager.GetTodosFilePath(dataDir, profile.Id);
            TodoList todoList;
            if (File.Exists(userTodoPath))
            {
                todoList = FileManager.LoadTodos(userTodoPath);
            }
            else
            {
                todoList = new TodoList();
                File.WriteAllText(userTodoPath, "");
            }
            todoList.OnTodoAdded += FileManager.SaveTodoList;
            todoList.OnTodoDeleted += FileManager.SaveTodoList;
            todoList.OnTodoUpdated += FileManager.SaveTodoList;
            todoList.OnStatusChanged += FileManager.SaveTodoList;

            AppInfo.TodosByUser[profile.Id] = todoList;
        }
    }
}
