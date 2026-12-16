public static class CommandParser
{
    public static ICommand Parse(string inputString, TodoList todoList, Profile profile)
    {
        string[] parts = inputString.Trim().Split(' ', 2);
        string args = parts.Length == 2 ? parts[1].Trim() : "";
        switch (parts[0].ToLowerInvariant())
        {
            case "help": return new HelpCommand();
            case "exit": return new ExitCommand();
            case "profile": return new ProfileCommand { Profile = profile };
            case "add":
                bool multi = args is "-m" or "--multiline" or "--multi-line";
                return new AddCommand { Todos = todoList, IsMultiline = multi, Text = multi ? Multiline() : Quoted(args) };
            case "view":
                string flags = Flags(args);
                return new ViewCommand
                {
                    Todos = todoList,
                    ShowIndex = flags.Contains('i'),
                    ShowDone = flags.Contains('s'),
                    ShowDate = flags.Contains('d')
                };
            case "read": return new ReadCommand { Todos = todoList, Index = Index(args, todoList) };
            case "delete": return new DeleteCommand { Todos = todoList, Index = Index(args, todoList) };
            case "status":
                string[] fields = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (fields.Length != 2 || !Enum.GetNames<TodoStatus>().Contains(fields[1], StringComparer.OrdinalIgnoreCase))
                    throw new FormatException("Проверьте индекс и название статуса.");
                return new StatusCommand
                {
                    Todos = todoList,
                    Index = Index(fields[0], todoList),
                    Status = Enum.Parse<TodoStatus>(fields[1], true)
                };
            case "update":
                string[] values = args.Split(' ', 2);
                if (values.Length != 2) throw new FormatException("Нужны индекс и текст.");
                return new UpdateCommand
                {
                    Todos = todoList,
                    Index = Index(values[0], todoList),
                    Text = Quoted(values[1].Trim())
                };
            default: throw new FormatException("Неизвестная команда. Введите help.");
        }
    }

    private static int Index(string value, TodoList todos)
    {
        if (!int.TryParse(value, out int index) || index < 0 || index >= todos.Count)
            throw new FormatException("Нет задачи с таким индексом.");
        return index;
    }

    private static string Multiline()
    {
        var lines = new List<string>();
        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line == null) throw new FormatException("Ввод прерван.");
            if (line == "!end") break;
            lines.Add(line);
        }
        string text = string.Join("\n", lines);
        if (string.IsNullOrWhiteSpace(text)) throw new FormatException("Пустая задача.");
        return text;
    }

    private static string Quoted(string text)
    {
        if (text.Length < 3 || !text.StartsWith('"') || !text.EndsWith('"') ||
            string.IsNullOrWhiteSpace(text[1..^1]))
            throw new FormatException("Введите текст в кавычках.");
        return text[1..^1];
    }

    private static string Flags(string arguments)
    {
        string result = "";
        foreach (string flag in arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            result += flag switch
            {
                "--index" => "i",
                "--status" => "s",
                "--update-date" => "d",
                "--all" => "a",
                _ when flag.StartsWith('-') && flag.Length > 1 &&
                    flag[1..].All(c => "isda".Contains(c)) => flag[1..],
                _ => throw new FormatException("Неизвестный флаг.")
            };
        }
        return result.Contains('a') ? "isd" : result;
    }
}
