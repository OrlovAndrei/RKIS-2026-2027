namespace TodoListApp;

internal sealed class AddCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public string Text { get; init; } = "";
    public bool Multiline { get; init; }

    public void Execute()
    {
        string? text = Multiline ? ReadLines() : Text;
        if (text is null)
            return;

        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine("Текст задачи пуст.");
            return;
        }

        TodoList.Add(new TodoItem(text));
        TodoList.Save();
        Console.WriteLine("Задача добавлена.");
    }

    private static string? ReadLines()
    {
        var text = new System.Text.StringBuilder();
        bool firstLine = true;
        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line is null)
                return null;
            if (line == "!end")
                return text.ToString();

            if (!firstLine)
                text.Append('\n');
            text.Append(line);
            firstLine = false;
        }
    }
}
