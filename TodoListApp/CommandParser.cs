public static class CommandParser
{
    public static ICommand Parse(string inputString, TodoList todoList, Profile profile)
    {
        string[] parts = inputString.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return Error("Введите команду. Для справки введите help.");
        string name = parts[0].ToLowerInvariant();
        string args = parts.Length == 2 ? parts[1].Trim() : "";

        switch (name)
        {
            case "exit":
                if (args != "") return Error("Формат: exit");
                return new ExitCommand();
            case "help":
                if (args != "") return Error("Формат: help");
                return new HelpCommand();
            case "profile":
                if (args != "") return Error("Формат: profile");
                return new ProfileCommand { User = profile };
            case "add":
                bool multi = args == "-m" || args == "--multiline" || args == "--multi-line";
                if (!multi && args.StartsWith('-')) return Error("Неизвестный флаг add");
                string taskText = multi ? "" : TextOf(args);
                if (!multi && taskText == "") return Error("Формат: add \"текст\"");
                return new AddCommand { List = todoList, Multiline = multi, Text = taskText };
            case "view":
                return ParseView(args, todoList);
            case "read":
            case "delete":
            case "status":
            case "update":
                return ParseTask(name, args, todoList);
            default:
                return Error("Неизвестная команда. Введите help.");
        }
    }

    private static ICommand ParseTask(string name, string args, TodoList list)
    {
        string[] parts = args.Split(' ', 2);
        if (!int.TryParse(parts[0], out int number) || number < 1 || number > list.Count)
            return Error("Нет задачи с таким номером");

        int index = number - 1;
        string value = parts.Length == 2 ? parts[1].Trim() : "";
        if (name == "update")
        {
            string text = TextOf(value);
            if (text == "") return Error("Формат: update N \"текст\"");
            return new UpdateCommand { List = list, Index = index, Text = text };
        }
        if (name == "status")
        {
            if (!Enum.TryParse<TodoStatus>(value, true, out var status) ||
                !string.Equals(status.ToString(), value, StringComparison.OrdinalIgnoreCase) ||
                !Enum.IsDefined(status))
                return Error("Укажите статус: notstarted, inprogress, completed, postponed или failed");
            return new StatusCommand { List = list, Index = index, Status = status };
        }
        if (value != "") return Error($"Формат: {name} N");
        if (name == "read") return new ReadCommand { List = list, Index = index };
        return new DeleteCommand { List = list, Index = index };
    }

    private static string TextOf(string value)
    {
        if (value.Length < 3 || value[0] != '"' || value[^1] != '"') return "";
        string text = value[1..^1].Trim();
        return text.Contains('"') ? "" : text;
    }

    private static ICommand Error(string message)
    {
        return new MessageCommand { Message = message };
    }

    private static ICommand ParseView(string options, TodoList list)
    {
        string flags = "";
        foreach (string part in options.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            switch (part)
            {
                case "--index": flags += "i"; break;
                case "--status": flags += "s"; break;
                case "--update-date": flags += "d"; break;
                case "--all": flags += "a"; break;
                default:
                    if (!part.StartsWith('-') || part.Length == 1 || part[1..].Any(c => !"isda".Contains(c)))
                    {
                        return Error("Неизвестный флаг view");
                    }
                    flags += part[1..];
                    break;
            }
        }
        bool all = flags.Contains('a');
        return new ViewCommand
        {
            List = list,
            ShowIndex = all || flags.Contains('i'),
            ShowStatus = all || flags.Contains('s'),
            ShowDate = all || flags.Contains('d')
        };
    }
}
