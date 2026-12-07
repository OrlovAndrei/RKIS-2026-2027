using System;

public class ReadCommand : ICommand
{
    public TodoList TodoList { get; set; }
    public int Index { get; set; }

    public void Execute()
    {
        TodoItem item = TodoList.GetItem(Index);
        if (item != null)
        {
            Console.WriteLine(item.GetFullInfo());
        }
        else
        {
            Console.WriteLine("Задача не найдена.");
        }
    }
}