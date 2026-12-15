static class AppInfo
{
    private static readonly Dictionary<Guid, List<TodoItem>> tasksByProfile = new();
    public static List<Profile> Profiles { get; } = new();
    public static Guid? CurrentProfileId { get; private set; }
    public static Profile CurrentProfile => Profiles.Single(p => p.Id == CurrentProfileId);
    public static TodoList Todos { get; private set; } = new();
    public static Stack<ICommand> UndoStack { get; } = new();
    public static Stack<ICommand> RedoStack { get; } = new();

    public static void SignIn(Profile profile)
    {
        string path = FileManager.TodoPath(profile.Id);
        tasksByProfile[profile.Id] = FileManager.LoadTodos(path).ToList();
        CurrentProfileId = profile.Id;
        Todos = new TodoList(tasksByProfile[profile.Id]);
        Todos.OnTodoAdded += FileManager.SaveTodoList;
        Todos.OnTodoDeleted += FileManager.SaveTodoList;
        Todos.OnTodoUpdated += FileManager.SaveTodoList;
        Todos.OnStatusChanged += FileManager.SaveTodoList;
        UndoStack.Clear();
        RedoStack.Clear();
    }

    public static void SignOut()
    {
        CurrentProfileId = null;
        Todos = new TodoList();
        UndoStack.Clear();
        RedoStack.Clear();
    }
}
