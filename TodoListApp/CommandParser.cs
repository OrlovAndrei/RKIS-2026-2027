internal static class CommandParser
{
    public static ICommand Parse(string inputString, TodoList todoList, Profile profile, string profilePath)
    {
        var (name, argument) = SplitCommand(inputString);
        switch (name.ToLowerInvariant())
        {
            case "help":
                return new HelpCommand();
            case "profile":
                bool editProfile = argument.Equals("edit", StringComparison.OrdinalIgnoreCase);
                return argument.Length == 0 || editProfile
                    ? new ProfileCommand { Profile = profile, FilePath = profilePath, Edit = editProfile }
                    : new MessageCommand("Формат команды: profile или profile edit");
            case "exit":
                return new ExitCommand();
            case "add":
                return ParseAdd(argument, todoList);
            case "view":
                return ParseView(argument, todoList);
            case "update":
                return ParseUpdate(argument, todoList);
            case "status":
                return ParseStatus(argument, todoList);
            case "read":
            case "delete":
                if (!TryParseIndex(argument, out int index))
                {
                    return new MessageCommand($"Формат команды: {name} <индекс>");
                }

                return name.Equals("read", StringComparison.OrdinalIgnoreCase)
                    ? new ReadCommand { TodoList = todoList, Index = index }
                    : new DeleteCommand { TodoList = todoList, Index = index };
            default:
                return new MessageCommand("Неизвестная команда. Введите help.");
        }
    }

    private static ICommand ParseAdd(string argument, TodoList todoList)
    {
        if (argument.ToLowerInvariant() is "--multiline" or "--multi-line" or "-m")
        {
            return new AddCommand { TodoList = todoList, Multiline = true };
        }

        string? text = QuotedText(argument);
        return text is not null
            ? new AddCommand { TodoList = todoList, Text = text }
            : new MessageCommand("Формат команды: add \"текст\" или add --multiline");
    }

    private static ICommand ParseView(string argument, TodoList todoList)
    {
        bool showIndex = false;
        bool showStatus = false;
        bool showDate = false;
        string[] flags = argument.ToLowerInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

        foreach (string flag in flags)
        {
            string options = flag switch
            {
                "--index" => "i",
                "--status" => "s",
                "--update-date" => "d",
                "--all" => "a",
                _ when flag.Length > 1 && flag[0] == '-' => flag[1..],
                _ => "?"
            };

            foreach (char option in options)
            {
                switch (option)
                {
                    case 'i': showIndex = true; break;
                    case 's': showStatus = true; break;
                    case 'd': showDate = true; break;
                    case 'a': showIndex = showStatus = showDate = true; break;
                    default: return new MessageCommand($"Неизвестный флаг команды view: {flag}");
                }
            }
        }

        return new ViewCommand
        {
            TodoList = todoList,
            ShowIndex = showIndex,
            ShowStatus = showStatus,
            ShowDate = showDate
        };
    }

    private static ICommand ParseUpdate(string argument, TodoList todoList)
    {
        var (indexText, rest) = SplitCommand(argument);
        string? text = QuotedText(rest);
        if (!TryParseIndex(indexText, out int index) || text is null)
        {
            return new MessageCommand("Формат команды: update <индекс> \"текст\"");
        }

        return new UpdateCommand { TodoList = todoList, Index = index, Text = text };
    }

    private static ICommand ParseStatus(string argument, TodoList todoList)
    {
        var (indexText, statusText) = SplitCommand(argument);
        if (!TryParseIndex(indexText, out int index))
        {
            return new MessageCommand("Формат команды: status <индекс> <статус>");
        }

        if (!Enum.GetNames<TodoStatus>().Contains(statusText, StringComparer.OrdinalIgnoreCase))
        {
            return new MessageCommand("Доступные статусы: notstarted, inprogress, completed, postponed, failed.");
        }

        var status = Enum.Parse<TodoStatus>(statusText, ignoreCase: true);
        return new StatusCommand { TodoList = todoList, Index = index, Status = status };
    }

    private static (string First, string Remainder) SplitCommand(string input)
    {
        string[] parts = input.Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return (parts.ElementAtOrDefault(0) ?? "", parts.ElementAtOrDefault(1) ?? "");
    }

    private static string? QuotedText(string input)
    {
        return input.Length >= 2 && input[0] == '"' && input[^1] == '"' && !string.IsNullOrWhiteSpace(input[1..^1])
            ? input[1..^1]
            : null;
    }

    private static bool TryParseIndex(string value, out int index) => int.TryParse(value, out index) && index >= 0;
}
