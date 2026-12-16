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
            case "add": Add(Quoted(argsText)); break;
            case "view": View(); break;
            default: Console.WriteLine("Неизвестная команда."); break;
        }
    }
    catch (FormatException error)
    {
        Console.WriteLine(error.Message);
    }
}

void Help() => Console.WriteLine("help — справка, profile — профиль, add — добавить, view — список, exit — выход");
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
