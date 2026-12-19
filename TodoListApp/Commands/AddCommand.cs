class AddCommand : ChangeCommand
{
    private TodoList Todos => AppInfo.Todos;
    public string Text { get; private set; }
    public bool Multiline { get; }

    public AddCommand(string text, bool multiline)
    {
        Text = text;
        Multiline = multiline;
    }

    protected override void Apply()
    {
        if (Multiline && Text.Length == 0) Text = ReadMultiline();
        Todos.Add(new TodoItem(Text));
    }

    private static string ReadMultiline()
    {
        var lines = new List<string>();
        Console.WriteLine("Введите строки. Для завершения введите !end.");
        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line == null) throw new ArgumentException("Ввод прерван.");
            if (line == "!end") break;
            lines.Add(line);
        }
        string text = string.Join("\n", lines);
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Текст задачи пуст.");
        return text;
    }

}
