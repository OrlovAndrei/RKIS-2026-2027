using System;

namespace TodoListApp.Commands;

/// <summary>
/// Разбирает строку пользователя и создаёт соответствующую команду.
/// </summary>
public static class CommandParser
{
    private const string MultilineFlag = "--multiline";
    private const string MultilineShortFlag = "-m";

    public static ICommand Parse(string inputString, TodoList todoList, Profile profile)
    {
        if (string.IsNullOrWhiteSpace(inputString))
        {
            return new UnknownCommand();
        }

        string[] parts = inputString.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        string commandName = parts[0].ToLowerInvariant();
        string arguments = parts.Length > 1 ? parts[1] : string.Empty;

        return commandName switch
        {
            "help" => new HelpCommand(),
            "profile" => new ProfileCommand { Profile = profile },
            "add" => ParseAdd(arguments, todoList),
            "view" => ParseView(arguments, todoList),
            "read" => new ReadCommand { TodoList = todoList, Index = ParseIndex(arguments) },
            "status" => ParseStatusCommand(arguments, todoList),
            "delete" => new DeleteCommand { TodoList = todoList, Index = ParseIndex(arguments) },
            "update" => ParseUpdate(arguments, todoList),
            "exit" => new ExitCommand(),
            _ => new UnknownCommand()
        };
    }

    private static AddCommand ParseAdd(string arguments, TodoList todoList)
    {
        bool isMultiline = HasFlag(arguments, MultilineFlag, MultilineShortFlag);

        return new AddCommand
        {
            TodoList = todoList,
            Multiline = isMultiline,
            Text = isMultiline ? string.Empty : ExtractTaskText(arguments)
        };
    }

    private static ViewCommand ParseView(string arguments, TodoList todoList)
    {
        ParseViewFlags(arguments, out bool showIndex, out bool showStatus, out bool showDate);

        return new ViewCommand
        {
            TodoList = todoList,
            ShowIndex = showIndex,
            ShowStatus = showStatus,
            ShowDate = showDate
        };
    }

    private static UpdateCommand ParseUpdate(string arguments, TodoList todoList)
    {
        string[] parts = arguments.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);

        int index = parts.Length > 0 && int.TryParse(parts[0], out int parsedIndex)
            ? parsedIndex
            : -1;

        string text = parts.Length > 1 ? ExtractTaskText(parts[1]) : string.Empty;

        return new UpdateCommand
        {
            TodoList = todoList,
            Index = index,
            Text = text
        };
    }

    private static StatusCommand ParseStatusCommand(string arguments, TodoList todoList)
    {
        string[] parts = arguments.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);

        int index = parts.Length > 0 && int.TryParse(parts[0], out int parsedIndex)
            ? parsedIndex
            : -1;

        TodoStatus status = TodoStatus.NotStarted;
        bool statusParsed = parts.Length > 1 && Enum.TryParse(parts[1].Trim(), ignoreCase: true, out status);

        return new StatusCommand
        {
            TodoList = todoList,
            Index = index,
            Status = status,
            StatusParsed = statusParsed
        };
    }

    private static int ParseIndex(string arguments)
    {
        return int.TryParse(arguments.Trim(), out int index) ? index : -1;
    }

    private static void ParseViewFlags(string arguments, out bool showIndex, out bool showStatus, out bool showDate)
    {
        showIndex = false;
        showStatus = false;
        showDate = false;

        string[] tokens = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (string token in tokens)
        {
            if (token.StartsWith("--", StringComparison.Ordinal))
            {
                switch (token.ToLowerInvariant())
                {
                    case "--index":
                        showIndex = true;
                        break;
                    case "--status":
                        showStatus = true;
                        break;
                    case "--update-date":
                        showDate = true;
                        break;
                    case "--all":
                        showIndex = true;
                        showStatus = true;
                        showDate = true;
                        break;
                    default:
                        Console.WriteLine($"Неизвестный флаг: {token}");
                        break;
                }

                continue;
            }

            if (token.StartsWith('-') && token.Length > 1)
            {
                foreach (char flag in token[1..])
                {
                    switch (char.ToLowerInvariant(flag))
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
                            Console.WriteLine($"Неизвестный флаг: -{flag}");
                            break;
                    }
                }
            }
        }
    }

    private static bool HasFlag(string arguments, params string[] flags)
    {
        string[] tokens = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (string token in tokens)
        {
            foreach (string flag in flags)
            {
                if (string.Equals(token, flag, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static string ExtractTaskText(string arguments)
    {
        string taskText = arguments.Trim();

        if (taskText.Length >= 2 && taskText.StartsWith('"') && taskText.EndsWith('"'))
        {
            taskText = taskText[1..^1].Trim();
        }

        return taskText;
    }
}