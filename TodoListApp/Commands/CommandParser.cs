using System;
using System.Collections.Generic;

namespace TodoListApp.Commands;

/// <summary>
/// Разбирает строку пользователя и создаёт соответствующую команду.
/// </summary>
public static class CommandParser
{
    private const string MultilineFlag = "--multiline";
    private const string MultilineShortFlag = "-m";

    private static readonly Dictionary<string, Func<string, ICommand>> CommandHandlers = new();

    static CommandParser()
    {
        CommandHandlers["help"] = _ => new HelpCommand();
        CommandHandlers["profile"] = ParseProfile;
        CommandHandlers["add"] = ParseAdd;
        CommandHandlers["view"] = ParseView;
        CommandHandlers["read"] = arguments => new ReadCommand { Index = ParseIndex(arguments) };
        CommandHandlers["status"] = ParseStatusCommand;
        CommandHandlers["delete"] = arguments => new DeleteCommand { Index = ParseIndex(arguments) };
        CommandHandlers["update"] = ParseUpdate;
        CommandHandlers["undo"] = _ => new UndoCommand();
        CommandHandlers["redo"] = _ => new RedoCommand();
        CommandHandlers["exit"] = _ => new ExitCommand();
    }

    public static ICommand Parse(string inputString)
    {
        if (string.IsNullOrWhiteSpace(inputString))
        {
            return new UnknownCommand();
        }

        string[] parts = inputString.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        string commandName = parts[0].ToLowerInvariant();
        string arguments = parts.Length > 1 ? parts[1] : string.Empty;

        if (CommandHandlers.TryGetValue(commandName, out Func<string, ICommand>? handler))
        {
            return handler(arguments);
        }

        return new UnknownCommand();
    }

    private static ICommand ParseProfile(string arguments)
    {
        return HasFlag(arguments, "--out", "-o")
            ? new ProfileOutCommand()
            : new ProfileCommand();
    }

    private static ICommand ParseAdd(string arguments)
    {
        bool isMultiline = HasFlag(arguments, MultilineFlag, MultilineShortFlag);

        return new AddCommand
        {
            Multiline = isMultiline,
            Text = isMultiline ? string.Empty : ExtractTaskText(arguments)
        };
    }

    private static ICommand ParseView(string arguments)
    {
        ParseViewFlags(arguments, out bool showIndex, out bool showStatus, out bool showDate);

        return new ViewCommand
        {
            ShowIndex = showIndex,
            ShowStatus = showStatus,
            ShowDate = showDate
        };
    }

    private static ICommand ParseUpdate(string arguments)
    {
        string[] parts = arguments.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);

        int index = parts.Length > 0 && int.TryParse(parts[0], out int parsedIndex)
            ? parsedIndex
            : -1;

        string text = parts.Length > 1 ? ExtractTaskText(parts[1]) : string.Empty;

        return new UpdateCommand
        {
            Index = index,
            Text = text
        };
    }

    private static ICommand ParseStatusCommand(string arguments)
    {
        string[] parts = arguments.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);

        int index = parts.Length > 0 && int.TryParse(parts[0], out int parsedIndex)
            ? parsedIndex
            : -1;

        TodoStatus status = TodoStatus.NotStarted;
        bool statusParsed = parts.Length > 1 && Enum.TryParse(parts[1].Trim(), ignoreCase: true, out status);

        return new StatusCommand
        {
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