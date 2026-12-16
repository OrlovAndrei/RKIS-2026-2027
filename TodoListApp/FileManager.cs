using System.Globalization;
using System.Text;

namespace TodoListApp;

public static class FileManager
{
    public static string DataDirectoryPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");

    public static string ProfileFilePath => Path.Combine(DataDirectoryPath, "profile.txt");

    public static string TodoFilePath => Path.Combine(DataDirectoryPath, "todo.csv");

    public static void EnsureDataDirectory(string dirPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dirPath);
        if (!Directory.Exists(dirPath))
            Directory.CreateDirectory(dirPath);
    }

    public static void SaveProfile(Profile profile, string filePath)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        string? directoryPath = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directoryPath))
            EnsureDataDirectory(directoryPath);

        EnsureFileExists(filePath);
        string[] lines =
        {
            profile.FirstName,
            profile.LastName,
            profile.BirthYear.ToString(CultureInfo.InvariantCulture)
        };

        File.WriteAllLines(filePath, lines, Encoding.UTF8);
    }

    public static Profile LoadProfile(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Файл профиля не найден.", filePath);

        string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
        if (lines.Length < 3 || string.IsNullOrWhiteSpace(lines[0]) ||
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

        string? directoryPath = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directoryPath))
            EnsureDataDirectory(directoryPath);

        EnsureFileExists(filePath);
        List<string> lines = new() { "Index;Text;Status;LastUpdate" };
        int index = 0;
        foreach (TodoItem item in todos)
        {
            string lastUpdate = item.LastUpdate.ToString("O", CultureInfo.InvariantCulture);
            lines.Add($"{index};{EscapeCsv(item.Text)};{item.Status};{lastUpdate}");
            index++;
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

        bool isLegacyFormat = lines[0] == "Index;Text;IsDone;LastUpdate";
        int firstDataLine = lines[0] == "Index;Text;Status;LastUpdate" || isLegacyFormat ? 1 : 0;
        int expectedIndex = 0;
        for (int lineNumber = firstDataLine; lineNumber < lines.Length; lineNumber++)
        {
            if (string.IsNullOrWhiteSpace(lines[lineNumber]))
                continue;

            List<string> fields = ParseCsvLine(lines[lineNumber]);
            if (fields.Count != 4 ||
                !int.TryParse(fields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int index) ||
                index != expectedIndex ||
                !DateTime.TryParseExact(
                    fields[3],
                    "O",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind,
                    out DateTime lastUpdate))
            {
                throw new InvalidDataException($"Некорректная запись задач в строке {lineNumber + 1}.");
            }

            TodoStatus status;
            if (isLegacyFormat && bool.TryParse(fields[2], out bool isDone))
            {
                status = isDone ? TodoStatus.Completed : TodoStatus.NotStarted;
            }
            else
            {
                try
                {
                    status = Enum.Parse<TodoStatus>(fields[2], true);
                }
                catch (ArgumentException exception)
                {
                    throw new InvalidDataException($"Некорректный статус задачи в строке {lineNumber + 1}.", exception);
                }

                if (!Enum.IsDefined(status) ||
                    !string.Equals(Enum.GetName(status), fields[2], StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException($"Некорректный статус задачи в строке {lineNumber + 1}.");
            }

            string text = fields[1].Replace("\\n", "\n", StringComparison.Ordinal);
            TodoItem item = new(text, status, lastUpdate);
            todos.Add(item);
            expectedIndex++;
        }

        return todos;
    }

    private static string EscapeCsv(string value)
    {
        string escaped = value.Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace('\r', '\n')
            .Replace("\"", "\"\"", StringComparison.Ordinal)
            .Replace("\n", "\\n", StringComparison.Ordinal);

        return $"\"{escaped}\"";
    }

    private static void EnsureFileExists(string filePath)
    {
        if (!File.Exists(filePath))
            File.WriteAllText(filePath, string.Empty, Encoding.UTF8);
    }

    private static List<string> ParseCsvLine(string line)
    {
        List<string> fields = new();
        int position = 0;

        while (position <= line.Length)
        {
            if (position < line.Length && line[position] == '"')
            {
                position++;
                StringBuilder field = new();
                bool closed = false;

                while (position < line.Length)
                {
                    if (line[position] != '"')
                    {
                        field.Append(line[position]);
                        position++;
                    }
                    else if (position + 1 < line.Length && line[position + 1] == '"')
                    {
                        field.Append('"');
                        position += 2;
                    }
                    else
                    {
                        position++;
                        closed = true;
                        break;
                    }
                }

                if (!closed || (position < line.Length && line[position] != ';'))
                    throw new InvalidDataException("Некорректное поле в CSV-файле задач.");

                fields.Add(field.ToString());
            }
            else
            {
                int separatorIndex = line.IndexOf(';', position);
                if (separatorIndex < 0)
                {
                    fields.Add(line[position..]);
                    break;
                }

                fields.Add(line[position..separatorIndex]);
                position = separatorIndex;
            }

            if (position == line.Length)
                break;

            if (line[position] != ';')
                throw new InvalidDataException("Некорректный разделитель в CSV-файле задач.");

            position++;
            if (position == line.Length)
            {
                fields.Add(string.Empty);
                break;
            }
        }

        return fields;
    }
}
