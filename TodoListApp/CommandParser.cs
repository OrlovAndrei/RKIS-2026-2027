internal static class CommandParser
{
    public static ICommand Parse(string inputString, TodoList todoList, Profile profile)
    {
        var (command, args) = Syntax.Split(inputString);
        return command.ToLowerInvariant() switch
        {
            "add" => ParseAdd(args, todoList),
            "view" => ParseView(args, todoList),
            "read" => int.TryParse(args, out int index) ? new ReadCommand(todoList, index) : Format("read <индекс>"),
            "status" => ParseStatus(args, todoList),
            "delete" => int.TryParse(args, out int index) ? new DeleteCommand(todoList, index) : Format("delete <индекс>"),
            "update" => ParseUpdate(args, todoList),
            "profile" when args.Length == 0 => new ProfileCommand(profile),
            "help" when args.Length == 0 => new HelpCommand(),
            "exit" when args.Length == 0 => new ExitCommand(),
            _ => new MessageCommand("Неизвестная команда или параметры. Введите help.")
        };
    }

    private static ICommand ParseAdd(string args, TodoList todos)
    {
        if (Syntax.Multiline(args))
            return new AddCommand(todos, null, true);
        string? text = Syntax.Quoted(args);
        return text is null ? Format("add \"текст\" или add -m") : new AddCommand(todos, text, false);
    }

    private static ICommand ParseView(string args, TodoList todos)
        => Syntax.ViewFlags(args, out bool index, out bool status, out bool date)
            ? new ViewCommand(todos, index, status, date)
            : new MessageCommand("Неизвестный флаг команды view.");

    private static ICommand ParseUpdate(string args, TodoList todos)
    {
        var (number, argument) = Syntax.Split(args);
        string? text = Syntax.Quoted(argument);
        return int.TryParse(number, out int index) && text is not null
            ? new UpdateCommand(todos, index, text)
            : Format("update <индекс> \"новый текст\"");
    }

    private static ICommand ParseStatus(string args, TodoList todos)
    {
        var (number, name) = Syntax.Split(args);
        return int.TryParse(number, out int index) && Syntax.TryStatus(name, out TodoStatus status)
            ? new StatusCommand(todos, index, status)
            : Format("status <индекс> <NotStarted|InProgress|Completed|Postponed|Failed>");
    }

    private static ICommand Format(string usage) => new MessageCommand($"Формат: {usage}");
}
