using TodoListApp;

try
{
    AppInfo.Initialize();

    while (true)
    {
        if (AppInfo.CurrentProfileId is null)
        {
            if (!ProfileSession.ChooseProfile())
                break;

            TodoList todos = AppInfo.Todos;
            string filePath = AppInfo.GetTodoFilePath(AppInfo.CurrentProfile.Id);
            void SaveTodoList(TodoItem _) => FileManager.SaveTodos(todos, filePath);

            todos.OnTodoAdded += SaveTodoList;
            todos.OnTodoDeleted += SaveTodoList;
            todos.OnTodoUpdated += SaveTodoList;
            todos.OnStatusChanged += SaveTodoList;
        }

        Console.Write("> ");
        string? input = Console.ReadLine();
        if (input is null)
            break;
        if (string.IsNullOrWhiteSpace(input))
            continue;

        try
        {
            ICommand command = CommandParser.Parse(input);
            if (command is ExitCommand)
                break;
            CommandHistory.Execute(command);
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
catch (EndOfStreamException)
{
}
catch (Exception exception) when (exception is ArgumentException or FormatException or IOException or UnauthorizedAccessException)
{
    Console.Error.WriteLine($"Ошибка загрузки: {exception.Message}");
    Environment.ExitCode = 1;
}
