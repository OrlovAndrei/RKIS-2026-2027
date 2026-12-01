using System;
using System.Text;

namespace TodoListApp.Commands;

/// <summary>
/// Добавление новой задачи (однострочной или многострочной).
/// </summary>
public class AddCommand : IUndoableCommand
{
    private const string MultilineEndMarker = "!end";
    private const string UsageMessage = "Формат команды: add \"текст задачи\"";

    private int _addedIndex = -1;

    public string Text { get; set; } = string.Empty;

    public bool Multiline { get; set; }

    public void Execute()
    {
        string text = Multiline ? ReadMultilineTask() : Text;

        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine(UsageMessage);
            return;
        }

        try
        {
            TodoItem item = new(text);
            AppInfo.Todos.Add(item);
            _addedIndex = AppInfo.Todos.Count - 1;

            // Для повторного выполнения (redo) не запрашиваем текст заново.
            Text = item.Text;
            Multiline = false;

            FileManager.SaveTodos(AppInfo.Todos, DataPaths.TodoFilePath);
            Console.WriteLine($"Задача добавлена: {item.Text}");
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine($"Ошибка: {exception.Message}");
        }
    }

    public void Unexecute()
    {
        if (_addedIndex >= 0 && _addedIndex < AppInfo.Todos.Count)
        {
            AppInfo.Todos.Delete(_addedIndex);
        }

        _addedIndex = -1;
    }

    private static string ReadMultilineTask()
    {
        Console.WriteLine($"Введите текст задачи. Для завершения введите {MultilineEndMarker}.");

        StringBuilder builder = new();
        bool isFirstLine = true;

        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();

            if (line is null || string.Equals(line.Trim(), MultilineEndMarker, StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            if (!isFirstLine)
            {
                builder.Append('\n');
            }

            builder.Append(line);
            isFirstLine = false;
        }

        return builder.ToString();
    }
}