using System.Text.RegularExpressions;
using TodoListApp.Models;

namespace TodoListApp.Commands;

public static class CommandParser
{
    private static readonly Regex TokenRegex = new("\\\"(?<quoted>(?:\\\\.|[^\\\"])*)\\\"|(?<plain>\\S+)", RegexOptions.Compiled);

    public static ICommand Parse(string inputString)
    {
        List<string> tokens = TokenRegex.Matches(inputString)
            .Select(match => match.Groups["quoted"].Success
                ? Regex.Unescape(match.Groups["quoted"].Value)
                : match.Groups["plain"].Value)
            .ToList();

        if (tokens.Count == 0) return new HelpCommand();
        string command = tokens[0].ToLowerInvariant();
        List<string> args = tokens.Skip(1).ToList();

        switch (command)
        {
            case "help": return new HelpCommand();
            case "profile": return new ProfileCommand();
            case "exit": return new ExitCommand();
            case "undo": return new UndoCommand();
            case "redo": return new RedoCommand();
            case "add":
            {
                bool multiline = args.Any(arg => arg is "--multiline" or "--multi-line" or "-m");
                string[] textParts = args.Where(arg => arg is not "--multiline" and not "--multi-line" and not "-m").ToArray();
                string? text = textParts.Length == 0 ? null : string.Join(" ", textParts);
                return new AddCommand(text, multiline);
            }
            case "view":
            {
                bool all = args.Any(arg => arg is "--all" or "-a");
                bool showIndex = all || args.Any(arg => arg is "--index" or "-i");
                bool showStatus = all || args.Any(arg => arg is "--status" or "-s");
                bool showDate = all || args.Any(arg => arg is "--update-date" or "-d");
                foreach (string flag in args.Where(arg => arg.StartsWith('-') && arg.Length > 2 && !arg.StartsWith("--")))
                {
                    showIndex |= flag.Contains('i');
                    showStatus |= flag.Contains('s');
                    showDate |= flag.Contains('d');
                }
                return new ViewCommand(showIndex, showStatus, showDate);
            }
            case "read":
                return new ReadCommand(ParseIndex(args, 0));
            case "delete":
                return new DeleteCommand(ParseIndex(args, 0));
            case "update":
                if (args.Count < 2) throw new ArgumentException("Формат: update <idx> \"новый текст\".");
                return new UpdateCommand(ParseIndex(args, 0), string.Join(" ", args.Skip(1)));
            case "status":
                if (args.Count < 2 ||
                    !Enum.TryParse(args[1], true, out TodoStatus status) ||
                    !Enum.IsDefined(status))
                    throw new ArgumentException("Формат: status <idx> <NotStarted|InProgress|Completed|Postponed|Failed>.");
                return new StatusCommand(ParseIndex(args, 0), status);
            default:
                throw new ArgumentException("Неизвестная команда. Введите help для списка команд.");
        }
    }

    private static int ParseIndex(IReadOnlyList<string> args, int position)
    {
        if (args.Count <= position || !int.TryParse(args[position], out int index))
            throw new ArgumentException("Укажите корректный числовой индекс задачи.");
        return index;
    }
}
