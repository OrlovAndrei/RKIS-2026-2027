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
            _commandHandlers["help"] = args => new HelpCommand();
            _commandHandlers["profile"] = ParseProfile;
            _commandHandlers["add"] = ParseAdd;
            _commandHandlers["view"] = ParseView;
            _commandHandlers["status"] = ParseStatus;
            _commandHandlers["delete"] = ParseDelete;
            _commandHandlers["update"] = ParseUpdate;
            _commandHandlers["read"] = ParseRead;
            _commandHandlers["undo"] = args => new UndoCommand();
            _commandHandlers["redo"] = args => new RedoCommand();
            _commandHandlers["exit"] = args => new ExitCommand();
        }

        public static ICommand Parse(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;

            string[] parts = input.Split(new char[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
            string command = parts[0].ToLower();
            string arguments = parts.Length > 1 ? parts[1] : "";

            if (_commandHandlers.TryGetValue(command, out var handler))
                return handler(arguments);

            Console.WriteLine("Неизвестная команда. Введите 'help'.");
            return new HelpCommand();
        }

        private static ICommand ParseProfile(string arguments)
        {
            ProfileCommand cmd = new ProfileCommand { Profile = AppInfo.CurrentProfile };
            if (arguments.Contains("-o") || arguments.Contains("--out"))
                cmd.IsLogout = true;
            return cmd;
        }

        private static ICommand ParseAdd(string arguments)
        {
            AddCommand cmd = new AddCommand { TodoList = AppInfo.Todos };
            if (arguments.Contains("-m") || arguments.Contains("--multiline"))
                cmd.IsMultiline = true;
            else
                cmd.TaskText = arguments.Trim('"');
            return cmd;
        }

        private static ICommand ParseView(string arguments)
        {
            ViewCommand cmd = new ViewCommand { TodoList = AppInfo.Todos };
            cmd.ShowIndex = arguments.Contains("-i") || arguments.Contains("--index");
            cmd.ShowStatus = arguments.Contains("-s") || arguments.Contains("--status");
            cmd.ShowDate = arguments.Contains("-d") || arguments.Contains("--update-date");
            bool showAll = arguments.Contains("-a") || arguments.Contains("--all");
            if (showAll)
            {
                cmd.ShowIndex = true;
                cmd.ShowStatus = true;
                cmd.ShowDate = true;
            }
            return cmd;
        }

        private static ICommand ParseStatus(string arguments)
        {
            string[] statusParts = arguments.Split(new char[] { ' ' }, 2);
            if (statusParts.Length == 2 &&
                int.TryParse(statusParts[0], out int idx) &&
                Enum.TryParse(statusParts[1], true, out TodoStatus st))
            {
                return new StatusCommand { Index = idx, NewStatus = st, TodoList = AppInfo.Todos };
            }
            return new HelpCommand();
        }

        private static ICommand ParseDelete(string arguments)
        {
            if (int.TryParse(arguments, out int idx))
                return new DeleteCommand { Index = idx, TodoList = AppInfo.Todos };
            return new HelpCommand();
        }

        private static ICommand ParseUpdate(string arguments)
        {
            string[] updateParts = arguments.Split(new char[] { ' ' }, 2);
            if (updateParts.Length > 1 && int.TryParse(updateParts[0], out int idx))
                return new UpdateCommand { Index = idx, NewText = updateParts[1].Trim('"'), TodoList = AppInfo.Todos };
            return new HelpCommand();
        }

        private static ICommand ParseRead(string arguments)
        {
            if (int.TryParse(arguments, out int idx))
                return new ReadCommand { Index = idx, TodoList = AppInfo.Todos };
            return new HelpCommand();
        }
    }
}