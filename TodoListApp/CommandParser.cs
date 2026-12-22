namespace TodoListApp;

internal static class CommandParser
{
    private static readonly char[] Separators = { ' ', '\t' };

    public static ICommand? Parse(string inputString, TodoList todoList, Profile profile)
    {
        var (command, arguments) = GetCommand(inputString);
        switch (command.ToLowerInvariant())
        {
            case "":
                return null;
            case "help":
                return new HelpCommand();
            case "profile":
                return new ProfileCommand { Profile = profile };
            case "add":
                return ParseAdd(arguments, todoList);
            case "view":
                return ParseView(arguments, todoList);
            case "status":
                return ParseStatus(arguments, todoList);
            case "delete":
                if (TryParseIndex(arguments, out int deleteIndex))
                {
                    return new DeleteCommand { TodoList = todoList, Index = deleteIndex };
                }

                return null;
            case "update":
                return ParseUpdate(arguments, todoList);
            case "read":
                if (TryParseIndex(arguments, out int readIndex))
                {
                    return new ReadCommand { TodoList = todoList, Index = readIndex };
                }

                return null;
            case "exit":
                return new ExitCommand();
            default:
                Console.WriteLine("Неизвестная команда. Введите help.");
                return null;
        }
    }

    private static AddCommand? ParseAdd(string arguments, TodoList todoList)
    {
        if (arguments.ToLowerInvariant() is "-m" or "--multiline" or "--multi-line")
        {
            return new AddCommand { TodoList = todoList, IsMultiline = true };
        }

        string? text = GetTaskText(arguments);
        if (text == null)
        {
            Console.WriteLine("Введите текст в кавычках или используйте add -m.");
            return null;
        }

        return new AddCommand { TodoList = todoList, Text = text };
    }

    private static ViewCommand? ParseView(string arguments, TodoList todoList)
    {
        if (!TryGetViewFlags(arguments.ToLowerInvariant(), out bool index, out bool status, out bool date))
        {
            Console.WriteLine("Неизвестный флаг команды view. Введите help.");
            return null;
        }

        return new ViewCommand
        {
            TodoList = todoList,
            ShowIndex = index,
            ShowStatus = status,
            ShowDate = date
        };
    }

    private static StatusCommand? ParseStatus(string arguments, TodoList todoList)
    {
        var (indexArgument, statusArgument) = GetCommand(arguments);
        if (!TryParseIndex(indexArgument, out int index))
        {
            return null;
        }

        if (!Enum.TryParse(statusArgument, ignoreCase: true, out TodoStatus status)
            || !string.Equals(statusArgument, status.ToString(), StringComparison.OrdinalIgnoreCase)
            || !Enum.IsDefined(status))
        {
            Console.WriteLine("Укажите статус: NotStarted, InProgress, Completed, Postponed или Failed.");
            return null;
        }

        return new StatusCommand { TodoList = todoList, Index = index, Status = status };
    }

    private static UpdateCommand? ParseUpdate(string arguments, TodoList todoList)
    {
        var (indexArgument, textArgument) = GetCommand(arguments);
        string? text = GetTaskText(textArgument);
        if (text == null)
        {
            Console.WriteLine("Используйте update <индекс> \"новый текст\".");
            return null;
        }

        return TryParseIndex(indexArgument, out int index)
            ? new UpdateCommand { TodoList = todoList, Index = index, Text = text }
            : null;
    }

    private static bool TryParseIndex(string argument, out int index)
    {
        if (int.TryParse(argument, out index) && index >= 0)
        {
            return true;
        }

        Console.WriteLine("Нет задачи с таким индексом.");
        return false;
    }

    private static bool TryGetViewFlags(string arguments, out bool showIndex,
        out bool showStatus, out bool showDate)
    {
        showIndex = false;
        showStatus = false;
        showDate = false;

        foreach (string flag in arguments.Split(Separators, StringSplitOptions.RemoveEmptyEntries))
        {
            string flags = flag switch
            {
                "--index" => "i",
                "--status" => "s",
                "--update-date" => "d",
                "--all" => "a",
                _ when flag.StartsWith('-') && !flag.StartsWith("--") => flag[1..],
                _ => ""
            };

            if (flags.Length == 0)
            {
                return false;
            }

            foreach (char letter in flags)
            {
                switch (letter)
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
        }

        return true;
    }

    private static (string Command, string Arguments) GetCommand(string input)
    {
        string[] parts = input.Split(Separators, 2, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
        {
            return ("", "");
        }

        string arguments = parts.Length == 2 ? parts[1].Trim() : "";
        return (parts[0], arguments);
    }

    private static string? GetTaskText(string arguments)
    {
        if (arguments.Length < 2 || arguments[0] != '"' || arguments[^1] != '"')
        {
            return null;
        }

        string text = arguments[1..^1].Trim();
        return text.Length == 0 ? null : text;
    }
}
