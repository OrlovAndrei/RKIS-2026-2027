class Program
{
    private static void Main()
    {
        Initialize();
        while (true)
        {
            string? input = Console.ReadLine();
            if (input == null || input.Trim() == "exit") break;
            if (string.IsNullOrWhiteSpace(input)) continue;
            try
            {
                ICommand command = CommandParser.Parse(input);
                command.Execute();
                if (command is not UndoCommand && command is not RedoCommand)
                {
                    AppInfo.UndoStack.Push(command);
                    AppInfo.RedoStack.Clear();
                }
            }
            catch (ArgumentException error) { Console.WriteLine(error.Message); }
            catch (IOException error) { Console.WriteLine(error.Message); }
            catch (UnauthorizedAccessException error) { Console.WriteLine(error.Message); }
            catch (FormatException error) { Console.WriteLine(error.Message); }
        }
    }
    private static void Initialize()
    {
        FileManager.EnsureDataDirectory(FileManager.DataPath);
        if (File.Exists(FileManager.ProfilePath)) AppInfo.CurrentProfile = FileManager.LoadProfile(FileManager.ProfilePath);
        else FileManager.SaveProfile(AppInfo.CurrentProfile, FileManager.ProfilePath);
        if (File.Exists(FileManager.TodoPath)) AppInfo.Todos = FileManager.LoadTodos(FileManager.TodoPath);
        else FileManager.SaveTodos(AppInfo.Todos, FileManager.TodoPath);
    }

}
