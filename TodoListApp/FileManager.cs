using System.Globalization;
using System.Text;
using Microsoft.VisualBasic.FileIO;

public static class FileManager
{
    public static void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath))
            Directory.CreateDirectory(dirPath);
    }

    public static void SaveProfile(Profile profile, string filePath)
    {
        string[] lines = { profile.FirstName, profile.LastName, profile.BirthYear.ToString() };
        File.WriteAllLines(filePath, lines);
    }

    public static Profile? LoadProfile(string filePath)
    {
        if (!File.Exists(filePath)) return null;
        string[] lines = File.ReadAllLines(filePath);
        if (lines.Length == 0) return null;
        if (lines.Length != 3 || string.IsNullOrWhiteSpace(lines[0]) ||
            string.IsNullOrWhiteSpace(lines[1]) || !int.TryParse(lines[2], out int year) ||
            year < 1900 || year > DateTime.Now.Year)
            throw new InvalidDataException("Проверьте содержимое profile.txt");
        return new Profile(lines[0], lines[1], year);
    }

    public static void SaveTodos(TodoList todos, string filePath)
    {
        var lines = new List<string> { "Index;Text;Status;LastUpdate" };
        int i = 0;
        foreach (TodoItem item in todos)
        {
            string text = item.Text.Replace("\\", "\\\\").Replace("\n", "\\n").Replace("\"", "\"\"");
            lines.Add($"{i};\"{text}\";{item.Status.ToString()};{item.LastUpdate:O}");
            i++;
        }
        string temp = filePath + ".tmp";
        File.WriteAllLines(temp, lines);
        File.Move(temp, filePath, true);
    }

    private static string DecodeText(string value)
    {
        var result = new StringBuilder();
        for (int i = 0; i < value.Length; i++)
        {
            if (value[i] == '\\' && i + 1 < value.Length)
            {
                if (value[i + 1] == 'n' || value[i + 1] == '\\')
                {
                    i++;
                    result.Append(value[i] == 'n' ? '\n' : '\\');
                    continue;
                }
            }
            result.Append(value[i]);
        }
        return result.ToString();
    }

    public static TodoList LoadTodos(string filePath)
    {
        var list = new TodoList();
        if (!File.Exists(filePath)) return list;
        using var csv = new TextFieldParser(filePath, Encoding.UTF8);
        csv.SetDelimiters(";");
        csv.HasFieldsEnclosedInQuotes = true;
        csv.TrimWhiteSpace = false;
        string? header = csv.ReadLine();
        bool oldFormat = header == "Index;Text;IsDone;LastUpdate";
        if (!oldFormat && header != "Index;Text;Status;LastUpdate")
            throw new InvalidDataException("Проверьте заголовок todo.csv");

        while (!csv.EndOfData)
        {
            long line = csv.LineNumber;
            string[]? fields = csv.ReadFields();
            if (fields == null || fields.Length != 4 ||
                fields[0] != list.Count.ToString(CultureInfo.InvariantCulture) ||
                string.IsNullOrWhiteSpace(DecodeText(fields[1])) ||
                !DateTime.TryParseExact(fields[3], "O", CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind, out DateTime date) || date == default)
                throw new InvalidDataException($"Ошибка в строке {line} файла todo.csv");

            TodoStatus status;
            if (oldFormat)
            {
                if (!bool.TryParse(fields[2], out bool done))
                    throw new InvalidDataException($"Неверная отметка в строке {line} файла todo.csv");
                status = done ? TodoStatus.Completed : TodoStatus.NotStarted;
            }
            else
            {
                if (!Enum.IsDefined(typeof(TodoStatus), fields[2]))
                    throw new InvalidDataException($"Неверный статус в строке {line} файла todo.csv");
                status = Enum.Parse<TodoStatus>(fields[2]);
            }
            list.Add(new TodoItem(DecodeText(fields[1]), status, date));
        }
        return list;
    }
}
