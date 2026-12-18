internal static class Program
{
    public static readonly string DataDirectory = Path.Combine(AppContext.BaseDirectory, "data");
    public static readonly string TodoPath = Path.Combine(DataDirectory, "todo.csv");
    public static readonly string ProfilePath = Path.Combine(DataDirectory, "profile.txt");

    private static void Main()
    {
        FileManager.EnsureDataDirectory(DataDirectory);
        if (!File.Exists(ProfilePath)) File.WriteAllText(ProfilePath, "");
        if (!File.Exists(TodoPath)) File.WriteAllText(TodoPath, "");
        var todos = FileManager.LoadTodos(TodoPath);
        var profile = FileManager.LoadProfile(ProfilePath);
        AppInfo.Todos = todos;
        AppInfo.CurrentProfile = profile;
        while (true)
        {
            string? line = Console.ReadLine();
            if (line is null || line.Trim() == "exit") return;
            if (string.IsNullOrWhiteSpace(line)) continue;
            try
            {
                ICommand action = CommandParser.Parse(line);
                action.Execute();
                if (action is not UndoCommand and not RedoCommand)
                {
                    AppInfo.UndoStack.Push(action);
                    AppInfo.RedoStack.Clear();
                }
            }
            catch (ArgumentException error) { Console.WriteLine(error.Message); }
            catch (FormatException error) { Console.WriteLine(error.Message); }
        }
    }
}
