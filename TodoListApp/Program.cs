using System.Text;

namespace TodoListApp;

internal class Program
{
    private static int Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("TodoListApp — Илья Зуев и Литовченко, группа 2122");

        try
        {
            FileManager.EnsureDataDirectory(FileManager.DataDirectory);
            TodoList todos = FileManager.LoadTodos(FileManager.TodoFilePath);

            Profile? profile = FileManager.LoadProfile(FileManager.ProfileFilePath);
            if (profile == null)
            {
                profile = ReadProfile();
                if (profile == null)
                {
                    return 0;
                }

                FileManager.SaveProfile(profile, FileManager.ProfileFilePath);
                Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");
            }
            else
            {
                Console.WriteLine($"Загружен профиль: {profile.GetInfo()}");
            }

            if (!File.Exists(FileManager.TodoFilePath))
            {
                FileManager.SaveTodos(todos, FileManager.TodoFilePath);
            }

            Console.WriteLine("Введите help для списка команд.");
            RunCommands(todos, profile);
            return 0;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or FormatException)
        {
            Console.Error.WriteLine($"Ошибка работы с данными: {error.Message}");
            return 1;
        }
    }

    private static Profile? ReadProfile()
    {
        Console.Write("Имя: ");
        string? firstName = Console.ReadLine()?.Trim();
        Console.Write("Фамилия: ");
        string? lastName = Console.ReadLine()?.Trim();
        Console.Write("Год рождения: ");
        string? yearInput = Console.ReadLine();

        int currentYear = DateTime.Now.Year;
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
        {
            Console.WriteLine("Введите имя и фамилию.");
            return null;
        }

        if (!int.TryParse(yearInput, out int birthYear) || birthYear < 1 || birthYear > currentYear)
        {
            Console.WriteLine("Введите корректный год рождения.");
            return null;
        }

        return new Profile(firstName, lastName, birthYear);
    }

    private static void RunCommands(TodoList todos, Profile profile)
    {
        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();
            if (input == null)
            {
                return;
            }

            ICommand? command = CommandParser.Parse(input, todos, profile);
            if (command == null)
            {
                continue;
            }

            command.Execute();
            if (command is ExitCommand)
            {
                return;
            }
        }
    }
}
