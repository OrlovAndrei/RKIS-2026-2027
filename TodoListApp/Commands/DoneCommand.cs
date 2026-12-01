using System;

namespace TodoListApp.Commands;

/// <summary>
/// Отметка задачи выполненной.
/// </summary>
public class DoneCommand : ICommand
{
    public TodoList TodoList { get; set; } = null!;

    public int Index { get; set; } = -1;

    public void Execute()
    {
        TodoItem? item = CommandSupport.GetItem(TodoList, Index);

        if (item is null)
        {
            Console.WriteLine("Формат команды: done <индекс>");
            return;
        }

        item.MarkDone();
        FileManager.SaveTodos(TodoList, DataPaths.TodoFilePath);
        Console.WriteLine($"Задача {Index} отмечена как выполненная.");
    }
}