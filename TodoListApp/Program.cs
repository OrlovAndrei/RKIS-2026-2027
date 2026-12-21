using System.Text;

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
            if (IsMultilineAdd(input))
                AddMultilineTodo(ref todos, ref statuses, ref dates, ref todoCount);
            else if (TryReadQuotedText(input, out string newText))
                AddTodo(ref todos, ref statuses, ref dates, ref todoCount, newText);
            else
                Console.WriteLine("Формат команды: add \"текст задачи\"");
            break;
        case "view":
            if (TryParseViewFlags(input, out bool showIndex, out bool showStatus, out bool showDate))
                ViewTodos(todos, statuses, dates, todoCount, showIndex, showStatus, showDate);
            else
                Console.WriteLine("Неизвестный флаг команды view.");
            break;
        case "read":
            if (TryGetIndex(input, todoCount, out int readIndex))
                ReadTodo(todos, statuses, dates, readIndex);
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

static bool IsMultilineAdd(string input)
{
    string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    return parts.Length == 2 &&
        parts[0].Equals("add", StringComparison.OrdinalIgnoreCase) &&
        parts[1] is "--multiline" or "--multi-line" or "-m";
}

static void AddMultilineTodo(
    ref string?[] todos,
    ref bool[] statuses,
    ref DateTime[] dates,
    ref int todoCount)
{
    Console.WriteLine("Введите строки задачи. Для завершения введите !end.");
    StringBuilder text = new();

    while (true)
    {
        Console.Write("> ");
        string? line = Console.ReadLine();
        if (line is null)
            return;

        if (line == "!end")
            break;

        if (text.Length > 0)
            text.Append('\n');

        text.Append(line);
    }

    if (string.IsNullOrWhiteSpace(text.ToString()))
    {
        Console.WriteLine("Пустую задачу добавить нельзя.");
        return;
    }

    AddTodo(ref todos, ref statuses, ref dates, ref todoCount, text.ToString());
}

static bool TryParseViewFlags(
    string input,
    out bool showIndex,
    out bool showStatus,
    out bool showDate)
{
    showIndex = false;
    showStatus = false;
    showDate = false;

    string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    for (int i = 1; i < parts.Length; i++)
    {
        string flag = parts[i];
        if (flag == "--all" || flag == "-a")
        {
            showIndex = true;
            showStatus = true;
            showDate = true;
            continue;
        }

        if (flag == "--index" || flag == "-i")
        {
            showIndex = true;
            continue;
        }

        if (flag == "--status" || flag == "-s")
        {
            showStatus = true;
            continue;
        }

        if (flag == "--update-date" || flag == "-d")
        {
            showDate = true;
            continue;
        }

        if (flag.Length > 1 && flag[0] == '-')
        {
            for (int j = 1; j < flag.Length; j++)
            {
                switch (flag[j])
                {
                    case 'i':
                        showIndex = true;
                        break;
                    case 's':
                        showStatus = true;
                        break;
                    case 'd':
                        showDate = true;
                        break;
                    case 'a':
                        showIndex = true;
                        showStatus = true;
                        showDate = true;
                        break;
                    default:
                        return false;
                }
            }

            continue;
        }

        return false;
    }

    return true;
}

static void ViewTodos(
    string?[] todos,
    bool[] statuses,
    DateTime[] dates,
    int todoCount,
    bool showIndex,
    bool showStatus,
    bool showDate)
{
    if (todoCount == 0)
    {
        Console.WriteLine("Список задач пуст.");
        return;
    }

    List<string> headers = new();
    if (showIndex)
        headers.Add("Индекс");
    headers.Add("Текст задачи");
    if (showStatus)
        headers.Add("Статус");
    if (showDate)
        headers.Add("Дата изменения");

    List<string[]> rows = new();
    for (int i = 0; i < todoCount; i++)
    {
        List<string> row = new();
        if (showIndex)
            row.Add(i.ToString());
        row.Add(GetTextPreview(todos[i]!));
        if (showStatus)
            row.Add(statuses[i] ? "сделано" : "не сделано");
        if (showDate)
            row.Add(dates[i].ToString("dd.MM.yyyy HH:mm"));
        rows.Add(row.ToArray());
    }

    int[] widths = new int[headers.Count];
    for (int i = 0; i < headers.Count; i++)
        widths[i] = headers[i].Length;

    foreach (string[] row in rows)
    {
        for (int i = 0; i < row.Length; i++)
            widths[i] = Math.Max(widths[i], row[i].Length);
    }

    Console.WriteLine(BuildTableBorder(widths));
    Console.WriteLine(BuildTableRow(headers, widths));
    Console.WriteLine(BuildTableBorder(widths));
    foreach (string[] row in rows)
        Console.WriteLine(BuildTableRow(row, widths));
    Console.WriteLine(BuildTableBorder(widths));
}

static void ReadTodo(string?[] todos, bool[] statuses, DateTime[] dates, int index)
{
    string status = statuses[index] ? "сделано" : "не сделано";
    Console.WriteLine($"Текст: {todos[index]}");
    Console.WriteLine($"Статус: {status}");
    Console.WriteLine($"Дата изменения: {dates[index]:dd.MM.yyyy HH:mm}");
}

static string GetTextPreview(string text)
{
    const int previewLength = 30;
    string singleLineText = text.Replace('\r', ' ').Replace('\n', ' ');
    return singleLineText.Length <= previewLength
        ? singleLineText
        : singleLineText[..previewLength] + "...";
}

static string BuildTableBorder(int[] widths)
{
    StringBuilder border = new();
    foreach (int width in widths)
        border.Append('+').Append('-', width + 2);

    return border.Append('+').ToString();
}

static string BuildTableRow(IReadOnlyList<string> cells, int[] widths)
{
    StringBuilder row = new();
    for (int i = 0; i < cells.Count; i++)
        row.Append("| ").Append(cells[i].PadRight(widths[i])).Append(' ');

    return row.Append('|').ToString();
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
    Console.WriteLine("add \"текст\"          — добавить задачу");
    Console.WriteLine("add --multiline      — добавить многострочную задачу (конец: !end)");
    Console.WriteLine("view [-i] [-s] [-d]  — показать задачи с выбранными столбцами");
    Console.WriteLine("read <индекс>        — показать задачу полностью");
    Console.WriteLine("done <индекс>        — отметить задачу выполненной");
    Console.WriteLine("delete <индекс>      — удалить задачу");
    Console.WriteLine("update <индекс> \"текст\" — изменить задачу");
    Console.WriteLine("exit                 — завершить работу");
}
