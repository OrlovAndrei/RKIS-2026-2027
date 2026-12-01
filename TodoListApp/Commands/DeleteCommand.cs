using System;

namespace TodoListApp.Commands;

/// <summary>
/// Удаление задачи по индексу.
/// </summary>
public class DeleteCommand : ICommand
{
    public TodoList TodoList { get; set; } = null!;

    public int Index { get; set; } = -1;

    public void Execute()
    {
        if (CommandSupport.GetItem(TodoList, Index) is null)
        {
            Console.WriteLine("Формат команды: delete <индекс>");
            return;
        }

        TodoList.Delete(Index);
        FileManager.SaveTodos(TodoList, DataPaths.TodoFilePath);
        Console.WriteLine($"Задача {Index} удалена.");
    }
}