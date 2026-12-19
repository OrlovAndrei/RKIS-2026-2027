using TodoListApp.Commands;
using TodoListApp.Models;
using TodoListApp.Services;

namespace TodoListApp;

public static class Program
{
    public static bool IsRunning { get; set; } = true;

    public static void Main()
    {
        try
        {
            FileManager.Initialize();
            AppInfo.Profiles = FileManager.LoadProfiles();

            while (IsRunning)
            {
                if (!SelectProfile())
                    break;

                RunProfileSession();
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Не удалось запустить приложение: {exception.Message}");
        }
    }

    private static bool SelectProfile()
    {
        while (IsRunning)
        {
            Console.Write("Войти в существующий профиль? [y/n]: ");
            string answer = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();

            if (answer == "y")
            {
                Console.Write("Логин: ");
                string login = Console.ReadLine() ?? string.Empty;
                Console.Write("Пароль: ");
                string password = Console.ReadLine() ?? string.Empty;

                Profile? profile = AppInfo.Profiles.FirstOrDefault(item =>
                    item.Login == login && item.Password == password);

                if (profile is null)
                {
                    Console.WriteLine("Неверный логин или пароль.");
                    continue;
                }

                ActivateProfile(profile);
                return true;
            }

            if (answer == "n")
            {
                Profile profile = CreateProfile();
                AppInfo.Profiles.Add(profile);
                FileManager.SaveProfiles(AppInfo.Profiles);
                ActivateProfile(profile);
                return true;
            }

            Console.WriteLine("Введите y или n.");
        }

        return false;
    }

    private static Profile CreateProfile()
    {
        Console.Write("Логин: ");
        string login = Console.ReadLine() ?? string.Empty;
        Console.Write("Пароль: ");
        string password = Console.ReadLine() ?? string.Empty;
        Console.Write("Имя: ");
        string firstName = Console.ReadLine() ?? string.Empty;
        Console.Write("Фамилия: ");
        string lastName = Console.ReadLine() ?? string.Empty;
        Console.Write("Год рождения: ");

        if (!int.TryParse(Console.ReadLine(), out int birthYear))
            throw new ArgumentException("Год рождения должен быть числом.");

        return new Profile(Guid.NewGuid(), login, password, firstName, lastName, birthYear);
    }

    private static void ActivateProfile(Profile profile)
    {
        AppInfo.CurrentProfileId = profile.Id;

        if (!AppInfo.TodosByProfile.TryGetValue(profile.Id, out TodoList? todos))
        {
            todos = FileManager.LoadTodos(FileManager.GetTodosPath(profile.Id));
            AppInfo.TodosByProfile[profile.Id] = todos;
            FileManager.SubscribeToTodoList(todos, profile.Id);
        }
        else if (!File.Exists(FileManager.GetTodosPath(profile.Id)))
        {
            FileManager.SaveTodos(todos, FileManager.GetTodosPath(profile.Id));
        }

        AppInfo.UndoStack.Clear();
        AppInfo.RedoStack.Clear();

        Console.WriteLine($"Добро пожаловать, {profile.GetInfo()}!");
        Console.WriteLine("Введите help для просмотра команд.");
    }

    private static void RunProfileSession()
    {
        while (IsRunning && AppInfo.CurrentProfileId is not null)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();
            if (input is null)
            {
                IsRunning = false;
                break;
            }

            if (string.IsNullOrWhiteSpace(input))
                continue;

            try
            {
                ICommand command = CommandParser.Parse(input);
                command.Execute();

                if (command is IStateChangingCommand)
                {
                    AppInfo.UndoStack.Push(command);
                    AppInfo.RedoStack.Clear();
                }
            }
            catch (Exception exception) when (
                exception is ArgumentException or InvalidOperationException or IOException)
            {
                Console.WriteLine($"Ошибка: {exception.Message}");
            }
        }
    }
}
