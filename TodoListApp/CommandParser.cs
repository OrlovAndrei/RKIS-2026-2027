using System;

public static class CommandParser
{
    private const int SplitLimit = 2;
    private const int IndexOffset = 1;

    private const string CmdHelp = "help";
    private const string CmdProfile = "profile";
    private const string CmdAdd = "add";
    private const string CmdView = "view";
    private const string CmdRead = "read";
    private const string CmdStatus = "status";
    private const string CmdDelete = "delete";
    private const string CmdUpdate = "update";
    private const string CmdExit = "exit";

    private const string FlagMultiline = "--multiline";
    private const string FlagMultilineAlt = "--multi-line";
    private const string FlagMultilineShort = "-m";

    private const string FlagIndex = "--index";
    private const string FlagStatus = "--status";
    private const string FlagUpdateDate = "--update-date";
    private const string FlagAll = "--all";

    public static ICommand Parse(
        string inputString,
        TodoList todoList,
        Profile profile,
        string todoFilePath = "",
        string profileFilePath = "")
    {
        if (string.IsNullOrWhiteSpace(inputString))
        {
            return new MessageCommand();
        }

        string[] parts = inputString.Trim().Split(' ', SplitLimit, StringSplitOptions.RemoveEmptyEntries);
        string action = parts[0].ToLower();
        string arguments = parts.Length > 1 ? parts[1].Trim() : string.Empty;

        switch (action)
        {
            case CmdHelp:
                return new HelpCommand();

            case CmdProfile:
                return ParseProfile(arguments, profile, profileFilePath);

            case CmdAdd:
                return ParseAdd(arguments, todoList, todoFilePath);

            case CmdView:
                return ParseView(arguments, todoList);

            case CmdRead:
                if (!TryParseIndex(arguments, out int readIdx, out string readErr))
                    return new MessageCommand { Message = readErr };
                return new ReadCommand { TodoList = todoList, Index = readIdx };

            case CmdStatus:
                return ParseStatus(arguments, todoList, todoFilePath);

            case CmdDelete:
                if (!TryParseIndex(arguments, out int delIdx, out string delErr))
                    return new MessageCommand { Message = delErr };
                return new DeleteCommand
                {
                    TodoList = todoList,
                    TodoFilePath = todoFilePath,
                    Index = delIdx
                };

            case CmdUpdate:
                return ParseUpdate(arguments, todoList, todoFilePath);

            case CmdExit:
                return new ExitCommand();

            default:
                return new MessageCommand { Message = $"Неизвестная команда. Введите {CmdHelp}." };
        }
    }

    private static ICommand ParseStatus(string arguments, TodoList todoList, string todoFilePath)
    {
        string[] parts = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length != 2)
        {
            return new MessageCommand
            {
                Message = $"Неверный формат. Используйте: {CmdStatus} <idx> <NotStarted|InProgress|Completed|Postponed|Failed>"
            };
        }

        if (!TryParseIndex(parts[0], out int index, out string indexError))
        {
            return new MessageCommand { Message = indexError };
        }

        if (!Enum.TryParse<TodoStatus>(parts[1], ignoreCase: true, out TodoStatus status) ||
            int.TryParse(parts[1], out _))
        {
            return new MessageCommand
            {
                Message = "Некорректный статус. Доступные значения: NotStarted, InProgress, Completed, Postponed, Failed."
            };
        }

        return new StatusCommand
        {
            TodoList = todoList,
            TodoFilePath = todoFilePath,
            Index = index,
            Status = status
        };
    }

    private static ICommand ParseProfile(string arguments, Profile profile, string profileFilePath)
    {
        if (string.IsNullOrWhiteSpace(arguments))
        {
            return new ProfileCommand
            {
                Profile = profile,
                ProfileFilePath = profileFilePath
            };
        }

        string[] tokens = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length != 3 || !int.TryParse(tokens[2], out int birthYear))
        {
            return new MessageCommand
            {
                Message = "Используйте: profile или profile <Имя> <Фамилия> <ГодРождения>"
            };
        }

        return new ProfileCommand
        {
            Profile = profile,
            ProfileFilePath = profileFilePath,
            NewFirstName = tokens[0],
            NewLastName = tokens[1],
            NewBirthYear = birthYear
        };
    }

    private static ICommand ParseAdd(string arguments, TodoList todoList, string todoFilePath)
    {
        string normalized = arguments.Trim().ToLower();
        bool isMultiline = normalized == FlagMultiline ||
                           normalized == FlagMultilineAlt ||
                           normalized == FlagMultilineShort;

        return new AddCommand
        {
            TodoList = todoList,
            TodoFilePath = todoFilePath,
            IsMultiline = isMultiline,
            Text = isMultiline ? string.Empty : ExtractTaskText(arguments)
        };
    }

    private static ICommand ParseView(string arguments, TodoList todoList)
    {
        bool showIndex = false;
        bool showStatus = false;
        bool showDate = false;

        if (!string.IsNullOrWhiteSpace(arguments))
        {
            string[] tokens = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (string rawToken in tokens)
            {
                string token = rawToken.ToLower();

                if (token.StartsWith("--"))
                {
                    switch (token)
                    {
                        case FlagIndex:
                            showIndex = true;
                            break;
                        case FlagStatus:
                            showStatus = true;
                            break;
                        case FlagUpdateDate:
                            showDate = true;
                            break;
                        case FlagAll:
                            showIndex = true;
                            showStatus = true;
                            showDate = true;
                            break;
                        default:
                            return new MessageCommand { Message = $"Неизвестный флаг: {rawToken}" };
                    }
                }
                else if (token.StartsWith("-") && token.Length > 1)
                {
                    for (int i = 1; i < token.Length; i++)
                    {
                        switch (token[i])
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
                                return new MessageCommand { Message = $"Неизвестный флаг: -{token[i]}" };
                        }
                    }
                }
                else
                {
                    return new MessageCommand { Message = $"Некорректный параметр: {rawToken}" };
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

    private static ICommand ParseUpdate(string arguments, TodoList todoList, string todoFilePath)
    {
        string[] parts = arguments.Split(' ', SplitLimit, StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length < SplitLimit)
        {
            return new MessageCommand { Message = $"Неверный формат. Используйте: {CmdUpdate} <idx> \"новый текст\"" };
        }

        if (!TryParseIndex(parts[0], out int index, out string error))
        {
            return new MessageCommand { Message = error };
        }

        return new UpdateCommand
        {
            TodoList = todoList,
            TodoFilePath = todoFilePath,
            Index = index,
            NewText = ExtractTaskText(parts[1])
        };
    }

    private static bool TryParseIndex(string? rawIndex, out int arrayIndex, out string errorMessage)
    {
        arrayIndex = -1;
        errorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(rawIndex) || !int.TryParse(rawIndex.Trim(), out int userIndex))
        {
            errorMessage = "Укажите корректный номер задачи.";
            return false;
        }

        arrayIndex = userIndex - IndexOffset;
        return true;
    }

    private static string ExtractTaskText(string? rawText)
    {
        return (rawText ?? string.Empty).Trim().Trim('"').Trim();
    }
}