using TodoListApp.Commands;
using TodoListApp.Models;
using TodoListApp.Services;

namespace TodoListApp;

public static class Program
{
    private static readonly string DataDirectory = Path.Combine(AppContext.BaseDirectory, "data");
    private static readonly string ProfilePath = Path.Combine(DataDirectory, "profile.txt");
    private static readonly string TodosPath = Path.Combine(DataDirectory, "todo.csv");
    public static bool IsRunning { get; set; } = true;

    public static void Main()
    {
        try
        {
            InitializeData();
            Console.WriteLine($"Добро пожаловать, {AppInfo.CurrentProfile.GetInfo()}!");
            Console.WriteLine("Введите help для просмотра команд.");

            while (IsRunning)
            {
                Console.Write("> ");
                string? input = Console.ReadLine();
                if (input is null) break;
                if (string.IsNullOrWhiteSpace(input)) continue;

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
                catch (Exception exception) when (exception is ArgumentException or InvalidOperationException or IOException)
                {
                    Console.WriteLine($"Ошибка: {exception.Message}");
                }
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Не удалось запустить приложение: {exception.Message}");
        }
    }

    private static void InitializeData()
    {
        FileManager.EnsureDataDirectory(DataDirectory);
        if (File.Exists(ProfilePath))
            AppInfo.CurrentProfile = FileManager.LoadProfile(ProfilePath);
        else
        {
            Console.Write("Введите имя: ");
            string firstName = Console.ReadLine() ?? "Давид";
            Console.Write("Введите фамилию: ");
            string lastName = Console.ReadLine() ?? "Геворгян";
            Console.Write("Введите год рождения: ");
            int birthYear = int.TryParse(Console.ReadLine(), out int parsedYear) ? parsedYear : 2008;
            AppInfo.CurrentProfile = new Profile(firstName, lastName, birthYear);
            FileManager.SaveProfile(AppInfo.CurrentProfile, ProfilePath);
        }

        AppInfo.Todos = File.Exists(TodosPath) ? FileManager.LoadTodos(TodosPath) : new TodoList();
        if (!File.Exists(TodosPath)) FileManager.SaveTodos(AppInfo.Todos, TodosPath);
    }

    public static void SaveData() => FileManager.SaveTodos(AppInfo.Todos, TodosPath);
}
