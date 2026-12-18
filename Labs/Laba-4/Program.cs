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
        string text = Quoted(argument);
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
        if (argument.Length > 0) throw new ArgumentException("Лишние параметры.");
        for (int index = 0; index < size; index++)
            Console.WriteLine($"{index} {todos[index]} {(statuses[index] ? "сделано" : "не сделано")} {dates[index]:g}");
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
    }
}
