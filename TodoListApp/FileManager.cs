using System.Globalization;
using System.Text;
using Microsoft.VisualBasic.FileIO;

internal static class FileManager
{
    private const string TodoHeader = "Index;Text;IsDone;LastUpdate";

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
            TodoItem item = todos.GetItem(index)!;
            string isDone = item.IsDone ? "true" : "false";
            csv.AppendLine(FormattableString.Invariant($"{index};{EscapeCsv(item.Text)};{isDone};{item.LastUpdate:O}"));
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
        if (parser.ReadLine() != TodoHeader)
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
                || !bool.TryParse(fields[2], out bool isDone)
                || !DateTime.TryParse(fields[3], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime lastUpdate))
            {
                throw new FormatException($"Строка {lineNumber} в todo.csv повреждена.");
            }

            todos.Add(new TodoItem(UnescapeText(fields[1]), isDone, lastUpdate));
        }

        return todos;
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
