// Вогуль Григорий, группа 3831.9
Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Вогуль Григорий, группа 3831.9");
try
{
    FileManager.EnsureDataDirectory(FileManager.DirectoryPath);
    AppInfo.Profiles.AddRange(FileManager.LoadProfiles());
    AppInfo.CurrentProfile = ProfileMenu.Choose();
    string todoPath = FileManager.TodoPath(AppInfo.CurrentProfile.Id);
    AppInfo.Todos = FileManager.LoadTodos(todoPath);
    while (true)
    {
        Console.Write("Команда: ");
        string? input = Console.ReadLine();
        if (input == null) break;
        try
        {
            ICommand command = CommandParser.Parse(input);
            command.Execute();
            if (command is TaskCommand)
            {
                AppInfo.UndoStack.Push(command);
                AppInfo.RedoStack.Clear();
            }
            if (command is TaskCommand or UndoCommand or RedoCommand)
                FileManager.SaveTodos(AppInfo.Todos, todoPath);
            if (command is ExitCommand) break;
        }
        catch (ArgumentException error) { Console.WriteLine(error.Message); }
    }
}
catch (EndOfStreamException) { }
catch (Exception error) when (error is IOException or InvalidDataException or FormatException or UnauthorizedAccessException
                              or Microsoft.VisualBasic.FileIO.MalformedLineException)
{
    Console.Error.WriteLine($"Ошибка работы с данными: {error.Message}");
    Environment.ExitCode = 1;
}
