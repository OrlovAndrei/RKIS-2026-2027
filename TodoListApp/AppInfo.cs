namespace TodoListApp;

public static class AppInfo
{
    private static readonly string DataDirectory = Path.Combine(AppContext.BaseDirectory, "data");
    private static readonly string ProfileFilePath = Path.Combine(DataDirectory, "profile.csv");
    private static readonly Dictionary<Guid, List<TodoItem>> TodosByProfile = new();
    private static TodoList? activeTodos;

    public static List<Profile> Profiles { get; private set; } = new();
    public static Guid? CurrentProfileId { get; private set; }
    public static TodoList Todos => activeTodos ?? throw new InvalidOperationException("Сначала войдите в профиль.");
    public static Profile CurrentProfile =>
        Profiles.SingleOrDefault(profile => profile.Id == CurrentProfileId)
        ?? throw new InvalidOperationException("Сначала войдите в профиль.");
    public static Stack<ICommand> UndoStack { get; } = new();
    public static Stack<ICommand> RedoStack { get; } = new();

    public static void Initialize()
    {
        FileManager.EnsureDataDirectory(DataDirectory);
        Profiles = FileManager.LoadProfiles(ProfileFilePath);
        TodosByProfile.Clear();
        SignOut();
    }

    public static void Register(Profile profile)
    {
        if (Profiles.Any(existing => existing.Login.Equals(profile.Login, StringComparison.OrdinalIgnoreCase)))
            throw new FormatException("Этот логин уже занят.");

        FileManager.SaveProfiles(Profiles.Append(profile), ProfileFilePath);
        Profiles.Add(profile);
    }

    internal static string GetTodoFilePath(Guid profileId) =>
        Path.Combine(DataDirectory, $"todos_{profileId}.csv");

    public static void SignIn(Profile profile)
    {
        string todoFilePath = GetTodoFilePath(profile.Id);
        TodosByProfile[profile.Id] = FileManager.LoadItems(todoFilePath);
        activeTodos = new TodoList(TodosByProfile[profile.Id]);
        CurrentProfileId = profile.Id;
        UndoStack.Clear();
        RedoStack.Clear();
    }

    public static void SignOut()
    {
        CurrentProfileId = null;
        activeTodos = null;
        UndoStack.Clear();
        RedoStack.Clear();
    }
}
