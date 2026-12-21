using System.Text;

const int InitialCapacity = 2;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Литовченко Глеб, группа 2122");

Console.Write("Имя: ");
string firstName = Console.ReadLine()?.Trim() ?? "";
Console.Write("Фамилия: ");
string lastName = Console.ReadLine()?.Trim() ?? "";
if (firstName.Length == 0 || lastName.Length == 0)
{
    Console.WriteLine("Нужно ввести имя и фамилию.");
    return;
}

int currentYear = DateTime.Now.Year;
Console.Write("Год рождения: ");
if (!int.TryParse(Console.ReadLine(), out int birthYear) || birthYear < 1 || birthYear > currentYear)
{
    Console.WriteLine("Введите корректный год рождения.");
    return;
}

Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {currentYear - birthYear}");

string?[] todos = new string?[InitialCapacity];
bool[] statuses = new bool[InitialCapacity];
DateTime[] dates = new DateTime[InitialCapacity];
int taskCount = 0;

while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();
    if (input is null)
    {
        return;
    }

    var (command, argument) = SplitCommand(input);
    switch (command.ToLowerInvariant())
    {
        case "exit":
            return;
        case "help":
            PrintHelp();
            break;
        case "profile":
            ShowProfile();
            break;
        case "add":
            AddTask(argument);
            break;
        case "view":
            ShowTasks(argument);
            break;
        case "read":
            ReadTask(argument);
            break;
        case "done":
            MarkDone(argument);
            break;
        case "delete":
            DeleteTask(argument);
            break;
        case "update":
            UpdateTask(argument);
            break;
        case "":
            break;
        default:
            Console.WriteLine("Неизвестная команда. Введите help.");
            break;
    }
}

static (string First, string Remainder) SplitCommand(string input)
{
    string[] parts = input.Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    return (parts.ElementAtOrDefault(0) ?? "", parts.ElementAtOrDefault(1) ?? "");
}

static string? QuotedText(string input)
{
    return input.Length >= 2 && input[0] == '"' && input[^1] == '"' && !string.IsNullOrWhiteSpace(input[1..^1])
        ? input[1..^1]
        : null;
}

static void PrintHelp()
{
    Console.WriteLine("help — показать команды");
    Console.WriteLine("profile — показать профиль");
    Console.WriteLine("add \"текст\" | add --multiline (-m) — добавить задачу");
    Console.WriteLine("view [-isda] — показать задачи с индексом, статусом, датой или всеми полями");
    Console.WriteLine("read <индекс> — показать полную задачу");
    Console.WriteLine("done <индекс> — отметить задачу сделанной");
    Console.WriteLine("delete <индекс> — удалить задачу");
    Console.WriteLine("update <индекс> \"текст\" — изменить задачу");
    Console.WriteLine("exit — выйти");
}

void ShowProfile()
{
    Console.WriteLine($"{firstName} {lastName}, {birthYear}");
}

void AddTask(string argument)
{
    bool multiline = argument.ToLowerInvariant() is "--multiline" or "--multi-line" or "-m";
    string? task = multiline ? ReadMultiline() : QuotedText(argument);
    if (string.IsNullOrWhiteSpace(task))
    {
        Console.WriteLine(multiline ? "Многострочная задача не добавлена." : "Формат команды: add \"текст\"");
        return;
    }

    EnsureCapacity();
    todos[taskCount] = task;
    statuses[taskCount] = false;
    dates[taskCount] = DateTime.Now;
    taskCount++;
    Console.WriteLine("Задача добавлена.");
}

static string? ReadMultiline()
{
    Console.WriteLine("Введите текст задачи. Завершите строкой !end.");
    var text = new StringBuilder();
    bool firstLine = true;
    while (true)
    {
        Console.Write("| ");
        string? line = Console.ReadLine();
        if (line is null)
        {
            return null;
        }

        if (line == "!end")
        {
            return text.ToString();
        }

        if (!firstLine)
        {
            text.Append('\n');
        }

        text.Append(line);
        firstLine = false;
    }
}

void ShowTasks(string argument)
{
    bool showIndex = false;
    bool showStatus = false;
    bool showDate = false;
    string[] flags = argument.ToLowerInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
    foreach (string flag in flags)
    {
        string options = flag switch
        {
            "--index" => "i",
            "--status" => "s",
            "--update-date" => "d",
            "--all" => "a",
            _ when flag.Length > 1 && flag[0] == '-' => flag[1..],
            _ => "?"
        };

        foreach (char option in options)
        {
            switch (option)
            {
                case 'i': showIndex = true; break;
                case 's': showStatus = true; break;
                case 'd': showDate = true; break;
                case 'a': showIndex = showStatus = showDate = true; break;
                default:
                    Console.WriteLine($"Неизвестный флаг команды view: {flag}");
                    return;
            }
        }
    }

    if (taskCount == 0)
    {
        Console.WriteLine("Список задач пуст.");
        return;
    }

    TaskTable.PrintRow("Задача", showIndex ? "Индекс" : null, showStatus ? "Статус" : null, showDate ? "Дата изменения" : null);
    for (int index = 0; index < taskCount; index++)
    {
        TaskTable.PrintRow(
            TaskTable.Preview(todos[index] ?? ""),
            showIndex ? index.ToString() : null,
            showStatus ? (statuses[index] ? "выполнена" : "не выполнена") : null,
            showDate ? dates[index].ToString(TaskTable.DateFormat) : null);
    }
}

void EnsureCapacity()
{
    if (taskCount < todos.Length)
    {
        return;
    }

    int newCapacity = todos.Length * 2;
    Array.Resize(ref todos, newCapacity);
    Array.Resize(ref statuses, newCapacity);
    Array.Resize(ref dates, newCapacity);
}

void ReadTask(string argument)
{
    if (!TryGetIndex(argument, out int index))
    {
        return;
    }

    Console.WriteLine(todos[index]);
    Console.WriteLine(statuses[index] ? "Статус: выполнена" : "Статус: не выполнена");
    Console.WriteLine($"Дата изменения: {dates[index].ToString(TaskTable.DateFormat)}");
}

bool TryGetIndex(string argument, out int index)
{
    if (int.TryParse(argument, out index) && index >= 0 && index < taskCount)
    {
        return true;
    }

    Console.WriteLine("Задача с таким индексом не найдена.");
    return false;
}

void MarkDone(string argument)
{
    if (!TryGetIndex(argument, out int index))
    {
        return;
    }

    statuses[index] = true;
    dates[index] = DateTime.Now;
    Console.WriteLine("Задача отмечена сделанной.");
}

void DeleteTask(string argument)
{
    if (!TryGetIndex(argument, out int index))
    {
        return;
    }

    int trailingCount = taskCount - index - 1;
    Array.Copy(todos, index + 1, todos, index, trailingCount);
    Array.Copy(statuses, index + 1, statuses, index, trailingCount);
    Array.Copy(dates, index + 1, dates, index, trailingCount);
    taskCount--;
    todos[taskCount] = null;
    statuses[taskCount] = false;
    dates[taskCount] = default;
    Console.WriteLine("Задача удалена.");
}

void UpdateTask(string argument)
{
    var (indexText, rest) = SplitCommand(argument);
    if (!TryGetIndex(indexText, out int index))
    {
        return;
    }

    string? newText = QuotedText(rest);
    if (newText is null)
    {
        Console.WriteLine("Формат команды: update <индекс> \"текст\"");
        return;
    }

    todos[index] = newText;
    dates[index] = DateTime.Now;
    Console.WriteLine("Задача обновлена.");
}
