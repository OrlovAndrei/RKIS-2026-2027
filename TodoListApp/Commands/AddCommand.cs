using System;
using System.Text;

namespace TodoListApp.Commands;

/// <summary>
/// Добавление новой задачи (однострочной или многострочной).
/// </summary>
public class AddCommand : ICommand
{
    private const string MultilineEndMarker = "!end";
    private const string UsageMessage = "Формат команды: add \"текст задачи\"";

    public TodoList TodoList { get; set; } = null!;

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
            TodoList.Add(item);
            FileManager.SaveTodos(TodoList, DataPaths.TodoFilePath);
            Console.WriteLine($"Задача добавлена: {item.Text}");
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine($"Ошибка: {exception.Message}");
        }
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