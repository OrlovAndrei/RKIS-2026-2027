using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        PrintHeader();

        AppInfo.DataDirPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
        AppInfo.ProfilesFilePath = Path.Combine(AppInfo.DataDirPath, "profile.csv");

        FileManager.EnsureDataDirectory(AppInfo.DataDirPath);

        if (File.Exists(AppInfo.ProfilesFilePath))
        {
            AppInfo.Profiles = FileManager.LoadProfiles(AppInfo.ProfilesFilePath);
        }
        else
        {
            AppInfo.Profiles = new List<Profile>();
            FileManager.SaveProfiles(AppInfo.Profiles, AppInfo.ProfilesFilePath);
        }

        while (true)
        {
            if (AppInfo.CurrentProfileId == null)
            {
                AuthenticateUser();
                if (AppInfo.CurrentProfileId == null)
                {
                    break;
                }
                Console.WriteLine("\nВведите команду (для справки введите help):");
            }

            Console.Write("> ");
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

            if (IsUndoableSucceeded(command))
            {
                AppInfo.UndoStack.Push(command);
                AppInfo.RedoStack.Clear();
            }
        }
    }

    static bool IsUndoableSucceeded(ICommand command)
    {
        if (command is AddCommand addCommand)
        {
            return addCommand.Succeeded;
        }
        if (command is DeleteCommand deleteCommand)
        {
            return deleteCommand.Succeeded;
        }
        if (command is UpdateCommand updateCommand)
        {
            return updateCommand.Succeeded;
        }
        if (command is StatusCommand statusCommand)
        {
            return statusCommand.Succeeded;
        }
        return false;
    }

    static void PrintHeader()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("Работу выполнили: Чичикин и Мартемьянов");
        Console.WriteLine("Группа: 3831");
        Console.WriteLine("========================================\n");
    }

    static void AuthenticateUser()
    {
        while (AppInfo.CurrentProfileId == null)
        {
            Console.Write("Войти в существующий профиль? [y/n] ");
            string? answer = Console.ReadLine();

            if (answer == null)
            {
                return;
            }

            answer = answer.Trim().ToLower();

            if (answer == "y")
            {
                if (!LoginUser())
                {
                    return;
                }
            }
            else if (answer == "n")
            {
                RegisterUser();
                if (AppInfo.CurrentProfileId == null)
                {
                    return;
                }
            }
            else
            {
                Console.WriteLine("Введите y или n.");
            }
        }
    }

    static bool LoginUser()
    {
        Console.Write("Введите логин: ");
        string? login = Console.ReadLine();
        if (login == null)
        {
            return false;
        }

        Console.Write("Введите пароль: ");
        string? password = Console.ReadLine();
        if (password == null)
        {
            return false;
        }

        foreach (Profile profile in AppInfo.Profiles)
        {
            if (profile.Login == login && profile.Password == password)
            {
                EnterProfile(profile);
                return true;
            }
        }

        Console.WriteLine("Неверный логин или пароль.");
        return true;
    }

    static void RegisterUser()
    {
        string login;
        while (true)
        {
            Console.Write("Введите логин: ");
            string? loginInput = Console.ReadLine();
            if (loginInput == null)
            {
                return;
            }

            login = loginInput.Trim();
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

            break;
        }

        string password;
        while (true)
        {
            Console.Write("Введите пароль: ");
            string? passwordInput = Console.ReadLine();
            if (passwordInput == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(passwordInput))
            {
                Console.WriteLine("Пароль не может быть пустым.");
                continue;
            }

            password = passwordInput;
            break;
        }

        Console.Write("Введите имя: ");
        string? firstNameInput = Console.ReadLine();
        if (firstNameInput == null)
        {
            return;
        }

        Console.Write("Введите фамилию: ");
        string? lastNameInput = Console.ReadLine();
        if (lastNameInput == null)
        {
            return;
        }

        int birthYear;
        while (true)
        {
            Console.Write("Введите год рождения: ");
            string? yearInput = Console.ReadLine();
            if (yearInput == null)
            {
                return;
            }

            if (int.TryParse(yearInput, out birthYear) && birthYear > 1900 && birthYear <= DateTime.Now.Year)
            {
                break;
            }
            Console.WriteLine("Некорректный год рождения, попробуйте снова.");
        }

        Profile newProfile = new Profile(login, password, firstNameInput, lastNameInput, birthYear);
        AppInfo.Profiles.Add(newProfile);
        FileManager.SaveProfiles(AppInfo.Profiles, AppInfo.ProfilesFilePath);

        Console.WriteLine($"\nДобавлен пользователь {newProfile.GetInfo()}");
        EnterProfile(newProfile);
    }

    static void EnterProfile(Profile profile)
    {
        AppInfo.CurrentProfileId = profile.Id;
        AppInfo.ClearHistory();

        List<TodoItem> items;
        if (File.Exists(AppInfo.TodoFilePath))
        {
            items = FileManager.LoadTodoItems(AppInfo.TodoFilePath);
        }
        else
        {
            items = new List<TodoItem>();
            FileManager.SaveTodos(new TodoList(items), AppInfo.TodoFilePath);
        }

        AppInfo.TodosByUser[profile.Id] = items;

        TodoList todos = new TodoList(items);
        todos.OnTodoAdded += FileManager.SaveTodoList;
        todos.OnTodoDeleted += FileManager.SaveTodoList;
        todos.OnTodoUpdated += FileManager.SaveTodoList;
        todos.OnStatusChanged += FileManager.SaveTodoList;
        AppInfo.Todos = todos;

        Console.WriteLine($"Вход выполнен: {profile.GetInfo()}!");
    }
}
