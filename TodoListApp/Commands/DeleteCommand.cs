using System;

public class DeleteCommand : ICommand
{
    private const int IndexOffset = 1;

    public TodoList TodoList { get; set; } = null!;
    public int Index { get; set; }

    public void Execute()
    {
        if (TodoList.Delete(Index))
        {
            Console.WriteLine($"Задача {Index + IndexOffset} удалена.");
        }
        else
        {
            Console.WriteLine("Задачи с таким номером не существует.");
        }
    }
}