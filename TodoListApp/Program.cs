class Program
{
    private const int InitialCapacity = 2;
    private const int GrowthFactor = 2;
    private static string[] todos = new string[InitialCapacity];
    private static bool[] statuses = new bool[InitialCapacity];
    private static DateTime[] dates = new DateTime[InitialCapacity];
    private static int count;

    static void Main()
    {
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
                    case "profile": ProfileCommand(); break;
                    case "add": Add(args); break;
                    case "view": ViewCommand(args); break;
                    case "done": Done(args); break;
                    case "delete": Delete(args); break;
                    case "update": Update(args); break;
                    case "read": Read(args); break;
                    case "exit": return;
                    default: Console.WriteLine("Неизвестная команда."); break;
                }
            }
            catch (ArgumentException error) { Console.WriteLine(error.Message); }
        }
    }

    private static void CheckIndex(int index)
    {
        if (index >= count) throw new ArgumentException("Задача не найдена.");
    }

    private static void IncreaseArrays()
    {
        int newCapacity = todos.Length * GrowthFactor;
        var newTodos = new string[newCapacity];
        var newStatuses = new bool[newCapacity];
        var newDates = new DateTime[newCapacity];
        for (int i = 0; i < count; i++)
        {
            newTodos[i] = todos[i];
            newStatuses[i] = statuses[i];
            newDates[i] = dates[i];
        }
        todos = newTodos;
        statuses = newStatuses;
        dates = newDates;
    }

    private static void Add(string input)
    {
        string text = ReadTaskText(input);
        if (count == todos.Length) IncreaseArrays();
        todos[count] = text;
        statuses[count] = false;
        dates[count] = DateTime.Now;
        count++;
    }

    private static void Done(string input)
    {
        var (index, rest) = ReadIndex(input);
        RequireNoArguments(rest);
        CheckIndex(index);
        statuses[index] = true;
        dates[index] = DateTime.Now;
    }

    private static void Delete(string input)
    {
        var (index, rest) = ReadIndex(input);
        RequireNoArguments(rest);
        CheckIndex(index);
        for (int i = index; i < count - 1; i++)
        {
            todos[i] = todos[i + 1];
            statuses[i] = statuses[i + 1];
            dates[i] = dates[i + 1];
        }
        count--;
        todos[count] = "";
        statuses[count] = false;
        dates[count] = default;
    }

    private static void Update(string input)
    {
        var (index, rest) = ReadIndex(input);
        CheckIndex(index);
        todos[index] = ReadQuotedText(rest);
        dates[index] = DateTime.Now;
    }

    private static void View(bool showIndex, bool showStatus, bool showDate)
    {
        var rows = new List<string[]>();
        for (int i = 0; i < count; i++)
        {
            var cells = new List<string>();
            if (showIndex) cells.Add(i.ToString());
            cells.Add(ShortText(todos[i]));
            if (showStatus) cells.Add(statuses[i] ? "выполнена" : "не выполнена");
            if (showDate) cells.Add(dates[i].ToString("g"));
            rows.Add(cells.ToArray());
        }
        PrintTable(rows);
    }

    private static void PrintTable(List<string[]> rows)
    {
        if (rows.Count == 0) return;
        int[] widths = new int[rows[0].Length];
        foreach (string[] row in rows)
            for (int i = 0; i < row.Length; i++)
                widths[i] = Math.Max(widths[i], row[i].Length);
        foreach (string[] row in rows)
            Console.WriteLine(string.Join(" | ", row.Select((cell, i) => cell.PadRight(widths[i]))));
    }

    private static void ViewCommand(string input)
    {
        var (index, status, date) = ReadViewFlags(input);
        View(index, status, date);
    }

    private static void Read(string input)
    {
        var (index, rest) = ReadIndex(input);
        RequireNoArguments(rest);
        CheckIndex(index);
        Console.WriteLine($"{todos[index]}\n{(statuses[index] ? "выполнена" : "не выполнена")}\n{dates[index]:g}");
    }

    private static void ProfileCommand()
    {

        Console.Write("Имя: ");
        string firstName = Console.ReadLine() ?? "";
        Console.Write("Фамилия: ");
        string lastName = Console.ReadLine() ?? "";
        Console.Write("Год рождения: ");
        if (!int.TryParse(Console.ReadLine(), out int birthYear) ||
            birthYear < 1 || birthYear > DateTime.Now.Year ||
            string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Некорректные данные профиля.");

        Console.WriteLine($"{firstName} {lastName}, {birthYear}");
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

}
