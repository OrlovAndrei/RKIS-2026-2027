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
            case "view": View(); break;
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

void Help() => Console.WriteLine("help — справка, profile — профиль, add — добавить, view — список, done — выполнить, update — изменить, delete — удалить, exit — выход");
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

void View()
{
    for (int i = 0; i < count; i++)
        Console.WriteLine($"{i} {todos[i]} {(statuses[i] ? "сделано" : "не сделано")} {dates[i]}");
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
