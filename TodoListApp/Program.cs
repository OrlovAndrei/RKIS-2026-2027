using System.Text;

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

var profile = new Profile(firstName, lastName, birthYear);
Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");

var todos = new TodoList();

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
    Console.WriteLine(profile.GetInfo());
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

    todos.Add(new TodoItem(task));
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

    todos.View(showIndex, showStatus, showDate);
}

void ReadTask(string argument)
{
    TodoItem? item = FindTask(argument);
    if (item is not null)
    {
        Console.WriteLine(item.GetFullInfo());
    }
}

TodoItem? FindTask(string argument)
{
    if (int.TryParse(argument, out int index) && todos.GetItem(index) is TodoItem item)
    {
        return item;
    }

    Console.WriteLine("Задача с таким индексом не найдена.");
    return null;
}

void MarkDone(string argument)
{
    TodoItem? item = FindTask(argument);
    if (item is null)
    {
        return;
    }

    item.MarkDone();
    Console.WriteLine("Задача отмечена сделанной.");
}

void DeleteTask(string argument)
{
    if (int.TryParse(argument, out int index) && todos.Delete(index))
    {
        Console.WriteLine("Задача удалена.");
        return;
    }

    Console.WriteLine("Задача с таким индексом не найдена.");
}

void UpdateTask(string argument)
{
    var (indexText, rest) = SplitCommand(argument);
    TodoItem? item = FindTask(indexText);
    if (item is null)
    {
        return;
    }

    string? newText = QuotedText(rest);
    if (newText is null)
    {
        Console.WriteLine("Формат команды: update <индекс> \"текст\"");
        return;
    }

    item.UpdateText(newText);
    Console.WriteLine("Задача обновлена.");
}
