class Program
{
    private static void Main()
    {
        var todos = new TodoList();
        var profile = new Profile();
        while (true)
        {
            string? input = Console.ReadLine();
            if (input == null) break;
            string[] parts = SplitCommand(input);
            if (parts.Length == 0) continue;
            string args = parts.Length > 1 ? parts[1] : "";
            try
            {
                switch (parts[0])
                {
                    case "help": Help(); break;
                    case "profile": ProfileCommand(profile); break;
                    case "add": todos.Add(new TodoItem(ReadTaskText(args))); break;
                    case "view": View(todos, args); break;
                    case "read": Read(todos, args); break;
                    case "done": Done(todos, args); break;
                    case "delete": Delete(todos, args); break;
                    case "update": Update(todos, args); break;
                    case "exit": return;
                    default: Console.WriteLine("Неизвестная команда."); break;
                }
            }
            catch (ArgumentException error) { Console.WriteLine(error.Message); }
        }
    }

    private static void View(TodoList todos, string input)
    {
        var (index, status, date) = ReadViewFlags(input);
        todos.View(index, status, date);
    }

    private static void Read(TodoList todos, string input)
    {
        var (index, rest) = ReadIndex(input);
        RequireNoArguments(rest);
        Console.WriteLine(todos.GetItem(index).GetFullInfo());
    }

    private static void Done(TodoList todos, string input)
    {
        var (index, rest) = ReadIndex(input);
        RequireNoArguments(rest);
        todos.GetItem(index).MarkDone();
    }

    private static void Delete(TodoList todos, string input)
    {
        var (index, rest) = ReadIndex(input);
        RequireNoArguments(rest);
        todos.Delete(index);
    }

    private static void Update(TodoList todos, string input)
    {
        var (index, rest) = ReadIndex(input);
        todos.GetItem(index).UpdateText(ReadQuotedText(rest));
    }

    private static void ProfileCommand(Profile profile)
    {

        if (profile.BirthYear != 0)
        {
            Console.WriteLine(profile.GetInfo());
            return;
        }

        Console.Write("Имя: ");
        string firstName = Console.ReadLine() ?? "";
        Console.Write("Фамилия: ");
        string lastName = Console.ReadLine() ?? "";
        Console.Write("Год рождения: ");
        if (!int.TryParse(Console.ReadLine(), out int birthYear) ||
            birthYear < 1 || birthYear > DateTime.Now.Year ||
            string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Некорректные данные профиля.");

        profile.Set(firstName, lastName, birthYear);
        Console.WriteLine(profile.GetInfo());

    }

    private static void Help()
    {
        Console.WriteLine("help — список команд");
        Console.WriteLine("profile — ввести и показать профиль");
        Console.WriteLine("add \"текст\" — добавить задачу; add --multiline или -m — ввод до !end");
        Console.WriteLine("view — показать задачи; -i, -s, -d, -a или --index, --status, --update-date, --all");
        Console.WriteLine("read <индекс> — полная информация");
        Console.WriteLine("done <индекс> — выполнить задачу");
        Console.WriteLine("update <индекс> \"текст\" — изменить задачу");
        Console.WriteLine("delete <индекс> — удалить задачу");
        Console.WriteLine("exit — выход");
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

    private static string ReadTaskText(string input)
    {
        if (input != "--multiline" && input != "--multi-line" && input != "-m")
            return ReadQuotedText(input);
        var lines = new List<string>();
        Console.WriteLine("Введите строки. Для завершения введите !end.");
        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line == null) throw new ArgumentException("Ввод прерван.");
            if (line == "!end") break;
            lines.Add(line);
        }
        string text = string.Join("\n", lines);
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Текст задачи пуст.");
        return text;
    }

    private static string ShortText(string text)
    {
        const int MaxTextLength = 30;
        text = text.Replace("\r", "").Replace("\n", " ");
        return text.Length > MaxTextLength ? text[..MaxTextLength] + "..." : text;
    }

}
