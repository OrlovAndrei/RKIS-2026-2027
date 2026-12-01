using System;

namespace TodoListApp.Commands;

/// <summary>
/// Удаление задачи по индексу.
/// </summary>
public class DeleteCommand : IUndoableCommand
{
    private TodoItem? _deletedItem;

    public int Index { get; set; } = -1;

    public void Execute()
    {
        TodoItem? item = CommandSupport.GetItem(Index);

        if (item is null)
        {
            Console.WriteLine("Формат команды: delete <индекс>");
            return;
        }

        _deletedItem = item;
        AppInfo.Todos.Delete(Index);
        FileManager.SaveTodos(AppInfo.Todos, DataPaths.TodoFilePath);

        Console.WriteLine($"Задача {Index} удалена.");
    }

    public void Unexecute()
    {
        if (_deletedItem is null)
        {
            return;
        }

        AppInfo.Todos.Insert(Index, _deletedItem);
        FileManager.SaveTodos(AppInfo.Todos, DataPaths.TodoFilePath);
        _deletedItem = null;
    }
}