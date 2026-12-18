public static class AppInfo
{
    public static TodoList Todos { get; set; } = null!;
    public static Profile CurrentProfile { get; set; } = null!;
    public static Stack<ICommand> UndoStack { get; } = new();
    public static Stack<ICommand> RedoStack { get; } = new();

    public static void Persist()
    {
        FileManager.SaveTodos(Todos, Program.TodoPath);
        FileManager.SaveProfile(CurrentProfile, Program.ProfilePath);
    }
}
