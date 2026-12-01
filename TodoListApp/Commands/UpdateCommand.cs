using System;

namespace TodoListApp.Commands;

/// <summary>
/// Изменение текста задачи по индексу.
/// </summary>
public class UpdateCommand : ICommand
{
    public TodoList TodoList { get; set; } = null!;

    public int Index { get; set; } = -1;

    public string Text { get; set; } = string.Empty;

    public void Execute()
    {
        TodoItem? item = CommandSupport.GetItem(TodoList, Index);

        if (item is null)
        {
            Console.WriteLine("Формат команды: update <индекс> \"новый текст\"");
            return;
        }

        if (string.IsNullOrWhiteSpace(Text))
        {
            Console.WriteLine("Ошибка: новый текст задачи не может быть пустым.");
            return;
        }

        try
        {
            item.UpdateText(Text);
            FileManager.SaveTodos(TodoList, DataPaths.TodoFilePath);
            Console.WriteLine($"Задача {Index} обновлена.");
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine($"Ошибка: {exception.Message}");
        }
    }
}