using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Литовченко Глеб, группа 2122");

try
{
    string dataDirectory = Path.Combine(Environment.CurrentDirectory, "TodoListAppData");
    FileManager.EnsureDataDirectory(dataDirectory);
    string lockPath = Path.Combine(dataDirectory, ".lock");
    using var dataLock = File.Open(lockPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
    string profilePath = Path.Combine(dataDirectory, "profile.txt");
    string todoPath = Path.Combine(dataDirectory, "todo.csv");

    TodoList todos = FileManager.LoadTodos(todoPath);
    Profile? profile = FileManager.LoadProfile(profilePath);
    if (profile is null)
    {
        profile = Profile.ReadFromConsole();
        if (profile is null)
        {
            return;
        }

        FileManager.SaveProfile(profile, profilePath);
        Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");
    }

    todos.ConnectStorage(todoPath);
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

        ICommand command = CommandParser.Parse(input, todos, profile, profilePath);
        command.Execute();
        if (command is ExitCommand)
        {
            break;
        }
    }
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException or FormatException)
{
    Console.Error.WriteLine($"Ошибка работы с данными: {error.Message}");
    Environment.ExitCode = 1;
}
