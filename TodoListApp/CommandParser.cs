static class CommandParser
{
    private static readonly Dictionary<string, Func<string, ICommand>> _commandHandlers = new(StringComparer.OrdinalIgnoreCase);

    static CommandParser()
    {
        _commandHandlers["help"] = ParseHelp;
        _commandHandlers["profile"] = ParseProfile;
        _commandHandlers["add"] = ParseAdd;
        _commandHandlers["view"] = ParseView;
        _commandHandlers["read"] = ParseRead;
        _commandHandlers["delete"] = ParseDelete;
        _commandHandlers["update"] = ParseUpdate;
        _commandHandlers["status"] = ParseStatus;
        _commandHandlers["undo"] = ParseUndo;
        _commandHandlers["redo"] = ParseRedo;
    }

    public static ICommand Parse(string inputString)
    {
        string[] parts = SplitCommand(inputString);
        if (parts.Length == 0) throw new ArgumentException("Введите команду.");
        string args = parts.Length > 1 ? parts[1] : "";
        if (_commandHandlers.TryGetValue(parts[0], out var handler)) return handler(args);
        Console.WriteLine("Неизвестная команда.");
        return new HelpCommand();
    }

    private static ICommand ParseHelp(string args) { RequireNoArguments(args); return new HelpCommand(); }
    private static ICommand ParseProfile(string args)
    {
        if (args is "--out" or "-o") return new ProfileCommand(true);
        RequireNoArguments(args);
        return new ProfileCommand();
    }
    private static ICommand ParseAdd(string args) => new AddCommand(args is "--multiline" or "-m" ? "" : ReadQuotedText(args), args is "--multiline" or "-m");
    private static ICommand ParseView(string args)
    {
        var (index, status, date) = ReadViewFlags(args);
        return new ViewCommand(index, status, date);
    }
    private static ICommand ParseRead(string args)
    {
        var (index, rest) = ReadIndex(args);
        RequireNoArguments(rest);
        return new ReadCommand(index);
    }
    private static ICommand ParseDelete(string args)
    {
        var (index, rest) = ReadIndex(args);
        RequireNoArguments(rest);
        return new DeleteCommand(index);
    }
    private static ICommand ParseUpdate(string args)
    {
        var (index, rest) = ReadIndex(args);
        return new UpdateCommand(index, ReadQuotedText(rest));
    }
    private static ICommand ParseStatus(string args)
    {
        var (index, rest) = ReadIndex(args);
        if (!Enum.GetNames<TodoStatus>().Any(name => name.Equals(rest, StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("Некорректный статус.");
        return new StatusCommand(index, Enum.Parse<TodoStatus>(rest, true));
    }
    private static ICommand ParseUndo(string args) { RequireNoArguments(args); return new UndoCommand(); }
    private static ICommand ParseRedo(string args) { RequireNoArguments(args); return new RedoCommand(); }

    private static string[] SplitCommand(string input) =>
        input.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);

    private static string ReadQuotedText(string input)
    {
        input = input.Trim();
        if (input.Length < 2 || input[0] != '"' || input[^1] != '"')
            throw new ArgumentException("Введите текст в кавычках.");
        string text = input[1..^1];
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Текст задачи пуст.");
        return text;
    }

    private static (int Index, string Remaining) ReadIndex(string input)
    {
        string[] parts = input.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0 || !int.TryParse(parts[0], out int index) || index < 0)
            throw new ArgumentException("Укажите корректный индекс.");
        return (index, parts.Length == 2 ? parts[1] : "");
    }

    private static void RequireNoArguments(string input)
    {
        if (!string.IsNullOrWhiteSpace(input)) throw new ArgumentException("Лишние параметры.");
    }

    private static (bool Index, bool Status, bool Date) ReadViewFlags(string input)
    {
        bool index = false, status = false, date = false;
        foreach (string flag in input.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            switch (flag)
            {
                case "--index": index = true; break;
                case "--status": status = true; break;
                case "--update-date": date = true; break;
                case "--all": index = status = date = true; break;
                default:
                    if (!flag.StartsWith('-') || flag.StartsWith("--") || flag.Length < 2)
                        throw new ArgumentException("Неизвестный флаг: " + flag);
                    foreach (char letter in flag[1..])
                    {
                        switch (letter)
                        {
                            case 'i': index = true; break;
                            case 's': status = true; break;
                            case 'd': date = true; break;
                            case 'a': index = status = date = true; break;
                            default: throw new ArgumentException("Неизвестный флаг: " + letter);
                        }
                    }
                    break;
            }
        }
        return (index, status, date);
    }




}
