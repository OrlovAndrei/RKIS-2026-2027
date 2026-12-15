// Вогуль Григорий, группа 3831.9
Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Вогуль Григорий, группа 3831.9");
try
{
    Run();
}
catch (EndOfStreamException) { }

static void Run()
{
    string firstName = ConsoleInput.Required("Имя: ");
    string lastName = ConsoleInput.Required("Фамилия: ");
    int birthYear = ConsoleInput.BirthYear();
    int age = DateTime.Today.Year - birthYear;
    Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");

    const int initialCapacity = 2;
    string[] todos = new string[initialCapacity];
    bool[] completed = new bool[initialCapacity];
    DateTime[] updated = new DateTime[initialCapacity];
    int count = 0;

    while (true)
    {
        Console.Write("Команда: ");
        string? line = Console.ReadLine();
        if (line == null) return;
        string[] parts = line.Trim().Split(' ', 2, StringSplitOptions.TrimEntries);
        string arguments = parts.Length == 2 ? parts[1] : "";
        switch (parts[0].ToLowerInvariant())
        {
            case "help": ShowHelp(); break;
            case "profile": ShowProfile(); break;
            case "add": Add(ConsoleInput.TaskText(arguments)); break;
            case "view": View(arguments); break;
            case "done": Done(arguments); break;
            case "delete": Delete(arguments); break;
            case "update": Update(arguments); break;
            case "read": Read(arguments); break;
            case "exit": return;
            default: Console.WriteLine("Неизвестная команда. Введите help."); break;
        }
    }

    void ShowHelp()
    {
        Console.WriteLine("help — справка, profile — профиль, exit — выход");
        Console.WriteLine("view --index (-i) --status (-s) --update-date (-d) --all (-a), например view -is");
        Console.WriteLine("read <индекс> — показать задачу полностью");
        Console.WriteLine("update <индекс> <текст> — изменить задачу");
        Console.WriteLine("done <индекс> — выполнить задачу, delete <индекс> — удалить");
        Console.WriteLine("add <текст> — добавить, add -m или --multiline — несколько строк, view — список задач");
    }

    void ShowProfile() => Console.WriteLine($"{firstName} {lastName}, {birthYear}");

    void Add(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine("Введите текст задачи.");
            return;
        }
        if (count == todos.Length) IncreaseCapacity();
        todos[count] = text;
        completed[count] = false;
        updated[count] = DateTime.Now;
        count++;
    }

    void IncreaseCapacity()
    {
        int capacity = todos.Length * 2;
        Array.Resize(ref todos, capacity);
        Array.Resize(ref completed, capacity);
        Array.Resize(ref updated, capacity);
    }

    void View(string arguments)
    {
        ViewOptions flags;
        try { flags = ViewOptions.Parse(arguments); }
        catch (ArgumentException error)
        {
            Console.WriteLine(error.Message);
            return;
        }
        void Row(string index, string text, string status, string date)
        {
            if (flags.Index) Console.Write($"{index,-8}");
            Console.Write($"{text,-35}");
            if (flags.Status) Console.Write($"{status,-15}");
            if (flags.Date) Console.Write(date);
            Console.WriteLine();
        }
        Row("Индекс", "Текст", "Статус", "Дата изменения");
        for (int i = 0; i < count; i++)
        {
            string text = todos[i].Replace('\n', ' ').Replace('\t', ' ');
            if (text.Length > 30) text = text[..30] + "...";
            Row(i.ToString(), text, completed[i] ? "Сделано" : "Не сделано", updated[i].ToString("dd.MM.yyyy HH:mm:ss"));
        }
    }

    bool TryIndex(string value, out int index)
    {
        if (int.TryParse(value, out index) && index >= 0 && index < count) return true;
        Console.WriteLine("Укажите индекс существующей задачи.");
        return false;
    }

    void Read(string value)
    {
        if (!TryIndex(value, out int index)) return;
        Console.WriteLine(todos[index]);
        Console.WriteLine(completed[index] ? "Сделано" : "Не сделано");
        Console.WriteLine(updated[index].ToString("dd.MM.yyyy HH:mm:ss"));
    }

    void Done(string value)
    {
        if (!TryIndex(value, out int index)) return;
        completed[index] = true;
        updated[index] = DateTime.Now;
    }

    void Delete(string value)
    {
        if (!TryIndex(value, out int index)) return;
        count--;
        for (int i = index; i < count; i++)
        {
            todos[i] = todos[i + 1];
            completed[i] = completed[i + 1];
            updated[i] = updated[i + 1];
        }
        todos[count] = string.Empty;
    }

    void Update(string arguments)
    {
        string[] parts = arguments.Split(' ', 2, StringSplitOptions.TrimEntries);
        if (!TryIndex(parts[0], out int index)) return;
        string text = parts.Length == 2 ? parts[1].Trim('"') : "";
        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine("Введите новый текст.");
            return;
        }
        todos[index] = text;
        updated[index] = DateTime.Now;
    }
}
