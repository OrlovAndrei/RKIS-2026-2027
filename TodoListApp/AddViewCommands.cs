public class AddCommand : ICommand
{
    public required TodoList List { get; init; }
    public string Text { get; init; } = "";
    public bool Multiline { get; init; }

    public void Execute()
    {
        string? text = Multiline ? ReadLines() : Text;
        if (text == null) return;
        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine("Введите текст задачи в двойных кавычках");
            return;
        }
        List.Add(new TodoItem(text));
        Console.WriteLine($"Задача №{List.Count} добавлена");
    }

    private string? ReadLines()
    {
        Console.WriteLine("Вводите текст. Для завершения введите !end на отдельной строке.");
        var lines = new List<string>();
        while (true)
        {
            string? line = Console.ReadLine();
            if (line == null)
            {
                Console.WriteLine("Ввод прерван. Задача не добавлена.");
                return null;
            }
            if (line.Trim() == "!end") break;
            lines.Add(line);
        }
        return string.Join("\n", lines);
    }
}

public class ViewCommand : ICommand
{
    public required TodoList List { get; init; }
    public bool ShowIndex { get; init; }
    public bool ShowStatus { get; init; }
    public bool ShowDate { get; init; }

    public void Execute()
    {
        List.View(ShowIndex, ShowStatus, ShowDate);
    }
}
