static class CommandParser
{
    private static readonly Dictionary<string, Func<string, ICommand>> handlers =
        new(StringComparer.OrdinalIgnoreCase);

    static CommandParser()
    {
        handlers["help"] = _ => new HelpCommand();
        handlers["profile"] = ParseProfile;
        handlers["add"] = args => new AddCommand(Text(args));
        handlers["view"] = args => new ViewCommand(ViewOptions.Parse(args));
        handlers["read"] = args => new ReadCommand(Index(args));
        handlers["status"] = ParseStatus;
        handlers["delete"] = args => new DeleteCommand(Index(args));
        handlers["update"] = ParseUpdate;
        handlers["undo"] = _ => new UndoCommand();
        handlers["redo"] = _ => new RedoCommand();
        handlers["exit"] = _ => new ExitCommand();
    }

    public static ICommand Parse(string inputString)
    {
        string[] parts = inputString.Trim().Split(' ', 2, StringSplitOptions.TrimEntries);
        string arguments = parts.Length == 2 ? parts[1] : "";
        if (handlers.TryGetValue(parts[0], out var handler)) return handler(arguments);
        Console.WriteLine("Неизвестная команда.");
        return new HelpCommand();
    }

    private static ICommand ParseProfile(string arguments)
    {
        if (arguments is not ("" or "-o" or "--out")) throw new ArgumentException("Используйте profile или profile -o.");
        return new ProfileCommand(arguments.Length > 0);
    }

    private static ICommand ParseStatus(string arguments)
    {
        string[] fields = arguments.Split(' ', 2, StringSplitOptions.TrimEntries);
        if (fields.Length != 2 || !Enum.TryParse(fields[1], true, out TodoStatus status) ||
            !Enum.IsDefined(status) || !fields[1].Equals(status.ToString(), StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Укажите индекс и название статуса из help.");
        return new StatusCommand(Index(fields[0]), status);
    }

    private static ICommand ParseUpdate(string arguments)
    {
        string[] fields = arguments.Split(' ', 2, StringSplitOptions.TrimEntries);
        if (fields.Length != 2) throw new ArgumentException("Укажите индекс и текст.");
        return new UpdateCommand(Index(fields[0]), Text(fields[1]));
    }

    private static int Index(string value)
    {
        if (!int.TryParse(value, out int index) || index < 0)
            throw new ArgumentException("Укажите индекс задачи от нуля.");
        return index;
    }

    private static string Text(string value)
    {
        string text = ConsoleInput.TaskText(value);
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Введите текст задачи.");
        return text;
    }
}
