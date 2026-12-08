using System;

public class ReadCommand : ICommand
{
    private const int IndexOffset = 1;

    public TodoList TodoList { get; set; } = null!;
    public int Index { get; set; }

    public void Execute()
    {
        TodoItem? item = TodoList.GetItem(Index);
        if (item == null)
        {
            Console.WriteLine("Задачи с таким номером не существует.");
            return;
        }

        Console.WriteLine($"Задача #{Index + IndexOffset}:");
        Console.WriteLine(item.GetFullInfo());
    }
}