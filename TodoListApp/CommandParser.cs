using System.Text.RegularExpressions;

namespace TodoListApp;

public static class CommandParser
{
    private static readonly Dictionary<string, Func<string, ICommand>> Handlers = new(StringComparer.OrdinalIgnoreCase)
    {
        ["help"] = _ => new HelpCommand(), ["undo"] = _ => new UndoCommand(), ["redo"] = _ => new RedoCommand(),
        ["add"] = ParseAdd, ["view"] = ParseView, ["read"] = ParseRead, ["update"] = ParseUpdate,
        ["delete"] = ParseDelete, ["status"] = ParseStatus, ["done"] = args => ParseStatus(args + " completed")
    };

    public static ICommand Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return new HelpCommand();
        var match = Regex.Match(input.Trim(), "^(?<name>\\S+)(?:\\s+(?<args>.*))?$");
        var name = match.Groups["name"].Value;
        var args = match.Groups["args"].Value;
        return Handlers.TryGetValue(name, out var handler) ? handler(args) : new HelpCommand();
    }

    private static ICommand ParseAdd(string args)
    {
        if (args.Equals("--multiline", StringComparison.OrdinalIgnoreCase) || args.Equals("-m", StringComparison.OrdinalIgnoreCase))
        {
            var lines = new List<string>(); string? line;
            while ((line = Console.ReadLine()) is not null && !line.Equals("!end", StringComparison.OrdinalIgnoreCase)) lines.Add(line);
            return new AddCommand(string.Join(Environment.NewLine, lines));
        }
        return new AddCommand(Unquote(args));
    }

    private static ICommand ParseView(string args)
    {
        var tokens = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var all = tokens.Any(token => token is "--all" or "-a");
        return new ViewCommand(all || tokens.Any(token => token is "--index" or "-i"), all || tokens.Any(token => token is "--status" or "-s"), all || tokens.Any(token => token is "--update-date" or "-d"));
    }

    private static ICommand ParseRead(string args) => new ReadCommand(ParseIndex(args));
    private static ICommand ParseDelete(string args) => new DeleteCommand(ParseIndex(args));
    private static ICommand ParseUpdate(string args) { var match = Regex.Match(args, "^(?<index>\\d+)\\s+(?<text>.*)$"); return new UpdateCommand(int.TryParse(match.Groups["index"].Value, out var index) ? index : -1, Unquote(match.Groups["text"].Value)); }
    private static ICommand ParseStatus(string args) { var tokens = args.Split(' ', StringSplitOptions.RemoveEmptyEntries); var index = tokens.Length > 0 && int.TryParse(tokens[0], out var value) ? value : -1; var status = tokens.Length > 1 && Enum.TryParse<TodoStatus>(tokens[1], true, out var parsed) ? parsed : TodoStatus.NotStarted; return new StatusCommand(index, status); }
    private static int ParseIndex(string args) => int.TryParse(args.Trim(), out var index) ? index : -1;
    private static string Unquote(string text) => text.Trim().Trim('"');
}

public sealed class ViewCommand : CommandBase
{
    private readonly bool _index; private readonly bool _status; private readonly bool _date;
    public ViewCommand(bool index, bool status, bool date) { _index = index; _status = status; _date = date; }
    public override bool CanUndo => false;
    public override void Execute() => Console.WriteLine(AppInfo.Todos.View(_index, _status, _date));
}

public sealed class ReadCommand : CommandBase
{
    private readonly int _index;
    public ReadCommand(int index) => _index = index;
    public override bool CanUndo => false;
    public override void Execute() => Console.WriteLine(AppInfo.Todos.GetItem(_index)?.GetFullInfo() ?? "Задача не найдена.");
}
