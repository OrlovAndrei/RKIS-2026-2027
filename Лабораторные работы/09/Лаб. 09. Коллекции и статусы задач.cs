using System.Collections;
using System.Globalization;
using System.Text;
using TodoListApp;

string dataDirectory = Path.Combine(AppContext.BaseDirectory, "data");
string profileFile = Path.Combine(dataDirectory, "profile.txt");
string todoFile = Path.Combine(dataDirectory, "todo.csv");

try
{
    FileManager.EnsureDataDirectory(dataDirectory);
    Profile profile = FileManager.LoadProfile(profileFile);
    TodoList todos = FileManager.LoadTodos(todoFile);
    Console.WriteLine("TodoList. Введите help для списка команд.");

    while (true)
    {
        Console.Write("> ");
        string? input = Console.ReadLine();
        if (input is null)
            break;
        if (string.IsNullOrWhiteSpace(input))
            continue;

        try
        {
            ICommand command = CommandParser.Parse(input, todos, profile);
            if (command is ExitCommand)
                break;
            command.Execute();
        }
        catch (EndOfStreamException)
        {
            break;
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Задача с таким индексом не найдена.");
        }
        catch (Exception exception) when (exception is FormatException or IOException or UnauthorizedAccessException)
        {
            Console.WriteLine(exception.Message);
        }
    }
}
catch (Exception exception) when (exception is ArgumentException or FormatException or IOException or UnauthorizedAccessException)
{
    Console.Error.WriteLine($"Ошибка загрузки: {exception.Message}");
    Environment.ExitCode = 1;
}

namespace TodoListApp
{
    public static class CommandParser
    {
        public static ICommand Parse(string inputString, TodoList todoList, Profile profile)
        {
            (string command, string args) = Split(inputString);
            string dataDirectory = Path.Combine(AppContext.BaseDirectory, "data");
            string todoFile = Path.Combine(dataDirectory, "todo.csv");
            string profileFile = Path.Combine(dataDirectory, "profile.txt");
            return command.ToLowerInvariant() switch
            {
                "add" => ParseAdd(args, todoList, todoFile),
                "view" => ParseView(args, todoList),
                "read" => new ReadCommand { Todos = todoList, Index = ParseIndex(args) },
                "update" => ParseUpdate(args, todoList, todoFile),
                "delete" => new DeleteCommand { Todos = todoList, FilePath = todoFile, Index = ParseIndex(args) },
                "status" => ParseStatus(args, todoList, todoFile),
                "profile" => ParseProfile(args, profile, profileFile),
                "help" => new HelpCommand(),
                "exit" => new ExitCommand(),
                _ => throw new FormatException("Неизвестная команда. Введите help.")
            };
        }

        private static ICommand ParseAdd(string args, TodoList todos, string todoFile) =>
            args is "-m" or "--multiline" or "--multi-line"
                ? new AddCommand { Todos = todos, FilePath = todoFile, Multiline = true }
                : new AddCommand { Todos = todos, FilePath = todoFile, Text = ParseText(args) };

        private static ICommand ParseView(string args, TodoList todos)
        {
            var flags = new HashSet<char>();
            foreach (string token in args.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            {
                string shortFlags = token switch
                {
                    "--index" => "i",
                    "--status" => "s",
                    "--update-date" => "d",
                    "--all" => "a",
                    _ when token.Length > 1 && token[0] == '-' && token[1] != '-' => token[1..],
                    _ => ""
                };

                if (shortFlags.Length == 0 || shortFlags.Any(flag => !"isda".Contains(flag)))
                    throw new FormatException($"Неизвестный флаг view: {token}.");
                flags.UnionWith(shortFlags);
            }

            bool all = flags.Contains('a');
            return new ViewCommand
            {
                Todos = todos, ShowIndex = all || flags.Contains('i'),
                ShowStatus = all || flags.Contains('s'), ShowDate = all || flags.Contains('d')
            };
        }

        private static ICommand ParseUpdate(string args, TodoList todos, string todoFile)
        {
            (string index, string text) = Split(args);
            return new UpdateCommand { Todos = todos, FilePath = todoFile, Index = ParseIndex(index), Text = ParseText(text) };
        }

        private static ICommand ParseStatus(string args, TodoList todos, string todoFile)
        {
            (string index, string statusText) = Split(args);
            if (!Enum.GetNames<TodoStatus>().Contains(statusText, StringComparer.OrdinalIgnoreCase))
                throw new FormatException("Введите статус из списка, доступного в help.");

            return new StatusCommand
            {
                Todos = todos, FilePath = todoFile,
                Index = ParseIndex(index), Status = Enum.Parse<TodoStatus>(statusText, ignoreCase: true)
            };
        }

        private static ICommand ParseProfile(string args, Profile profile, string filePath) =>
            args.Length == 0
                ? new ProfileCommand { Profile = profile, FilePath = filePath }
                : throw new FormatException("Формат: profile.");

        private static int ParseIndex(string index)
        {
            if (!int.TryParse(index, out int value) || value < 1)
                throw new FormatException("Укажите целый индекс задачи от 1.");

            return value - 1;
        }

        private static string ParseText(string text)
        {
            if (text.Length >= 2 && text[0] == '"' && text[^1] == '"')
                text = text[1..^1];
            if (string.IsNullOrWhiteSpace(text))
                throw new FormatException("Введите текст задачи.");
            return text;
        }

        private static (string First, string Arguments) Split(string input)
        {
            string[] parts = input.Trim().Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length switch
            {
                0 => ("", ""),
                1 => (parts[0], ""),
                _ => (parts[0], parts[1].Trim())
            };
        }
    }

    public sealed class AddCommand : ICommand
    {
        public required TodoList Todos { get; init; }
        public required string FilePath { get; init; }
        public string Text { get; init; } = "";
        public bool Multiline { get; init; }

        public void Execute()
        {
            string text = Multiline ? CommandInput.ReadMultiline() : Text;
            if (string.IsNullOrWhiteSpace(text))
                throw new FormatException("Введите текст задачи.");
            Todos.Add(new TodoItem(text));
            FileManager.SaveTodos(Todos, FilePath);
        }
    }

    public sealed class ViewCommand : ICommand
    {
        public required TodoList Todos { get; init; }
        public bool ShowIndex { get; init; }
        public bool ShowStatus { get; init; }
        public bool ShowDate { get; init; }
        public void Execute() => Todos.View(ShowIndex, ShowStatus, ShowDate);
    }

    public sealed class ReadCommand : ICommand
    {
        public required TodoList Todos { get; init; }
        public int Index { get; init; }
        public void Execute() => Console.WriteLine(Todos[Index].GetFullInfo());
    }

    public sealed class UpdateCommand : ICommand
    {
        public required TodoList Todos { get; init; }
        public required string FilePath { get; init; }
        public int Index { get; init; }
        public required string Text { get; init; }

        public void Execute()
        {
            Todos.Update(Index, Text);
            FileManager.SaveTodos(Todos, FilePath);
        }
    }

    public sealed class DeleteCommand : ICommand
    {
        public required TodoList Todos { get; init; }
        public required string FilePath { get; init; }
        public int Index { get; init; }

        public void Execute()
        {
            Todos.Delete(Index);
            FileManager.SaveTodos(Todos, FilePath);
        }
    }

    public sealed class StatusCommand : ICommand
    {
        public required TodoList Todos { get; init; }
        public required string FilePath { get; init; }
        public int Index { get; init; }
        public TodoStatus Status { get; init; }

        public void Execute()
        {
            Todos.SetStatus(Index, Status);
            FileManager.SaveTodos(Todos, FilePath);
        }
    }

    public sealed class ProfileCommand : ICommand
    {
        public required Profile Profile { get; init; }
        public required string FilePath { get; init; }

        public void Execute()
        {
            if (Profile.BirthYear == 0)
            {
                var profile = CommandInput.ReadProfile();
                FileManager.SaveProfile(profile, FilePath);
                Profile.FirstName = profile.FirstName;
                Profile.LastName = profile.LastName;
                Profile.BirthYear = profile.BirthYear;
            }

            Console.WriteLine(Profile.GetInfo());
        }
    }

    public sealed class HelpCommand : ICommand
    {
        public void Execute() => Console.WriteLine(
            """
            help                                показать команды
            profile                             показать профиль
            add "текст"                         добавить задачу
            add --multiline|-m                  ввести несколько строк, завершить строкой !end
            view [-i] [-s] [-d] [-a]             показать список задач
                --index, --status, --update-date, --all
            read <индекс>                       прочитать задачу
            update <индекс> "новый текст"       изменить текст задачи
            delete <индекс>                     удалить задачу
            status <индекс> <статус>            изменить статус задачи
                NotStarted, InProgress, Completed, Postponed, Failed
            exit                                выйти из программы
            """);
    }

    public sealed class ExitCommand : ICommand
    {
        public void Execute() { }
    }

    internal static class CommandInput
    {
        public static string ReadMultiline()
        {
            var lines = new List<string>();
            while (true)
            {
                string line = Read("> ");
                if (line == "!end")
                    return string.Join('\n', lines);
                lines.Add(line);
            }
        }

        public static Profile ReadProfile()
        {
            string firstName = Read("Имя: ").Trim();
            string lastName = Read("Фамилия: ").Trim();
            string year = Read("Год рождения: ").Trim();

            if (firstName.Length == 0 || lastName.Length == 0)
                throw new FormatException("Имя и фамилия не должны быть пустыми.");
            if (!int.TryParse(year, out int birthYear) || birthYear < 1 || birthYear > DateTime.Now.Year)
                throw new FormatException("Введите корректный год рождения.");

            return new Profile { FirstName = firstName, LastName = lastName, BirthYear = birthYear };
        }

        public static string Read(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine() ?? throw new EndOfStreamException();
        }
    }

    internal static class Csv
    {
        public static string Escape(string value) =>
            "\"" + value.Replace("\\", "\\\\").Replace("\"", "\"\"")
                .Replace("\r", "\\r").Replace("\n", "\\n") + "\"";

        public static List<string> ReadRow(string line)
        {
            var fields = new List<string>();
            var field = new StringBuilder();
            bool insideQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char current = line[i];
                if (current == '"')
                {
                    if (insideQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else
                    {
                        insideQuotes = !insideQuotes;
                    }
                }
                else if (current == ';' && !insideQuotes)
                {
                    fields.Add(field.ToString());
                    field.Clear();
                }
                else if (current == '\\' && insideQuotes && i + 1 < line.Length)
                {
                    switch (line[i + 1])
                    {
                        case 'n':
                            field.Append('\n');
                            i++;
                            break;
                        case 'r':
                            field.Append('\r');
                            i++;
                            break;
                        case '\\':
                            field.Append('\\');
                            i++;
                            break;
                        default:
                            field.Append(current);
                            break;
                    }
                }
                else
                {
                    field.Append(current);
                }
            }

            if (insideQuotes)
                throw new FormatException("Не закрыты кавычки в строке CSV.");

            fields.Add(field.ToString());
            return fields;
        }
    }

    public static class FileManager
    {
        public static void EnsureDataDirectory(string dirPath)
        {
            if (!Directory.Exists(dirPath))
                Directory.CreateDirectory(dirPath);
        }

        public static void SaveProfile(Profile profile, string filePath) =>
            WriteLines(filePath, profile.BirthYear == 0
                ? Array.Empty<string>()
                : new[] { profile.FirstName, profile.LastName, profile.BirthYear.ToString() });

        public static Profile LoadProfile(string filePath)
        {
            EnsureFile(filePath);
            string[] lines = File.ReadAllLines(filePath);
            if (lines.Length == 0)
                return new Profile();
            if (lines.Length != 3 || !int.TryParse(lines[2], out int birthYear))
                throw new FormatException("В profile.txt ожидаются имя, фамилия и год рождения.");

            return new Profile { FirstName = lines[0], LastName = lines[1], BirthYear = birthYear };
        }

        public static TodoList LoadTodos(string filePath) => new TodoList(LoadItems(filePath));

        internal static List<TodoItem> LoadItems(string filePath)
        {
            EnsureFile(filePath);
            var items = new List<TodoItem>();
            foreach (string line in File.ReadLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(line) ||
                    line is "Index;Text;Status;LastUpdate" or "Index;Text;IsDone;LastUpdate")
                    continue;

                List<string> fields = Csv.ReadRow(line);
                if (fields.Count != 4 || !int.TryParse(fields[0], out int index) || index != items.Count)
                    throw new FormatException($"Некорректная запись задачи в файле {filePath}.");

                TodoStatus status;
                if (bool.TryParse(fields[2], out bool wasCompleted))
                {
                    status = wasCompleted ? TodoStatus.Completed : TodoStatus.NotStarted;
                }
                else
                {
                    status = Enum.Parse<TodoStatus>(fields[2], ignoreCase: true);
                    if (!Enum.IsDefined(status))
                        throw new FormatException($"Некорректный статус задачи в файле {filePath}.");
                }

                DateTime lastUpdate = DateTime.Parse(fields[3], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
                items.Add(new TodoItem(fields[1], status, lastUpdate));
            }

            return items;
        }

        public static void SaveTodos(TodoList todos, string filePath)
        {
            var rows = new List<string> { "Index;Text;Status;LastUpdate" };
            int index = 0;
            foreach (TodoItem item in todos)
            {
                rows.Add($"{index};{Csv.Escape(item.Text)};{item.Status.ToString()};{item.LastUpdate:O}");
                index++;
            }

            WriteLines(filePath, rows);
        }

        internal static void EnsureFile(string filePath)
        {
            if (!File.Exists(filePath))
                File.WriteAllText(filePath, "");
        }

        internal static void WriteLines(string filePath, IEnumerable<string> lines)
        {
            string temporaryPath = $"{filePath}.{Guid.NewGuid():N}.tmp";
            try
            {
                File.WriteAllLines(temporaryPath, lines);
                File.Move(temporaryPath, filePath, overwrite: true);
            }
            finally
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }
        }
    }

    public interface ICommand
    {
        void Execute();
    }

    public sealed class Profile
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public int BirthYear { get; set; }

        public string GetInfo() => $"{FirstName} {LastName}, возраст {DateTime.Now.Year - BirthYear}";
    }

    public sealed class TodoItem
    {
        public string Text { get; private set; }
        public TodoStatus Status { get; private set; }
        public DateTime LastUpdate { get; private set; }

        public TodoItem(string text) : this(text, TodoStatus.NotStarted, DateTime.Now)
        {
        }

        public TodoItem(string text, TodoStatus status, DateTime lastUpdate)
        {
            Text = text;
            Status = status;
            LastUpdate = lastUpdate;
        }

        public void UpdateText(string text, DateTime? lastUpdate = null)
        {
            Text = text;
            LastUpdate = lastUpdate ?? DateTime.Now;
        }

        public void SetStatus(TodoStatus status, DateTime? lastUpdate = null)
        {
            Status = status;
            LastUpdate = lastUpdate ?? DateTime.Now;
        }

        public string GetShortText()
        {
            string oneLine = Text.Replace("\r\n", " ").Replace('\r', ' ').Replace('\n', ' ');
            return oneLine.Length > 30 ? oneLine[..30] + "..." : oneLine;
        }

        public string GetShortInfo() => $"{GetShortText()} | {Status} | {LastUpdate:yyyy-MM-dd HH:mm:ss}";
        public string GetFullInfo() => $"{Text}\nСтатус: {Status}\nИзменена: {LastUpdate:yyyy-MM-dd HH:mm:ss}";
    }

    public sealed class TodoList : IEnumerable<TodoItem>
    {
        private readonly List<TodoItem> items;

        public TodoList() : this(new List<TodoItem>())
        {
        }

        internal TodoList(List<TodoItem> items)
        {
            this.items = items;
        }

        public int Count => items.Count;
        public TodoItem this[int index] => items[index];

        public TodoItem GetItem(int index) => this[index];
        public void Add(TodoItem item) => items.Add(item);
        public void Insert(int index, TodoItem item) => items.Insert(index, item);
        public void Delete(int index) => items.RemoveAt(index);
        public void Update(int index, string text, DateTime? lastUpdate = null) =>
            this[index].UpdateText(text, lastUpdate);
        public void SetStatus(int index, TodoStatus status, DateTime? lastUpdate = null) =>
            this[index].SetStatus(status, lastUpdate);

        public void View(bool showIndex, bool showStatus, bool showDate)
        {
            if (Count == 0)
            {
                Console.WriteLine("Задач пока нет.");
                return;
            }

            Console.WriteLine(FormatRow("Индекс", "Текст задачи", "Статус", "Изменена"));
            int index = 1;
            foreach (TodoItem item in this)
            {
                Console.WriteLine(FormatRow(
                    index.ToString(), item.GetShortText(), item.Status.ToString(),
                    item.LastUpdate.ToString("yyyy-MM-dd HH:mm:ss")));
                index++;
            }

            string FormatRow(string index, string text, string status, string date) =>
                (showIndex ? $"{index,6} | " : "") + $"{text,-33}" +
                (showStatus ? $" | {status,-10}" : "") + (showDate ? $" | {date}" : "");
        }

        public IEnumerator<TodoItem> GetEnumerator()
        {
            foreach (TodoItem item in items)
                yield return item;
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public enum TodoStatus
    {
        NotStarted,
        InProgress,
        Completed,
        Postponed,
        Failed
    }
}
