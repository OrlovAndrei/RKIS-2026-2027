using System;

namespace TodoListApp
{
    public static class CommandParser
    {
        public static ICommand Parse(string inputString, TodoList todoList, Profile profile, string todoFilePath = null)
        {
            if (string.IsNullOrWhiteSpace(inputString))
                return new InvalidCommand();

            string[] parts = inputString.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            string command = parts[0].ToLower();
            string argument = parts.Length > 1 ? parts[1] : string.Empty;

            switch (command)
            {
                case "help":
                    return new HelpCommand();

                case "profile":
                    return new ProfileCommand { Profile = profile };

                case "add":
                    return ParseAdd(argument, todoList, todoFilePath);

                case "view":
                    return ParseView(argument, todoList);

                case "read":
                    if (!int.TryParse(argument.Trim(), out int readIndex))
                    {
                        return new InvalidCommand { Message = "Укажите корректный индекс задачи: read <индекс>" };
                    }
                    return new ReadCommand { Index = readIndex, TodoList = todoList };

                case "status":
                    return ParseStatus(argument, todoList, todoFilePath);

                case "delete":
                    if (!int.TryParse(argument.Trim(), out int deleteIndex))
                    {
                        return new InvalidCommand { Message = "Укажите корректный индекс задачи." };
                    }
                    return new DeleteCommand { Index = deleteIndex, TodoList = todoList, TodoFilePath = todoFilePath };

                case "update":
                    return ParseUpdate(argument, todoList, todoFilePath);

                case "exit":
                    return new ExitCommand();

                default:
                    return new InvalidCommand { Message = "Неизвестная команда. Введите help для просмотра команд." };
            }
        }

        private static ICommand ParseAdd(string argument, TodoList todoList, string todoFilePath)
        {
            string trimmedArg = (argument ?? string.Empty).Trim();
            bool isMultiline =
                trimmedArg.Equals("--multiline", StringComparison.OrdinalIgnoreCase) ||
                trimmedArg.Equals("--multi-line", StringComparison.OrdinalIgnoreCase) ||
                trimmedArg.Equals("-m", StringComparison.OrdinalIgnoreCase);

            if (isMultiline)
            {
                return new AddCommand
                {
                    IsMultiline = true,
                    TodoList = todoList,
                    TodoFilePath = todoFilePath
                };
            }

            string taskText = trimmedArg.Replace("\"", "").Trim();
            return new AddCommand
            {
                IsMultiline = false,
                TaskText = taskText,
                TodoList = todoList,
                TodoFilePath = todoFilePath
            };
        }

        private static ICommand ParseView(string argument, TodoList todoList)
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
                ShowDate = showDate,
                TodoList = todoList
            };
        }

        private static ICommand ParseStatus(string argument, TodoList todoList, string todoFilePath)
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
                Status = status,
                TodoList = todoList,
                TodoFilePath = todoFilePath
            };
        }

        private static ICommand ParseUpdate(string argument, TodoList todoList, string todoFilePath)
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
                NewText = newText,
                TodoList = todoList,
                TodoFilePath = todoFilePath
            };
        }
    }
}

