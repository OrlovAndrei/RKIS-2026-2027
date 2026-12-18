class AddCommand : ICommand
{
    private TodoList Todos { get; }
    public string Text { get; private set; }
    public bool Multiline { get; }

    public AddCommand(TodoList todoList, string text, bool multiline)
    {
        Todos = todoList;
        Text = text;
        Multiline = multiline;
    }

    public void Execute()
    {
        if (Multiline && Text.Length == 0) Text = ReadMultiline();
        Todos.Add(new TodoItem(Text));
        FileManager.SaveTodos(Todos, FileManager.TodoPath);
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
