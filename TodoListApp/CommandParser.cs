using System;

namespace TodoListApp
{
    public static class CommandParser
    {
        public static ICommand Parse(
            string inputString,
            TodoList todoList,
            Profile profile)
        {
            if (string.IsNullOrWhiteSpace(inputString))
            {
                return new HelpCommand();
            }

            string[] parts = inputString.Trim().Split(
                new[] { ' ' },
                2,
                StringSplitOptions.RemoveEmptyEntries
            );

            string command = parts[0].ToLower();
            string argument = parts.Length > 1
                ? parts[1]
                : string.Empty;

            switch (command)
            {
                case "help":
                    return new HelpCommand();

                case "profile":
                    return new ProfileCommand(profile);

                case "add":
                    bool isMultiline =
                        argument.Contains("--multiline") ||
                        argument.Contains("-m");

                    return new AddCommand(
                        todoList,
                        isMultiline
                    );

                case "view":
                    bool showIndex =
                        argument.Contains("--index") ||
                        argument.Contains("-i") ||
                        argument.Contains("--all") ||
                        argument.Contains("-a");

                    bool showStatus =
                        argument.Contains("--status") ||
                        argument.Contains("-s") ||
                        argument.Contains("--all") ||
                        argument.Contains("-a");

                    bool showDate =
                        argument.Contains("--update-date") ||
                        argument.Contains("-d") ||
                        argument.Contains("--all") ||
                        argument.Contains("-a");

                    return new ViewCommand(
                        todoList,
                        showIndex,
                        showStatus,
                        showDate
                    );

                case "read":
                    if (int.TryParse(
                        argument.Trim(),
                        out int readIndex))
                    {
                        return new ReadCommand(
                            todoList,
                            readIndex
                        );
                    }

                    return new MessageCommand(
                        "Ошибка: Укажите корректный номер задачи."
                    );

                case "done":
                    if (int.TryParse(
                        argument.Trim(),
                        out int doneIndex))
                    {
                        return new DoneCommand(
                            todoList,
                            doneIndex
                        );
                    }

                    return new MessageCommand(
                        "Ошибка: Укажите корректный номер задачи."
                    );

                case "update":
                    string[] updateParts = argument.Split(
                        new[] { ' ' },
                        2,
                        StringSplitOptions.RemoveEmptyEntries
                    );

                    if (updateParts.Length >= 2 &&
                        int.TryParse(
                            updateParts[0],
                            out int updateIndex))
                    {
                        string newText = updateParts[1].Trim('"');

                        return new UpdateCommand(
                            todoList,
                            updateIndex,
                            newText
                        );
                    }

                    return new MessageCommand(
                        "Ошибка формата. Пример: update 1 \"Новый текст\""
                    );

                case "delete":
                    if (int.TryParse(
                        argument.Trim(),
                        out int deleteIndex))
                    {
                        return new DeleteCommand(
                            todoList,
                            deleteIndex
                        );
                    }

                    return new MessageCommand(
                        "Ошибка: Укажите корректный номер задачи."
                    );

                case "exit":
                    return new ExitCommand();

                default:
                    return new MessageCommand(
                        "Неизвестная команда. Введите 'help'."
                    );
            }
        }

        private class MessageCommand : ICommand
        {
            private string Message { get; set; }

            public MessageCommand(string message)
            {
                Message = message;
            }

            public void Execute()
            {
                Console.WriteLine(Message);
            }
        }
    }
}