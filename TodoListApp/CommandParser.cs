
using System;

namespace TodoListApp
{
    public class CommandParser
    {
        private readonly TodoList _todoList;
        private readonly Profile _profile;

        public CommandParser(TodoList todoList, Profile profile)
        {
            _todoList = todoList;
            _profile = profile;
        }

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
                    return new ProfileCommand(_profile);

                case "add":
                    return new AddCommand(_todoList, args);

                case "view":
                    bool isTable =
                        args.Equals("-t", StringComparison.OrdinalIgnoreCase)
                        || args.Equals("--table", StringComparison.OrdinalIgnoreCase)
                        || args.Equals("table", StringComparison.OrdinalIgnoreCase);

                    return new ViewCommand(_todoList, isTable);

                case "status":
                    return new StatusCommand(_todoList, args);

                case "delete":
                    return new DeleteCommand(_todoList, args);

                case "exit":
                    return new ExitCommand();

                default:
                    Console.WriteLine(
                        "Неизвестная команда. Введите 'help' для списка команд.");

                    return null!;
            }
        }
    }
}
