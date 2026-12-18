using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

internal static class FileManager
{
    private const string TodoHeader = "Index;Text;IsDone;LastUpdate";
    private const string TimestampFormat = "yyyy-MM-dd'T'HH:mm:ss";

    private static readonly Regex TodoRow = new(
        @"^(?<index>[0-9]+);""(?<text>(?:[^""]|"""")*)"";(?<done>true|false);(?<date>[^;]+)$");
    private static readonly Regex TextEscape = new(@"\\(\\|n|r)");

    public static string DataDirectoryPath { get; } = Path.Combine(AppContext.BaseDirectory, "data");
    public static string ProfileFilePath { get; } = Path.Combine(DataDirectoryPath, "profile.txt");
    public static string TodoFilePath { get; } = Path.Combine(DataDirectoryPath, "todo.csv");

    public static void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath))
        {
            Directory.CreateDirectory(dirPath);
        }
    }

    public static void SaveProfile(Profile profile, string filePath)
    {
        string contents = profile.HasData
            ? string.Join("\n", profile.FirstName, profile.LastName, profile.BirthYear.ToString(CultureInfo.InvariantCulture))
            : "";
        WriteFile(filePath, contents);
    }

    public static Profile LoadProfile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return new Profile();
        }

        string[] lines = File.ReadAllLines(filePath);
        if (lines.Length == 0)
        {
            return new Profile();
        }

        if (lines.Length != 3 || string.IsNullOrWhiteSpace(lines[0]) || string.IsNullOrWhiteSpace(lines[1])
            || !int.TryParse(lines[2], NumberStyles.None, CultureInfo.InvariantCulture, out int year)
            || year < 1 || year > DateTime.Now.Year)
        {
            throw new InvalidDataException("Неверный формат файла profile.txt.");
        }

        return new Profile(lines[0], lines[1], year);
    }

    public static void SaveTodos(TodoList todos, string filePath)
    {
        var csv = new StringBuilder();
        csv.AppendLine(TodoHeader);
        for (int index = 0; index < todos.Count; index++)
        {
            if (todos.GetItem(index) is TodoItem item)
            {
                string done = item.IsDone ? "true" : "false";
                string timestamp = item.LastUpdate.ToString(TimestampFormat, CultureInfo.InvariantCulture);
                csv.AppendLine($"{index};{EscapeCsv(item.Text)};{done};{timestamp}");
            }
        }

        WriteFile(filePath, csv.ToString());
    }

    public static TodoList LoadTodos(string filePath)
    {
        var todos = new TodoList();
        if (!File.Exists(filePath))
        {
            return todos;
        }

        bool firstLine = true;
        foreach (string line in File.ReadLines(filePath))
        {
            if (firstLine && line == TodoHeader)
            {
                firstLine = false;
                continue;
            }

            firstLine = false;
            if (line.Length == 0)
            {
                continue;
            }

            Match row = TodoRow.Match(line);
            if (!row.Success
                || !int.TryParse(row.Groups["index"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out int index)
                || index != todos.Count
                || !bool.TryParse(row.Groups["done"].Value, out bool done)
                || !DateTime.TryParseExact(row.Groups["date"].Value, TimestampFormat,
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime timestamp))
            {
                throw new InvalidDataException($"Неверная запись в todo.csv для индекса {todos.Count}.");
            }

            todos.Add(new TodoItem(UnescapeCsv(row.Groups["text"].Value), done, timestamp));
        }

        return todos;
    }

    private static string EscapeCsv(string text)
    {
        return "\"" + text.Replace("\\", "\\\\").Replace("\"", "\"\"")
            .Replace("\r", "\\r").Replace("\n", "\\n") + "\"";
    }

    private static string UnescapeCsv(string text)
    {
        return TextEscape.Replace(text.Replace("\"\"", "\""), match => match.Groups[1].Value switch
        {
            "n" => "\n",
            "r" => "\r",
            _ => "\\"
        });
    }

    private static void WriteFile(string filePath, string contents)
    {
        bool alreadyExists = File.Exists(filePath);
        string temporaryPath = $"{filePath}.{Guid.NewGuid():N}.tmp";
        try
        {
            File.WriteAllText(temporaryPath, contents, Encoding.UTF8);
            File.Move(temporaryPath, filePath, overwrite: alreadyExists);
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
