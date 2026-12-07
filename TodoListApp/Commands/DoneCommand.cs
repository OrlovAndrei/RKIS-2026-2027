using System;

public class DoneCommand : ICommand
{
    private const int IndexOffset = 1;

    public TodoList TodoList { get; set; } = null!;
    public string TodoFilePath { get; set; } = string.Empty;
    public int Index { get; set; }

    public void Execute()
    {
        TodoItem? item = TodoList.GetItem(Index);
        if (item == null)
        {
            Console.WriteLine("Задачи с таким номером не существует.");
            return;
        }

        item.MarkDone();
        FileManager.SaveTodos(TodoList, TodoFilePath);

        Console.WriteLine($"Задача {Index + IndexOffset} отмечена как выполненная.");
    }
}