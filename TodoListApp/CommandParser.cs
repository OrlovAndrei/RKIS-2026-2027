namespace TodoListApp
{
    internal static class CommandParser
    {
        private const char Separator = ' ';
        private const char Quote = '"';

        public static ICommand Parse(string inputString, TodoList todoList, Profile profile)
        {
            string[] parts = inputString.Trim().Split(Separator, 2);
            string name = parts[0];
            string arguments = parts.Length == 2 ? parts[1].Trim() : "";

            if (arguments != "" && (name == "exit" || name == "profile" || name == "help"))
                return new ErrorCommand("Команда не принимает аргументы.");

            switch (name)
            {
                case "help":
                    return new HelpCommand();
                case "profile":
                    return new ProfileCommand(profile);
                case "exit":
                    return new ExitCommand();
                case "add":
                    if (GetFlags(arguments) == "m")
                        return new AddCommand(todoList) { IsMultiline = true };

                    string text = GetText(arguments);
                    if (string.IsNullOrWhiteSpace(text))
                        return new ErrorCommand("Формат: add \"текст задачи\" или add -m");

                    return new AddCommand(todoList) { Text = text };
                case "view":
                    return ParseView(arguments, todoList);
                case "read":
                case "done":
                case "delete":
                case "status":
                case "update":
                    return ParseTask(name, arguments, todoList);
                default:
                    return new ErrorCommand("Неизвестная команда. Введите help.");
            }
        }

        private static ICommand ParseView(string arguments, TodoList todoList)
        {
            string flags = GetFlags(arguments);
            foreach (char flag in flags)
            {
                if (!"isda".Contains(flag))
                    return new ErrorCommand("Неизвестный флаг view.");
            }

            bool all = flags.Contains('a');
            return new ViewCommand(todoList)
            {
                ShowIndex = all || flags.Contains('i'),
                ShowStatus = all || flags.Contains('s'),
                ShowDate = all || flags.Contains('d')
            };
        }

        private static ICommand ParseTask(string name, string arguments, TodoList todoList)
        {
            string[] parts = arguments.Split(Separator, 2);
            if (!int.TryParse(parts[0], out int index))
                return new ErrorCommand("Неверный индекс.");

            if (name == "status")
            {
                string value = parts.Length == 2 ? parts[1].Trim() : "";
                if (!Enum.TryParse(value, true, out TodoStatus status) ||
                    status.ToString().ToLowerInvariant() != value.ToLowerInvariant() ||
                    !Enum.IsDefined(typeof(TodoStatus), status))
                {
                    return new ErrorCommand("Неверный статус. Введите help.");
                }

                return new StatusCommand(todoList) { Index = index, Status = status };
            }

            if (name == "update")
            {
                string text = parts.Length == 2 ? GetText(parts[1].Trim()) : "";
                if (string.IsNullOrWhiteSpace(text))
                    return new ErrorCommand("Формат: update <idx> \"текст\"");

                return new UpdateCommand(todoList) { Index = index, Text = text };
            }

            if (parts.Length != 1)
                return new ErrorCommand("Укажите только индекс задачи.");

            switch (name)
            {
                case "read":
                    return new ReadCommand(todoList) { Index = index };
                case "done":
                    return new DoneCommand(todoList) { Index = index };
                case "delete":
                    return new DeleteCommand(todoList) { Index = index };
                default:
                    return new ErrorCommand("Неизвестная команда.");
            }
        }

        private static string GetText(string argument)
        {
            if (argument.Length < 2 || argument[0] != Quote || argument[^1] != Quote)
                return "";

            return argument[1..^1];
        }

        private static string GetFlags(string arguments)
        {
            string flags = "";
            foreach (string part in arguments.Split(Separator, StringSplitOptions.RemoveEmptyEntries))
            {
                switch (part)
                {
                    case "--multi-line":
                    case "--multiline": flags += "m"; break;
                    case "--index": flags += "i"; break;
                    case "--status": flags += "s"; break;
                    case "--update-date": flags += "d"; break;
                    case "--all": flags += "a"; break;
                    default:
                        if (!part.StartsWith("-") || part.Length == 1 || part.StartsWith("--"))
                            return "?";
                        flags += part[1..];
                        break;
                }
            }
            return flags;
        }
    }
}
