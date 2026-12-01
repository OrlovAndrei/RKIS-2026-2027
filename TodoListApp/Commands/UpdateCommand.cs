using System;

namespace TodoListApp.Commands;

/// <summary>
/// Изменение текста задачи по индексу.
/// </summary>
public class UpdateCommand : IUndoableCommand
{
    private string? _previousText;
    private TodoStatus _previousStatus;
    private DateTime _previousLastUpdate;

    public int Index { get; set; } = -1;

    public string Text { get; set; } = string.Empty;

    public void Execute()
    {
        TodoItem? item = CommandSupport.GetItem(Index);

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
            _previousText = item.Text;
            _previousStatus = item.Status;
            _previousLastUpdate = item.LastUpdate;

            item.UpdateText(Text);
            FileManager.SaveTodos(AppInfo.Todos, DataPaths.TodoFilePath);

            Console.WriteLine($"Задача {Index} обновлена.");
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine($"Ошибка: {exception.Message}");
        }
    }

    public void Unexecute()
    {
        if (_previousText is null)
        {
            return;
        }

        TodoItem? item = CommandSupport.GetItem(Index);

        if (item is null)
        {
            return;
        }

        item.RestoreState(_previousText, _previousStatus, _previousLastUpdate);
        FileManager.SaveTodos(AppInfo.Todos, DataPaths.TodoFilePath);
    }
}