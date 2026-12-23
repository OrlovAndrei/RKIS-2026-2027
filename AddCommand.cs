using System;
using TodoListApp;

namespace TodoListApp.Commands;

public class AddCommand : ICommand
{
    public string Text { get; set; } = "";
    public bool IsMultiline { get; set; }
    public TodoList? TodoList { get; set; } // Разрешаем null

    public void Execute()
    {
        if (TodoList == null)
            throw new InvalidOperationException("TodoList не назначен команде.");

        var item = new TodoItem(Text);
        TodoList.Add(item);
        Console.WriteLine($"Задача добавлена: \"{Text}\"");
    }
}