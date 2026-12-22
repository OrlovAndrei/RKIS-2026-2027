namespace TodoListApp;

internal static class Program
{
    private static int Main()
    {
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        try
        {
            Run();
            return 0;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            Console.Error.WriteLine($"Ошибка работы с данными: {error.Message}");
            return 1;
        }
    }

    private static void Run()
    {
        Console.WriteLine("Работу выполнили Гущин и Антонян");
        Console.WriteLine("Добро пожаловать в TodoListApp!");
        string directory = Path.Combine(Environment.CurrentDirectory, "data");
        string profilePath = Path.Combine(directory, "profile.txt");
        string todoPath = Path.Combine(directory, "todo.csv");
        FileManager.EnsureDataDirectory(directory);

        TodoList todoList = FileManager.LoadTodos(todoPath);
        Profile? profile = FileManager.LoadProfile(profilePath);
        if (profile is null)
        {
            profile = ReadProfile();
            if (profile is not null)
                FileManager.SaveProfile(profile, profilePath);
        }

        if (profile is null)
            return;

        if (!File.Exists(todoPath))
            todoList.Save();

        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();
            if (input is null)
                return;

            ICommand command = CommandParser.Parse(input, todoList, profile);
            command.Execute();
            if (command is ExitCommand)
                return;
        }
    }

    private static Profile? ReadProfile()
    {
        Console.Write("Имя: ");
        string? firstName = Console.ReadLine();
        Console.Write("Фамилия: ");
        string? lastName = Console.ReadLine();
        Console.Write("Год рождения: ");
        string? yearInput = Console.ReadLine();

        int currentYear = DateTime.Now.Year;
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
            !int.TryParse(yearInput, out int birthYear) || birthYear < 1 || birthYear > currentYear)
        {
            Console.WriteLine("Проверьте имя, фамилию и год рождения.");
            return null;
        }

        int age = currentYear - birthYear;
        firstName = firstName.Trim();
        lastName = lastName.Trim();
        Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");
        return new Profile(firstName, lastName, birthYear);
    }
}
