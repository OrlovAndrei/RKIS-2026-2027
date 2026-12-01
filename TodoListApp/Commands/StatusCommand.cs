using System;

namespace TodoListApp.Commands;

/// <summary>
/// Изменение статуса задачи.
/// </summary>
public class StatusCommand : IUndoableCommand
{
    private TodoStatus _previousStatus;
    private DateTime _previousLastUpdate;
    private bool _hasPreviousState;

    public int Index { get; set; } = -1;

    public TodoStatus Status { get; set; } = TodoStatus.NotStarted;

    public bool StatusParsed { get; set; }

    public void Execute()
    {
        TodoItem? item = CommandSupport.GetItem(Index);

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

        _previousStatus = item.Status;
        _previousLastUpdate = item.LastUpdate;
        _hasPreviousState = true;

        AppInfo.Todos.SetStatus(Index, Status);
        FileManager.SaveTodos(AppInfo.Todos, DataPaths.TodoFilePath);

        Console.WriteLine($"Статус задачи {Index}: {item.StatusText}");
    }

    public void Unexecute()
    {
        if (!_hasPreviousState)
        {
            return;
        }

        TodoItem? item = CommandSupport.GetItem(Index);

        if (item is null)
        {
            return;
        }

        item.RestoreState(item.Text, _previousStatus, _previousLastUpdate);
        FileManager.SaveTodos(AppInfo.Todos, DataPaths.TodoFilePath);
    }
}