using System.Globalization;
using System.Text;

internal static class Program
{
    private const int InitialCapacity = 2;
    private const int CapacityMultiplier = 2;
    private const string IndexError = "Задача с таким номером не найдена.";

    private static string?[] todos = new string?[InitialCapacity];
    private static bool[] statuses = new bool[InitialCapacity];
    private static DateTime[] dates = new DateTime[InitialCapacity];
    private static int taskCount;

    private static void Main()
    {
        Console.WriteLine("TodoListApp — список задач");
        if (!ConsoleInput.TryReadProfile(out string firstName, out string lastName, out int birthYear))
        {
            return;
        }

        Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {DateTime.Now.Year - birthYear}");
        Console.WriteLine("Введите help, чтобы увидеть список команд.");

        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line is null)
            {
                break;
            }

            var (command, arguments) = CommandArguments.SplitCommand(line);
            if (command.Length == 0)
            {
                continue;
            }

            if (command == "exit")
            {
                Exit();
                break;
            }

            switch (command)
            {
                case "help": ShowHelp(); break;
                case "profile": ShowProfile(firstName, lastName, birthYear); break;
                case "add": AddTask(arguments); break;
                case "view": ViewTasks(arguments); break;
                case "read": ReadTask(arguments); break;
                case "done": CompleteTask(arguments); break;
                case "delete": DeleteTask(arguments); break;
                case "update": UpdateTask(arguments); break;
                default: Console.WriteLine("Неизвестная команда. Введите help."); break;
            }
        }
    }

    private static void ShowHelp()
    {
        Console.WriteLine("help — показать список команд");
        Console.WriteLine("profile — показать данные пользователя");
        Console.WriteLine("add \"текст задачи\" — добавить задачу");
        Console.WriteLine("add --multiline | -m — ввести многострочную задачу до строки !end");
        Console.WriteLine("view — показать текст задач в таблице");
        Console.WriteLine("  --index | -i — номер, --status | -s — статус");
        Console.WriteLine("  --update-date | -d — дата, --all | -a — все колонки");
        Console.WriteLine("  Короткие флаги можно объединять, например view -is");
        Console.WriteLine("read <idx> — показать полный текст, статус и дату");
        Console.WriteLine("done <idx> — отметить задачу сделанной");
        Console.WriteLine("delete <idx> — удалить задачу");
        Console.WriteLine("update <idx> \"новый текст\" — изменить текст задачи");
        Console.WriteLine("exit — выйти из программы");
    }

    private static void ShowProfile(string firstName, string lastName, int birthYear)
    {
        Console.WriteLine($"{firstName} {lastName}, {birthYear}");
    }

    private static void AddTask(string arguments)
    {
        string? text;
        if (CommandArguments.IsMultiline(arguments))
        {
            text = ConsoleInput.ReadMultiline();
        }
        else if (CommandArguments.TryReadText(arguments, out string singleLine))
        {
            text = singleLine;
        }
        else
        {
            Console.WriteLine("Формат: add \"текст задачи\" или add --multiline");
            return;
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine("Задача не добавлена. Нужен непустой текст и строка !end для окончания многострочного ввода.");
            return;
        }

        ExpandTaskArrays();
        todos[taskCount] = text;
        statuses[taskCount] = false;
        dates[taskCount] = DateTime.Now;
        taskCount++;
        Console.WriteLine("Задача добавлена.");
    }

    private static void ViewTasks(string arguments)
    {
        if (!CommandArguments.TryReadViewFlags(arguments, out bool showIndex, out bool showStatus, out bool showDate))
        {
            Console.WriteLine("Неизвестный флаг команды view. Введите help.");
            return;
        }

        if (taskCount == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        TodoDisplay.WriteHeader(showIndex, showStatus, showDate);
        for (int index = 0; index < taskCount; index++)
        {
            TodoDisplay.WriteRow(
                (index + 1).ToString(),
                TodoDisplay.ShortText(todos[index] ?? ""),
                TodoDisplay.Status(statuses[index]),
                TodoDisplay.Date(dates[index]),
                showIndex, showStatus, showDate);
        }
    }

    private static void ReadTask(string arguments)
    {
        if (!TryFindTask(arguments, out int index))
        {
            Console.WriteLine(IndexError);
            return;
        }

        Console.WriteLine(todos[index]);
        Console.WriteLine($"Статус: {TodoDisplay.Status(statuses[index])}");
        Console.WriteLine($"Дата последнего изменения: {TodoDisplay.Date(dates[index])}");
    }

    private static void CompleteTask(string arguments)
    {
        if (!TryFindTask(arguments, out int index))
        {
            Console.WriteLine(IndexError);
            return;
        }

        statuses[index] = true;
        dates[index] = DateTime.Now;
        Console.WriteLine("Задача сделана.");
    }

    private static void DeleteTask(string arguments)
    {
        if (!TryFindTask(arguments, out int index))
        {
            Console.WriteLine(IndexError);
            return;
        }

        for (int nextIndex = index + 1; nextIndex < taskCount; nextIndex++)
        {
            todos[nextIndex - 1] = todos[nextIndex];
            statuses[nextIndex - 1] = statuses[nextIndex];
            dates[nextIndex - 1] = dates[nextIndex];
        }

        taskCount--;
        todos[taskCount] = null;
        statuses[taskCount] = false;
        dates[taskCount] = default;
        Console.WriteLine("Задача удалена.");
    }

    private static void UpdateTask(string arguments)
    {
        if (!CommandArguments.TryReadUpdate(arguments, out int index, out string text))
        {
            Console.WriteLine("Формат: update <idx> \"новый текст\"");
            return;
        }

        if (index >= taskCount)
        {
            Console.WriteLine(IndexError);
            return;
        }

        todos[index] = text;
        dates[index] = DateTime.Now;
        Console.WriteLine("Задача обновлена.");
    }

    private static void Exit()
    {
        Console.WriteLine("До свидания!");
    }

    private static void ExpandTaskArrays()
    {
        if (taskCount < todos.Length)
        {
            return;
        }

        int newCapacity = todos.Length * CapacityMultiplier;
        var newTodos = new string?[newCapacity];
        var newStatuses = new bool[newCapacity];
        var newDates = new DateTime[newCapacity];

        for (int index = 0; index < taskCount; index++)
        {
            newTodos[index] = todos[index];
            newStatuses[index] = statuses[index];
            newDates[index] = dates[index];
        }

        todos = newTodos;
        statuses = newStatuses;
        dates = newDates;
    }

    private static bool TryFindTask(string argument, out int index)
    {
        return CommandArguments.TryReadIndex(argument, out index) && index < taskCount;
    }
}

internal static class CommandArguments
{
    internal static (string Command, string Arguments) SplitCommand(string input)
    {
        string[] parts = input.Trim().Split(
            (char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries);

        return parts.Length switch
        {
            0 => ("", ""),
            1 => (parts[0].ToLowerInvariant(), ""),
            _ => (parts[0].ToLowerInvariant(), parts[1].Trim())
        };
    }

    internal static bool IsMultiline(string arguments)
    {
        return arguments is "--multiline" or "--multi-line" or "-m";
    }

    internal static bool TryReadText(string arguments, out string text)
    {
        text = "";
        if (arguments.Length < 2 || arguments[0] != '"' || arguments[^1] != '"')
        {
            return false;
        }

        text = arguments[1..^1];
        return !string.IsNullOrWhiteSpace(text);
    }

    internal static bool TryReadIndex(string arguments, out int index)
    {
        index = -1;
        if (!int.TryParse(arguments, out int number) || number < 1)
        {
            return false;
        }

        index = number - 1;
        return true;
    }

    internal static bool TryReadUpdate(string arguments, out int index, out string text)
    {
        index = -1;
        text = "";
        string[] parts = arguments.Split(
            (char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries);

        return parts.Length == 2
            && TryReadIndex(parts[0], out index)
            && TryReadText(parts[1].Trim(), out text);
    }

    internal static bool TryReadViewFlags(
        string arguments, out bool showIndex, out bool showStatus, out bool showDate)
    {
        showIndex = false;
        showStatus = false;
        showDate = false;

        foreach (string flag in arguments.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            string flags = flag switch
            {
                "--index" => "i",
                "--status" => "s",
                "--update-date" => "d",
                "--all" => "a",
                _ when flag.Length > 1 && flag[0] == '-' && flag[1] != '-' => flag[1..],
                _ => ""
            };

            if (flags.Length == 0)
            {
                return false;
            }

            foreach (char option in flags)
            {
                switch (option)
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
                        showIndex = showStatus = showDate = true;
                        break;
                    default:
                        return false;
                }
            }
        }

        return true;
    }
}

internal static class ConsoleInput
{
    internal static bool TryReadProfile(out string firstName, out string lastName, out int birthYear)
    {
        firstName = ReadName("Введите имя: ") ?? "";
        lastName = "";
        birthYear = 0;
        if (firstName.Length == 0)
        {
            return false;
        }

        lastName = ReadName("Введите фамилию: ") ?? "";
        if (lastName.Length == 0)
        {
            return false;
        }

        while (true)
        {
            Console.Write("Введите год рождения: ");
            string? line = Console.ReadLine();
            if (line is null)
            {
                return false;
            }

            if (int.TryParse(line, out birthYear) && birthYear > 0 && birthYear <= DateTime.Now.Year)
            {
                return true;
            }

            Console.WriteLine("Введите корректный год рождения.");
        }
    }

    internal static string? ReadMultiline()
    {
        var text = new StringBuilder();
        bool firstLine = true;
        Console.WriteLine("Введите текст задачи. Для окончания введите !end.");
        while (true)
        {
            Console.Write("> ");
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

    private static string? ReadName(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? name = Console.ReadLine();
            if (name is null)
            {
                return null;
            }

            if (!string.IsNullOrWhiteSpace(name))
            {
                return name.Trim();
            }

            Console.WriteLine("Это поле не должно быть пустым.");
        }
    }
}

internal static class TodoDisplay
{
    private const int PreviewLength = 30;
    private const int IndexWidth = 6;
    private const int TextWidth = 33;
    private const int StatusWidth = 13;
    private const string DateFormat = "yyyy-MM-dd HH:mm:ss";

    internal static string ShortText(string text)
    {
        string oneLine = text.Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');
        int[] characterStarts = StringInfo.ParseCombiningCharacters(oneLine);
        return characterStarts.Length > PreviewLength
            ? oneLine[..characterStarts[PreviewLength]] + "..."
            : oneLine;
    }

    internal static string Status(bool done) => done ? "выполнена" : "не выполнена";

    internal static string Date(DateTime value) =>
        value.ToString(DateFormat, CultureInfo.InvariantCulture);

    internal static void WriteHeader(bool showIndex, bool showStatus, bool showDate) =>
        WriteRow("Индекс", "Текст задачи", "Статус", "Дата изменения", showIndex, showStatus, showDate);

    internal static void WriteRow(
        string index, string text, string status, string date,
        bool showIndex, bool showStatus, bool showDate)
    {
        if (showIndex)
        {
            Console.Write(index.PadRight(IndexWidth) + " | ");
        }

        Console.Write(showStatus || showDate ? text.PadRight(TextWidth) : text);

        if (showStatus)
        {
            Console.Write(" | " + (showDate ? status.PadRight(StatusWidth) : status));
        }

        if (showDate)
        {
            Console.Write(" | " + date);
        }

        Console.WriteLine();
    }
}
