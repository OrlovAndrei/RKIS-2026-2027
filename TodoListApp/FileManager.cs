using System.Globalization;
using System.Text;

internal static class FileManager
{
    private const string TodoHeader = "Index;Text;Status;LastUpdate";
    private const string LegacyTodoHeader = "Index;Text;IsDone;LastUpdate";

    public static void EnsureDataDirectory(string dirPath) => Directory.CreateDirectory(dirPath);

    private const string ProfileHeader = "Id;Login;Password;FirstName;LastName;BirthYear";

    public static void SaveProfiles(IEnumerable<Profile> profiles, string filePath)
    {
        var rows = new List<string> { ProfileHeader };
        foreach (Profile profile in profiles)
        {
            rows.Add(FormattableString.Invariant(
                $"{profile.Id:D};{Csv.Field(profile.Login)};{Csv.Field(profile.Password)};{Csv.Field(profile.FirstName)};{Csv.Field(profile.LastName)};{profile.BirthYear}"));
        }

        WriteAtomic(filePath, rows);
    }

    public static List<Profile> LoadProfiles(string filePath)
    {
        var profiles = new List<Profile>();
        if (!File.Exists(filePath))
            return profiles;

        var ids = new HashSet<Guid>();
        var logins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string line in File.ReadLines(filePath))
        {
            if (string.IsNullOrWhiteSpace(line) || line == ProfileHeader)
                continue;

            string[] fields = Csv.Parse(line);
            if (fields.Length != 6 || !Guid.TryParse(fields[0], out Guid id) || id == Guid.Empty ||
                string.IsNullOrWhiteSpace(fields[1]) || string.IsNullOrWhiteSpace(fields[2]) ||
                string.IsNullOrWhiteSpace(fields[3]) || string.IsNullOrWhiteSpace(fields[4]) ||
                !int.TryParse(fields[5], out int year) || year < 1 || year > DateTime.Now.Year ||
                !ids.Add(id) || !logins.Add(fields[1]))
                throw new FormatException("Некорректная запись или дубликат в profile.csv.");

            profiles.Add(new Profile(id, fields[1], fields[2], fields[3], fields[4], year));
        }

        return profiles;
    }

    public static bool MatchesLegacyProfile(string filePath, Profile profile)
    {
        if (!File.Exists(filePath))
            return false;

        string? line = File.ReadLines(filePath).FirstOrDefault();
        if (string.IsNullOrWhiteSpace(line))
            return false;

        string[] fields = Csv.Parse(line);
        return fields.Length == 3 && fields[0] == profile.FirstName &&
            fields[1] == profile.LastName && int.TryParse(fields[2], out int year) && year == profile.BirthYear;
    }

    public static void SaveTodos(TodoList todos, string filePath)
    {
        var rows = new List<string> { TodoHeader };
        int i = 0;
        foreach (TodoItem item in todos)
        {
            rows.Add(FormattableString.Invariant(
                $"{i++};{Csv.Field(item.Text)};{item.Status};{item.LastUpdate:O}"));
        }

        WriteAtomic(filePath, rows);
    }

    public static TodoList LoadTodos(string filePath, List<TodoItem>? items = null)
    {
        var todos = new TodoList(items ?? new List<TodoItem>());
        if (!File.Exists(filePath))
            return todos;

        foreach (string line in File.ReadLines(filePath))
        {
            if (string.IsNullOrWhiteSpace(line) || line is TodoHeader or LegacyTodoHeader)
                continue;

            string[] fields = Csv.Parse(line);
            if (fields.Length != 4 || !int.TryParse(fields[0], out int index) || index != todos.Count ||
                !TryLoadStatus(fields[2], out TodoStatus status) || string.IsNullOrWhiteSpace(fields[1]) ||
                !DateTime.TryParse(fields[3], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime date))
                throw new FormatException($"Некорректная запись задачи {todos.Count} в {Path.GetFileName(filePath)}.");

            todos.Add(new TodoItem(fields[1], status, date));
        }

        return todos;
    }

    private static bool TryLoadStatus(string text, out TodoStatus status)
    {
        if (bool.TryParse(text, out bool done))
        {
            status = done ? TodoStatus.Completed : TodoStatus.NotStarted;
            return true;
        }

        return Syntax.TryStatus(text, out status);
    }

    private static void WriteAtomic(string filePath, IEnumerable<string> lines)
    {
        string temporary = filePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllLines(temporary, lines, new UTF8Encoding(false));
            File.Move(temporary, filePath, overwrite: File.Exists(filePath));
        }
        finally
        {
            if (File.Exists(temporary))
                File.Delete(temporary);
        }
    }
}
