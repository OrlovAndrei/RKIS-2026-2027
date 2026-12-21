using System.Text;
using TodoListApp;

namespace TodoListApp.Commands;

public sealed class AddCommand : ICommand
{
    private readonly TodoList _todoList;
    private readonly string? _text;
    private readonly bool _isMultiline;

    public AddCommand(TodoList todoList, string? text, bool isMultiline)
    {
        ArgumentNullException.ThrowIfNull(todoList);
        if (!isMultiline)
            ArgumentException.ThrowIfNullOrWhiteSpace(text);

        _todoList = todoList;
        _text = text;
        _isMultiline = isMultiline;
    }

    public void Execute()
    {
        string? text = _isMultiline ? ReadMultilineText() : _text;
        if (text is null)
            return;

        _todoList.Add(new TodoItem(text));
        FileManager.SaveTodos(_todoList, FileManager.TodoFilePath);
        Console.WriteLine("Задача добавлена.");
    }

    private static string? ReadMultilineText()
    {
        Console.WriteLine("Введите строки задачи. Для завершения введите !end.");
        StringBuilder text = new();

        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line is null)
                return null;

            if (line == "!end")
                break;

            if (text.Length > 0)
                text.Append('\n');

            text.Append(line);
        }

        if (string.IsNullOrWhiteSpace(text.ToString()))
        {
            Console.WriteLine("Пустую задачу добавить нельзя.");
            return null;
        }

        return text.ToString();
    }
}
