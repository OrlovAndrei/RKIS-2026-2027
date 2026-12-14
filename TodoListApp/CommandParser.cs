
using System;

namespace TodoListApp
{
    public class CommandParser
    {
        public ICommand Parse(string input)
        {
            string trimmed = (input ?? "").Trim();

            if (string.IsNullOrEmpty(trimmed))
            {
                return null!;
            }

            int spaceIndex = trimmed.IndexOf(' ');

            string commandName = spaceIndex == -1
                ? trimmed
                : trimmed.Substring(0, spaceIndex);

            string args = spaceIndex == -1
                ? ""
                : trimmed.Substring(spaceIndex + 1).Trim();

            switch (commandName.ToLowerInvariant())
            {
                case "help":
                    return new HelpCommand();

                case "profile":
                    return new ProfileCommand(args);

                case "add":
                    return new AddCommand(args);

                case "view":
                    bool isTable =
                        args.Equals("-t", StringComparison.OrdinalIgnoreCase)
                        || args.Equals("--table", StringComparison.OrdinalIgnoreCase)
                        || args.Equals("table", StringComparison.OrdinalIgnoreCase);

                    return new ViewCommand(isTable);

                case "status":
                    return new StatusCommand(args);

                case "delete":
                    return new DeleteCommand(args);

                case "undo":
                    return new UndoCommand();

                case "redo":
                    return new RedoCommand();

                case "exit":
                    return new ExitCommand();

                default:
                    Console.WriteLine(
                        "Неизвестная команда. Введите 'help' для списка команд."
                    );

                    return null!;
            }
        }
    }
}
