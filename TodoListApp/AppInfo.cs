using System.Collections.Generic;

static class AppInfo
{
    public static TodoList Todos { get; set; } = new TodoList();
    public static Profile? CurrentProfile { get; set; }
    public static Stack<ICommand> UndoStack { get; set; } = new Stack<ICommand>();
    public static Stack<ICommand> RedoStack { get; set; } = new Stack<ICommand>();
    public static string TodoFilePath { get; set; } = "";
    public static string ProfileFilePath { get; set; } = "";
}
