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

var profile = new Profile { FirstName = firstName, LastName = lastName, BirthYear = year };
var todos = new TodoList();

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
                todos.View(flags.Contains('i'), flags.Contains('s'), flags.Contains('d'));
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
void ShowProfile() => Console.WriteLine(profile.GetInfo());

string Quoted(string text)
{
    if (text.Length < 3 || !text.StartsWith('"') || !text.EndsWith('"') ||
        string.IsNullOrWhiteSpace(text[1..^1]))
        throw new FormatException("Введите текст в кавычках.");
    return text[1..^1];
}

void Add(string text) => todos.Add(new TodoItem(text));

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



int Index(string value)
{
    if (!int.TryParse(value, out int index) || index < 0 || index >= todos.Count)
        throw new FormatException("Нет задачи с таким индексом.");
    return index;
}

void Done(int index) => todos.GetItem(index).MarkDone();
void Update(int index, string text) => todos.GetItem(index).UpdateText(text);
void Delete(int index) => todos.Delete(index);
void Read(int index) => Console.WriteLine(todos.GetItem(index).GetFullInfo());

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
