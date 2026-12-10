using System;

namespace TodoList
{
    internal static class CommandParser
    {
        public static ICommand Parse(string? inputString, TodoList todoList, Profile profile)
        {
            if (string.IsNullOrWhiteSpace(inputString))
            {
                return new UnknownCommand();
            }

            string trimmed = inputString.Trim();
            string[] parts = trimmed.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            string commandName = parts[0].ToLower();
            string args = parts.Length > 1 ? parts[1].Trim() : string.Empty;

            return commandName switch
            {
                "help" => new HelpCommand(),
                "profile" => new ProfileCommand { Profile = profile },
                "add" => ParseAddCommand(args, todoList),
                "view" => ParseViewCommand(args, todoList),
                "read" => new ReadCommand { TodoList = todoList, Index = ParseIndex(args) },
                "done" => new DoneCommand { TodoList = todoList, Index = ParseIndex(args) },
                "delete" => new DeleteCommand { TodoList = todoList, Index = ParseIndex(args) },
                "update" => ParseUpdateCommand(args, todoList),
                "exit" => new ExitCommand(),
                _ => new UnknownCommand()
            };
        }

        private static ICommand ParseAddCommand(string args, TodoList todoList)
        {
            bool isMultiline = HasFlag(args, "--multiline", 'm');
            string text = isMultiline ? string.Empty : (ExtractQuotedText(args) ?? string.Empty);

            return new AddCommand
            {
                TodoList = todoList,
                IsMultiline = isMultiline,
                Text = text
            };
        }

        private static ICommand ParseViewCommand(string args, TodoList todoList)
        {
            bool all = HasFlag(args, "--all", 'a');
            return new ViewCommand
            {
                TodoList = todoList,
                ShowIndex = all || HasFlag(args, "--index", 'i'),
                ShowStatus = all || HasFlag(args, "--status", 's'),
                ShowDate = all || HasFlag(args, "--update-date", 'd')
            };
        }

        private static ICommand ParseUpdateCommand(string args, TodoList todoList)
        {
            string[] parts = args.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
            {
                return new UpdateCommand { TodoList = todoList, Index = -1, Text = string.Empty };
            }

            int index = ParseIndex(parts[0]);
            string newText = ExtractQuotedText(parts[1]) ?? string.Empty;

            return new UpdateCommand
            {
                TodoList = todoList,
                Index = index,
                Text = newText
            };
        }

        private static int ParseIndex(string rawIndex)
        {
            return int.TryParse(rawIndex.Trim(), out int index) ? index : -1;
        }

        private static bool HasFlag(string args, string longFlag, char shortFlag)
        {
            string[] tokens = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (string rawToken in tokens)
            {
                string token = rawToken.ToLower();
                if (token == longFlag)
                {
                    return true;
                }

                if (token.StartsWith("-") && !token.StartsWith("--") && token.IndexOf(shortFlag) > 0)
                {
                    return true;
                }
            }

            return false;
        }

        private static string? ExtractQuotedText(string text)
        {
            string[] quoteParts = text.Split('"');
            if (quoteParts.Length >= 3 && !string.IsNullOrWhiteSpace(quoteParts[1]))
            {
                return quoteParts[1];
            }

            string trimmed = text.Trim().Trim('"');
            return string.IsNullOrWhiteSpace(trimmed) ? null : trimmed;
        }
    }
}