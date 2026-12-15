using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic.FileIO;

static class FileManager
{
    public static void EnsureDataDirectory(string dirPath) => Directory.CreateDirectory(dirPath);

    private static void WriteLines(string path, IEnumerable<string> lines)
    {
        string temp = path + ".tmp";
        try
        {
            File.WriteAllLines(temp, lines);
            File.Move(temp, path, overwrite: File.Exists(path));
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }

    public const string DirectoryPath = "data";
    private static readonly string ProfilePath = Path.Combine(DirectoryPath, "profile.csv");
    private const string ProfileHeader = "Id;Login;Password;FirstName;LastName;BirthYear";

    public static string TodoPath(Guid id) => Path.Combine(DirectoryPath, $"todos_{id}.csv");

    public static void SaveProfiles(IEnumerable<Profile> profiles)
    {
        var rows = new List<string> { ProfileHeader };
        foreach (Profile profile in profiles)
        {
            rows.Add($"{profile.Id};{Quote(profile.Login)};{profile.Password};" +
                     $"{Quote(profile.FirstName)};{Quote(profile.LastName)};{profile.BirthYear}");
        }
        WriteLines(ProfilePath, rows);
    }

    public static List<Profile> LoadProfiles()
    {
        var profiles = new List<Profile>();
        if (!File.Exists(ProfilePath)) SaveProfiles(profiles);
        foreach (string[] row in Rows(ProfilePath, ProfileHeader))
        {
            if (row.Length != 6 || !Guid.TryParse(row[0], out Guid id) || !int.TryParse(row[5], out int year) ||
                profiles.Any(p => p.Id == id || p.Login.Equals(row[1], StringComparison.OrdinalIgnoreCase)))
                throw new InvalidDataException("Некорректная запись в profile.csv.");
            profiles.Add(new Profile(id, row[1], row[2], row[3], row[4], year));
        }
        return profiles;
    }

    private static string Quote(string text) => "\"" + text.Replace("\"", "\"\"") + "\"";

    private static string Encode(string text) => Quote(text.Replace("\\", "\\\\").Replace("\n", "\\n"));

    private static string Decode(string text) =>
        Regex.Replace(text, @"\\([\\n])", match => match.Value == "\\n" ? "\n" : "\\");

    private static IEnumerable<string[]> Rows(string path, string header)
    {
        using var csv = new TextFieldParser(path) { TrimWhiteSpace = false };
        csv.SetDelimiters(";");
        string? actual = csv.ReadLine();
        if (actual != header && !(header == TodoHeader && actual == "Index;Text;IsDone;LastUpdate"))
            throw new InvalidDataException($"Ошибка заголовка {path}");
        while (!csv.EndOfData)
        {
            string[]? fields = csv.ReadFields();
            if (fields != null) yield return fields;
        }
    }

    private const string TodoHeader = "Index;Text;Status;LastUpdate";

    public static void SaveTodoList(TodoItem _) => SaveTodos(AppInfo.Todos, TodoPath(AppInfo.CurrentProfile.Id));

    public static void SaveTodos(TodoList todos, string filePath)
    {
        var rows = new List<string> { TodoHeader };
        int i = 0;
        foreach (var item in todos)
        {
            rows.Add($"{i++};{Encode(item.Text)};{item.Status.ToString()};{item.LastUpdate:O}");
        }
        WriteLines(filePath, rows);
    }

    public static TodoList LoadTodos(string filePath)
    {
        var todos = new TodoList();
        if (!File.Exists(filePath))
        {
            SaveTodos(todos, filePath);
            return todos;
        }
        foreach (string[] row in Rows(filePath, TodoHeader))
        {
            if (row.Length != 4 || !int.TryParse(row[0], out int index) || index != todos.Count ||
                !DateTime.TryParse(row[3], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime date))
                throw new InvalidDataException($"Ошибка в записи задачи {todos.Count}.");
            if (bool.TryParse(row[2], out bool completed))
                row[2] = completed ? nameof(TodoStatus.Completed) : nameof(TodoStatus.NotStarted);
            if (!Enum.TryParse(row[2], true, out TodoStatus status) || !Enum.IsDefined(status))
                throw new InvalidDataException("Некорректный статус задачи.");
            todos.Add(new TodoItem(Decode(row[1]), status, date));
        }
        return todos;
    }
}
