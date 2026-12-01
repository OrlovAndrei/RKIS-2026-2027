using System.Collections.Generic;
using TodoListApp.Commands;

namespace TodoListApp;

/// <summary>
/// Общее состояние приложения, доступное всем командам.
/// </summary>
public static class AppInfo
{
    public static TodoList Todos { get; set; } = null!;

    public static Profile CurrentProfile { get; set; } = null!;

    public static Stack<ICommand> UndoStack { get; } = new();

    public static Stack<ICommand> RedoStack { get; } = new();
}