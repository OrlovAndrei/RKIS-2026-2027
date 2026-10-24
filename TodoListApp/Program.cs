namespace TodoListApp;

internal static class Program
{
    private const int InitialCapacity = 2;
    private const int GrowthFactor = 2;
    private const string DateFormat = "dd.MM.yyyy HH:mm:ss";
    private const int PreviewLength = 30;
    private const string Truncation = "...";
    private static string?[] _todos = new string?[InitialCapacity];
    private static bool[] _statuses = new bool[InitialCapacity];
    private static DateTime[] _dates = new DateTime[InitialCapacity];
    private static int _count;

    private static void Main()
    {
        if (ReadProfile() is not { } profile)
            return;

        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();
            if (input is null)
                return;

            string[] parts = SplitCommand(input);
            if (parts.Length == 0)
                continue;

            string argument = parts.Length == 2 ? parts[1] : "";
            switch (parts[0].ToLowerInvariant())
            {
                case "help": ShowHelp(); break;
                case "profile": ShowProfile(profile); break;
                case "add": Add(argument); break;
                case "view": View(argument); break;
                case "done": Done(argument); break;
                case "delete": Delete(argument); break;
                case "update": Update(argument); break;
                case "read": Read(argument); break;
                case "exit": return;
                default: Console.WriteLine("Неизвестная команда. Введите help."); break;
            }
        }
    }

    private static (string FirstName, string LastName, int BirthYear)? ReadProfile()
    {
        Console.WriteLine("Работу выполнили Гущин и Антонян");
        Console.WriteLine("Добро пожаловать в TodoListApp!");
        Console.Write("Имя: ");
        string? firstName = Console.ReadLine();
        Console.Write("Фамилия: ");
        string? lastName = Console.ReadLine();
        Console.Write("Год рождения: ");
        string? yearInput = Console.ReadLine();

        int currentYear = DateTime.Now.Year;
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
            !int.TryParse(yearInput, out int birthYear) || birthYear < 1 || birthYear > currentYear)
        {
            Console.WriteLine("Проверьте имя, фамилию и год рождения.");
            return null;
        }

        int age = currentYear - birthYear;
        firstName = firstName.Trim();
        lastName = lastName.Trim();
        Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");
        return (firstName, lastName, birthYear);
    }

    private static string[] SplitCommand(string input) =>
        input.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static void ShowHelp()
    {
        Console.WriteLine("help — список команд");
        Console.WriteLine("profile — имя, фамилия и год рождения");
        Console.WriteLine("add \"текст\" | add -m — добавить задачу");
        Console.WriteLine("view [-i] [-s] [-d] [-a] — показать задачи");
        Console.WriteLine("  -i, --index; -s, --status; -d, --update-date; -a, --all");
        Console.WriteLine("done <индекс> — отметить выполнение");
        Console.WriteLine("delete <индекс> — удалить задачу");
        Console.WriteLine("update <индекс> \"текст\" — изменить задачу");
        Console.WriteLine("read <индекс> — показать полный текст");
        Console.WriteLine("exit — выйти");
    }

    private static void ShowProfile((string FirstName, string LastName, int BirthYear) profile) =>
        Console.WriteLine($"{profile.FirstName} {profile.LastName}, {profile.BirthYear}");

    private static bool TryReadText(string argument, out string text)
    {
        text = "";
        if (argument.Length < 2 || argument[0] != '"' || argument[^1] != '"')
            return false;

        text = argument[1..^1];
        return !string.IsNullOrWhiteSpace(text);
    }

    private static void Add(string argument)
    {
        string text;
        if (argument is "-m" or "--multiline" or "--multi-line")
        {
            var lines = new List<string>();
            while (true)
            {
                Console.Write("> ");
                string? line = Console.ReadLine();
                if (line is null)
                    return;
                if (line == "!end")
                    break;
                lines.Add(line);
            }

            text = string.Join("\n", lines);
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Текст задачи пуст.");
                return;
            }
        }
        else if (!TryReadText(argument, out text))
        {
            Console.WriteLine("Формат: add \"текст задачи\" или add --multiline");
            return;
        }

        EnsureCapacity();
        _todos[_count] = text;
        _statuses[_count] = false;
        _dates[_count] = DateTime.Now;
        _count++;
        Console.WriteLine("Задача добавлена.");
    }

    private static bool TryReadViewColumns(string argument, out (bool Index, bool Status, bool Date) columns)
    {
        columns = default;
        foreach (string flag in argument.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            string options = flag switch
            {
                "--index" => "i",
                "--status" => "s",
                "--update-date" => "d",
                "--all" => "a",
                _ when flag.Length > 1 && flag[0] == '-' && flag[1] != '-' => flag[1..],
                _ => ""
            };
            if (options.Length == 0)
                return false;

            foreach (char option in options)
            {
                switch (option)
                {
                    case 'i': columns.Index = true; break;
                    case 's': columns.Status = true; break;
                    case 'd': columns.Date = true; break;
                    case 'a': columns = (true, true, true); break;
                    default: return false;
                }
            }
        }

        return true;
    }

    private static void View(string argument)
    {
        if (!TryReadViewColumns(argument, out var columns))
        {
            Console.WriteLine("Неизвестный флаг команды view. Введите help.");
            return;
        }

        if (_count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        PrintRow(columns, "Индекс", "Задача", "Статус", "Изменено");
        for (int index = 0; index < _count; index++)
        {
            string text = (_todos[index] ?? "").ReplaceLineEndings(" ");
            if (text.Length > PreviewLength)
                text = text[..PreviewLength] + Truncation;

            PrintRow(columns, index.ToString(), text, FormatStatus(_statuses[index]), _dates[index].ToString(DateFormat));
        }
    }

    private static void PrintRow((bool Index, bool Status, bool Date) columns, string index, string text, string status, string date)
    {
        var cells = new List<string>();
        if (columns.Index)
            cells.Add(index.PadRight(10));
        cells.Add(text.PadRight(PreviewLength + Truncation.Length));
        if (columns.Status)
            cells.Add(status.PadRight(13));
        if (columns.Date)
            cells.Add(date);
        Console.WriteLine(string.Join(" | ", cells).TrimEnd());
    }

    private static string FormatStatus(bool isDone) => isDone ? "выполнена" : "не выполнена";

    private static bool TryReadIndex(string argument, out int index)
    {
        if (int.TryParse(argument, out index) && index >= 0 && index < _count)
            return true;

        Console.WriteLine("Нет задачи с таким индексом.");
        return false;
    }

    private static void Done(string argument)
    {
        if (!TryReadIndex(argument, out int index))
            return;

        _statuses[index] = true;
        _dates[index] = DateTime.Now;
        Console.WriteLine("Задача отмечена выполненной.");
    }

    private static void Read(string argument)
    {
        if (!TryReadIndex(argument, out int index))
            return;

        Console.WriteLine(_todos[index]);
        Console.WriteLine($"Статус: {FormatStatus(_statuses[index])}");
        Console.WriteLine($"Изменено: {_dates[index].ToString(DateFormat)}");
    }

    private static void Delete(string argument)
    {
        if (!TryReadIndex(argument, out int index))
            return;

        for (int next = index + 1; next < _count; next++)
        {
            _todos[next - 1] = _todos[next];
            _statuses[next - 1] = _statuses[next];
            _dates[next - 1] = _dates[next];
        }

        _count--;
        _todos[_count] = null;
        _statuses[_count] = false;
        _dates[_count] = default;
        Console.WriteLine("Задача удалена.");
    }

    private static void Update(string argument)
    {
        string[] parts = SplitCommand(argument);
        if (parts.Length != 2 || !TryReadText(parts[1], out string text))
        {
            Console.WriteLine("Формат: update <индекс> \"новый текст\"");
            return;
        }

        if (!TryReadIndex(parts[0], out int index))
            return;

        _todos[index] = text;
        _dates[index] = DateTime.Now;
        Console.WriteLine("Текст задачи изменён.");
    }

    private static void EnsureCapacity()
    {
        if (_count < _todos.Length)
            return;

        int capacity = _todos.Length * GrowthFactor;
        var todos = new string?[capacity];
        var statuses = new bool[capacity];
        var dates = new DateTime[capacity];
        for (int index = 0; index < _count; index++)
        {
            todos[index] = _todos[index];
            statuses[index] = _statuses[index];
            dates[index] = _dates[index];
        }

        _todos = todos;
        _statuses = statuses;
        _dates = dates;
    }
}
