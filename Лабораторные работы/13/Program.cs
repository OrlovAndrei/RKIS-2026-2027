using System.Collections;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using TodoListApp;

try
{
    AppInfo.Initialize();

    while (true)
    {
        if (AppInfo.CurrentProfileId is null)
        {
            if (!ProfileSession.ChooseProfile())
                break;

            TodoList todos = AppInfo.Todos;
            string filePath = AppInfo.GetTodoFilePath(AppInfo.CurrentProfile.Id);
            void SaveTodoList(TodoItem _) => FileManager.SaveTodos(todos, filePath);

            todos.OnTodoAdded += SaveTodoList;
            todos.OnTodoDeleted += SaveTodoList;
            todos.OnTodoUpdated += SaveTodoList;
            todos.OnStatusChanged += SaveTodoList;
        }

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
catch (EndOfStreamException)
{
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
        private static readonly string ProfileFilePath = Path.Combine(DataDirectory, "profile.csv");
        private static readonly Dictionary<Guid, List<TodoItem>> TodosByProfile = new();
        private static TodoList? activeTodos;

        public static List<Profile> Profiles { get; private set; } = new();
        public static Guid? CurrentProfileId { get; private set; }
        public static TodoList Todos => activeTodos ?? throw new InvalidOperationException("Сначала войдите в профиль.");
        public static Profile CurrentProfile =>
            Profiles.SingleOrDefault(profile => profile.Id == CurrentProfileId)
            ?? throw new InvalidOperationException("Сначала войдите в профиль.");
        public static Stack<ICommand> UndoStack { get; } = new();
        public static Stack<ICommand> RedoStack { get; } = new();

        public static void Initialize()
        {
            FileManager.EnsureDataDirectory(DataDirectory);
            Profiles = FileManager.LoadProfiles(ProfileFilePath);
            TodosByProfile.Clear();
            SignOut();
        }

        public static void Register(Profile profile)
        {
            if (Profiles.Any(existing => existing.Login.Equals(profile.Login, StringComparison.OrdinalIgnoreCase)))
                throw new FormatException("Этот логин уже занят.");

            FileManager.SaveProfiles(Profiles.Append(profile), ProfileFilePath);
            Profiles.Add(profile);
        }

        internal static string GetTodoFilePath(Guid profileId) =>
            Path.Combine(DataDirectory, $"todos_{profileId}.csv");

        public static void SignIn(Profile profile)
        {
            string todoFilePath = GetTodoFilePath(profile.Id);
            TodosByProfile[profile.Id] = FileManager.LoadItems(todoFilePath);
            activeTodos = new TodoList(TodosByProfile[profile.Id]);
            CurrentProfileId = profile.Id;
            UndoStack.Clear();
            RedoStack.Clear();
        }

        public static void SignOut()
        {
            CurrentProfileId = null;
            activeTodos = null;
            UndoStack.Clear();
            RedoStack.Clear();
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
        private static readonly Dictionary<string, Func<string, ICommand>> CommandHandlers =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["add"] = ParseAdd,
                ["view"] = ParseView,
                ["read"] = args => new ReadCommand { Index = ParseIndex(args) },
                ["update"] = ParseUpdate,
                ["delete"] = args => new DeleteCommand { Index = ParseIndex(args) },
                ["status"] = ParseStatus,
                ["profile"] = ParseProfile,
                ["undo"] = _ => new UndoCommand(),
                ["redo"] = _ => new RedoCommand(),
                ["help"] = _ => new HelpCommand(),
                ["exit"] = _ => new ExitCommand()
            };

        public static ICommand Parse(string inputString)
        {
            (string command, string args) = Split(inputString);
            if (CommandHandlers.TryGetValue(command, out Func<string, ICommand>? handler))
                return handler(args);

            Console.WriteLine("Неизвестная команда.");
            return new HelpCommand();
        }

        private static ICommand ParseAdd(string args) =>
            args is "-m" or "--multiline" or "--multi-line"
                ? new AddCommand { Multiline = true }
                : new AddCommand { Text = ParseText(args) };

        private static ICommand ParseView(string args)
        {
            var flags = new HashSet<char>();
            ITodoViewOrder order = new IndexTodoViewOrder();
            foreach (string token in args.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            {
                if (token == "--sort=status")
                {
                    order = new StatusTodoViewOrder();
                    continue;
                }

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
                ShowStatus = all || flags.Contains('s'),
                ShowDate = all || flags.Contains('d'),
                Order = order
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

        private static ICommand ParseProfile(string args) => args switch
        {
            "" => new ProfileCommand(),
            "--out" or "-o" => new ProfileCommand { Out = true },
            _ => throw new FormatException("Формат: profile [--out|-o].")
        };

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
            todos.Add(addedItem);
        }

        public void Unexecute() => AppInfo.Todos.Delete(index);
    }

    public sealed class ViewCommand : ICommand
    {
        public bool ShowIndex { get; init; }
        public bool ShowStatus { get; init; }
        public bool ShowDate { get; init; }
        public required ITodoViewOrder Order { get; init; }

        public void Execute()
        {
            IEnumerable<(int Index, TodoItem Item)> rows = AppInfo.Todos.Select((item, index) => (index + 1, item));
            TodoView.Show(Order.Order(rows), ShowIndex, ShowStatus, ShowDate);
        }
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
            todos.Update(Index, Text, updateDate);
        }

        public void Unexecute() => AppInfo.Todos.Update(Index, previousText, previousDate);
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
            todos.Delete(Index);
            deletedItem = item;
        }

        public void Unexecute() =>
            AppInfo.Todos.Insert(Index, deletedItem ?? throw new InvalidOperationException());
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
            todos.SetStatus(Index, Status, updateDate);
        }

        public void Unexecute() => AppInfo.Todos.SetStatus(Index, previousStatus, previousDate);
    }

    public sealed class ProfileCommand : ICommand
    {
        public bool Out { get; init; }

        public void Execute()
        {
            if (Out)
                AppInfo.SignOut();
            else
                Console.WriteLine(AppInfo.CurrentProfile.GetInfo());
        }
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
            profile --out|-o                    выйти из текущего профиля
            add "текст"                         добавить задачу
            add --multiline|-m                  ввести несколько строк, завершить строкой !end
            view [-i] [-s] [-d] [-a]             показать список задач
                --sort=status                   упорядочить задачи по статусу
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

        public static Profile ReadProfile(Guid id, string login, string password)
        {
            string firstName = Read("Имя: ").Trim();
            string lastName = Read("Фамилия: ").Trim();
            string year = Read("Год рождения: ").Trim();

            if (firstName.Length == 0 || lastName.Length == 0)
                throw new FormatException("Имя и фамилия не должны быть пустыми.");
            if (!int.TryParse(year, out int birthYear) || birthYear < 1 || birthYear > DateTime.Now.Year)
                throw new FormatException("Введите корректный год рождения.");

            return new Profile
            {
                Id = id, Login = login, Password = password,
                FirstName = firstName, LastName = lastName, BirthYear = birthYear
            };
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

        public static void SaveProfiles(IEnumerable<Profile> profiles, string filePath)
        {
            WriteLines(filePath, profiles.Select(profile =>
                $"{profile.Id};{Csv.Escape(profile.Login)};{Csv.Escape(profile.Password)};" +
                $"{Csv.Escape(profile.FirstName)};{Csv.Escape(profile.LastName)};{profile.BirthYear}"));
        }

        public static List<Profile> LoadProfiles(string filePath)
        {
            EnsureFile(filePath);
            var profiles = new List<Profile>();
            var ids = new HashSet<Guid>();
            var logins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string line in File.ReadLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(line) || line == "Id;Login;Password;FirstName;LastName;BirthYear")
                    continue;

                List<string> fields = Csv.ReadRow(line);
                if (fields.Count != 6 || !Guid.TryParse(fields[0], out Guid id) || id == Guid.Empty ||
                    string.IsNullOrWhiteSpace(fields[1]) || !ids.Add(id) || !logins.Add(fields[1]) ||
                    !int.TryParse(fields[5], out int birthYear))
                    throw new FormatException($"Некорректная запись профиля в файле {filePath}.");

                profiles.Add(new Profile
                {
                    Id = id, Login = fields[1], Password = fields[2],
                    FirstName = fields[3], LastName = fields[4], BirthYear = birthYear
                });
            }

            return profiles;
        }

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

    public interface ITodoViewOrder
    {
        // Возвращает те же задачи с исходными индексами в выбранном порядке.
        IEnumerable<(int Index, TodoItem Item)> Order(IEnumerable<(int Index, TodoItem Item)> tasks);
    }

    public sealed class IndexTodoViewOrder : ITodoViewOrder
    {
        public IEnumerable<(int Index, TodoItem Item)> Order(IEnumerable<(int Index, TodoItem Item)> tasks)
        {
            return tasks.OrderBy(task => task.Index);
        }
    }

    public sealed class StatusTodoViewOrder : ITodoViewOrder
    {
        public IEnumerable<(int Index, TodoItem Item)> Order(IEnumerable<(int Index, TodoItem Item)> tasks)
        {
            return tasks.OrderBy(task => task.Item.Status).ThenBy(task => task.Index);
        }
    }

    public sealed class Profile
    {
        public Guid Id { get; init; }
        public string Login { get; init; } = "";
        public string Password { get; init; } = "";
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public int BirthYear { get; set; }

        public string GetInfo() => $"{FirstName} {LastName}, возраст {DateTime.Now.Year - BirthYear}";
    }

    internal static class ProfileSession
    {
        private const int Iterations = 600_000;
        private const int KeyLength = 32;

        public static bool ChooseProfile()
        {
            while (true)
            {
                string choice = CommandInput.Read("Войти в существующий профиль? [y/n] ").Trim();
                if (choice.Equals("exit", StringComparison.OrdinalIgnoreCase))
                    return false;

                try
                {
                    Profile profile = choice.ToLowerInvariant() switch
                    {
                        "y" => Authenticate(),
                        "n" => CreateProfile(),
                        _ => throw new FormatException("Введите y для входа, n для регистрации или exit для выхода.")
                    };
                    AppInfo.SignIn(profile);
                    Console.WriteLine($"Вход выполнен: {profile.Login}. Введите help для списка команд.");
                    return true;
                }
                catch (FormatException exception)
                {
                    Console.WriteLine(exception.Message);
                }
            }
        }

        private static Profile Authenticate()
        {
            string login = CommandInput.Read("Логин: ").Trim();
            string password = ReadPassword();
            Profile? profile = AppInfo.Profiles.FirstOrDefault(existing =>
                existing.Login.Equals(login, StringComparison.OrdinalIgnoreCase));

            if (profile is null || !MatchesPassword(password, profile.Password))
                throw new FormatException("Неверный логин или пароль.");

            return profile;
        }

        private static Profile CreateProfile()
        {
            string login = CommandInput.Read("Логин: ").Trim();
            if (login.Length == 0)
                throw new FormatException("Введите непустой логин.");

            string password = ReadPassword();
            if (password.Length == 0)
                throw new FormatException("Введите непустой пароль.");

            Profile profile = CommandInput.ReadProfile(Guid.NewGuid(), login, EncodePassword(password));
            AppInfo.Register(profile);
            return profile;
        }

        private static string EncodePassword(string value)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] key = Rfc2898DeriveBytes.Pbkdf2(value, salt, Iterations, HashAlgorithmName.SHA256, KeyLength);
            return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(key)}";
        }

        private static bool MatchesPassword(string value, string encoded)
        {
            string[] parts = encoded.Split(':');
            if (parts.Length != 2)
                return false;

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expected = Convert.FromBase64String(parts[1]);
            byte[] key = Rfc2898DeriveBytes.Pbkdf2(value, salt, Iterations, HashAlgorithmName.SHA256, KeyLength);
            return CryptographicOperations.FixedTimeEquals(key, expected);
        }

        private static string ReadPassword()
        {
            if (Console.IsInputRedirected)
                return CommandInput.Read("Пароль: ");

            Console.Write("Пароль: ");
            var password = new StringBuilder();
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(intercept: true);
                switch (key.Key)
                {
                    case ConsoleKey.Enter:
                        Console.WriteLine();
                        return password.ToString();
                    case ConsoleKey.Backspace when password.Length > 0:
                        password.Length--;
                        break;
                    default:
                        if (!char.IsControl(key.KeyChar))
                            password.Append(key.KeyChar);
                        break;
                }
            }
        }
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

        public event Action<TodoItem>? OnTodoAdded;
        public event Action<TodoItem>? OnTodoDeleted;
        public event Action<TodoItem>? OnTodoUpdated;
        public event Action<TodoItem>? OnStatusChanged;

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
        public void Add(TodoItem item) => Insert(items.Count, item);

        public void Insert(int index, TodoItem item)
        {
            items.Insert(index, item);
            NotifyOrRevert(OnTodoAdded, item, () => items.RemoveAt(index));
        }

        public void Delete(int index)
        {
            TodoItem item = items[index];
            items.RemoveAt(index);
            NotifyOrRevert(OnTodoDeleted, item, () => items.Insert(index, item));
        }

        public void Update(int index, string text, DateTime? lastUpdate = null)
        {
            TodoItem item = this[index];
            string oldText = item.Text;
            DateTime oldDate = item.LastUpdate;
            item.UpdateText(text, lastUpdate);
            NotifyOrRevert(OnTodoUpdated, item, () => item.UpdateText(oldText, oldDate));
        }

        public void SetStatus(int index, TodoStatus status, DateTime? lastUpdate = null)
        {
            TodoItem item = this[index];
            TodoStatus oldStatus = item.Status;
            DateTime oldDate = item.LastUpdate;
            item.SetStatus(status, lastUpdate);
            NotifyOrRevert(OnStatusChanged, item, () => item.SetStatus(oldStatus, oldDate));
        }

        private static void NotifyOrRevert(Action<TodoItem>? notification, TodoItem item, Action revert)
        {
            try
            {
                notification?.Invoke(item);
            }
            catch
            {
                revert();
                throw;
            }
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

    public static class TodoView
    {
        public static void Show(
            IEnumerable<(int Index, TodoItem Item)> rows, bool showIndex, bool showStatus, bool showDate)
        {
            using IEnumerator<(int Index, TodoItem Item)> row = rows.GetEnumerator();
            if (!row.MoveNext())
            {
                Console.WriteLine("Задач пока нет.");
                return;
            }

            Console.WriteLine(FormatRow("Индекс", "Текст задачи", "Статус", "Изменена"));
            do
            {
                (int index, TodoItem item) = row.Current;
                Console.WriteLine(FormatRow(
                    index.ToString(), item.GetShortText(), item.Status.ToString(),
                    item.LastUpdate.ToString("yyyy-MM-dd HH:mm:ss")));
            }
            while (row.MoveNext());

            string FormatRow(string index, string text, string status, string date) =>
                (showIndex ? $"{index,6} | " : "") + $"{text,-33}" +
                (showStatus ? $" | {status,-10}" : "") + (showDate ? $" | {date}" : "");
        }
    }
}
