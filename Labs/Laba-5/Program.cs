using System.Text;

internal static class Program
{
    private const int StartSize = 4;
    private const int PreviewSize = 30;
    private static string[] todos = new string[StartSize];
    private static bool[] statuses = new bool[StartSize];
    private static DateTime[] dates = new DateTime[StartSize];
    private static int size;

    private static void Main()
    {
        while (true)
        {
            string? line = Console.ReadLine();
            if (line is null) return;
            string[] tokens = line.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length == 0) continue;
            string argument = tokens.Length == 2 ? tokens[1].Trim() : "";

            try
            {
                switch (tokens[0].ToLowerInvariant())
                {
                    case "help": PrintHelp(); break;
                    case "profile": PrintProfile(); break;
                    case "add": Add(argument); break;
                    case "view": View(argument); break;
                    case "done": Done(argument); break;
                    case "update": Update(argument); break;
                    case "delete": Delete(argument); break;
                    case "read": Read(argument); break;
                    case "exit": return;
                    default: Console.WriteLine("Команда не найдена."); break;
                }
            }
            catch (ArgumentException error) { Console.WriteLine(error.Message); }
        }
    }

    private static void Grow()
    {
        int nextSize = todos.Length * 2;
        Array.Resize(ref todos, nextSize);
        Array.Resize(ref statuses, nextSize);
        Array.Resize(ref dates, nextSize);
    }

    private static void Add(string argument)
    {
        string text = ReadAddText(argument);
        if (size == todos.Length) Grow();
        todos[size] = text;
        statuses[size] = false;
        dates[size] = DateTime.Now;
        size++;
        Console.WriteLine("Задача добавлена.");
    }

    private static void Done(string argument)
    {
        int index = IndexOnly(argument);
        statuses[index] = true;
        dates[index] = DateTime.Now;
        Console.WriteLine("Задача выполнена.");
    }

    private static void Update(string argument)
    {
        var (index, remainder) = TakeIndex(argument);
        todos[index] = Quoted(remainder);
        dates[index] = DateTime.Now;
        Console.WriteLine("Задача обновлена.");
    }

    private static void Delete(string argument)
    {
        int index = IndexOnly(argument);
        for (int position = index; position < size - 1; position++)
        {
            todos[position] = todos[position + 1];
            statuses[position] = statuses[position + 1];
            dates[position] = dates[position + 1];
        }
        size--;
        todos[size] = string.Empty;
        statuses[size] = false;
        dates[size] = default;
        Console.WriteLine("Задача удалена.");
    }

    private static void View(string argument)
    {
        bool indexFlag = false, statusFlag = false, dateFlag = false;
        foreach (string part in argument.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            switch (part)
            {
                case "--index": indexFlag = true; break;
                case "--status": statusFlag = true; break;
                case "--update-date": dateFlag = true; break;
                case "--all": indexFlag = statusFlag = dateFlag = true; break;
                default:
                    if (!part.StartsWith('-') || part.Length < 2 || part[1] == '-')
                        throw new ArgumentException("Неизвестный флаг view.");
                    foreach (char flag in part[1..])
                    {
                        switch (flag)
                        {
                            case 'i': indexFlag = true; break;
                            case 's': statusFlag = true; break;
                            case 'd': dateFlag = true; break;
                            case 'a': indexFlag = statusFlag = dateFlag = true; break;
                            default: throw new ArgumentException("Неизвестный флаг view.");
                        }
                    }
                    break;
            }
        }
        var widths = new List<int>();
        if (indexFlag) widths.Add(6);
        widths.Add(33);
        if (statusFlag) widths.Add(15);
        if (dateFlag) widths.Add(19);
        string Row(params string[] cells) => string.Join(" | ", cells.Select((cell, col) => cell.PadRight(widths[col])));
        var columns = new List<string>();
        if (indexFlag) columns.Add("Индекс");
        columns.Add("Задача");
        if (statusFlag) columns.Add("Статус");
        if (dateFlag) columns.Add("Обновлена");
        Console.WriteLine(Row(columns.ToArray()));
        for (int i = 0; i < size; i++)
        {
            var values = new List<string>();
            if (indexFlag) values.Add(i.ToString());
            string preview = todos[i].Replace("\\n", " ").Replace('\n', ' ');
            values.Add(preview.Length > PreviewSize ? preview[..PreviewSize] + "..." : preview);
            if (statusFlag) values.Add(statuses[i] ? "выполнена" : "не выполнена");
            if (dateFlag) values.Add(dates[i].ToString("g"));
            Console.WriteLine(Row(values.ToArray()));
        }
    }

    private static void Read(string argument)
    {
        int index = IndexOnly(argument);
        Console.WriteLine(todos[index]);
        Console.WriteLine(statuses[index] ? "выполнена" : "не выполнена");
        Console.WriteLine(dates[index].ToString("g"));
    }

    private static string ReadAddText(string argument)
    {
        if (argument is "--multiline" or "-m")
        {
            var lines = new List<string>();
            while (true)
            {
                string? line = Console.ReadLine();
                if (line is null || line == "!end") break;
                lines.Add(line);
            }
            string result = string.Join("\n", lines);
            if (string.IsNullOrWhiteSpace(result)) throw new ArgumentException("Пустая задача.");
            return result;
        }
        return Quoted(argument);
    }

    private static void PrintProfile()
    {
        Console.Write("Имя: ");
        string first = Console.ReadLine() ?? "";
        Console.Write("Фамилия: ");
        string last = Console.ReadLine() ?? "";
        Console.Write("Год рождения: ");
        if (!int.TryParse(Console.ReadLine(), out int year) || year < 1 || year > DateTime.Now.Year ||
            string.IsNullOrWhiteSpace(first) || string.IsNullOrWhiteSpace(last))
            throw new ArgumentException("Неверные данные профиля.");
        Console.WriteLine($"{first} {last}, {DateTime.Now.Year - year}");
    }

    private static (int Index, string Remaining) TakeIndex(string argument)
    {
        string[] pieces = argument.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        if (pieces.Length == 0 || !int.TryParse(pieces[0], out int index) || index < 0 || index >= size)
            throw new ArgumentException("Неверный индекс задачи.");
        return (index, pieces.Length == 2 ? pieces[1].Trim() : "");
    }

    private static int IndexOnly(string argument)
    {
        var (index, rest) = TakeIndex(argument);
        if (rest.Length > 0) throw new ArgumentException("Лишние параметры.");
        return index;
    }

    private static string Quoted(string argument)
    {
        if (argument.Length < 2 || argument[0] != '"' || argument[^1] != '"' ||
            string.IsNullOrWhiteSpace(argument[1..^1]))
            throw new ArgumentException("Текст нужно ввести в кавычках.");
        return argument[1..^1];
    }

    private static void PrintHelp()
    {
        Console.WriteLine("help | profile | add \"текст\" | view | done <индекс> | update <индекс> \"текст\" | delete <индекс> | exit");
        Console.WriteLine("add --multiline (-m), завершить строкой !end; view -i -s -d -a; read <индекс>");
    }
}
