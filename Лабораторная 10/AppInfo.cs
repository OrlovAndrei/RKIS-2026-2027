using TodoListApp.Commands;
using TodoListApp.Models;

namespace TodoListApp.Services;

public static class AppInfo
{
    public static TodoList Todos { get; set; } = new();
    public static Profile CurrentProfile { get; set; } = new("Давид", "Геворгян", 2008);
    public static Stack<ICommand> UndoStack { get; } = new();
    public static Stack<ICommand> RedoStack { get; } = new();
}
