static class CommandParser
{
    public static ICommand Parse(string inputString)
    {
        string[] parts = SplitCommand(inputString);
        if (parts.Length == 0) throw new ArgumentException("Введите команду.");
        string args = parts.Length > 1 ? parts[1] : "";
        switch (parts[0])
        {
            case "help": RequireNoArguments(args); return new HelpCommand();
            case "profile":
                if (args is "--out" or "-o") return new ProfileCommand(true);
                RequireNoArguments(args); return new ProfileCommand();
            case "add": return new AddCommand(args is "--multiline" or "-m" ? "" : ReadQuotedText(args), args is "--multiline" or "-m");
            case "view":
                var (indexFlag, statusFlag, dateFlag) = ReadViewFlags(args);
                return new ViewCommand(indexFlag, statusFlag, dateFlag);
            case "read":
            case "delete":
            case "update":
            case "status":

                var (index, rest) = ReadIndex(args);
                switch (parts[0])
                {
                    case "read": RequireNoArguments(rest); return new ReadCommand(index);
                    case "delete": RequireNoArguments(rest); return new DeleteCommand(index);
                    case "update": return new UpdateCommand(index, ReadQuotedText(rest));
                    case "status":
                        if (!Enum.GetNames<TodoStatus>().Any(name => name.Equals(rest, StringComparison.OrdinalIgnoreCase)))
                            throw new ArgumentException("Некорректный статус.");
                        return new StatusCommand(index, Enum.Parse<TodoStatus>(rest, true));

                }
                throw new ArgumentException("Неизвестная команда.");
            case "undo": RequireNoArguments(args); return new UndoCommand();
            case "redo": RequireNoArguments(args); return new RedoCommand();
            default: throw new ArgumentException("Неизвестная команда.");
        }
    }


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
