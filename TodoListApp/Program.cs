string Ask(string prompt)
{
    Console.Write(prompt + " ");
    return Console.ReadLine()?.Trim() ?? "";
}

string firstName = Ask("Имя");
string lastName = Ask("Фамилия");
int year;
while (!int.TryParse(Ask("Год рождения"), out year) || year < 1 || year > DateTime.Now.Year)
{
    if (Console.IsInputRedirected && Console.In.Peek() == -1) return;
    Console.WriteLine("Проверьте год рождения.");
}

const int InitialSize = 2;
string[] todos = new string[InitialSize];
bool[] statuses = new bool[InitialSize];
DateTime[] dates = new DateTime[InitialSize];
int count = 0;

while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();
    if (input == null || input == "exit") break;
    string[] parts = input.Trim().Split(' ', 2);
    string argsText = parts.Length == 2 ? parts[1].Trim() : "";
    try
    {
        switch (parts[0])
        {
            case "help": Help(); break;
            case "profile": ShowProfile(); break;
            case "add": Add(argsText is "-m" or "--multiline" ? Multiline() : Quoted(argsText)); break;
            case "view":
                string flags = Flags(argsText);
                View(flags.Contains('i'), flags.Contains('s'), flags.Contains('d'));
                break;
            case "read": Read(Index(argsText)); break;
            case "done": Done(Index(argsText)); break;
            case "update":
                string[] values = argsText.Split(' ', 2);
                if (values.Length != 2) throw new FormatException("Нужны индекс и текст.");
                Update(Index(values[0]), Quoted(values[1].Trim()));
                break;
            case "delete": Delete(Index(argsText)); break;
            default: Console.WriteLine("Неизвестная команда."); break;
        }
    }
    catch (FormatException error)
    {
        Console.WriteLine(error.Message);
    }
}

void Help() => Console.WriteLine("""
help — справка, profile — профиль, exit — выход
add "текст" — добавить задачу
add -m или --multiline — ввод до отдельной строки !end
view — список задач. Флаги можно объединять, например view -is
-i --index — индекс, -s --status — статус, -d --update-date — дата
-a --all — все столбцы
read 0 — полный текст, done 0 — отметить выполнение
update 0 "текст" — изменить, delete 0 — удалить
""");
void ShowProfile() => Console.WriteLine($"{firstName} {lastName}, {year}");

string Quoted(string text)
{
    if (text.Length < 3 || !text.StartsWith('"') || !text.EndsWith('"') ||
        string.IsNullOrWhiteSpace(text[1..^1]))
        throw new FormatException("Введите текст в кавычках.");
    return text[1..^1];
}

void Expand()
{
    int size = count * 2;
    Array.Resize(ref todos, size);
    Array.Resize(ref statuses, size);
    Array.Resize(ref dates, size);
}

void Add(string text)
{
    if (count == todos.Length) Expand();
    todos[count] = text;
    statuses[count] = false;
    dates[count] = DateTime.Now;
    count++;
}

string Flags(string arguments)
{
    string result = "";
    foreach (string flag in arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries))
    {
        result += flag switch
        {
            "--index" => "i",
            "--status" => "s",
            "--update-date" => "d",
            "--all" => "a",
            _ when flag.StartsWith('-') && flag.Length > 1 &&
                flag[1..].All(c => "isda".Contains(c)) => flag[1..],
            _ => throw new FormatException("Неизвестный флаг.")
        };
    }
    return result.Contains('a') ? "isd" : result;
}

void View(bool showIndex, bool showDone, bool showDate)
{
    void Row(string index, string text, string status, string date)
    {
        if (showIndex) Console.Write($"{index,-7}");
        Console.Write($"{text,-35}");
        if (showDone) Console.Write($"{status,-15}");
        if (showDate) Console.Write(date);
        Console.WriteLine();
    }

    Row("Индекс", "Задача", "Статус", "Изменено");
    for (int i = 0; i < count; i++)
    {
        string text = todos[i].Replace('\n', ' ').Replace('\t', ' ');
        if (text.Length > 30) text = text[..30] + "...";
        Row(i.ToString(), text, statuses[i] ? "выполнена" : "не выполнена", dates[i].ToString("dd.MM.yyyy HH:mm:ss"));
    }
}

int Index(string value)
{
    if (!int.TryParse(value, out int index) || index < 0 || index >= count)
        throw new FormatException("Нет задачи с таким индексом.");
    return index;
}

void Done(int index)
{
    statuses[index] = true;
    dates[index] = DateTime.Now;
}

void Update(int index, string text)
{
    todos[index] = text;
    dates[index] = DateTime.Now;
}

void Delete(int index)
{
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

string Multiline()
{
    var lines = new List<string>();
    while (true)
    {
        Console.Write("> ");
        string? line = Console.ReadLine();
        if (line == null) throw new FormatException("Ввод прерван.");
        if (line == "!end") break;
        lines.Add(line);
    }
    string text = string.Join("\n", lines);
    if (string.IsNullOrWhiteSpace(text)) throw new FormatException("Пустая задача.");
    return text;
}

void Read(int index)
{
    Console.WriteLine(todos[index]);
    Console.WriteLine(statuses[index] ? "выполнена" : "не выполнена");
    Console.WriteLine(dates[index]);
}
