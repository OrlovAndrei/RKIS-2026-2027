using System.Text;

internal sealed class AddCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public string? Text { get; init; }
    public bool Multiline { get; init; }

    public void Execute()
    {
        string? text = Multiline ? ReadMultiline() : Text;
        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine("Задача не добавлена. Введите непустой текст.");
            return;
        }

        TodoList.Add(new TodoItem(text));
        Console.WriteLine("Задача добавлена.");
    }

    private static string? ReadMultiline()
    {
        Console.WriteLine("Введите текст задачи. Завершите строкой !end.");
        var text = new StringBuilder();
        bool firstLine = true;
        while (true)
        {
            Console.Write("| ");
            string? line = Console.ReadLine();
            if (line is null)
            {
                return null;
            }

            if (line == "!end")
            {
                return text.ToString();
            }

            if (!firstLine)
            {
                text.Append('\n');
            }

            text.Append(line);
            firstLine = false;
        }
    }
}

internal sealed class ViewCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public bool ShowIndex { get; init; }
    public bool ShowStatus { get; init; }
    public bool ShowDate { get; init; }

    public void Execute() => TodoList.View(ShowIndex, ShowStatus, ShowDate);
}

internal sealed class ReadCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public int Index { get; init; }

    public void Execute()
    {
        TodoItem? item = TodoList.GetItem(Index);
        Console.WriteLine(item?.GetFullInfo() ?? "Задача с таким индексом не найдена.");
    }
}

internal sealed class StatusCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public int Index { get; init; }
    public TodoStatus Status { get; init; }

    public void Execute()
    {
        string message = TodoList.SetStatus(Index, Status) ? "Статус задачи обновлён." : "Задача с таким индексом не найдена.";
        Console.WriteLine(message);
    }
}

internal sealed class DeleteCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public int Index { get; init; }

    public void Execute()
    {
        string message = TodoList.Delete(Index) ? "Задача удалена." : "Задача с таким индексом не найдена.";
        Console.WriteLine(message);
    }
}

internal sealed class UpdateCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public int Index { get; init; }
    public required string Text { get; init; }

    public void Execute()
    {
        string message = TodoList.Update(Index, Text) ? "Задача обновлена." : "Задача с таким индексом не найдена.";
        Console.WriteLine(message);
    }
}
