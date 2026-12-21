namespace TodoListApp.Commands;

public static class CommandParser
{
    public static ICommand Parse(string inputString, TodoList todoList, Profile profile)
    {
        ArgumentNullException.ThrowIfNull(inputString);
        ArgumentNullException.ThrowIfNull(todoList);
        ArgumentNullException.ThrowIfNull(profile);

        string input = inputString.Trim();
        if (input.Length == 0)
            return new MessageCommand("Введите команду. Введите help для списка команд.");

        int separatorIndex = input.IndexOf(' ');
        string commandName = separatorIndex < 0 ? input : input[..separatorIndex];
        string arguments = separatorIndex < 0 ? string.Empty : input[(separatorIndex + 1)..].Trim();

        return commandName switch
        {
            "help" => ParseNoArguments(arguments, new HelpCommand(), "help"),
            "profile" => ParseNoArguments(arguments, new ProfileCommand(profile), "profile"),
            "add" => ParseAdd(arguments, todoList),
            "view" => ParseView(arguments, todoList),
            "read" => ParseIndex(arguments, todoList, static (list, index) => new ReadCommand(list, index), "read"),
            "status" => ParseStatus(arguments, todoList),
            "delete" => ParseIndex(arguments, todoList, static (list, index) => new DeleteCommand(list, index), "delete"),
            "update" => ParseUpdate(arguments, todoList),
            "exit" => ParseNoArguments(arguments, new ExitCommand(), "exit"),
            _ => new MessageCommand("Неизвестная команда. Введите help для списка команд.")
        };
    }

    private static ICommand ParseNoArguments(string arguments, ICommand command, string commandName)
    {
        return arguments.Length == 0
            ? command
            : new MessageCommand($"Команда {commandName} не принимает аргументы.");
    }

    private static ICommand ParseAdd(string arguments, TodoList todoList)
    {
        if (arguments == "--multiline" || arguments == "--multi-line" || arguments == "-m")
            return new AddCommand(todoList, string.Empty, true);

        if (arguments.StartsWith("-", StringComparison.Ordinal))
            return new MessageCommand($"Неизвестный флаг команды add: {arguments.Split(' ')[0]}");

        string text = RemoveSurroundingQuotes(arguments.Trim());
        if (string.IsNullOrWhiteSpace(text))
            return new MessageCommand("Используйте формат: add \"текст задачи\" или add --multiline.");

        return new AddCommand(todoList, text, false);
    }

    private static ICommand ParseView(string arguments, TodoList todoList)
    {
        bool showIndex = false;
        bool showStatus = false;
        bool showDate = false;

        string[] flags = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        foreach (string flag in flags)
        {
            if (flag == "--all" || flag == "-a")
            {
                showIndex = true;
                showStatus = true;
                showDate = true;
            }
            else if (flag == "--index" || flag == "-i")
            {
                showIndex = true;
            }
            else if (flag == "--status" || flag == "-s")
            {
                showStatus = true;
            }
            else if (flag == "--update-date" || flag == "-d")
            {
                showDate = true;
            }
            else if (flag.StartsWith("-", StringComparison.Ordinal) && !flag.StartsWith("--", StringComparison.Ordinal))
            {
                foreach (char shortFlag in flag[1..])
                {
                    if (shortFlag == 'i')
                        showIndex = true;
                    else if (shortFlag == 's')
                        showStatus = true;
                    else if (shortFlag == 'd')
                        showDate = true;
                    else if (shortFlag == 'a')
                    {
                        showIndex = true;
                        showStatus = true;
                        showDate = true;
                    }
                    else
                    {
                        return new MessageCommand($"Неизвестный флаг команды view: -{shortFlag}");
                    }
                }
            }
            else
            {
                return new MessageCommand($"Неизвестный флаг команды view: {flag}");
            }
        }

        return new ViewCommand(todoList, showIndex, showStatus, showDate);
    }

    private static ICommand ParseIndex(
        string arguments,
        TodoList todoList,
        Func<TodoList, int, ICommand> createCommand,
        string commandName)
    {
        if (!int.TryParse(arguments, out int index) || index < 0)
            return new MessageCommand($"Используйте формат: {commandName} <idx>, где idx — неотрицательное целое число.");

        return createCommand(todoList, index);
    }

    private static ICommand ParseStatus(string arguments, TodoList todoList)
    {
        string[] statusParts = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (statusParts.Length != 2 ||
            !int.TryParse(statusParts[0], out int index) ||
            index < 0)
        {
            return new MessageCommand("Используйте формат: status <idx> <notstarted|inprogress|completed|postponed|failed>.");
        }

        string normalizedStatus = statusParts[1]
            .Replace("-", string.Empty, StringComparison.Ordinal)
            .Replace("_", string.Empty, StringComparison.Ordinal);
        if (!Enum.TryParse(normalizedStatus, true, out TodoStatus status) ||
            !Enum.IsDefined(status) ||
            !string.Equals(Enum.GetName(status), normalizedStatus, StringComparison.OrdinalIgnoreCase))
        {
            return new MessageCommand("Неизвестный статус. Допустимые значения: notstarted, inprogress, completed, postponed, failed.");
        }

        return new StatusCommand(todoList, index, status);
    }

    private static ICommand ParseUpdate(string arguments, TodoList todoList)
    {
        string[] updateParts = arguments.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        if (updateParts.Length < 2 || !int.TryParse(updateParts[0], out int index) || index < 0)
            return new MessageCommand("Используйте формат: update <idx> \"новый текст\".");

        string text = RemoveSurroundingQuotes(updateParts[1].Trim());
        if (string.IsNullOrWhiteSpace(text))
            return new MessageCommand("Новый текст задачи не может быть пустым.");

        return new UpdateCommand(todoList, index, text);
    }

    private static string RemoveSurroundingQuotes(string text)
    {
        return text.Length >= 2 && text[0] == '"' && text[^1] == '"'
            ? text[1..^1]
            : text;
    }
}
