using TodoListApp;
using System;
using TodoListApp.Commands;

namespace TodoListApp;

public static class CommandParser
{
    // Статические поля для хранения текущих данных программы
    public static TodoList? CurrentTodoList { get; set; }
    public static Profile? CurrentProfile { get; set; }

    public static ICommand Parse(string input)
    {
        if (CurrentTodoList == null || CurrentProfile == null)
            throw new InvalidOperationException("Данные приложения не инициализированы.");

        var parts = input.Trim().Split(' ', 2);
        string cmd = parts[0].ToLower();
        string args = parts.Length > 1 ? parts[1] : "";

        return cmd switch
        {
            "add" => new AddCommand 
            { 
                TodoList = CurrentTodoList, 
                Text = args 
            },
            "view" => new ViewCommand 
            { 
                TodoList = CurrentTodoList,
                ShowIndex = !args.Contains("--no-index"),
                ShowDone = args.Contains("--done") || args.Contains("--all"),
                ShowDate = args.Contains("--date")
            },
            "complete" when int.TryParse(args, out int idx) => new CompleteCommand 
            { 
                TodoList = CurrentTodoList, 
                Index = idx 
            },
            "delete" when int.TryParse(args, out int idx) => new DeleteCommand 
            { 
                TodoList = CurrentTodoList, 
                Index = idx 
            },
            _ => throw new ArgumentException($"Неизвестная команда: {cmd}")
        };
    }
}