using System.Globalization;
using System.Text;
using Microsoft.VisualBasic.FileIO;

internal static class FileManager
{
    private const string TodoHeader = "Index;Text;Status;LastUpdate";
    private const string PreviousTodoHeader = "Index;Text;IsDone;LastUpdate";

    public static void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath))
        {
            Directory.CreateDirectory(dirPath);
        }
    }

    public static void SaveProfile(Profile profile, string filePath)
    {
        SaveText(filePath, string.Join("\n", profile.FirstName, profile.LastName, profile.BirthYear.ToString(CultureInfo.InvariantCulture)) + "\n");
    }

    public static Profile? LoadProfile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return null;
        }

        string[] lines = File.ReadAllLines(filePath);
        if (lines.Length != 3 || string.IsNullOrWhiteSpace(lines[0]) || string.IsNullOrWhiteSpace(lines[1])
            || !Profile.TryParseBirthYear(lines[2], out int birthYear))
        {
            throw new FormatException("Не удалось прочитать данные в profile.txt.");
        }

        return new Profile(lines[0], lines[1], birthYear);
    }

    public static void SaveTodos(TodoList todos, string filePath)
    {
        var csv = new StringBuilder().AppendLine(TodoHeader);
        for (int index = 0; index < todos.Count; index++)
        {
            TodoItem item = todos[index];
            string status = item.Status.ToString();
            csv.AppendLine(FormattableString.Invariant($"{index};{EscapeCsv(item.Text)};{status};{item.LastUpdate:O}"));
        }

        SaveText(filePath, csv.ToString());
    }

    public static TodoList LoadTodos(string filePath)
    {
        var todos = new TodoList();
        if (!File.Exists(filePath))
        {
            return todos;
        }

        using var parser = new TextFieldParser(new StringReader(File.ReadAllText(filePath)))
        {
            TrimWhiteSpace = false,
            HasFieldsEnclosedInQuotes = true
        };
        parser.SetDelimiters(";");
        string? header = parser.ReadLine();
        bool legacyFormat = header == PreviousTodoHeader;
        if (header != TodoHeader && !legacyFormat)
        {
            throw new FormatException("В todo.csv отсутствует заголовок с именами столбцов.");
        }

        while (!parser.EndOfData)
        {
            long lineNumber = parser.LineNumber;
            string[]? fields;
            try
            {
                fields = parser.ReadFields();
            }
            catch (MalformedLineException error)
            {
                throw new FormatException($"Строка {lineNumber} в todo.csv повреждена.", error);
            }

            if (fields is not { Length: 4 }
                || !int.TryParse(fields[0], NumberStyles.None, CultureInfo.InvariantCulture, out int index) || index != todos.Count
                || !TryReadStatus(fields[2], legacyFormat, out TodoStatus status)
                || !DateTime.TryParse(fields[3], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime lastUpdate))
            {
                throw new FormatException($"Строка {lineNumber} в todo.csv повреждена.");
            }

            todos.Add(new TodoItem(UnescapeText(fields[1]), status, lastUpdate));
        }

        return todos;
    }

    private static bool TryReadStatus(string value, bool legacyFormat, out TodoStatus status)
    {
        status = TodoStatus.NotStarted;
        if (legacyFormat)
        {
            if (!bool.TryParse(value, out bool isDone))
            {
                return false;
            }

            status = isDone ? TodoStatus.Completed : TodoStatus.NotStarted;
            return true;
        }

        if (!Enum.GetNames<TodoStatus>().Contains(value, StringComparer.OrdinalIgnoreCase))
        {
            return false;
        }

        status = Enum.Parse<TodoStatus>(value, ignoreCase: true);
        return true;
    }

    private static string EscapeCsv(string text)
    {
        string escaped = text.Replace("\\", "\\\\").Replace("\r", "\\r").Replace("\n", "\\n").Replace("\"", "\"\"");
        return $"\"{escaped}\"";
    }

    private static string UnescapeText(string text)
    {
        var result = new StringBuilder();
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] == '\\' && i + 1 < text.Length && text[i + 1] is '\\' or 'r' or 'n')
            {
                i++;
                result.Append(text[i] switch { 'r' => '\r', 'n' => '\n', _ => '\\' });
            }
            else
            {
                result.Append(text[i]);
            }
        }

        return result.ToString();
    }

    private static void SaveText(string filePath, string text)
    {
        string temporaryPath = $"{filePath}.{Guid.NewGuid():N}.tmp";
        try
        {
            File.WriteAllText(temporaryPath, text, Encoding.UTF8);
            File.Move(temporaryPath, filePath, overwrite: true);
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
