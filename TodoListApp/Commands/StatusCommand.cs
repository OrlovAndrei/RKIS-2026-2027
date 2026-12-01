using System;

namespace TodoListApp.Commands;

/// <summary>
/// Изменение статуса задачи.
/// </summary>
public class StatusCommand : ICommand
{
    public TodoList TodoList { get; set; } = null!;

    public int Index { get; set; } = -1;

    public TodoStatus Status { get; set; } = TodoStatus.NotStarted;

    public bool StatusParsed { get; set; }

    public void Execute()
    {
        TodoItem? item = CommandSupport.GetItem(TodoList, Index);

        if (item is null)
        {
            Console.WriteLine("Формат команды: status <индекс> <статус>");
            return;
        }

        if (!StatusParsed)
        {
            Console.WriteLine("Неизвестный статус. Доступны: notstarted, inprogress, completed, postponed, failed.");
            return;
        }

        TodoList.SetStatus(Index, Status);
        FileManager.SaveTodos(TodoList, DataPaths.TodoFilePath);

        Console.WriteLine($"Статус задачи {Index}: {item.StatusText}");
    }
}