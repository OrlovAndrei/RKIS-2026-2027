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

    public static void SaveProfile(Profile profile, string filePath) =>
        WriteLines(filePath, [profile.FirstName, profile.LastName, profile.BirthYear.ToString()]);

    public static Profile LoadProfile(string filePath)
    {
        string[] lines = File.ReadAllLines(filePath);
        if (lines.Length != 3 || !int.TryParse(lines[2], out int year))
            throw new InvalidDataException("Ошибка в файле профиля.");
        return new Profile(lines[0], lines[1], year);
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
