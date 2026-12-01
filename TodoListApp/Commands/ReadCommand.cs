using System;

namespace TodoListApp.Commands;

/// <summary>
/// Вывод полной информации о задаче по индексу.
/// </summary>
public class ReadCommand : ICommand
{
    public int Index { get; set; } = -1;

    public void Execute()
    {
        TodoItem? item = CommandSupport.GetItem(Index);

        if (item is null)
        {
            Console.WriteLine("Формат команды: read <индекс>");
            return;
        }

        Console.WriteLine(item.GetFullInfo());
    }

    public void Unexecute()
    {
        // Просмотр не изменяет данные.
    }
}