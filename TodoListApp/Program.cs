
using System;
using System.IO;
using System.Linq;

namespace TodoListApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FileManager.EnsureDataDirectory(FileManager.DataDirectory);

            AppInfo.Profiles = FileManager.LoadProfiles(
                FileManager.ProfileFilePath
            );

            CommandParser parser = new CommandParser();

            while (true)
            {
                Profile profile = LoginOrRegister();
                AppInfo.CurrentProfile = profile;

                string todosPath = FileManager.GetTodosFilePath(profile.Id);

                AppInfo.Todos = File.Exists(todosPath)
                    ? FileManager.LoadTodos(todosPath)
                    : new TodoList();

                // Подписка на события списка задач
                AppInfo.Todos.OnTodoAdded += FileManager.SaveTodoList;
                AppInfo.Todos.OnTodoDeleted += FileManager.SaveTodoList;
                AppInfo.Todos.OnTodoUpdated += FileManager.SaveTodoList;
                AppInfo.Todos.OnStatusChanged += FileManager.SaveTodoList;

                FileManager.SaveTodos(AppInfo.Todos, todosPath);

                AppInfo.UndoStack.Clear();
                AppInfo.RedoStack.Clear();
                AppInfo.ShouldLogout = false;

                Console.WriteLine("\nПрофиль: " + profile.GetInfo());
                Console.WriteLine("Введите 'help' для просмотра списка команд.");

                while (true)
                {
                    Console.Write("\n> ");
                    string input = Console.ReadLine() ?? "";

                    ICommand command = parser.Parse(input);

                    if (command == null)
                        continue;

                    command.Execute();

                    bool successful = false;

                    if (command is AddCommand addCommand)
                        successful = addCommand.WasSuccessful;
                    else if (command is DeleteCommand deleteCommand)
                        successful = deleteCommand.WasSuccessful;
                    else if (command is StatusCommand statusCommand)
                        successful = statusCommand.WasSuccessful;

                    if (successful)
                    {
                        AppInfo.UndoStack.Push(command);
                        AppInfo.RedoStack.Clear();
                    }

                    if (AppInfo.ShouldLogout)
                        break;

                    ExitCommand exitCommand = command as ExitCommand;

                    if (exitCommand != null && exitCommand.ShouldExit)
                        return;
                }
            }
        }

        private static Profile LoginOrRegister()
        {
            while (true)
            {
                Console.WriteLine("\n1. Войти");
                Console.WriteLine("2. Зарегистрироваться");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine() ?? "";

                if (choice == "1")
                {
                    Console.Write("Логин: ");
                    string login = Console.ReadLine() ?? "";

                    Console.Write("Пароль: ");
                    string password = Console.ReadLine() ?? "";

                    Profile profile = AppInfo.Profiles.FirstOrDefault(
                        p => p.Login == login && p.Password == password
                    )!;

                    if (profile != null)
                        return profile;

                    Console.WriteLine("Неверный логин или пароль.");
                }
                else if (choice == "2")
                {
                    Console.Write("Придумайте логин: ");
                    string login = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(login) ||
                        AppInfo.Profiles.Any(p => p.Login == login))
                    {
                        Console.WriteLine("Логин пустой или уже занят.");
                        continue;
                    }

                    Console.Write("Придумайте пароль: ");
                    string password = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(password))
                    {
                        Console.WriteLine("Пароль не может быть пустым.");
                        continue;
                    }

                    Console.Write("Введите имя: ");
                    string firstName = Console.ReadLine() ?? "";

                    Console.Write("Введите фамилию: ");
                    string lastName = Console.ReadLine() ?? "";

                    Console.Write("Введите год рождения: ");

                    int birthYear = int.TryParse(
                        Console.ReadLine(),
                        out int year
                    ) ? year : 2000;

                    Profile profile = new Profile(
                        firstName,
                        lastName,
                        birthYear,
                        login,
                        password
                    );

                    AppInfo.Profiles.Add(profile);

                    FileManager.SaveProfiles(
                        AppInfo.Profiles,
                        FileManager.ProfileFilePath
                    );

                    Console.WriteLine("Регистрация успешна!");
                    return profile;
                }
                else
                {
                    Console.WriteLine("Выберите 1 или 2.");
                }
            }
        }
    }
}
