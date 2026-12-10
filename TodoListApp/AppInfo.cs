internal static class AppInfo
{
    public static List<Profile> Profiles { get; set; } = new();
    public static Dictionary<Guid, List<TodoItem>> UserTodos { get; } = new();
    public static Guid? CurrentProfileId { get; private set; }
    public static Profile CurrentProfile => Profiles.Single(profile => profile.Id == CurrentProfileId);
    public static TodoList Todos { get; private set; } = new();
    public static Stack<ICommand> UndoStack { get; } = new();
    public static Stack<ICommand> RedoStack { get; } = new();

    public static void StartSession(Profile profile, string directory)
    {
        string path = Path.Combine(directory, $"todos_{profile.Id:D}.csv");
        var items = new List<TodoItem>();
        TodoList todos = FileManager.LoadTodos(path, items);
        if (!File.Exists(path))
            FileManager.SaveTodos(todos, path);

        UndoStack.Clear();
        RedoStack.Clear();
        UserTodos[profile.Id] = items;
        Todos = todos;
        void SaveList(TodoItem _) => FileManager.SaveTodos(todos, path);
        todos.OnTodoAdded += SaveList;
        todos.OnTodoDeleted += SaveList;
        todos.OnTodoUpdated += SaveList;
        todos.OnStatusChanged += SaveList;
        CurrentProfileId = profile.Id;
    }

    public static void EndSession()
    {
        CurrentProfileId = null;
        UndoStack.Clear();
        RedoStack.Clear();
    }
}
