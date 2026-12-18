namespace TodoList;
internal static class CommandParser
{
    private static readonly Dictionary<string, Func<string, ICommand>> _commandHandlers = new(StringComparer.OrdinalIgnoreCase)
    {
        ["help"] = _ => new HelpCommand(), ["exit"] = _ => new ExitCommand(),
        ["profile"] = args => new ProfileCommand { Logout = args is "--out" or "-o" },
        ["view"] = ParseView, ["read"] = args => new ReadCommand { Index = Index(args) },
        ["add"] = ParseAdd, ["delete"] = args => new DeleteCommand { Index = Index(args) },
        ["update"] = ParseUpdate, ["status"] = ParseStatus,
        ["undo"] = _ => new HistoryCommand(), ["redo"] = _ => new HistoryCommand { Redo = true }
    };
    public static ICommand Parse(string input)
    {
        var parts = input.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        return parts.Length > 0 && _commandHandlers.TryGetValue(parts[0], out var handler) ? handler(parts.Length > 1 ? parts[1].Trim() : "") : new UnknownCommand();
    }
    private static int Index(string text) => int.TryParse(text.Trim(), out int index) ? index : -1;
    private static string Text(string text) { text = text.Trim(); return text.Length >= 2 && text[0] == '"' && text[^1] == '"' ? text[1..^1] : text; }
    private static ICommand ParseAdd(string args) => new AddCommand { IsMultiline = args is "--multiline" or "--multi-line" or "-m", Text = Text(args) };
    private static ICommand ParseView(string args)
    {
        bool index = false, status = false, date = false;
        foreach (string flag in args.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (flag is "--all" or "-a") { index = status = date = true; continue; }
            if (flag == "--index") { index = true; continue; }
            if (flag == "--status") { status = true; continue; }
            if (flag == "--update-date") { date = true; continue; }
            if (flag.StartsWith('-') && !flag.StartsWith("--") && flag.Length > 1)
            {
                foreach (char c in flag[1..])
                {
                    if (c == 'i') index = true;
                    else if (c == 's') status = true;
                    else if (c == 'd') date = true;
                    else if (c == 'a') index = status = date = true;
                    else return new UnknownCommand();
                }
                continue;
            }
            return new UnknownCommand();
        }
        return new ViewCommand { ShowIndex = index, ShowStatus = status, ShowDate = date };
    }
    private static ICommand ParseUpdate(string args)
    {
        var p = args.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        return new UpdateCommand { Index = p.Length > 0 ? Index(p[0]) : -1, Text = p.Length > 1 ? Text(p[1]) : "" };
    }
    private static ICommand ParseStatus(string args)
    {
        var p = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return p.Length == 2 && Enum.TryParse<TodoStatus>(p[1], true, out var status) && Enum.IsDefined(status)
            ? new StatusCommand { Index = Index(p[0]), Status = status } : new UnknownCommand();
    }
}
