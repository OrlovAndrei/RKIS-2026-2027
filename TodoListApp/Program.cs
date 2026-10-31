namespace TodoListApp;

internal static class Program
{
    private static readonly TodoList Todos = new();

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

    private static Profile? ReadProfile()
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
        return new Profile(firstName, lastName, birthYear);
    }

    private static string[] SplitCommand(string input) =>
        input.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static void ShowHelp()
    {
        Console.WriteLine("help — список команд");
        Console.WriteLine("profile — имя, фамилия и возраст");
        Console.WriteLine("add \"текст\" | add -m — добавить задачу");
        Console.WriteLine("view [-i] [-s] [-d] [-a] — показать задачи");
        Console.WriteLine("  -i, --index; -s, --status; -d, --update-date; -a, --all");
        Console.WriteLine("done <индекс> — отметить выполнение");
        Console.WriteLine("delete <индекс> — удалить задачу");
        Console.WriteLine("update <индекс> \"текст\" — изменить задачу");
        Console.WriteLine("read <индекс> — показать полный текст");
        Console.WriteLine("exit — выйти");
    }

    private static void ShowProfile(Profile profile) =>
        Console.WriteLine(profile.GetInfo());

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

        Todos.Add(new TodoItem(text));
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

        Todos.View(columns.Index, columns.Status, columns.Date);
    }

    private static TodoItem? FindItem(string argument)
    {
        if (int.TryParse(argument, out int index) && Todos.GetItem(index) is { } item)
            return item;

        Console.WriteLine("Нет задачи с таким индексом.");
        return null;
    }

    private static void Done(string argument)
    {
        if (FindItem(argument) is not { } item)
            return;

        item.MarkDone();
        Console.WriteLine("Задача отмечена выполненной.");
    }

    private static void Read(string argument)
    {
        if (FindItem(argument) is { } item)
            Console.WriteLine(item.GetFullInfo());
    }

    private static void Delete(string argument)
    {
        if (int.TryParse(argument, out int index) && Todos.Delete(index))
            Console.WriteLine("Задача удалена.");
        else
            Console.WriteLine("Нет задачи с таким индексом.");
    }

    private static void Update(string argument)
    {
        string[] parts = SplitCommand(argument);
        if (parts.Length != 2 || !TryReadText(parts[1], out string text))
        {
            Console.WriteLine("Формат: update <индекс> \"новый текст\"");
            return;
        }

        if (FindItem(parts[0]) is not { } item)
            return;

        item.UpdateText(text);
        Console.WriteLine("Текст задачи изменён.");
    }
}
