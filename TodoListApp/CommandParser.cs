
using System;
using System.Collections.Generic;

namespace TodoListApp
{
    public class CommandParser
    {
        private static readonly Dictionary<string, Func<string, ICommand>> _commandHandlers
            = new Dictionary<string, Func<string, ICommand>>
        {
            { "help", args => new HelpCommand() },
            { "profile", args => new ProfileCommand(args) },
            { "add", args => new AddCommand(args) },
            { "view", ParseView },
            { "status", args => new StatusCommand(args) },
            { "delete", args => new DeleteCommand(args) },
            { "undo", args => new UndoCommand() },
            { "redo", args => new RedoCommand() },
            { "exit", args => new ExitCommand() }
        };

        public ICommand Parse(string input)
        {
            string trimmed = (input ?? "").Trim();

            if (string.IsNullOrEmpty(trimmed))
                return null!;

            int spaceIndex = trimmed.IndexOf(' ');

            string commandName = spaceIndex == -1
                ? trimmed
                : trimmed.Substring(0, spaceIndex);

            string args = spaceIndex == -1
                ? ""
                : trimmed.Substring(spaceIndex + 1).Trim();

            if (_commandHandlers.TryGetValue(
                commandName.ToLowerInvariant(),
                out Func<string, ICommand> handler))
            {
                return handler(args);
            }

            Console.WriteLine(
                "Неизвестная команда. Введите 'help' для списка команд."
            );

            return null!;
        }

        private static ICommand ParseView(string args)
        {
            bool isTable =
                args.Equals("-t", StringComparison.OrdinalIgnoreCase)
                || args.Equals("--table", StringComparison.OrdinalIgnoreCase)
                || args.Equals("table", StringComparison.OrdinalIgnoreCase);

            return new ViewCommand(isTable);
        }
    }
}
