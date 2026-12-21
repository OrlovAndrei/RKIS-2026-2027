using System.Globalization;
using System.Text;

namespace TodoListApp;

public static class FileManager
{
    public static string DataDirectoryPath =>
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");

    public static string ProfileFilePath =>
        Path.Combine(DataDirectoryPath, "profile.txt");

    public static string TodoFilePath =>
        Path.Combine(DataDirectoryPath, "todo.csv");

    public static void EnsureDataDirectory(string dirPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dirPath);
        Directory.CreateDirectory(dirPath);
    }

    public static void SaveProfile(Profile profile, string filePath)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        EnsureParentDirectory(filePath);

        string[] lines =
        {
            profile.FirstName,
            profile.LastName,
            profile.BirthYear.ToString(CultureInfo.InvariantCulture)
        };
        File.WriteAllLines(filePath, lines, new UTF8Encoding(false));
    }

    public static Profile LoadProfile(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Файл профиля не найден.", filePath);

        string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
        if (lines.Length < 3 ||
            string.IsNullOrWhiteSpace(lines[0]) ||
            string.IsNullOrWhiteSpace(lines[1]) ||
            !int.TryParse(lines[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int birthYear))
        {
            throw new InvalidDataException("Файл профиля имеет неверный формат.");
        }

        return new Profile(lines[0], lines[1], birthYear);
    }

    public static void SaveTodos(TodoList todos, string filePath)
    {
        ArgumentNullException.ThrowIfNull(todos);
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        EnsureParentDirectory(filePath);

        List<string> lines = new() { "Index;Text;IsDone;LastUpdate" };
        for (int i = 0; i < todos.Count; i++)
        {
            TodoItem item = todos.GetItem(i);
            string lastUpdate = item.LastUpdate.ToString("O", CultureInfo.InvariantCulture);
            lines.Add($"{i};{EscapeCsv(item.Text)};{item.IsDone};{lastUpdate}");
        }

        File.WriteAllLines(filePath, lines, new UTF8Encoding(false));
    }

    public static TodoList LoadTodos(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Файл задач не найден.", filePath);

        string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
        TodoList todos = new();
        if (lines.Length == 0)
            return todos;

        int firstDataLine = lines[0] == "Index;Text;IsDone;LastUpdate" ? 1 : 0;
        int expectedIndex = 0;
        for (int lineNumber = firstDataLine; lineNumber < lines.Length; lineNumber++)
        {
            if (string.IsNullOrWhiteSpace(lines[lineNumber]))
                continue;

            List<string> fields = ParseCsvLine(lines[lineNumber]);
            if (fields.Count != 4 ||
                !int.TryParse(fields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int index) ||
                index != expectedIndex ||
                !bool.TryParse(fields[2], out bool isDone) ||
                !DateTime.TryParseExact(
                    fields[3],
                    "O",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind,
                    out DateTime lastUpdate))
            {
                throw new InvalidDataException($"Некорректная запись задач в строке {lineNumber + 1}.");
            }

            string text = fields[1].Replace("\\n", "\n", StringComparison.Ordinal);
            todos.Add(new TodoItem(text, isDone, lastUpdate));
            expectedIndex++;
        }

        return todos;
    }

    private static string EscapeCsv(string text)
    {
        string escaped = text.Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace('\r', '\n')
            .Replace("\"", "\"\"", StringComparison.Ordinal)
            .Replace("\n", "\\n", StringComparison.Ordinal);
        return $"\"{escaped}\"";
    }

    private static List<string> ParseCsvLine(string line)
    {
        List<string> fields = new();
        StringBuilder field = new();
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
            else
            {
                field.Append(current);
            }
        }

        if (insideQuotes)
            throw new InvalidDataException("Незакрытое quoted-поле в CSV-файле задач.");

        fields.Add(field.ToString());
        return fields;
    }

    private static void EnsureParentDirectory(string filePath)
    {
        string? directoryPath = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directoryPath))
            EnsureDataDirectory(directoryPath);
    }
}
