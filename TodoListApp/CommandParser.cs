using System;
using System.Collections.Generic;

static class CommandParser
{
    private static Dictionary<string, Func<string, ICommand>> _commandHandlers = new Dictionary<string, Func<string, ICommand>>();

    static CommandParser()
    {
        Init();
    }

    private static void Init()
    {
        _commandHandlers["help"] = _ => new HelpCommand();
        _commandHandlers["profile"] = ParseProfile;
        _commandHandlers["undo"] = _ => new UndoCommand();
        _commandHandlers["redo"] = _ => new RedoCommand();
        _commandHandlers["exit"] = _ => new ExitCommand();
        _commandHandlers["add"] = ParseAdd;
        _commandHandlers["view"] = ParseView;
        _commandHandlers["status"] = ParseStatus;
        _commandHandlers["delete"] = ParseDelete;
        _commandHandlers["update"] = ParseUpdate;
        _commandHandlers["read"] = ParseRead;
    }

    public static ICommand Parse(string inputString)
    {
        string input = inputString.Trim();
        if (string.IsNullOrEmpty(input))
        {
            return new UnknownCommand("Неизвестная команда. Введите help для списка команд.");
        }

        string[] parts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        string commandName = parts[0].ToLower();
        string args = parts.Length > 1 ? parts[1].Trim() : "";

        if (_commandHandlers.TryGetValue(commandName, out Func<string, ICommand>? handler))
        {
            return handler(args);
        }

        return new UnknownCommand("Неизвестная команда. Введите help для списка команд.");
    }

    private static ICommand ParseProfile(string args)
    {
        if (string.IsNullOrEmpty(args))
        {
            return new ProfileCommand { Logout = false };
        }

        if (args == "--out" || args == "-o")
        {
            return new ProfileCommand { Logout = true };
        }

        return new UnknownCommand("Неверный флаг для profile. Используйте: profile или profile --out (-o)");
    }

    private static ICommand ParseAdd(string args)
    {
        if (args == "--multiline" || args == "-m")
        {
            return new AddCommand
            {
                IsMultiline = true
            };
        }

        string? task = ExtractQuotedText(args);
        if (!string.IsNullOrWhiteSpace(task))
        {
            return new AddCommand
            {
                Text = task,
                IsMultiline = false
            };
        }

        return new UnknownCommand("Неверный формат. Используйте: add \"текст задачи\" или add --multiline");
    }

    private static ICommand ParseView(string args)
    {
        bool showIndex = false;
        bool showStatus = false;
        bool showDate = false;

        string[] parts = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < parts.Length; i++)
        {
            string flag = parts[i];

            if (flag == "--all")
            {
                showIndex = true;
                showStatus = true;
                showDate = true;
            }
            else if (flag == "--index")
            {
                showIndex = true;
            }
            else if (flag == "--status")
            {
                showStatus = true;
            }
            else if (flag == "--update-date")
            {
                showDate = true;
            }
            else if (flag.StartsWith("-") && !flag.StartsWith("--") && flag.Length > 1)
            {
                for (int j = 1; j < flag.Length; j++)
                {
                    char c = flag[j];
                    if (c == 'i')
                    {
                        showIndex = true;
                    }
                    else if (c == 's')
                    {
                        showStatus = true;
                    }
                    else if (c == 'd')
                    {
                        showDate = true;
                    }
                    else if (c == 'a')
                    {
                        showIndex = true;
                        showStatus = true;
                        showDate = true;
                    }
                    else
                    {
                        return new UnknownCommand($"Неизвестный флаг: -{c}");
                    }
                }
            }
            else
            {
                return new UnknownCommand($"Неизвестный флаг: {flag}");
            }
        }

        return new ViewCommand
        {
            ShowIndex = showIndex,
            ShowStatus = showStatus,
            ShowDate = showDate
        };
    }

    private static ICommand ParseStatus(string args)
    {
        string[] parts = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length >= 2 &&
            int.TryParse(parts[0], out int number) &&
            !int.TryParse(parts[1], out _) &&
            Enum.TryParse<TodoStatus>(parts[1], true, out TodoStatus status))
        {
            return new StatusCommand
            {
                Index = number - 1,
                Status = status
            };
        }

        return new UnknownCommand("Неверный формат или статус. Используйте: status <номер> <notstarted|inprogress|completed|postponed|failed>");
    }

    private static ICommand ParseDelete(string args)
    {
        string[] parts = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length >= 1 && int.TryParse(parts[0], out int number))
        {
            return new DeleteCommand
            {
                Index = number - 1
            };
        }

        return new UnknownCommand("Неверный номер задачи. Используйте: delete <номер>");
    }

    private static ICommand ParseUpdate(string args)
    {
        string[] quoteParts = args.Split('"');
        if (quoteParts.Length >= 2 && !string.IsNullOrWhiteSpace(quoteParts[1]))
        {
            string[] firstParts = quoteParts[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (firstParts.Length >= 1 && int.TryParse(firstParts[0], out int number))
            {
                return new UpdateCommand
                {
                    Index = number - 1,
                    Text = quoteParts[1]
                };
            }
        }

        return new UnknownCommand("Неверный формат или номер задачи. Используйте: update <номер> \"новый текст\"");
    }

    private static ICommand ParseRead(string args)
    {
        string[] parts = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length >= 1 && int.TryParse(parts[0], out int number))
        {
            return new ReadCommand
            {
                Index = number - 1
            };
        }

        return new UnknownCommand("Неверный номер задачи. Используйте: read <номер>");
    }

    private static string? ExtractQuotedText(string input)
    {
        string[] parts = input.Split('"');
        if (parts.Length >= 2 && !string.IsNullOrWhiteSpace(parts[1]))
        {
            return parts[1];
        }
        return null;
    }
}
