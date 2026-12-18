using System;
using System.Collections.Generic;
using TodoListApp.Commands;

namespace TodoListApp
{
    public static class CommandParser
    {
        private static Dictionary<string, Func<string, ICommand>> _commandHandlers = new();

        static CommandParser()
        {
            _commandHandlers["add"] = ParseAdd;
            _commandHandlers["view"] = ParseView;
            _commandHandlers["delete"] = ParseDelete;
            _commandHandlers["update"] = ParseUpdate;
            _commandHandlers["read"] = ParseRead;
            _commandHandlers["status"] = ParseStatus;
            _commandHandlers["profile"] = ParseProfile;
            _commandHandlers["undo"] = ParseUndo;
            _commandHandlers["redo"] = ParseRedo;
            _commandHandlers["help"] = ParseHelp;
            _commandHandlers["exit"] = ParseExit;
        }

        public static ICommand Parse(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return new HelpCommand();
            }

            var parts = input.Trim().Split(' ', 2);
            var command = parts[0].ToLower();
            var args = parts.Length > 1 ? parts[1] : "";

            if (_commandHandlers.TryGetValue(command, out var handler))
            {
                return handler(args);
            }

            Console.WriteLine("Неизвестная команда.");
            return new HelpCommand();
        }

        private static ICommand ParseHelp(string args)
        {
            return new HelpCommand();
        }

        private static ICommand ParseExit(string args)
        {
            return new ExitCommand();
        }

        private static ICommand ParseUndo(string args)
        {
            return new UndoCommand();
        }

        private static ICommand ParseRedo(string args)
        {
            return new RedoCommand();
        }

        private static ICommand ParseProfile(string args)
        {
            string[] tokens = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            bool logout = false;
            for (int i = 0; i < tokens.Length; i++)
            {
                if (tokens[i] == "--out" || tokens[i] == "-o")
                {
                    logout = true;
                }
            }
            return new ProfileCommand { IsLogout = logout };
        }

        private static ICommand ParseAdd(string args)
        {
            string[] tokens = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            bool multiline = false;
            for (int i = 0; i < tokens.Length; i++)
            {
                if (tokens[i] == "--multiline" || tokens[i] == "--multi-line" || tokens[i] == "-m")
                {
                    multiline = true;
                }
            }
            return new AddCommand
            {
                IsMultiline = multiline,
                TaskText = ExtractQuotedText(args)
            };
        }

        private static ICommand ParseView(string args)
        {
            bool showIndex = false;
            bool showStatus = false;
            bool showDate = false;
            string[] tokens = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < tokens.Length; i++)
            {
                string t = tokens[i];
                if (t == "--index") showIndex = true;
                else if (t == "--status") showStatus = true;
                else if (t == "--update-date") showDate = true;
                else if (t == "--all")
                {
                    showIndex = true;
                    showStatus = true;
                    showDate = true;
                }
                else if (t.StartsWith("-") && !t.StartsWith("--"))
                {
                    for (int j = 1; j < t.Length; j++)
                    {
                        if (t[j] == 'i') showIndex = true;
                        else if (t[j] == 's') showStatus = true;
                        else if (t[j] == 'd') showDate = true;
                        else if (t[j] == 'a')
                        {
                            showIndex = true;
                            showStatus = true;
                            showDate = true;
                        }
                    }
                }
            }
            return new ViewCommand
            {
                ShowIndex = showIndex,
                ShowStatus = showStatus,
                ShowDate = showDate
            };
        }

        private static ICommand ParseStatus(string args)
        {
            string[] tokens = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int idx = -1;
            if (tokens.Length >= 1) int.TryParse(tokens[0], out idx);
            TodoStatus status = TodoStatus.NotStarted;
            bool valid = tokens.Length >= 2 && Enum.TryParse<TodoStatus>(tokens[1], true, out status);
            return new StatusCommand
            {
                Index = idx,
                NewStatus = status,
                IsValid = valid
            };
        }

        private static ICommand ParseDelete(string args)
        {
            string[] tokens = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int idx = -1;
            if (tokens.Length >= 1) int.TryParse(tokens[0], out idx);
            return new DeleteCommand { Index = idx };
        }

        private static ICommand ParseUpdate(string args)
        {
            string[] tokens = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int idx = -1;
            if (tokens.Length >= 1) int.TryParse(tokens[0], out idx);
            return new UpdateCommand
            {
                Index = idx,
                NewText = ExtractQuotedText(args)
            };
        }

        private static ICommand ParseRead(string args)
        {
            string[] tokens = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int idx = -1;
            if (tokens.Length >= 1) int.TryParse(tokens[0], out idx);
            return new ReadCommand { Index = idx };
        }

        private static string ExtractQuotedText(string args)
        {
            string[] parts = args.Split('"');
            if (parts.Length >= 2)
            {
                return parts[1];
            }
            return args.Trim();
        }
    }
}
