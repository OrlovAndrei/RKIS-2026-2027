using System.Text.RegularExpressions;
using TodoListApp.Models;

namespace TodoListApp.Commands;

public static class CommandParser
{
    private static readonly Dictionary<string, Func<string, ICommand>> _commandHandlers = new();

    private static readonly Regex TokenRegex = new("\"(?<quoted>(?:\\\\.|[^\"])*)\"|(?<plain>\\S+)",
        RegexOptions.Compiled);

    static CommandParser()
    {
        Init();
    }

    private static void Init()
    {
        _commandHandlers["help"] = _ => new HelpCommand();
        _commandHandlers["exit"] = _ => new ExitCommand();
        _commandHandlers["undo"] = _ => new UndoCommand();
        _commandHandlers["redo"] = _ => new RedoCommand();
        _commandHandlers["profile"] = ParseProfile;
        _commandHandlers["add"] = ParseAdd;
        _commandHandlers["view"] = ParseView;
        _commandHandlers["read"] = args => new ReadCommand(ParseIndex(Tokenize(args), 0));
        _commandHandlers["delete"] = args => new DeleteCommand(ParseIndex(Tokenize(args), 0));
        _commandHandlers["update"] = ParseUpdate;
        _commandHandlers["status"] = ParseStatus;
    }

    public static ICommand Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return new HelpCommand();

        int separator = input.IndexOfAny(new[] { ' ', '\t' });
        string commandName = (separator < 0 ? input : input[..separator]).ToLowerInvariant();
        string arguments = separator < 0 ? string.Empty : input[(separator + 1)..].Trim();

        if (_commandHandlers.TryGetValue(commandName, out Func<string, ICommand>? handler))
            return handler(arguments);

        Console.WriteLine("Неизвестная команда.");
        return new HelpCommand();
    }

    private static ICommand ParseProfile(string args)
    {
        List<string> tokens = Tokenize(args);
        bool logout = tokens.Any(token => token is "--out" or "-o");
        return new ProfileCommand(logout);
    }

    private static ICommand ParseAdd(string args)
    {
        List<string> tokens = Tokenize(args);
        bool multiline = tokens.Any(token => token is "--multiline" or "--multi-line" or "-m");
        string[] textParts = tokens.Where(token => token is not "--multiline" and not "--multi-line" and not "-m").ToArray();
        string? text = textParts.Length == 0 ? null : string.Join(" ", textParts);
        return new AddCommand(text, multiline);
    }

    private static ICommand ParseView(string args)
    {
        List<string> tokens = Tokenize(args);
        bool all = tokens.Any(token => token is "--all" or "-a");
        bool showIndex = all || tokens.Contains("--index") || tokens.Contains("-i");
        bool showStatus = all || tokens.Contains("--status") || tokens.Contains("-s");
        bool showDate = all || tokens.Contains("--update-date") || tokens.Contains("-d");

        foreach (string flag in tokens.Where(token =>
                     token.StartsWith('-') && token.Length > 2 && !token.StartsWith("--")))
        {
            showIndex |= flag.Contains('i');
            showStatus |= flag.Contains('s');
            showDate |= flag.Contains('d');
        }

        return new ViewCommand(showIndex, showStatus, showDate);
    }

    private static ICommand ParseUpdate(string args)
    {
        List<string> tokens = Tokenize(args);
        if (tokens.Count < 2)
            throw new ArgumentException("Формат: update <индекс> \"новый текст\".");

        return new UpdateCommand(ParseIndex(tokens, 0), string.Join(" ", tokens.Skip(1)));
    }

    private static ICommand ParseStatus(string args)
    {
        List<string> tokens = Tokenize(args);
        if (tokens.Count < 2 ||
            !Enum.TryParse(tokens[1], true, out TodoStatus status) ||
            !Enum.IsDefined(status))
            throw new ArgumentException("Формат: status <индекс> <NotStarted|InProgress|Completed|Postponed|Failed>.");

        return new StatusCommand(ParseIndex(tokens, 0), status);
    }

    private static int ParseIndex(IReadOnlyList<string> tokens, int position)
    {
        if (tokens.Count <= position || !int.TryParse(tokens[position], out int index))
            throw new ArgumentException("Укажите корректный числовой индекс задачи.");

        return index;
    }

    private static List<string> Tokenize(string input) =>
        TokenRegex.Matches(input)
            .Select(match => match.Groups["quoted"].Success
                ? Regex.Unescape(match.Groups["quoted"].Value)
                : match.Groups["plain"].Value)
            .ToList();
}
