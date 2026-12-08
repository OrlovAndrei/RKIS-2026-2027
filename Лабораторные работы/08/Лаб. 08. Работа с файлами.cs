using System.Globalization;
using System.Text.RegularExpressions;
using System.Text;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("TodoListApp — список задач");
        try
        {
            Run();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            Console.Error.WriteLine($"Ошибка работы с данными: {exception.Message}");
            Environment.ExitCode = 1;
        }
    }

    private static void Run()
    {
        FileManager.EnsureDataDirectory(FileManager.DataDirectoryPath);
        Profile profile = FileManager.LoadProfile(FileManager.ProfileFilePath);
        TodoList todoList = FileManager.LoadTodos(FileManager.TodoFilePath);

        if (!File.Exists(FileManager.ProfileFilePath))
        {
            FileManager.SaveProfile(profile, FileManager.ProfileFilePath);
        }

        if (!File.Exists(FileManager.TodoFilePath))
        {
            FileManager.SaveTodos(todoList, FileManager.TodoFilePath);
        }

        if (!profile.HasData)
        {
            new ProfileCommand { Profile = profile }.Execute();
            if (!profile.HasData)
            {
                return;
            }
        }

        Console.WriteLine("Введите help, чтобы увидеть список команд.");
        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();
            if (input is null)
            {
                break;
            }

            if (string.IsNullOrWhiteSpace(input))
            {
                continue;
            }

            ICommand command = CommandParser.Parse(input, todoList, profile);
            command.Execute();
            if (command is ExitCommand)
            {
                break;
            }
        }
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

internal static class CommandParser
{
    public static ICommand Parse(string inputString, TodoList todoList, Profile profile)
    {
        var (command, arguments) = CommandArguments.SplitCommand(inputString);
        return command switch
        {
            "help" => new HelpCommand(),
            "profile" => new ProfileCommand { Profile = profile },
            "add" => ParseAdd(arguments, todoList),
            "view" => ParseView(arguments, todoList),
            "read" => CommandArguments.TryReadIndex(arguments, out int readIndex)
                ? new ReadCommand { TodoList = todoList, Index = readIndex }
                : new ErrorCommand { Message = "Формат: read <idx>" },
            "done" => CommandArguments.TryReadIndex(arguments, out int doneIndex)
                ? new DoneCommand { TodoList = todoList, Index = doneIndex }
                : new ErrorCommand { Message = "Формат: done <idx>" },
            "delete" => CommandArguments.TryReadIndex(arguments, out int deleteIndex)
                ? new DeleteCommand { TodoList = todoList, Index = deleteIndex }
                : new ErrorCommand { Message = "Формат: delete <idx>" },
            "update" => CommandArguments.TryReadUpdate(arguments, out int updateIndex, out string text)
                ? new UpdateCommand { TodoList = todoList, Index = updateIndex, Text = text }
                : new ErrorCommand { Message = "Формат: update <idx> \"новый текст\"" },
            "exit" => new ExitCommand(),
            _ => new ErrorCommand { Message = "Неизвестная команда. Введите help." }
        };
    }

    private static ICommand ParseAdd(string arguments, TodoList todoList)
    {
        if (CommandArguments.IsMultiline(arguments))
        {
            return new AddCommand { TodoList = todoList, Multiline = true };
        }

        return CommandArguments.TryReadText(arguments, out string text)
            ? new AddCommand { TodoList = todoList, Text = text }
            : new ErrorCommand { Message = "Формат: add \"текст задачи\" или add --multiline" };
    }

    private static ICommand ParseView(string arguments, TodoList todoList)
    {
        if (!CommandArguments.TryReadViewFlags(arguments, out bool showIndex, out bool showDone, out bool showDate))
        {
            return new ErrorCommand { Message = "Неизвестный флаг команды view. Введите help." };
        }

        return new ViewCommand
        {
            TodoList = todoList,
            ShowIndex = showIndex,
            ShowDone = showDone,
            ShowDate = showDate
        };
    }
}

internal sealed class AddCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public bool Multiline { get; init; }
    public string Text { get; init; } = "";

    public void Execute()
    {
        string? text = Multiline ? ConsoleInput.ReadMultiline() : Text;
        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine("Задача не добавлена. Нужен непустой текст и строка !end для окончания многострочного ввода.");
            return;
        }

        TodoList.Add(new TodoItem(text));
        FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
        Console.WriteLine("Задача добавлена.");
    }
}

internal sealed class DeleteCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public required int Index { get; init; }

    public void Execute()
    {
        if (!TodoList.Delete(Index))
        {
            Console.WriteLine("Задача с таким номером не найдена.");
            return;
        }

        FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
        Console.WriteLine("Задача удалена.");
    }
}

internal sealed class DoneCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public required int Index { get; init; }

    public void Execute()
    {
        TodoItem? item = TodoList.GetItem(Index);
        if (item is null)
        {
            Console.WriteLine("Задача с таким номером не найдена.");
            return;
        }

        item.MarkDone();
        FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
        Console.WriteLine("Задача сделана.");
    }
}

internal sealed class ErrorCommand : ICommand
{
    public required string Message { get; init; }

    public void Execute() => Console.WriteLine(Message);
}

internal sealed class ExitCommand : ICommand
{
    public void Execute() => Console.WriteLine("До свидания!");
}

internal sealed class HelpCommand : ICommand
{
    public void Execute()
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
}

internal interface ICommand
{
    void Execute();
}

internal sealed class ProfileCommand : ICommand
{
    public required Profile Profile { get; init; }

    public void Execute()
    {
        if (Profile.HasData)
        {
            Console.WriteLine(Profile.GetInfo());
            return;
        }

        if (!ConsoleInput.TryReadProfile(out string firstName, out string lastName, out int birthYear))
        {
            return;
        }

        Profile.SetInfo(firstName, lastName, birthYear);
        FileManager.SaveProfile(Profile, FileManager.ProfileFilePath);
        Console.WriteLine($"Добавлен пользователь {Profile.GetInfo()}");
    }
}

internal sealed class ReadCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public required int Index { get; init; }

    public void Execute()
    {
        TodoItem? item = TodoList.GetItem(Index);
        if (item is null)
        {
            Console.WriteLine("Задача с таким номером не найдена.");
            return;
        }

        Console.WriteLine(item.GetFullInfo());
    }
}

internal sealed class UpdateCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public required int Index { get; init; }
    public required string Text { get; init; }

    public void Execute()
    {
        TodoItem? item = TodoList.GetItem(Index);
        if (item is null)
        {
            Console.WriteLine("Задача с таким номером не найдена.");
            return;
        }

        item.UpdateText(Text);
        FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
        Console.WriteLine("Задача обновлена.");
    }
}

internal sealed class ViewCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public bool ShowIndex { get; init; }
    public bool ShowDone { get; init; }
    public bool ShowDate { get; init; }

    public void Execute() => TodoList.View(ShowIndex, ShowDone, ShowDate);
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

internal static class FileManager
{
    private const string TodoHeader = "Index;Text;IsDone;LastUpdate";
    private const string TimestampFormat = "yyyy-MM-dd'T'HH:mm:ss";

    private static readonly Regex TodoRow = new(
        @"^(?<index>[0-9]+);""(?<text>(?:[^""]|"""")*)"";(?<done>true|false);(?<date>[^;]+)$");
    private static readonly Regex TextEscape = new(@"\\(\\|n|r)");

    public static string DataDirectoryPath { get; } = Path.Combine(AppContext.BaseDirectory, "data");
    public static string ProfileFilePath { get; } = Path.Combine(DataDirectoryPath, "profile.txt");
    public static string TodoFilePath { get; } = Path.Combine(DataDirectoryPath, "todo.csv");

    public static void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath))
        {
            Directory.CreateDirectory(dirPath);
        }
    }

    public static void SaveProfile(Profile profile, string filePath)
    {
        string contents = profile.HasData
            ? string.Join("\n", profile.FirstName, profile.LastName, profile.BirthYear.ToString(CultureInfo.InvariantCulture))
            : "";
        WriteFile(filePath, contents);
    }

    public static Profile LoadProfile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return new Profile();
        }

        string[] lines = File.ReadAllLines(filePath);
        if (lines.Length == 0)
        {
            return new Profile();
        }

        if (lines.Length != 3 || string.IsNullOrWhiteSpace(lines[0]) || string.IsNullOrWhiteSpace(lines[1])
            || !int.TryParse(lines[2], NumberStyles.None, CultureInfo.InvariantCulture, out int year)
            || year < 1 || year > DateTime.Now.Year)
        {
            throw new InvalidDataException("Неверный формат файла profile.txt.");
        }

        return new Profile(lines[0], lines[1], year);
    }

    public static void SaveTodos(TodoList todos, string filePath)
    {
        var csv = new StringBuilder();
        csv.AppendLine(TodoHeader);
        for (int index = 0; index < todos.Count; index++)
        {
            if (todos.GetItem(index) is TodoItem item)
            {
                string done = item.IsDone ? "true" : "false";
                string timestamp = item.LastUpdate.ToString(TimestampFormat, CultureInfo.InvariantCulture);
                csv.AppendLine($"{index};{EscapeCsv(item.Text)};{done};{timestamp}");
            }
        }

        WriteFile(filePath, csv.ToString());
    }

    public static TodoList LoadTodos(string filePath)
    {
        var todos = new TodoList();
        if (!File.Exists(filePath))
        {
            return todos;
        }

        bool firstLine = true;
        foreach (string line in File.ReadLines(filePath))
        {
            if (firstLine && line == TodoHeader)
            {
                firstLine = false;
                continue;
            }

            firstLine = false;
            if (line.Length == 0)
            {
                continue;
            }

            Match row = TodoRow.Match(line);
            if (!row.Success
                || !int.TryParse(row.Groups["index"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out int index)
                || index != todos.Count
                || !bool.TryParse(row.Groups["done"].Value, out bool done)
                || !DateTime.TryParseExact(row.Groups["date"].Value, TimestampFormat,
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime timestamp))
            {
                throw new InvalidDataException($"Неверная запись в todo.csv для индекса {todos.Count}.");
            }

            todos.Add(new TodoItem(UnescapeCsv(row.Groups["text"].Value), done, timestamp));
        }

        return todos;
    }

    private static string EscapeCsv(string text)
    {
        return "\"" + text.Replace("\\", "\\\\").Replace("\"", "\"\"")
            .Replace("\r", "\\r").Replace("\n", "\\n") + "\"";
    }

    private static string UnescapeCsv(string text)
    {
        return TextEscape.Replace(text.Replace("\"\"", "\""), match => match.Groups[1].Value switch
        {
            "n" => "\n",
            "r" => "\r",
            _ => "\\"
        });
    }

    private static void WriteFile(string filePath, string contents)
    {
        bool alreadyExists = File.Exists(filePath);
        string temporaryPath = $"{filePath}.{Guid.NewGuid():N}.tmp";
        try
        {
            File.WriteAllText(temporaryPath, contents, Encoding.UTF8);
            File.Move(temporaryPath, filePath, overwrite: alreadyExists);
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }
}

internal sealed class Profile
{
    public string FirstName { get; private set; } = "";
    public string LastName { get; private set; } = "";
    public int BirthYear { get; private set; }
    public bool HasData => BirthYear > 0;

    public Profile()
    {
    }

    public Profile(string firstName, string lastName, int birthYear)
    {
        SetInfo(firstName, lastName, birthYear);
    }

    public void SetInfo(string firstName, string lastName, int birthYear)
    {
        FirstName = firstName;
        LastName = lastName;
        BirthYear = birthYear;
    }

    public string GetInfo() => $"{FirstName} {LastName}, возраст {DateTime.Now.Year - BirthYear}";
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

internal sealed class TodoItem
{
    public string Text { get; private set; }
    public bool IsDone { get; private set; }
    public DateTime LastUpdate { get; private set; }

    public TodoItem(string text) : this(text, false, DateTime.Now)
    {
    }

    internal TodoItem(string text, bool isDone, DateTime lastUpdate)
    {
        Text = text;
        IsDone = isDone;
        LastUpdate = lastUpdate;
    }

    public void MarkDone()
    {
        IsDone = true;
        LastUpdate = DateTime.Now;
    }

    public void UpdateText(string newText)
    {
        Text = newText;
        LastUpdate = DateTime.Now;
    }

    public string GetShortInfo() =>
        $"{TodoDisplay.ShortText(Text)} | {TodoDisplay.Status(IsDone)} | {TodoDisplay.Date(LastUpdate)}";

    public string GetFullInfo() =>
        $"{Text}{Environment.NewLine}Статус: {TodoDisplay.Status(IsDone)}{Environment.NewLine}" +
        $"Дата последнего изменения: {TodoDisplay.Date(LastUpdate)}";
}

internal sealed class TodoList
{
    private const int InitialCapacity = 2;
    private const int CapacityMultiplier = 2;
    private TodoItem?[] items = new TodoItem?[InitialCapacity];

    public int Count { get; private set; }

    public void Add(TodoItem item)
    {
        if (Count == items.Length)
        {
            items = IncreaseArray(items, item);
        }
        else
        {
            items[Count] = item;
        }

        Count++;
    }

    public bool Delete(int index)
    {
        if (index < 0 || index >= Count)
        {
            return false;
        }

        for (int nextIndex = index + 1; nextIndex < Count; nextIndex++)
        {
            items[nextIndex - 1] = items[nextIndex];
        }

        Count--;
        items[Count] = null;
        return true;
    }

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        if (Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        TodoDisplay.WriteHeader(showIndex, showDone, showDate);
        for (int index = 0; index < Count; index++)
        {
            if (items[index] is TodoItem item)
            {
                TodoDisplay.WriteRow(
                    (index + 1).ToString(),
                    TodoDisplay.ShortText(item.Text),
                    TodoDisplay.Status(item.IsDone),
                    TodoDisplay.Date(item.LastUpdate),
                    showIndex, showDone, showDate);
            }
        }
    }

    public TodoItem? GetItem(int index) =>
        index >= 0 && index < Count ? items[index] : null;

    private TodoItem?[] IncreaseArray(TodoItem?[] items, TodoItem item)
    {
        var expanded = new TodoItem?[items.Length * CapacityMultiplier];
        Array.Copy(items, expanded, items.Length);
        expanded[items.Length] = item;
        return expanded;
    }
}
