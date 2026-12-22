using System.Globalization;
using System.Text;

namespace TodoListApp;

internal static class FileManager
{
    private const string Header = "Index;Text;Status;LastUpdate";
    private const string PreviousHeader = "Index;Text;IsDone;LastUpdate";
    private const string TimestampFormat = "yyyy-MM-dd'T'HH:mm:ss";

    public static void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath))
            Directory.CreateDirectory(dirPath);
    }

    public static void SaveProfile(Profile profile, string filePath)
    {
        WriteLines(filePath, new[] { profile.FirstName, profile.LastName, profile.BirthYear.ToString(CultureInfo.InvariantCulture) });
    }

    public static Profile? LoadProfile(string filePath)
    {
        if (!File.Exists(filePath))
            return null;

        string[] lines = File.ReadAllLines(filePath);
        if (lines.Length == 0)
            return null;

        if (lines.Length != 3 || string.IsNullOrWhiteSpace(lines[0]) || string.IsNullOrWhiteSpace(lines[1]) ||
            !int.TryParse(lines[2], out int year) || year < 1 || year > DateTime.Now.Year)
        {
            throw new InvalidDataException("Проверьте формат файла profile.txt.");
        }

        return new Profile(lines[0], lines[1], year);
    }

    public static void SaveTodos(TodoList todos, string filePath)
    {
        WriteLines(filePath, FormatRows(todos));
    }

    private static IEnumerable<string> FormatRows(TodoList todos)
    {
        yield return Header;
        int index = 0;
        foreach (TodoItem item in todos)
        {
            string status = item.Status.ToString();
            string date = item.LastUpdate.ToString(TimestampFormat, CultureInfo.InvariantCulture);
            yield return $"{index};{EscapeText(item.Text)};{status};{date}";
            index++;
        }
    }

    public static TodoList LoadTodos(string filePath)
    {
        var todos = new TodoList(filePath);
        if (!File.Exists(filePath))
            return todos;

        int lineNumber = 0;
        foreach (string line in File.ReadLines(filePath))
        {
            lineNumber++;
            if (lineNumber == 1 && (line == Header || line == PreviousHeader))
                continue;

            todos.Add(ParseRow(line, todos.Count, lineNumber));
        }

        return todos;
    }

    private static TodoItem ParseRow(string line, int index, int lineNumber)
    {
        int first = line.IndexOf(';');
        int last = line.LastIndexOf(';');
        int beforeStatus = last > 0 ? line.LastIndexOf(';', last - 1) : -1;
        if (first < 1 || beforeStatus <= first + 2 || line[first + 1] != '"' || line[beforeStatus - 1] != '"' ||
            !int.TryParse(line[..first], out int storedIndex) || storedIndex != index ||
            !DateTime.TryParse(line[(last + 1)..], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime updated))
        {
            throw new InvalidDataException($"Неверная запись в todo.csv, строка {lineNumber}.");
        }

        TodoStatus status = ParseStoredStatus(line[(beforeStatus + 1)..last], lineNumber);
        return new TodoItem(UnescapeText(line[(first + 2)..(beforeStatus - 1)]), status, updated);
    }

    private static TodoStatus ParseStoredStatus(string value, int lineNumber)
    {
        if (bool.TryParse(value, out bool wasDone))
            return wasDone ? TodoStatus.Completed : TodoStatus.NotStarted;

        if (Enum.GetNames<TodoStatus>().Contains(value, StringComparer.OrdinalIgnoreCase))
            return Enum.Parse<TodoStatus>(value, ignoreCase: true);

        throw new InvalidDataException($"Неизвестный статус в todo.csv, строка {lineNumber}.");
    }

    private static string EscapeText(string text) =>
        "\"" + text.Replace("\\", "\\\\").Replace("\r", "\\r").Replace("\n", "\\n").Replace("\"", "\"\"") + "\"";

    private static string UnescapeText(string text)
    {
        var result = new StringBuilder();
        text = text.Replace("\"\"", "\"");
        for (int index = 0; index < text.Length; index++)
        {
            char character = text[index];
            if (character == '\\' && index + 1 < text.Length)
            {
                char escaped = text[index + 1];
                if (escaped is '\\' or 'r' or 'n')
                {
                    result.Append(escaped == 'r' ? '\r' : escaped == 'n' ? '\n' : '\\');
                    index++;
                    continue;
                }
            }

            result.Append(character);
        }

        return result.ToString();
    }

    private static void WriteLines(string filePath, IEnumerable<string> lines)
    {
        string temporaryPath = $"{filePath}.{Guid.NewGuid():N}.tmp";
        try
        {
            File.WriteAllLines(temporaryPath, lines);
            File.Move(temporaryPath, filePath, overwrite: File.Exists(filePath));
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }
}
