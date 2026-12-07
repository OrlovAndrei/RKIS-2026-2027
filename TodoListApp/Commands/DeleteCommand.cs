using System;

public class DeleteCommand : ICommand
{
    private const int IndexOffset = 1;

    public TodoList TodoList { get; set; } = null!;
    public string TodoFilePath { get; set; } = string.Empty;
    public int Index { get; set; }

    public void Execute()
    {
        if (TodoList.Delete(Index))
        {
            FileManager.SaveTodos(TodoList, TodoFilePath);
            Console.WriteLine($"Задача {Index + IndexOffset} удалена.");
        }
        else
        {
            Console.WriteLine("Задачи с таким номером не существует.");
        }
    }
}