using System.Globalization;
using System.Text;

namespace TodoListApp;

internal static class FileManager
{
    private const string TodoHeader = "Index;Text;Status;LastUpdate";
    private const string LegacyTodoHeader = "Index;Text;IsDone;LastUpdate";
    private static readonly string[] DateFormats = { "O", "yyyy-MM-dd'T'HH:mm:ss" };

    public static string DataDirectory => "data";
    public static string ProfileFilePath => Path.Combine(DataDirectory, "profile.txt");
    public static string TodoFilePath => Path.Combine(DataDirectory, "todo.csv");

    public static void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath))
        {
            Directory.CreateDirectory(dirPath);
        }
    }

    public static void SaveProfile(Profile profile, string filePath)
    {
        WriteLines(filePath, new[]
        {
            profile.FirstName,
            profile.LastName,
            profile.BirthYear.ToString(CultureInfo.InvariantCulture)
        });
    }

    public static Profile? LoadProfile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return null;
        }

        string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
        if (lines.Length == 0)
        {
            return null;
        }

        if (lines.Length != 3 || string.IsNullOrWhiteSpace(lines[0])
            || string.IsNullOrWhiteSpace(lines[1])
            || !int.TryParse(lines[2], out int birthYear)
            || birthYear < 1 || birthYear > DateTime.Now.Year)
        {
            throw new FormatException("Неверный формат файла profile.txt.");
        }

        return new Profile(lines[0], lines[1], birthYear);
    }

    public static void SaveTodos(TodoList todos, string filePath)
    {
        var lines = new string[todos.Count + 1];
        lines[0] = TodoHeader;
        int index = 0;
        foreach (TodoItem item in todos)
        {
            string text = EscapeText(item.Text);
            string status = item.Status.ToString();
            string date = item.LastUpdate.ToString("O", CultureInfo.InvariantCulture);
            lines[index + 1] = $"{index};\"{text}\";{status};{date}";
            index++;
        }

        WriteLines(filePath, lines);
    }

    public static TodoList LoadTodos(string filePath)
    {
        var todos = new TodoList();
        if (!File.Exists(filePath))
        {
            return todos;
        }

        int lineNumber = 0;
        foreach (string line in File.ReadLines(filePath, Encoding.UTF8))
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line) || lineNumber == 1 && (line == TodoHeader || line == LegacyTodoHeader))
            {
                continue;
            }

            todos.Add(ParseTodo(line, todos.Count, lineNumber));
        }

        return todos;
    }

    private static TodoItem ParseTodo(string line, int index, int lineNumber)
    {
        int textStart = line.IndexOf(';');
        int dateStart = line.LastIndexOf(';');
        int statusStart = dateStart >= 1 ? line.LastIndexOf(';', dateStart - 1) : -1;
        if (textStart < 1 || statusStart < textStart + 3
            || line[textStart + 1] != '"' || line[statusStart - 1] != '"'
            || !int.TryParse(line[..textStart], out int savedIndex) || savedIndex != index
            || !DateTime.TryParseExact(line[(dateStart + 1)..], DateFormats,
                CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime lastUpdate))
        {
            throw new FormatException($"Неверная строка {lineNumber} в файле todo.csv.");
        }

        string text = UnescapeText(line[(textStart + 2)..(statusStart - 1)]);
        TodoStatus status = ParseStatus(line[(statusStart + 1)..dateStart], lineNumber);
        return new TodoItem(text, status, lastUpdate);
    }

    private static TodoStatus ParseStatus(string value, int lineNumber)
    {
        if (bool.TryParse(value, out bool wasDone))
        {
            return wasDone ? TodoStatus.Completed : TodoStatus.NotStarted;
        }

        if (Enum.IsDefined(typeof(TodoStatus), value))
        {
            return Enum.Parse<TodoStatus>(value);
        }

        throw new FormatException($"Неизвестный статус в строке {lineNumber} файла todo.csv.");
    }

    private static string EscapeText(string text)
    {
        return text.Replace("\\", "\\\\").Replace("\"", "\"\"")
            .Replace("\r", "\\r").Replace("\n", "\\n");
    }

    private static string UnescapeText(string text)
    {
        text = text.Replace("\"\"", "\"");
        var result = new StringBuilder();
        for (int i = 0; i < text.Length; i++)
        {
            char current = text[i];
            if (current == '\\' && i + 1 < text.Length)
            {
                switch (text[i + 1])
                {
                    case '\\':
                        result.Append('\\');
                        i++;
                        continue;
                    case 'r':
                        result.Append('\r');
                        i++;
                        continue;
                    case 'n':
                        result.Append('\n');
                        i++;
                        continue;
                }
            }

            result.Append(current);
        }

        return result.ToString();
    }

    private static void WriteLines(string filePath, string[] lines)
    {
        string temporaryPath = $"{filePath}.{Guid.NewGuid():N}.tmp";
        try
        {
            File.WriteAllLines(temporaryPath, lines, Encoding.UTF8);
            File.Move(temporaryPath, filePath, overwrite: File.Exists(filePath));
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
