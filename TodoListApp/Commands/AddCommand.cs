using System;
using System.Collections.Generic;

public class AddCommand : ICommand
{
    private const string MultilineEndMarker = "!end";

    public TodoList TodoList { get; set; } = null!;
    public string TodoFilePath { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public bool IsMultiline { get; set; }

    public void Execute()
    {
        string taskText = IsMultiline ? ReadMultilineTaskText() : Text;

        if (string.IsNullOrWhiteSpace(taskText))
        {
            Console.WriteLine("Введите текст задачи.");
            return;
        }

        TodoItem newItem = new TodoItem(taskText);
        TodoList.Add(newItem);
        FileManager.SaveTodos(TodoList, TodoFilePath);

        Console.WriteLine("Задача добавлена.");
    }

    private string ReadMultilineTaskText()
    {
        Console.WriteLine($"Многострочный режим. Введите {MultilineEndMarker} на новой строке для завершения:");
        List<string> lines = new List<string>();

        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();

            if (line == null || line.Trim() == MultilineEndMarker)
            {
                break;
            }

            lines.Add(line);
        }

        return string.Join("\n", lines);
    }
}