namespace TodoListApp;

public static class CommandParser
{
    public static ICommand Parse(string inputString, TodoList todoList, Profile profile)
    {
        (string command, string args) = Split(inputString);
        string dataDirectory = Path.Combine(AppContext.BaseDirectory, "data");
        string todoFile = Path.Combine(dataDirectory, "todo.csv");
        string profileFile = Path.Combine(dataDirectory, "profile.txt");
        return command.ToLowerInvariant() switch
        {
            "add" => ParseAdd(args, todoList, todoFile),
            "view" => ParseView(args, todoList),
            "read" => new ReadCommand { Todos = todoList, Index = ParseIndex(args) },
            "update" => ParseUpdate(args, todoList, todoFile),
            "delete" => new DeleteCommand { Todos = todoList, FilePath = todoFile, Index = ParseIndex(args) },
            "status" => ParseStatus(args, todoList, todoFile),
            "profile" => ParseProfile(args, profile, profileFile),
            "help" => new HelpCommand(),
            "exit" => new ExitCommand(),
            _ => throw new FormatException("Неизвестная команда. Введите help.")
        };
    }

    private static ICommand ParseAdd(string args, TodoList todos, string todoFile) =>
        args is "-m" or "--multiline" or "--multi-line"
            ? new AddCommand { Todos = todos, FilePath = todoFile, Multiline = true }
            : new AddCommand { Todos = todos, FilePath = todoFile, Text = ParseText(args) };

    private static ICommand ParseView(string args, TodoList todos)
    {
        var flags = new HashSet<char>();
        foreach (string token in args.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            string shortFlags = token switch
            {
                "--index" => "i",
                "--status" => "s",
                "--update-date" => "d",
                "--all" => "a",
                _ when token.Length > 1 && token[0] == '-' && token[1] != '-' => token[1..],
                _ => ""
            };

            if (shortFlags.Length == 0 || shortFlags.Any(flag => !"isda".Contains(flag)))
                throw new FormatException($"Неизвестный флаг view: {token}.");
            flags.UnionWith(shortFlags);
        }

        bool all = flags.Contains('a');
        return new ViewCommand
        {
            Todos = todos, ShowIndex = all || flags.Contains('i'),
            ShowStatus = all || flags.Contains('s'), ShowDate = all || flags.Contains('d')
        };
    }

    private static ICommand ParseUpdate(string args, TodoList todos, string todoFile)
    {
        (string index, string text) = Split(args);
        return new UpdateCommand { Todos = todos, FilePath = todoFile, Index = ParseIndex(index), Text = ParseText(text) };
    }

    private static ICommand ParseStatus(string args, TodoList todos, string todoFile)
    {
        (string index, string statusText) = Split(args);
        if (!Enum.GetNames<TodoStatus>().Contains(statusText, StringComparer.OrdinalIgnoreCase))
            throw new FormatException("Введите статус из списка, доступного в help.");

        return new StatusCommand
        {
            Todos = todos, FilePath = todoFile,
            Index = ParseIndex(index), Status = Enum.Parse<TodoStatus>(statusText, ignoreCase: true)
        };
    }

    private static ICommand ParseProfile(string args, Profile profile, string filePath) =>
        args.Length == 0
            ? new ProfileCommand { Profile = profile, FilePath = filePath }
            : throw new FormatException("Формат: profile.");

    private static int ParseIndex(string index)
    {
        if (!int.TryParse(index, out int value) || value < 1)
            throw new FormatException("Укажите целый индекс задачи от 1.");

        return value - 1;
    }

    private static string ParseText(string text)
    {
        if (text.Length >= 2 && text[0] == '"' && text[^1] == '"')
            text = text[1..^1];
        if (string.IsNullOrWhiteSpace(text))
            throw new FormatException("Введите текст задачи.");
        return text;
    }

    private static (string First, string Arguments) Split(string input)
    {
        string[] parts = input.Trim().Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries);
        return parts.Length switch
        {
            0 => ("", ""),
            1 => (parts[0], ""),
            _ => (parts[0], parts[1].Trim())
        };
    }
}
