using System.Globalization;
using System.Text;

internal static class FileManager
{
    private const string TodoHeader = "Index;Text;Status;LastUpdate";
    private const string LegacyTodoHeader = "Index;Text;IsDone;LastUpdate";

    public static void EnsureDataDirectory(string dirPath) => Directory.CreateDirectory(dirPath);

    public static void SaveProfile(Profile profile, string filePath)
        => WriteAtomic(filePath, new[] { string.Join(';', Csv.Field(profile.FirstName),
            Csv.Field(profile.LastName), profile.BirthYear.ToString(CultureInfo.InvariantCulture)) });

    public static Profile? LoadProfile(string filePath)
    {
        if (!File.Exists(filePath))
            return null;

        string? line = File.ReadLines(filePath).FirstOrDefault();
        if (string.IsNullOrWhiteSpace(line))
            return null;

        string[] fields = Csv.Parse(line);
        if (fields.Length != 3 || string.IsNullOrWhiteSpace(fields[0]) || string.IsNullOrWhiteSpace(fields[1]) ||
            !int.TryParse(fields[2], out int year) || year < 1 || year > DateTime.Now.Year)
            throw new FormatException("Некорректный файл профиля.");

        return new Profile(fields[0], fields[1], year);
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

    public static TodoList LoadTodos(string filePath)
    {
        var todos = new TodoList();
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
