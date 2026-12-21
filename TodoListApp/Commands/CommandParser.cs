using TodoListApp;

namespace TodoListApp.Commands;

public static class CommandParser
{
    public static ICommand Parse(string inputString, TodoList todoList, Profile profile)
    {
        ArgumentNullException.ThrowIfNull(inputString);
        ArgumentNullException.ThrowIfNull(todoList);
        ArgumentNullException.ThrowIfNull(profile);

        string input = inputString.Trim();
        string[] parts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
            return new MessageCommand("Введите команду.");

        switch (parts[0].ToLowerInvariant())
        {
            case "help":
                return new HelpCommand();
            case "profile":
                return new ProfileCommand(profile);
            case "add":
                if (IsMultilineAdd(input))
                    return new AddCommand(todoList, null, true);

                if (parts.Length == 2 && TryReadQuotedText(parts[1], out string taskText))
                    return new AddCommand(todoList, taskText, false);

                return new MessageCommand("Формат команды: add \"текст задачи\" или add --multiline.");
            case "view":
                if (TryParseViewFlags(input, out bool showIndex, out bool showStatus, out bool showDate))
                    return new ViewCommand(todoList, showIndex, showStatus, showDate);

                return new MessageCommand("Неизвестный флаг команды view.");
            case "read":
                if (TryGetIndex(input, todoList, out int readIndex, out string readError))
                    return new ReadCommand(todoList, readIndex);

                return new MessageCommand(readError);
            case "status":
                if (TryGetIndexAndStatus(input, todoList, out int statusIndex, out TodoStatus status, out string statusError))
                    return new StatusCommand(todoList, statusIndex, status);

                return new MessageCommand(statusError);
            case "delete":
                if (TryGetIndex(input, todoList, out int deleteIndex, out string deleteError))
                    return new DeleteCommand(todoList, deleteIndex);

                return new MessageCommand(deleteError);
            case "update":
                if (TryGetIndexAndText(input, todoList, out int updateIndex, out string updateText, out string updateError))
                    return new UpdateCommand(todoList, updateIndex, updateText);

                return new MessageCommand(updateError);
            case "exit":
                return parts.Length == 1
                    ? new ExitCommand()
                    : new MessageCommand("Команда exit не принимает параметры.");
            default:
                return new MessageCommand("Неизвестная команда. Введите help.");
        }
    }

    private static bool IsMultilineAdd(string input)
    {
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length == 2 &&
            parts[0].Equals("add", StringComparison.OrdinalIgnoreCase) &&
            parts[1] is "--multiline" or "--multi-line" or "-m";
    }

    private static bool TryParseViewFlags(
        string input,
        out bool showIndex,
        out bool showStatus,
        out bool showDate)
    {
        showIndex = false;
        showStatus = false;
        showDate = false;

        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        for (int i = 1; i < parts.Length; i++)
        {
            string flag = parts[i];
            if (flag is "--all" or "-a")
            {
                showIndex = true;
                showStatus = true;
                showDate = true;
                continue;
            }

            if (flag is "--index" or "-i")
            {
                showIndex = true;
                continue;
            }

            if (flag is "--status" or "-s")
            {
                showStatus = true;
                continue;
            }

            if (flag is "--update-date" or "-d")
            {
                showDate = true;
                continue;
            }

            if (flag.Length > 1 && flag[0] == '-')
            {
                for (int j = 1; j < flag.Length; j++)
                {
                    switch (flag[j])
                    {
                        case 'i':
                            showIndex = true;
                            break;
                        case 's':
                            showStatus = true;
                            break;
                        case 'd':
                            showDate = true;
                            break;
                        case 'a':
                            showIndex = true;
                            showStatus = true;
                            showDate = true;
                            break;
                        default:
                            return false;
                    }
                }

                continue;
            }

            return false;
        }

        return true;
    }

    private static bool TryGetIndex(
        string input,
        TodoList todoList,
        out int index,
        out string error)
    {
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 2 &&
            int.TryParse(parts[1], out index) &&
            index >= 0 &&
            index < todoList.Count)
        {
            error = string.Empty;
            return true;
        }

        index = -1;
        error = $"Укажите индекс задачи от 0 до {todoList.Count - 1}.";
        return false;
    }

    private static bool TryGetIndexAndText(
        string input,
        TodoList todoList,
        out int index,
        out string text,
        out string error)
    {
        string[] parts = input.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
        text = string.Empty;
        if (parts.Length == 3 &&
            int.TryParse(parts[1], out index) &&
            index >= 0 &&
            index < todoList.Count &&
            TryReadQuotedText(parts[2], out text))
        {
            error = string.Empty;
            return true;
        }

        index = -1;
        error = "Формат команды: update <индекс> \"новый текст\".";
        return false;
    }

    private static bool TryGetIndexAndStatus(
        string input,
        TodoList todoList,
        out int index,
        out TodoStatus status,
        out string error)
    {
        string[] parts = input.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 3 &&
            int.TryParse(parts[1], out index) &&
            index >= 0 &&
            index < todoList.Count &&
            TryParseTodoStatus(parts[2], out status))
        {
            error = string.Empty;
            return true;
        }

        index = -1;
        status = default;
        error = "Формат команды: status <индекс> <NotStarted|InProgress|Completed|Postponed|Failed>.";
        return false;
    }

    private static bool TryParseTodoStatus(string value, out TodoStatus status)
    {
        string compactValue = value.Replace("-", string.Empty, StringComparison.Ordinal)
            .Replace("_", string.Empty, StringComparison.Ordinal)
            .ToLowerInvariant();

        string enumName = compactValue switch
        {
            "notstarted" => nameof(TodoStatus.NotStarted),
            "inprogress" => nameof(TodoStatus.InProgress),
            "completed" => nameof(TodoStatus.Completed),
            "postponed" => nameof(TodoStatus.Postponed),
            "failed" => nameof(TodoStatus.Failed),
            _ => string.Empty
        };

        if (enumName.Length == 0)
        {
            status = default;
            return false;
        }

        status = Enum.Parse<TodoStatus>(enumName, true);
        return true;
    }

    private static bool TryReadQuotedText(string input, out string text)
    {
        if (input.Length < 2 || input[0] != '"' || input[^1] != '"')
        {
            text = string.Empty;
            return false;
        }

        text = input[1..^1];
        return !string.IsNullOrWhiteSpace(text) && !text.Contains('"');
    }
}
