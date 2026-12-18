using TodoListApp;

string dataDirectory = Path.Combine(AppContext.BaseDirectory, "data");
string profileFile = Path.Combine(dataDirectory, "profile.txt");
string todoFile = Path.Combine(dataDirectory, "todo.csv");

try
{
    FileManager.EnsureDataDirectory(dataDirectory);
    Profile profile = FileManager.LoadProfile(profileFile);
    TodoList todos = FileManager.LoadTodos(todoFile);
    Console.WriteLine("TodoList. Введите help для списка команд.");

    while (true)
    {
        Console.Write("> ");
        string? input = Console.ReadLine();
        if (input is null)
            break;
        if (string.IsNullOrWhiteSpace(input))
            continue;

        try
        {
            ICommand command = CommandParser.Parse(input, todos, profile);
            if (command is ExitCommand)
                break;
            command.Execute();
        }
        catch (EndOfStreamException)
        {
            break;
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Задача с таким индексом не найдена.");
        }
        catch (Exception exception) when (exception is FormatException or IOException or UnauthorizedAccessException)
        {
            Console.WriteLine(exception.Message);
        }
    }
}
catch (Exception exception) when (exception is ArgumentException or FormatException or IOException or UnauthorizedAccessException)
{
    Console.Error.WriteLine($"Ошибка загрузки: {exception.Message}");
    Environment.ExitCode = 1;
}
