namespace TodoList;
internal static class AppInfo
{
    public static List<Profile> Profiles { get; set; } = new();
    public static Guid? CurrentProfileId { get; set; }
    public static Profile? CurrentProfile => Profiles.FirstOrDefault(p => p.Id == CurrentProfileId);
    public static Dictionary<Guid, List<TodoItem>> TodosByProfile { get; } = new();
    public static TodoList Todos { get; set; } = new();
    public static Stack<ICommand> UndoStack { get; } = new();
    public static Stack<ICommand> RedoStack { get; } = new();
    public static bool ShouldExit { get; set; }
}
