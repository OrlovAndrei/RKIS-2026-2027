namespace TodoListApp;

public static class AppInfo
{
    public static TodoList Todos { get; set; } = new();
    public static Profile? CurrentProfile { get; set; }
    public static List<Profile> Profiles { get; } = new();
    public static string? CurrentProfileId { get; set; }
    public static Stack<ICommand> UndoStack { get; } = new();
    public static Stack<ICommand> RedoStack { get; } = new();
    public static bool IsReplaying { get; set; }
    public static string DataDirectory { get; set; } = Path.Combine(AppContext.BaseDirectory, "data");
    public static void ExecuteCommand(ICommand command, bool record = true)
    {
        ArgumentNullException.ThrowIfNull(command); command.Execute();
        if (record && !IsReplaying && command is not UndoCommand and not RedoCommand && command.CanUndo) { UndoStack.Push(command); RedoStack.Clear(); }
    }
    public static void ResetHistory() { UndoStack.Clear(); RedoStack.Clear(); }
}
