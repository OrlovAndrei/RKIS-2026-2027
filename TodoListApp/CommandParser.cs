using System;
using System.Collections.Generic;

namespace TodoListApp
{
    public static class CommandParser
    {
        private static readonly Dictionary<string, Func<string, ICommand>> _commandHandlers =
            new Dictionary<string, Func<string, ICommand>>();

        static CommandParser()
        {
            Init();
        }

        private static void Init()
        {
            _commandHandlers["help"] = _ => new HelpCommand();
            _commandHandlers["profile"] = ParseProfile;
            _commandHandlers["add"] = ParseAdd;
            _commandHandlers["view"] = ParseView;
            _commandHandlers["read"] = ParseRead;
            _commandHandlers["status"] = ParseStatus;
            _commandHandlers["delete"] = ParseDelete;
            _commandHandlers["update"] = ParseUpdate;
            _commandHandlers["undo"] = _ => new UndoCommand();
            _commandHandlers["redo"] = _ => new RedoCommand();
            _commandHandlers["exit"] = _ => new ExitCommand();
        }

        public static ICommand Parse(string inputString)
        {
            if (string.IsNullOrWhiteSpace(inputString))
                return new InvalidCommand();

            string[] parts = inputString.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            string command = parts[0].ToLower();
            string argument = parts.Length > 1 ? parts[1] : string.Empty;

            if (_commandHandlers.TryGetValue(command, out Func<string, ICommand> handler))
                return handler(argument);

            return new InvalidCommand { Message = "Неизвестная команда. Введите help для просмотра команд." };
        }

        private static ICommand ParseProfile(string argument)
        {
            string trimmedArg = (argument ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(trimmedArg))
                return new ProfileCommand();

            if (trimmedArg.Equals("--out", StringComparison.OrdinalIgnoreCase) ||
                trimmedArg.Equals("-o", StringComparison.OrdinalIgnoreCase))
            {
                return new ProfileCommand { Logout = true };
            }

            return new InvalidCommand { Message = $"Неизвестный параметр команды profile: {trimmedArg}" };
        }

        private static ICommand ParseAdd(string argument)
        {
            string trimmedArg = (argument ?? string.Empty).Trim();
            bool isMultiline =
                trimmedArg.Equals("--multiline", StringComparison.OrdinalIgnoreCase) ||
                trimmedArg.Equals("--multi-line", StringComparison.OrdinalIgnoreCase) ||
                trimmedArg.Equals("-m", StringComparison.OrdinalIgnoreCase);

            if (isMultiline)
            {
                return new AddCommand { IsMultiline = true };
            }

            string taskText = trimmedArg.Replace("\"", "").Trim();
            return new AddCommand
            {
                IsMultiline = false,
                TaskText = taskText
            };
        }

        private static ICommand ParseView(string argument)
        {
            bool showIndex = false;
            bool showStatus = false;
            bool showDate = false;

            string[] tokens = (argument ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (string token in tokens)
            {
                if (token.StartsWith("--"))
                {
                    switch (token.ToLower())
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
                            return new InvalidCommand { Message = $"Неизвестный флаг: {token}" };
                    }
                }
                else if (token.StartsWith("-") && token.Length > 1)
                {
                    for (int c = 1; c < token.Length; c++)
                    {
                        switch (char.ToLower(token[c]))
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
                                return new InvalidCommand { Message = $"Неизвестный флаг: -{token[c]}" };
                        }
                    }
                }
                else
                {
                    return new InvalidCommand { Message = $"Некорректный параметр команды view: {token}" };
                }
            }

            return new ViewCommand
            {
                ShowIndex = showIndex,
                ShowStatus = showStatus,
                ShowDate = showDate
            };
        }

        private static ICommand ParseRead(string argument)
        {
            if (!int.TryParse((argument ?? string.Empty).Trim(), out int readIndex))
            {
                return new InvalidCommand { Message = "Укажите корректный индекс задачи: read <индекс>" };
            }

            return new ReadCommand { Index = readIndex };
        }

        private static ICommand ParseDelete(string argument)
        {
            if (!int.TryParse((argument ?? string.Empty).Trim(), out int deleteIndex))
            {
                return new InvalidCommand { Message = "Укажите корректный индекс задачи." };
            }

            return new DeleteCommand { Index = deleteIndex };
        }

        private static ICommand ParseStatus(string argument)
        {
            string[] statusArgs = (argument ?? string.Empty).Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            if (statusArgs.Length < 2 || !int.TryParse(statusArgs[0], out int index))
            {
                return new InvalidCommand { Message = "Использование: status <индекс> <NotStarted|InProgress|Completed|Postponed|Failed>" };
            }

            if (!Enum.TryParse<TodoStatus>(statusArgs[1].Trim(), true, out TodoStatus status) ||
                !Enum.IsDefined(typeof(TodoStatus), status))
            {
                return new InvalidCommand { Message = "Неизвестный статус. Доступные: NotStarted, InProgress, Completed, Postponed, Failed." };
            }

            return new StatusCommand
            {
                Index = index,
                Status = status
            };
        }

        private static ICommand ParseUpdate(string argument)
        {
            string[] updateArgs = (argument ?? string.Empty).Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            if (updateArgs.Length < 2 || !int.TryParse(updateArgs[0], out int index))
            {
                return new InvalidCommand { Message = "Использование: update <индекс> \"новый текст\"" };
            }

            string newText = updateArgs[1].Replace("\"", "").Trim();
            return new UpdateCommand
            {
                Index = index,
                NewText = newText
            };
        }
    }
}
