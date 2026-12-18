static class AppInfo
{
    public static TodoList Todos { get; set; } = new();
    public static Profile CurrentProfile { get; set; } = new();
    public static Stack<ICommand> UndoStack { get; } = new();
    public static Stack<ICommand> RedoStack { get; } = new();

    public static void Save()
    {
        FileManager.SaveTodos(Todos, FileManager.TodoPath);
        FileManager.SaveProfile(CurrentProfile, FileManager.ProfilePath);
    }
}
