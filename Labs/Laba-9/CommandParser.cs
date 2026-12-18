public static class CommandParser
{
    public static ICommand Parse(string inputString, TodoList todoList, Profile profile)
    {
        if (string.IsNullOrWhiteSpace(inputString)) throw new ArgumentException("Пустая команда.");
        string[] pieces = inputString.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        string command = pieces[0].ToLowerInvariant();
        string argument = pieces.Length == 2 ? pieces[1].Trim() : "";
        return command switch
        {
            "help" => new HelpCommand(),
            "profile" => new ProfileCommand { Profile = profile },
            "add" => ParseAdd(argument, todoList),
            "view" => ParseView(argument, todoList),
            "read" => new ReadCommand { TodoList = todoList, Index = SingleIndex(argument) },
            "delete" => new DeleteCommand { TodoList = todoList, Index = SingleIndex(argument) },
            "update" => ParseUpdate(argument, todoList),
            "status" => ParseStatus(argument, todoList),
            
            _ => throw new ArgumentException("Команда не найдена.")
        };
    }

    private static ICommand ParseAdd(string argument, TodoList list)
    {
        if (argument is "--multiline" or "-m")
            return new AddCommand { TodoList = list, Multiline = true };
        return new AddCommand { TodoList = list, Text = Quoted(argument) };
    }

    private static ICommand ParseView(string argument, TodoList list)
    {
        bool showIndex = false, showStatus = false, showDate = false;
        foreach (string flag in argument.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (flag == "--all") { showIndex = showStatus = showDate = true; continue; }
            if (flag == "--index") { showIndex = true; continue; }
            if (flag == "--status") { showStatus = true; continue; }
            if (flag == "--update-date") { showDate = true; continue; }
            if (flag.Length < 2 || flag[0] != '-' || flag[1] == '-')
                throw new ArgumentException("Неверный флаг view.");
            foreach (char shortFlag in flag[1..])
                switch (shortFlag)
                {
                    case 'i': showIndex = true; break;
                    case 's': showStatus = true; break;
                    case 'd': showDate = true; break;
                    case 'a': showIndex = showStatus = showDate = true; break;
                    default: throw new ArgumentException("Неверный флаг view.");
                }
        }
        return new ViewCommand { TodoList = list, ShowIndex = showIndex, ShowStatus = showStatus, ShowDate = showDate };
    }

    private static ICommand ParseUpdate(string argument, TodoList list)
    {
        var (index, remainder) = TakeIndex(argument);
        return new UpdateCommand { TodoList = list, Index = index, Text = Quoted(remainder) };
    }

    private static string Quoted(string input)
    {
        if (input.Length < 2 || input[0] != '"' || input[^1] != '"' ||
            string.IsNullOrWhiteSpace(input[1..^1]))
            throw new ArgumentException("Текст задачи укажите в кавычках.");
        return input[1..^1];
    }

    public static string ReadMultiline()
    {
        var lines = new List<string>();
        while (true)
        {
            string? line = Console.ReadLine();
            if (line is null || line == "!end") break;
            lines.Add(line);
        }
        string text = string.Join("\n", lines);
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Пустая задача.");
        return text;
    }

    private static (int Index, string Remaining) TakeIndex(string argument)
    {
        string[] parts = argument.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0 || !int.TryParse(parts[0], out int index) || index < 0)
            throw new ArgumentException("Неверный индекс задачи.");
        return (index, parts.Length == 2 ? parts[1].Trim() : "");
    }

    private static int SingleIndex(string argument)
    {
        var (index, remaining) = TakeIndex(argument);
        if (remaining.Length > 0) throw new ArgumentException("Лишние параметры.");
        return index;
    }

    private static ICommand ParseStatus(string argument, TodoList list)
    {
        var (index, statusText) = TakeIndex(argument);
        if (statusText.Contains(' ') || !Enum.TryParse<TodoStatus>(statusText, true, out var status) ||
            !Enum.IsDefined(status))
            throw new ArgumentException("Неверный статус задачи.");
        return new StatusCommand { TodoList = list, Index = index, Status = status };
    }
}
