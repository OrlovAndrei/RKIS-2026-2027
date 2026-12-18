class Program
{
    private static void Main()
    {
        FileManager.EnsureDataDirectory(FileManager.DataPath);
        var profile = File.Exists(FileManager.ProfilePath) ? FileManager.LoadProfile(FileManager.ProfilePath) : new Profile();
        var todos = File.Exists(FileManager.TodoPath) ? FileManager.LoadTodos(FileManager.TodoPath) : new TodoList();
        if (!File.Exists(FileManager.ProfilePath)) FileManager.SaveProfile(profile, FileManager.ProfilePath);
        if (!File.Exists(FileManager.TodoPath)) FileManager.SaveTodos(todos, FileManager.TodoPath);
        while (true)
        {
            string? input = Console.ReadLine();
            if (input == null || input.Trim() == "exit") break;
            if (string.IsNullOrWhiteSpace(input)) continue;
            try
            {
                ICommand command = CommandParser.Parse(input, todos, profile);
                command.Execute();

            }
            catch (ArgumentException error) { Console.WriteLine(error.Message); }
            catch (IOException error) { Console.WriteLine(error.Message); }
            catch (UnauthorizedAccessException error) { Console.WriteLine(error.Message); }
            catch (FormatException error) { Console.WriteLine(error.Message); }
        }
    }
}
