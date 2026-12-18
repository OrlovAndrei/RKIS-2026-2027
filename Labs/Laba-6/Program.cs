internal static class Program
{
    private static void Main()
    {
        var todos = new TodoList();
        var profile = new Profile();
        while (true)
        {
            string? input = Console.ReadLine();
            if (input is null || input.Trim() == "exit") return;
            try { Execute(input.Trim(), todos, profile); }
            catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
        }
    }

    private static void Execute(string input, TodoList todos, Profile profile)
    {
        if (input.Length == 0) return;
        string[] parts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        string arg = parts.Length == 2 ? parts[1].Trim() : "";
        switch (parts[0].ToLowerInvariant())
        {
            case "add":
                string text = arg is "--multiline" or "-m" ? MultiLine() : Quoted(arg);
                todos.Add(new TodoItem(text));
                Console.WriteLine("Задача добавлена.");
                break;
            case "view":
                var (showIndex, showDone, showDate) = Flags(arg);
                todos.View(showIndex, showDone, showDate);
                break;
            case "read": Console.WriteLine(todos.GetItem(Index(arg, todos)).GetFullInfo()); break;
            case "done": todos.GetItem(Index(arg, todos)).MarkDone(); Console.WriteLine("Задача выполнена."); break;
            case "delete": todos.Delete(Index(arg, todos)); Console.WriteLine("Задача удалена."); break;
            case "update":
                var (idx, remainder) = TakeIndex(arg, todos);
                todos.GetItem(idx).UpdateText(Quoted(remainder));
                Console.WriteLine("Задача обновлена.");
                break;
            case "profile":
                Console.Write("Имя: "); profile.FirstName = Console.ReadLine() ?? "";
                Console.Write("Фамилия: "); profile.LastName = Console.ReadLine() ?? "";
                Console.Write("Год рождения: ");
                if (!int.TryParse(Console.ReadLine(), out int year) || year < 1 || year > DateTime.Now.Year ||
                    string.IsNullOrWhiteSpace(profile.FirstName) || string.IsNullOrWhiteSpace(profile.LastName))
                    throw new ArgumentException("Неверные данные профиля.");
                profile.BirthYear = year;
                Console.WriteLine(profile.GetInfo());
                break;
            case "help": Console.WriteLine("add \"текст\" | add -m | view [-isda] | read <индекс> | done <индекс> | update <индекс> \"текст\" | delete <индекс> | profile | exit"); break;
            default: throw new ArgumentException("Команда не найдена.");
        }
    }

    private static string Quoted(string input)
    {
        if (input.Length < 2 || input[0] != '"' || input[^1] != '"' || string.IsNullOrWhiteSpace(input[1..^1]))
            throw new ArgumentException("Текст нужно ввести в кавычках.");
        return input[1..^1];
    }

    private static string MultiLine()
    {
        var lines = new List<string>();
        while (true)
        {
            string? line = Console.ReadLine();
            if (line is null || line == "!end") break;
            lines.Add(line);
        }
        string text = string.Join("\n", lines);
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Пустая задача.");
        return text;
    }

    private static (int Index, string Remaining) TakeIndex(string input, TodoList todos)
    {
        string[] parts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0 || !int.TryParse(parts[0], out int index))
            throw new ArgumentException("Неверный индекс задачи.");
        todos.GetItem(index);
        return (index, parts.Length == 2 ? parts[1].Trim() : "");
    }

    private static int Index(string input, TodoList todos)
    {
        var (index, rest) = TakeIndex(input, todos);
        if (rest.Length > 0) throw new ArgumentException("Лишние параметры.");
        return index;
    }

    private static (bool Index, bool Done, bool Date) Flags(string input)
    {
        bool i = false, s = false, d = false;
        foreach (string part in input.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (part == "--all") { i = s = d = true; continue; }
            if (part == "--index") { i = true; continue; }
            if (part == "--status") { s = true; continue; }
            if (part == "--update-date") { d = true; continue; }
            if (!part.StartsWith('-') || part.Length < 2 || part[1] == '-') throw new ArgumentException("Неверный флаг view.");
            foreach (char flag in part[1..])
                switch (flag)
                {
                    case 'i': i = true; break;
                    case 's': s = true; break;
                    case 'd': d = true; break;
                    case 'a': i = s = d = true; break;
                    default: throw new ArgumentException("Неверный флаг view.");
                }
        }
        return (i, s, d);
    }
}
