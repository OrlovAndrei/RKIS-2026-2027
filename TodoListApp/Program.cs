Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Работу выполнил Балтабаев, группа ИСИТ-2122");


TodoList list = new TodoList();
Profile profile = new Profile(ReadName("Имя"), ReadName("Фамилия"), ReadYear());
Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");
Help();
while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();
    if (input == null) break;
    string[] parts = input.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length == 0) continue;
    string argsText = parts.Length == 2 ? parts[1].Trim() : "";
    switch (parts[0].ToLowerInvariant())
    {
        case "exit": return;
        case "help": Help(); break;
        case "profile": Console.WriteLine(profile.GetInfo()); break;
        case "add": Add(argsText); break;
        case "view": View(argsText); break;
        case "done": Done(Index(argsText)); break;
        case "delete": Delete(Index(argsText)); break;
        case "update": Update(argsText); break;
        case "read": Read(Index(argsText)); break;
        default: Console.WriteLine("Неизвестная команда. Введите help."); break;
    }
}

string ReadName(string label)
{
    while (true)
    {
        Console.Write(label + ": ");
        string? value = Console.ReadLine();
        if (value == null) Environment.Exit(0);
        if (!string.IsNullOrWhiteSpace(value)) return value.Trim();
    }
}

int ReadYear()
{
    while (true)
    {
        Console.Write("Год рождения: ");
        string? value = Console.ReadLine();
        if (value == null) Environment.Exit(0);
        if (int.TryParse(value, out int year) && year >= 1 && year <= DateTime.Now.Year)
            return year;
        Console.WriteLine("Проверьте год рождения");
    }
}

void Help()
{
    Console.WriteLine("add \"текст\" — добавить задачу, view — список");
    Console.WriteLine("add -m или --multiline — ввод нескольких строк до !end");
    Console.WriteLine("done N — отметить выполненной");
    Console.WriteLine("delete N — удалить задачу");
    Console.WriteLine("update N \"текст\" — изменить задачу");
    Console.WriteLine("view -i (--index), -s (--status), -d (--update-date), -a (--all). Пример: view -is");
    Console.WriteLine("read N — полный текст, статус и дата");
    Console.WriteLine("profile — профиль, help — справка, exit — выход");
}

void Add(string text)
{
    if (text == "-m" || text == "--multiline" || text == "--multi-line")
        text = ReadLines();
    else
        text = text.Trim('"').Trim();
    if (string.IsNullOrWhiteSpace(text))
    {
        Console.WriteLine("Введите текст задачи");
        return;
    }

    list.Add(new TodoItem(text));
    Console.WriteLine("Задача добавлена");
}

void View(string options)
{
    string flags = "";
    foreach (string part in options.Split(' ', StringSplitOptions.RemoveEmptyEntries))
    {
        switch (part)
        {
            case "--index": flags += "i"; break;
            case "--status": flags += "s"; break;
            case "--update-date": flags += "d"; break;
            case "--all": flags += "a"; break;
            default:
                if (!part.StartsWith('-') || part.Length == 1 || part[1..].Any(c => !"isda".Contains(c)))
                {
                    Console.WriteLine("Неизвестный флаг view");
                    return;
                }
                flags += part[1..];
                break;
        }
    }
    bool all = flags.Contains('a');
    list.View(all || flags.Contains('i'), all || flags.Contains('s'), all || flags.Contains('d'));
}

int Index(string value)
{
    if (int.TryParse(value, out int number) && number >= 1 && number <= list.Count)
        return number - 1;
    Console.WriteLine("Нет задачи с таким номером");
    return -1;
}

void Done(int i)
{
    if (i < 0) return;
    list.GetItem(i)!.MarkDone();
    Console.WriteLine("Задача выполнена");
}

void Delete(int i)
{
    if (i < 0) return;
    list.Delete(i);
    Console.WriteLine("Задача удалена");
}

void Update(string value)
{
    string[] fields = value.Split(' ', 2);
    int i = Index(fields[0]);
    if (i < 0) return;
    string text = fields.Length == 2 ? fields[1].Trim(' ', '"') : "";
    if (text == "")
    {
        Console.WriteLine("Введите новый текст");
        return;
    }

    list.GetItem(i)!.UpdateText(text);
    Console.WriteLine("Текст изменён");
}

string ReadLines()
{
    Console.WriteLine("Вводите текст. Для завершения введите !end на отдельной строке.");
    var lines = new List<string>();
    while (true)
    {
        string? line = Console.ReadLine();
        if (line == null || line == "!end") break;
        lines.Add(line);
    }
    return string.Join("\n", lines);
}

void Read(int i)
{
    if (i < 0) return;
    Console.WriteLine(todos[i]);
    Console.WriteLine($"Статус: {State(i)}");
    Console.WriteLine($"Изменена: {dates[i]:dd.MM.yyyy HH:mm}");
}

void Read(int i)
{
    if (i >= 0) Console.WriteLine(list.GetItem(i)!.GetFullInfo());
}
