static class AppInfo
{
    public static List<Profile> Profiles { get; } = new();
    public static TodoList Todos { get; set; } = new();
    public static Profile CurrentProfile { get; set; } = null!;
    public static Stack<ICommand> UndoStack { get; } = new();
    public static Stack<ICommand> RedoStack { get; } = new();
}
