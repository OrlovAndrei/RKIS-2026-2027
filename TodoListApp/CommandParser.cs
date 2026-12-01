using System;

namespace TodoListApp
{
    public static class CommandParser
    {
        public static ICommand Parse(string input)
        {
            string[] parts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            string commandName = parts.Length > 0 ? parts[0].ToLower() : string.Empty;
            string arguments = parts.Length > 1 ? parts[1] : string.Empty;

            switch (commandName)
            {
                case "help":
                    return new HelpCommand();
                case "exit":
                    return new ExitCommand();
                case "profile":
                    return CreateProfileCommand(arguments);
                case "add":
                    return CreateAddCommand(arguments);
                case "view":
                    return CreateViewCommand(arguments);
                case "read":
                    return CreateReadCommand(arguments);
                case "status":
                    return CreateStatusCommand(arguments);
                case "delete":
                    return CreateDeleteCommand(arguments);
                case "update":
                    return CreateUpdateCommand(arguments);
                case "undo":
                    return new UndoCommand();
                case "redo":
                    return new RedoCommand();
                default:
                    Console.WriteLine("Неизвестная команда. Введите help для списка команд.");
                    return new HelpCommand();
            }
        }

        private static ICommand CreateProfileCommand(string arguments)
        {
            return new ProfileCommand { Logout = HasFlag(arguments, "--out", 'o') };
        }

        private static ICommand CreateAddCommand(string arguments)
        {
            string trimmedArguments = arguments.Trim();

            if (trimmedArguments == "--multiline" || trimmedArguments == "-m")
            {
                return new AddCommand { Multiline = true };
            }

            string[] parts = arguments.Split('"', StringSplitOptions.RemoveEmptyEntries);
            string text = parts.Length > 0 ? parts[0].Trim() : string.Empty;

            return new AddCommand { Text = text };
        }

        private static ICommand CreateViewCommand(string arguments)
        {
            bool showAll = HasFlag(arguments, "--all", 'a');

            return new ViewCommand
            {
                ShowIndex = showAll || HasFlag(arguments, "--index", 'i'),
                ShowStatus = showAll || HasFlag(arguments, "--status", 's'),
                ShowDate = showAll || HasFlag(arguments, "--update-date", 'd')
            };
        }

        private static ICommand CreateReadCommand(string arguments)
        {
            return new ReadCommand { Index = ParseIndex(arguments) };
        }

        private static ICommand CreateStatusCommand(string arguments)
        {
            string[] parts = arguments.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2)
            {
                return new StatusCommand
                {
                    ErrorMessage = "Формат команды: status <индекс> <статус>. " +
                                   "Допустимые статусы: notstarted, inprogress, completed, postponed, failed."
                };
            }

            string normalizedStatus = parts[1]
                .Trim()
                .Replace("_", string.Empty)
                .Replace("-", string.Empty)
                .Replace(" ", string.Empty);

            if (!Enum.TryParse(normalizedStatus, true, out TodoStatus status))
            {
                return new StatusCommand
                {
                    ErrorMessage = "Неизвестный статус. " +
                                   "Допустимые статусы: notstarted, inprogress, completed, postponed, failed."
                };
            }

            return new StatusCommand
            {
                Index = ParseIndex(parts[0]),
                Status = status
            };
        }

        private static ICommand CreateDeleteCommand(string arguments)
        {
            return new DeleteCommand { Index = ParseIndex(arguments) };
        }

        private static ICommand CreateUpdateCommand(string arguments)
        {
            string[] parts = arguments.Split('"', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2)
            {
                Console.WriteLine("Формат команды: update <индекс> \"новый текст\"");
                return new HelpCommand();
            }

            return new UpdateCommand
            {
                Index = ParseIndex(parts[0]),
                Text = parts[1].Trim()
            };
        }

        private static int ParseIndex(string rawIndex)
        {
            return int.TryParse(rawIndex.Trim(), out int index) ? index : -1;
        }

        private static bool HasFlag(string arguments, string longName, char shortName)
        {
            string[] tokens = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (string token in tokens)
            {
                if (token == longName)
                {
                    return true;
                }

                if (token.StartsWith("-") && !token.StartsWith("--") && token.Contains(shortName))
                {
                    return true;
                }
            }

            return false;
        }
    }
}