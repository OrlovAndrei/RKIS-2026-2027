internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("TodoListApp — список задач");
        try
        {
            Run();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            Console.Error.WriteLine($"Ошибка работы с данными: {exception.Message}");
            Environment.ExitCode = 1;
        }
    }

    private static void Run()
    {
        FileManager.EnsureDataDirectory(FileManager.DataDirectoryPath);
        Profile profile = FileManager.LoadProfile(FileManager.ProfileFilePath);
        TodoList todoList = FileManager.LoadTodos(FileManager.TodoFilePath);

        if (!File.Exists(FileManager.ProfileFilePath))
        {
            FileManager.SaveProfile(profile, FileManager.ProfileFilePath);
        }

        if (!File.Exists(FileManager.TodoFilePath))
        {
            FileManager.SaveTodos(todoList, FileManager.TodoFilePath);
        }

        if (!profile.HasData)
        {
            new ProfileCommand { Profile = profile }.Execute();
            if (!profile.HasData)
            {
                return;
            }
        }

        Console.WriteLine("Введите help, чтобы увидеть список команд.");
        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();
            if (input is null)
            {
                break;
            }

            if (string.IsNullOrWhiteSpace(input))
            {
                continue;
            }

            ICommand command = CommandParser.Parse(input, todoList, profile);
            command.Execute();
            if (command is ExitCommand)
            {
                break;
            }
        }
    }
}
