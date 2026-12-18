namespace TodoListApp;

public static class CommandParser
{
    public static ICommand Parse(string inputString)
    {
        (string command, string args) = Split(inputString);
        return command.ToLowerInvariant() switch
        {
            "add" => ParseAdd(args),
            "view" => ParseView(args),
            "read" => new ReadCommand { Index = ParseIndex(args) },
            "update" => ParseUpdate(args),
            "delete" => new DeleteCommand { Index = ParseIndex(args) },
            "status" => ParseStatus(args),
            "profile" => ParseProfile(args),
            "undo" => new UndoCommand(),
            "redo" => new RedoCommand(),
            "help" => new HelpCommand(),
            "exit" => new ExitCommand(),
            _ => throw new FormatException("Неизвестная команда. Введите help.")
        };
    }

    private static ICommand ParseAdd(string args) =>
        args is "-m" or "--multiline" or "--multi-line"
            ? new AddCommand { Multiline = true }
            : new AddCommand { Text = ParseText(args) };

    private static ICommand ParseView(string args)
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
            ShowIndex = all || flags.Contains('i'),
            ShowStatus = all || flags.Contains('s'), ShowDate = all || flags.Contains('d')
        };
    }

    private static ICommand ParseUpdate(string args)
    {
        (string index, string text) = Split(args);
        return new UpdateCommand { Index = ParseIndex(index), Text = ParseText(text) };
    }

    private static ICommand ParseStatus(string args)
    {
        (string index, string statusText) = Split(args);
        if (!Enum.GetNames<TodoStatus>().Contains(statusText, StringComparer.OrdinalIgnoreCase))
            throw new FormatException("Введите статус из списка, доступного в help.");

        return new StatusCommand
        {
            Index = ParseIndex(index), Status = Enum.Parse<TodoStatus>(statusText, ignoreCase: true)
        };
    }

    private static ICommand ParseProfile(string args) => args switch
    {
        "" => new ProfileCommand(),
        "--out" or "-o" => new ProfileCommand { Out = true },
        _ => throw new FormatException("Формат: profile [--out|-o].")
    };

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
