internal static class CommandParser
{
    public static ICommand Parse(string inputString)
    {
        var (command, args) = Syntax.Split(inputString);
        return command.ToLowerInvariant() switch
        {
            "add" => ParseAdd(args),
            "view" => ParseView(args),
            "read" => int.TryParse(args, out int index) ? new ReadCommand(index) : Format("read <индекс>"),
            "status" => ParseStatus(args),
            "delete" => int.TryParse(args, out int index) ? new DeleteCommand(index) : Format("delete <индекс>"),
            "update" => ParseUpdate(args),
            "profile" => ParseProfile(args),
            "help" when args.Length == 0 => new HelpCommand(),
            "undo" when args.Length == 0 => new HistoryCommand(false),
            "redo" when args.Length == 0 => new HistoryCommand(true),
            "exit" when args.Length == 0 => new ExitCommand(),
            _ => new MessageCommand("Неизвестная команда или параметры. Введите help.")
        };
    }

    private static ICommand ParseAdd(string args)
    {
        if (Syntax.Multiline(args))
            return new AddCommand(null, true);
        string? text = Syntax.Quoted(args);
        return text is null ? Format("add \"текст\" или add -m") : new AddCommand(text, false);
    }

    private static ICommand ParseView(string args)
        => Syntax.ViewFlags(args, out bool index, out bool status, out bool date)
            ? new ViewCommand(index, status, date)
            : new MessageCommand("Неизвестный флаг команды view.");

    private static ICommand ParseUpdate(string args)
    {
        var (number, argument) = Syntax.Split(args);
        string? text = Syntax.Quoted(argument);
        return int.TryParse(number, out int index) && text is not null
            ? new UpdateCommand(index, text)
            : Format("update <индекс> \"новый текст\"");
    }

    private static ICommand ParseProfile(string args) => args switch
    {
        "" => new ProfileCommand(false),
        "-o" or "--out" => new ProfileCommand(true),
        _ => Format("profile [-o|--out]")
    };

    private static ICommand ParseStatus(string args)
    {
        var (number, name) = Syntax.Split(args);
        return int.TryParse(number, out int index) && Syntax.TryStatus(name, out TodoStatus status)
            ? new StatusCommand(index, status)
            : Format("status <индекс> <NotStarted|InProgress|Completed|Postponed|Failed>");
    }

    private static ICommand Format(string usage) => new MessageCommand($"Формат: {usage}");
}
