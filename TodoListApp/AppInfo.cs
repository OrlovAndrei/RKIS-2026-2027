static class AppInfo
{
    public static List<Profile> Profiles { get; } = new();
    public static Guid? CurrentProfileId { get; private set; }
    public static Profile CurrentProfile => Profiles.First(p => p.Id == CurrentProfileId);
    public static Dictionary<Guid, List<TodoItem>> ProfileTodos { get; } = new();
    private static TodoList? activeTodos;
    public static TodoList Todos => activeTodos ?? throw new InvalidOperationException("Войдите в профиль.");
    public static Stack<ICommand> UndoStack { get; } = new();
    public static Stack<ICommand> RedoStack { get; } = new();

    public static void Login(Profile profile)
    {
        string path = FileManager.TodoPath(profile.Id);
        var todos = FileManager.LoadTodos(path);
        if (!File.Exists(path)) FileManager.SaveTodos(todos, path);
        void SaveTodoList(TodoItem item) => FileManager.SaveTodos(todos, path);
        todos.OnTodoAdded += SaveTodoList;
        todos.OnTodoDeleted += SaveTodoList;
        todos.OnTodoUpdated += SaveTodoList;
        todos.OnStatusChanged += SaveTodoList;
        todos.OnRestored += () => FileManager.SaveTodos(todos, path);
        ProfileTodos[profile.Id] = todos.Items;
        activeTodos = todos;
        CurrentProfileId = profile.Id;
        UndoStack.Clear();
        RedoStack.Clear();
    }

    public static void Logout()
    {
        CurrentProfileId = null;
        activeTodos = null;
        UndoStack.Clear();
        RedoStack.Clear();
    }

}
