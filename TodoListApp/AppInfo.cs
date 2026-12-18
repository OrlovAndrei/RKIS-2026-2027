namespace TodoListApp;

public static class AppInfo
{
    private static readonly string DataDirectory = Path.Combine(AppContext.BaseDirectory, "data");
    private static readonly string ProfileFilePath = Path.Combine(DataDirectory, "profile.txt");
    private static readonly string TodoFilePath = Path.Combine(DataDirectory, "todo.csv");

    public static TodoList Todos { get; set; } = new();
    public static Profile CurrentProfile { get; set; } = new();
    public static Stack<ICommand> UndoStack { get; } = new();
    public static Stack<ICommand> RedoStack { get; } = new();

    public static void Initialize()
    {
        FileManager.EnsureDataDirectory(DataDirectory);
        CurrentProfile = FileManager.LoadProfile(ProfileFilePath);
        Todos = FileManager.LoadTodos(TodoFilePath);
    }

    public static void ApplyTodoChange(Action change, Action revert)
    {
        change();
        try
        {
            FileManager.SaveTodos(Todos, TodoFilePath);
        }
        catch
        {
            revert();
            throw;
        }
    }

    public static void ApplyProfileChange(Profile profile)
    {
        FileManager.SaveProfile(profile, ProfileFilePath);
        CurrentProfile = profile;
    }
}
