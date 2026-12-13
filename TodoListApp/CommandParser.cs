internal static class CommandParser
{
    private static readonly Dictionary<string, Func<string, ICommand>> CommandHandlers =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["add"] = ParseAdd,
            ["view"] = ParseView,
            ["read"] = ParseRead,
            ["update"] = ParseUpdate,
            ["delete"] = ParseDelete,
            ["status"] = ParseStatus,
            ["profile"] = ParseProfile,
            ["help"] = args => NoArguments(args, "help", () => new HelpCommand()),
            ["exit"] = args => NoArguments(args, "exit", () => new ExitCommand()),
            ["undo"] = args => NoArguments(args, "undo", () => new HistoryCommand(false)),
            ["redo"] = args => NoArguments(args, "redo", () => new HistoryCommand(true))
        };

    public static ICommand Parse(string inputString)
    {
        var (command, args) = Syntax.Split(inputString);
        return CommandHandlers.TryGetValue(command, out Func<string, ICommand>? handler)
            ? handler(args)
            : new MessageCommand("Неизвестная команда. Введите help.");
    }

    private static ICommand NoArguments(string args, string name, Func<ICommand> create)
        => args.Length == 0 ? create() : Format(name);

    private static ICommand ParseRead(string args)
        => int.TryParse(args, out int index) ? new ReadCommand(index) : Format("read <индекс>");

    private static ICommand ParseDelete(string args)
        => int.TryParse(args, out int index) ? new DeleteCommand(index) : Format("delete <индекс>");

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
