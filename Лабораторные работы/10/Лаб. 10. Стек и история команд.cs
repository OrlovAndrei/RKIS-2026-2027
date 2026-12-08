using System.Collections;
using System.Globalization;
using System.Text;
using TodoListApp;

try
{
    AppInfo.Initialize();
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
            ICommand command = CommandParser.Parse(input);
            if (command is ExitCommand)
                break;
            CommandHistory.Execute(command);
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
    public static class AppInfo
    {
        private static readonly string DataDirectory = Path.Combine(AppContext.BaseDirectory, "data");
        private static readonly string ProfileFilePath = Path.Combine(DataDirectory, "profile.txt");
        private static readonly string TodoFilePath = Path.Combine(DataDirectory, "todo.csv");

        public static TodoList Todos { get; set; } = new();
        public static Profile CurrentProfile { get; set; } = new();
        public static Stack<ICommand> UndoStack { get; } = new();
        public static Stack<ICommand> RedoStack { get; } = new();

        public static void Initialize()
        {
            FileManager.EnsureDataDirectory(DataDirectory);
            CurrentProfile = FileManager.LoadProfile(ProfileFilePath);
            Todos = FileManager.LoadTodos(TodoFilePath);
        }

        public static void ApplyTodoChange(Action change, Action revert)
        {
            change();
            try
            {
                FileManager.SaveTodos(Todos, TodoFilePath);
            }
            catch
            {
                revert();
                throw;
            }
        }

        public static void ApplyProfileChange(Profile profile)
        {
            FileManager.SaveProfile(profile, ProfileFilePath);
            CurrentProfile = profile;
        }
    }

    public static class CommandHistory
    {
        public static void Execute(ICommand command)
        {
            command.Execute();
            if (command.ChangesState)
            {
                AppInfo.UndoStack.Push(command);
                AppInfo.RedoStack.Clear();
            }
        }

        public static void Undo()
        {
            if (!AppInfo.UndoStack.TryPeek(out ICommand? command))
            {
                Console.WriteLine("Нечего отменять.");
                return;
            }

            command.Unexecute();
            AppInfo.UndoStack.Pop();
            AppInfo.RedoStack.Push(command);
        }

        public static void Redo()
        {
            if (!AppInfo.RedoStack.TryPeek(out ICommand? command))
            {
                Console.WriteLine("Нечего повторять.");
                return;
            }

            command.Execute();
            AppInfo.RedoStack.Pop();
            AppInfo.UndoStack.Push(command);
        }
    }

    public static class CommandParser
    {
        public static ICommand Parse(string inputString)
        {
            (string command, string args) = Split(inputString);
            return command.ToLowerInvariant() switch
            {
                "add" => ParseAdd(args),
                "view" => ParseView(args),
                "read" => new ReadCommand { Index = ParseIndex(args) },
                "update" => ParseUpdate(args),
                "delete" => new DeleteCommand { Index = ParseIndex(args) },
                "status" => ParseStatus(args),
                "profile" => ParseProfile(args),
                "undo" => new UndoCommand(),
                "redo" => new RedoCommand(),
                "help" => new HelpCommand(),
                "exit" => new ExitCommand(),
                _ => throw new FormatException("Неизвестная команда. Введите help.")
            };
        }

        private static ICommand ParseAdd(string args) =>
            args is "-m" or "--multiline" or "--multi-line"
                ? new AddCommand { Multiline = true }
                : new AddCommand { Text = ParseText(args) };

        private static ICommand ParseView(string args)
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
                ShowIndex = all || flags.Contains('i'),
                ShowStatus = all || flags.Contains('s'), ShowDate = all || flags.Contains('d')
            };
        }

        private static ICommand ParseUpdate(string args)
        {
            (string index, string text) = Split(args);
            return new UpdateCommand { Index = ParseIndex(index), Text = ParseText(text) };
        }

        private static ICommand ParseStatus(string args)
        {
            (string index, string statusText) = Split(args);
            if (!Enum.GetNames<TodoStatus>().Contains(statusText, StringComparer.OrdinalIgnoreCase))
                throw new FormatException("Введите статус из списка, доступного в help.");

            return new StatusCommand
            {
                Index = ParseIndex(index), Status = Enum.Parse<TodoStatus>(statusText, ignoreCase: true)
            };
        }

        private static ICommand ParseProfile(string args) =>
            args.Length == 0
                ? new ProfileCommand()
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
        private TodoItem? item;
        private int index;

        public string Text { get; init; } = "";
        public bool Multiline { get; init; }
        public bool ChangesState => true;

        public void Execute()
        {
            if (item is null)
            {
                string text = Multiline ? CommandInput.ReadMultiline() : Text;
                if (string.IsNullOrWhiteSpace(text))
                    throw new FormatException("Введите текст задачи.");
                item = new TodoItem(text);
            }

            TodoItem addedItem = item;
            TodoList todos = AppInfo.Todos;
            index = todos.Count;
            AppInfo.ApplyTodoChange(() => todos.Add(addedItem), () => todos.Delete(index));
        }

        public void Unexecute()
        {
            TodoList todos = AppInfo.Todos;
            TodoItem addedItem = todos[index];
            AppInfo.ApplyTodoChange(() => todos.Delete(index), () => todos.Insert(index, addedItem));
        }
    }

    public sealed class ViewCommand : ICommand
    {
        public bool ShowIndex { get; init; }
        public bool ShowStatus { get; init; }
        public bool ShowDate { get; init; }
        public void Execute() => AppInfo.Todos.View(ShowIndex, ShowStatus, ShowDate);
    }

    public sealed class ReadCommand : ICommand
    {
        public int Index { get; init; }
        public void Execute() => Console.WriteLine(AppInfo.Todos[Index].GetFullInfo());
    }

    public sealed class UpdateCommand : ICommand
    {
        private string previousText = "";
        private DateTime previousDate;
        private DateTime? updateDate;

        public int Index { get; init; }
        public required string Text { get; init; }
        public bool ChangesState => true;

        public void Execute()
        {
            TodoList todos = AppInfo.Todos;
            TodoItem item = todos[Index];
            previousText = item.Text;
            previousDate = item.LastUpdate;
            updateDate ??= DateTime.Now;
            AppInfo.ApplyTodoChange(
                () => todos.Update(Index, Text, updateDate),
                () => todos.Update(Index, previousText, previousDate));
        }

        public void Unexecute()
        {
            TodoList todos = AppInfo.Todos;
            AppInfo.ApplyTodoChange(
                () => todos.Update(Index, previousText, previousDate),
                () => todos.Update(Index, Text, updateDate));
        }
    }

    public sealed class DeleteCommand : ICommand
    {
        private TodoItem? deletedItem;

        public int Index { get; init; }
        public bool ChangesState => true;

        public void Execute()
        {
            TodoList todos = AppInfo.Todos;
            TodoItem item = todos[Index];
            AppInfo.ApplyTodoChange(() => todos.Delete(Index), () => todos.Insert(Index, item));
            deletedItem = item;
        }

        public void Unexecute()
        {
            TodoList todos = AppInfo.Todos;
            TodoItem item = deletedItem ?? throw new InvalidOperationException();
            AppInfo.ApplyTodoChange(() => todos.Insert(Index, item), () => todos.Delete(Index));
        }
    }

    public sealed class StatusCommand : ICommand
    {
        private TodoStatus previousStatus;
        private DateTime previousDate;
        private DateTime? updateDate;

        public int Index { get; init; }
        public TodoStatus Status { get; init; }
        public bool ChangesState => true;

        public void Execute()
        {
            TodoList todos = AppInfo.Todos;
            TodoItem item = todos[Index];
            previousStatus = item.Status;
            previousDate = item.LastUpdate;
            updateDate ??= DateTime.Now;
            AppInfo.ApplyTodoChange(
                () => todos.SetStatus(Index, Status, updateDate),
                () => todos.SetStatus(Index, previousStatus, previousDate));
        }

        public void Unexecute()
        {
            TodoList todos = AppInfo.Todos;
            AppInfo.ApplyTodoChange(
                () => todos.SetStatus(Index, previousStatus, previousDate),
                () => todos.SetStatus(Index, Status, updateDate));
        }
    }

    public sealed class ProfileCommand : ICommand
    {
        private Profile? previousProfile;
        private Profile? newProfile;

        public bool ChangesState => newProfile is not null;

        public void Execute()
        {
            if (AppInfo.CurrentProfile.BirthYear == 0)
            {
                newProfile ??= CommandInput.ReadProfile();
                previousProfile = AppInfo.CurrentProfile;
                AppInfo.ApplyProfileChange(newProfile);
            }

            Console.WriteLine(AppInfo.CurrentProfile.GetInfo());
        }

        public void Unexecute() =>
            AppInfo.ApplyProfileChange(previousProfile ?? throw new InvalidOperationException());
    }

    public sealed class UndoCommand : ICommand
    {
        public void Execute() => CommandHistory.Undo();
    }

    public sealed class RedoCommand : ICommand
    {
        public void Execute() => CommandHistory.Redo();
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
            undo                                отменить последнее изменение
            redo                                повторить отменённое изменение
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
        bool ChangesState => false;
        void Execute();
        void Unexecute() { }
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
