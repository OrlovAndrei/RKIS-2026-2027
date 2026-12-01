using System;

namespace TodoListApp.Commands;

/// <summary>
/// Вывод полной информации о задаче по индексу.
/// </summary>
public class ReadCommand : ICommand
{
    public TodoList TodoList { get; set; } = null!;

    public int Index { get; set; } = -1;

    public void Execute()
    {
        TodoItem? item = CommandSupport.GetItem(TodoList, Index);

        if (item is null)
        {
            Console.WriteLine("Формат команды: read <индекс>");
            return;
        }

        Console.WriteLine(item.GetFullInfo());
    }
}