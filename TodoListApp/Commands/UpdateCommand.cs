using System;

public class UpdateCommand : ICommand
{
    private const int IndexOffset = 1;

    public TodoList TodoList { get; set; } = null!;
    public string TodoFilePath { get; set; } = string.Empty;
    public int Index { get; set; }
    public string NewText { get; set; } = string.Empty;

    public void Execute()
    {
        if (string.IsNullOrWhiteSpace(NewText))
        {
            Console.WriteLine("Новый текст задачи не может быть пустым.");
            return;
        }

        TodoItem? item = TodoList.GetItem(Index);
        if (item == null)
        {
            Console.WriteLine("Задачи с таким номером не существует.");
            return;
        }

        item.UpdateText(NewText);
        FileManager.SaveTodos(TodoList, TodoFilePath);

        Console.WriteLine($"Задача {Index + IndexOffset} обновлена.");
    }
}