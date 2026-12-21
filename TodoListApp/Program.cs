using System.Text;
using TodoListApp;

Console.WriteLine("TodoListApp — консольный список задач");

Profile? profile = ReadProfile();
if (profile is null)
    return;

Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}.");
TodoList todoList = new();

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
            Console.WriteLine(profile.GetInfo());
            break;
        case "add":
            if (IsMultilineAdd(input))
                AddMultilineTodo(todoList);
            else if (TryReadQuotedText(input, out string newText))
                AddTodo(todoList, newText);
            else
                Console.WriteLine("Формат команды: add \"текст задачи\"");
            break;
        case "view":
            if (TryParseViewFlags(input, out bool showIndex, out bool showDone, out bool showDate))
                todoList.View(showIndex, showDone, showDate);
            else
                Console.WriteLine("Неизвестный флаг команды view.");
            break;
        case "read":
            if (TryGetIndex(input, todoList, out int readIndex))
                Console.WriteLine(todoList.GetItem(readIndex).GetFullInfo());
            break;
        case "done":
            if (TryGetIndex(input, todoList, out int doneIndex))
                todoList.GetItem(doneIndex).MarkDone();
            break;
        case "delete":
            if (TryGetIndex(input, todoList, out int deleteIndex))
                todoList.Delete(deleteIndex);
            break;
        case "update":
            if (TryGetIndexAndText(input, todoList, out int updateIndex, out string updateText))
                todoList.GetItem(updateIndex).UpdateText(updateText);
            break;
        case "exit":
            return;
        default:
            Console.WriteLine("Неизвестная команда. Введите help.");
            break;
    }
}

static Profile? ReadProfile()
{
    string? firstName = ReadRequiredValue("Введите имя: ");
    if (firstName is null)
        return null;

    string? lastName = ReadRequiredValue("Введите фамилию: ");
    if (lastName is null)
        return null;

    int? birthYear = ReadBirthYear();
    return birthYear is null ? null : new Profile(firstName, lastName, birthYear.Value);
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

static void AddTodo(TodoList todoList, string text)
{
    todoList.Add(new TodoItem(text));
    Console.WriteLine("Задача добавлена.");
}

static void AddMultilineTodo(TodoList todoList)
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

    AddTodo(todoList, text.ToString());
}

static bool IsMultilineAdd(string input)
{
    string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    return parts.Length == 2 &&
        parts[0].Equals("add", StringComparison.OrdinalIgnoreCase) &&
        parts[1] is "--multiline" or "--multi-line" or "-m";
}

static bool TryParseViewFlags(
    string input,
    out bool showIndex,
    out bool showDone,
    out bool showDate)
{
    showIndex = false;
    showDone = false;
    showDate = false;

    string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    for (int i = 1; i < parts.Length; i++)
    {
        string flag = parts[i];
        if (flag == "--all" || flag == "-a")
        {
            showIndex = true;
            showDone = true;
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
            showDone = true;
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
                        showDone = true;
                        break;
                    case 'd':
                        showDate = true;
                        break;
                    case 'a':
                        showIndex = true;
                        showDone = true;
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

static bool TryGetIndex(string input, TodoList todoList, out int index)
{
    string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length == 2 &&
        int.TryParse(parts[1], out index) &&
        index >= 0 &&
        index < todoList.Count)
    {
        return true;
    }

    index = -1;
    Console.WriteLine($"Укажите индекс задачи от 0 до {todoList.Count - 1}.");
    return false;
}

static bool TryGetIndexAndText(
    string input,
    TodoList todoList,
    out int index,
    out string text)
{
    string[] parts = input.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
    text = string.Empty;
    if (parts.Length == 3 &&
        int.TryParse(parts[1], out index) &&
        index >= 0 &&
        index < todoList.Count &&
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
