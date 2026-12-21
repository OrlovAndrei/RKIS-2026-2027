Console.WriteLine("TodoListApp — консольный список задач");

string? firstName = ReadRequiredValue("Введите имя: ");
if (firstName is null)
    return;

string? lastName = ReadRequiredValue("Введите фамилию: ");
if (lastName is null)
    return;

int? birthYear = ReadBirthYear();
if (birthYear is null)
    return;

int age = DateTime.Now.Year - birthYear.Value;
Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст — {age}.");

string?[] todos = new string?[2];
bool[] statuses = new bool[2];
DateTime[] dates = new DateTime[2];
int todoCount = 0;

while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();
    if (input is null)
        break;

    string[] commandParts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
    if (commandParts.Length == 0)
        continue;

    switch (commandParts[0].ToLowerInvariant())
    {
        case "help":
            ShowHelp();
            break;
        case "profile":
            Console.WriteLine($"{firstName} {lastName}, {birthYear.Value}");
            break;
        case "add":
            if (TryReadQuotedText(input, out string newText))
                AddTodo(ref todos, ref statuses, ref dates, ref todoCount, newText);
            else
                Console.WriteLine("Формат команды: add \"текст задачи\"");
            break;
        case "view":
            ViewTodos(todos, statuses, dates, todoCount);
            break;
        case "done":
            if (TryGetIndex(input, todoCount, out int doneIndex))
                MarkDone(statuses, dates, doneIndex);
            break;
        case "delete":
            if (TryGetIndex(input, todoCount, out int deleteIndex))
                DeleteTodo(todos, statuses, dates, ref todoCount, deleteIndex);
            break;
        case "update":
            if (TryGetIndexAndText(input, todoCount, out int updateIndex, out string updateText))
                UpdateTodo(todos, dates, updateIndex, updateText);
            break;
        case "exit":
            return;
        default:
            Console.WriteLine("Неизвестная команда. Введите help.");
            break;
    }
}

static string? ReadRequiredValue(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? value = Console.ReadLine();
        if (value is null)
            return null;

        if (!string.IsNullOrWhiteSpace(value))
            return value;

        Console.WriteLine("Значение не может быть пустым.");
    }
}

static int? ReadBirthYear()
{
    while (true)
    {
        Console.Write("Введите год рождения: ");
        string? value = Console.ReadLine();
        if (value is null)
            return null;

        if (int.TryParse(value, out int year) && year > 0 && year <= DateTime.Now.Year)
            return year;

        Console.WriteLine("Введите корректный год рождения.");
    }
}

static void AddTodo(
    ref string?[] todos,
    ref bool[] statuses,
    ref DateTime[] dates,
    ref int todoCount,
    string text)
{
    EnsureCapacity(ref todos, ref statuses, ref dates, todoCount);
    todos[todoCount] = text;
    statuses[todoCount] = false;
    dates[todoCount] = DateTime.Now;
    todoCount++;
    Console.WriteLine("Задача добавлена.");
}

static void EnsureCapacity(
    ref string?[] todos,
    ref bool[] statuses,
    ref DateTime[] dates,
    int todoCount)
{
    if (todoCount < todos.Length)
        return;

    int newLength = Math.Max(1, todos.Length * 2);
    string?[] largerTodos = new string?[newLength];
    bool[] largerStatuses = new bool[newLength];
    DateTime[] largerDates = new DateTime[newLength];

    for (int i = 0; i < todoCount; i++)
    {
        largerTodos[i] = todos[i];
        largerStatuses[i] = statuses[i];
        largerDates[i] = dates[i];
    }

    todos = largerTodos;
    statuses = largerStatuses;
    dates = largerDates;
}

static void ViewTodos(string?[] todos, bool[] statuses, DateTime[] dates, int todoCount)
{
    if (todoCount == 0)
    {
        Console.WriteLine("Список задач пуст.");
        return;
    }

    for (int i = 0; i < todoCount; i++)
    {
        string status = statuses[i] ? "сделано" : "не сделано";
        Console.WriteLine($"{i} {todos[i]} {status} {dates[i]:dd.MM.yyyy HH:mm}");
    }
}

static void MarkDone(bool[] statuses, DateTime[] dates, int index)
{
    statuses[index] = true;
    dates[index] = DateTime.Now;
    Console.WriteLine("Задача отмечена выполненной.");
}

static void DeleteTodo(
    string?[] todos,
    bool[] statuses,
    DateTime[] dates,
    ref int todoCount,
    int index)
{
    for (int i = index; i < todoCount - 1; i++)
    {
        todos[i] = todos[i + 1];
        statuses[i] = statuses[i + 1];
        dates[i] = dates[i + 1];
    }

    todoCount--;
    todos[todoCount] = null;
    statuses[todoCount] = false;
    dates[todoCount] = default;
    Console.WriteLine("Задача удалена.");
}

static void UpdateTodo(string?[] todos, DateTime[] dates, int index, string text)
{
    todos[index] = text;
    dates[index] = DateTime.Now;
    Console.WriteLine("Задача обновлена.");
}

static bool TryGetIndex(string input, int todoCount, out int index)
{
    string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length == 2 &&
        int.TryParse(parts[1], out index) &&
        index >= 0 &&
        index < todoCount)
    {
        return true;
    }

    index = -1;
    Console.WriteLine($"Укажите индекс задачи от 0 до {todoCount - 1}.");
    return false;
}

static bool TryGetIndexAndText(
    string input,
    int todoCount,
    out int index,
    out string text)
{
    string[] parts = input.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
    text = string.Empty;
    if (parts.Length == 3 &&
        int.TryParse(parts[1], out index) &&
        index >= 0 &&
        index < todoCount &&
        TryReadQuotedText(parts[2], out text))
    {
        return true;
    }

    index = -1;
    Console.WriteLine("Формат команды: update <индекс> \"новый текст\"");
    return false;
}

static bool TryReadQuotedText(string input, out string text)
{
    int firstQuote = input.IndexOf('"');
    int lastQuote = input.LastIndexOf('"');
    if (firstQuote < 0 || lastQuote <= firstQuote + 1)
    {
        text = string.Empty;
        return false;
    }

    text = input[(firstQuote + 1)..lastQuote];
    return !string.IsNullOrWhiteSpace(text);
}

static void ShowHelp()
{
    Console.WriteLine("help                 — список команд");
    Console.WriteLine("profile              — показать профиль");
    Console.WriteLine("add \"текст задачи\"   — добавить задачу");
    Console.WriteLine("view                 — показать задачи");
    Console.WriteLine("done <индекс>        — отметить задачу выполненной");
    Console.WriteLine("delete <индекс>      — удалить задачу");
    Console.WriteLine("update <индекс> \"текст\" — изменить задачу");
    Console.WriteLine("exit                 — завершить работу");
}
