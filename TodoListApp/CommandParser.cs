static class CommandParser
{
    public static ICommand Parse(string inputString)
    {
        string[] parts = inputString.Trim().Split(' ', 2, StringSplitOptions.TrimEntries);
        string arguments = parts.Length == 2 ? parts[1] : "";
        return parts[0].ToLowerInvariant() switch
        {
            "help" => new HelpCommand(),
            "profile" => ParseProfile(arguments),
            "add" => new AddCommand(Text(arguments)),
            "view" => new ViewCommand(ViewOptions.Parse(arguments)),
            "read" => new ReadCommand(Index(arguments)),
            "status" => ParseStatus(arguments),
            "delete" => new DeleteCommand(Index(arguments)),
            "update" => ParseUpdate(arguments),
            "undo" => new UndoCommand(),
            "redo" => new RedoCommand(),
            "exit" => new ExitCommand(),
            _ => throw new ArgumentException("Неизвестная команда. Введите help.")
        };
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
