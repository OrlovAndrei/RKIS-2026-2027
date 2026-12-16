Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Работу выполнил Балтабаев, группа ИСИТ-2122");


const int StartSize = 2;
const int Growth = 2;
string[] todos = new string[StartSize];
bool[] statuses = new bool[StartSize];
DateTime[] dates = new DateTime[StartSize];
int count = 0;
string firstName = ReadName("Имя");
string lastName = ReadName("Фамилия");
int birthYear = ReadYear();
Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {DateTime.Now.Year - birthYear}");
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
        case "profile": Profile(); break;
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

void Profile()
{
    Console.WriteLine($"{firstName} {lastName}, {birthYear}");
}

void Grow()
{
    int size = todos.Length * Growth;
    Array.Resize(ref todos, size);
    Array.Resize(ref statuses, size);
    Array.Resize(ref dates, size);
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
    if (count == todos.Length) Grow();
    todos[count] = text;
    statuses[count] = false;
    dates[count] = DateTime.Now;
    count++;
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
    ShowTable(all || flags.Contains('i'), all || flags.Contains('s'), all || flags.Contains('d'));
}

void ShowTable(bool showIndex, bool showStatus, bool showDate)
{
    if (count == 0)
    {
        Console.WriteLine("Список пуст");
        return;
    }
    PrintRow("№", "Задача", "Статус", "Изменена");
    for (int i = 0; i < count; i++)
    {
        string preview = todos[i].Replace('\n', ' ');
        if (preview.Length > 30) preview = preview[..30] + "...";
        PrintRow((i + 1).ToString(), preview, State(i), dates[i].ToString("dd.MM.yyyy HH:mm"));
    }

    void PrintRow(string number, string text, string status, string date)
    {
        string row = "";
        if (showIndex) row += number.PadRight(5);
        row += text.PadRight(35);
        if (showStatus) row += status.PadRight(18);
        if (showDate) row += date;
        Console.WriteLine(row.TrimEnd());
    }
}

string State(int i)
{
    return statuses[i] ? "Выполнена" : "Не выполнена";
}

int Index(string value)
{
    if (int.TryParse(value, out int number) && number >= 1 && number <= count)
        return number - 1;
    Console.WriteLine("Нет задачи с таким номером");
    return -1;
}

void Done(int i)
{
    if (i < 0) return;
    statuses[i] = true;
    dates[i] = DateTime.Now;
    Console.WriteLine("Задача выполнена");
}

void Delete(int i)
{
    if (i < 0) return;
    for (int j = i; j < count - 1; j++)
    {
        todos[j] = todos[j + 1];
        statuses[j] = statuses[j + 1];
        dates[j] = dates[j + 1];
    }
    count--;
    todos[count] = "";
    statuses[count] = false;
    dates[count] = default;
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
    todos[i] = text;
    dates[i] = DateTime.Now;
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
