using System;

public class StatusCommand : ICommand
{
    private const int IndexOffset = 1;

    public TodoList TodoList { get; set; } = null!;
    public string TodoFilePath { get; set; } = string.Empty;
    public int Index { get; set; }
    public TodoStatus Status { get; set; }

    public void Execute()
    {
        if (!TodoList.SetStatus(Index, Status))
        {
            Console.WriteLine("Задачи с таким номером не существует.");
            return;
        }

        FileManager.SaveTodos(TodoList, TodoFilePath);
        TodoItem item = TodoList[Index];
        Console.WriteLine($"Статус задачи {Index + IndexOffset} изменён на «{item.GetStatusText()}».");
    }
}