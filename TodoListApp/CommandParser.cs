namespace TodoListApp;

internal static class CommandParser
{
    private const string InvalidIndex = "Укажите целочисленный индекс задачи.";

    public static ICommand Parse(string inputString, TodoList todoList, Profile profile)
    {
        string[] parts = SplitCommand(inputString);
        if (parts.Length == 0)
            return new MessageCommand();

        string argument = parts.Length == 2 ? parts[1] : "";
        return parts[0].ToLowerInvariant() switch
        {
            "help" => new HelpCommand(),
            "profile" => new ProfileCommand { Profile = profile },
            "add" => ParseAdd(argument, todoList),
            "view" => ParseView(argument, todoList),
            "status" => ParseStatus(argument, todoList),
            "delete" => int.TryParse(argument, out int index)
                ? new DeleteCommand { TodoList = todoList, Index = index }
                : new MessageCommand(InvalidIndex),
            "update" => ParseUpdate(argument, todoList),
            "read" => int.TryParse(argument, out int index)
                ? new ReadCommand { TodoList = todoList, Index = index }
                : new MessageCommand(InvalidIndex),
            "exit" => new ExitCommand(),
            _ => new MessageCommand("Неизвестная команда. Введите help.")
        };
    }

    private static ICommand ParseAdd(string argument, TodoList todoList)
    {
        if (argument is "-m" or "--multiline" or "--multi-line")
            return new AddCommand { TodoList = todoList, Multiline = true };

        return TryReadText(argument, out string text)
            ? new AddCommand { TodoList = todoList, Text = text }
            : new MessageCommand("Формат: add \"текст задачи\" или add --multiline");
    }

    private static ICommand ParseView(string argument, TodoList todoList)
    {
        if (!TryReadViewColumns(argument, out var columns))
            return new MessageCommand("Неизвестный флаг команды view. Введите help.");

        return new ViewCommand
        {
            TodoList = todoList,
            ShowIndex = columns.Index,
            ShowStatus = columns.Status,
            ShowDate = columns.Date
        };
    }

    private static ICommand ParseUpdate(string argument, TodoList todoList)
    {
        string[] parts = SplitCommand(argument);
        if (parts.Length != 2 || !int.TryParse(parts[0], out int index) || !TryReadText(parts[1], out string text))
            return new MessageCommand("Формат: update <индекс> \"новый текст\"");

        return new UpdateCommand { TodoList = todoList, Index = index, Text = text };
    }

    private static ICommand ParseStatus(string argument, TodoList todoList)
    {
        string[] parts = SplitCommand(argument);
        if (parts.Length != 2 || !int.TryParse(parts[0], out int index) ||
            !Enum.TryParse(parts[1], ignoreCase: true, out TodoStatus status) ||
            !string.Equals(Enum.GetName(status), parts[1], StringComparison.OrdinalIgnoreCase))
        {
            return new MessageCommand("Формат: status <индекс> <статус>. Введите help, чтобы увидеть статусы.");
        }

        return new StatusCommand { TodoList = todoList, Index = index, Status = status };
    }

    private static string[] SplitCommand(string input) =>
        input.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static bool TryReadText(string argument, out string text)
    {
        text = "";
        if (argument.Length < 2 || argument[0] != '"' || argument[^1] != '"')
            return false;

        text = argument[1..^1];
        return !string.IsNullOrWhiteSpace(text);
    }

    private static bool TryReadViewColumns(string argument, out (bool Index, bool Status, bool Date) columns)
    {
        columns = default;
        foreach (string flag in argument.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            string options = flag switch
            {
                "--index" => "i",
                "--status" => "s",
                "--update-date" => "d",
                "--all" => "a",
                _ when flag.Length > 1 && flag[0] == '-' && flag[1] != '-' => flag[1..],
                _ => ""
            };
            if (options.Length == 0)
                return false;

            foreach (char option in options)
            {
                switch (option)
                {
                    case 'i': columns.Index = true; break;
                    case 's': columns.Status = true; break;
                    case 'd': columns.Date = true; break;
                    case 'a': columns = (true, true, true); break;
                    default: return false;
                }
            }
        }

        return true;
    }
}
