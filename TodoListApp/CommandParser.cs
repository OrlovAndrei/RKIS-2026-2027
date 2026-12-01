using System;
using System.Collections.Generic;

namespace TodoListApp
{
    public static class CommandParser
    {
        /// <summary>Обработчики команд: ключ — имя команды, значение — делегат разбора аргументов.</summary>
        private static readonly Dictionary<string, Func<string, ICommand>> CommandHandlers =
            new Dictionary<string, Func<string, ICommand>>(StringComparer.OrdinalIgnoreCase);

        static CommandParser()
        {
            RegisterHandlers();
        }

        private static void RegisterHandlers()
        {
            CommandHandlers["help"] = _ => new HelpCommand();
            CommandHandlers["exit"] = _ => new ExitCommand();
            CommandHandlers["profile"] = ParseProfile;
            CommandHandlers["add"] = ParseAdd;
            CommandHandlers["view"] = ParseView;
            CommandHandlers["read"] = ParseRead;
            CommandHandlers["status"] = ParseStatus;
            CommandHandlers["delete"] = ParseDelete;
            CommandHandlers["update"] = ParseUpdate;
            CommandHandlers["undo"] = _ => new UndoCommand();
            CommandHandlers["redo"] = _ => new RedoCommand();
        }

        public static ICommand Parse(string input)
        {
            string[] parts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            string commandName = parts.Length > 0 ? parts[0].ToLowerInvariant() : string.Empty;
            string arguments = parts.Length > 1 ? parts[1] : string.Empty;

            if (CommandHandlers.TryGetValue(commandName, out Func<string, ICommand> handler))
            {
                return handler(arguments);
            }

            Console.WriteLine("Неизвестная команда. Введите help для списка команд.");
            return new HelpCommand();
        }

        private static ICommand ParseProfile(string arguments)
        {
            return new ProfileCommand { Logout = HasFlag(arguments, "--out", 'o') };
        }

        private static ICommand ParseAdd(string arguments)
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

        private static ICommand ParseView(string arguments)
        {
            bool showAll = HasFlag(arguments, "--all", 'a');

            return new ViewCommand
            {
                ShowIndex = showAll || HasFlag(arguments, "--index", 'i'),
                ShowStatus = showAll || HasFlag(arguments, "--status", 's'),
                ShowDate = showAll || HasFlag(arguments, "--update-date", 'd')
            };
        }

        private static ICommand ParseRead(string arguments)
        {
            return new ReadCommand { Index = ParseIndex(arguments) };
        }

        private static ICommand ParseStatus(string arguments)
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

        private static ICommand ParseDelete(string arguments)
        {
            return new DeleteCommand { Index = ParseIndex(arguments) };
        }

        private static ICommand ParseUpdate(string arguments)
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