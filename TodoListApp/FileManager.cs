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
        while (!csv.EndOfData)
        {
            string[]? fields = csv.ReadFields();
            if (fields == null || fields[0] == "Index") continue;
            if (fields.Length != 4 || !int.TryParse(fields[0], out int index) || index < 0 ||
                !DateTime.TryParse(fields[3], CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind, out DateTime date))
                throw new InvalidDataException("Проверьте строку задачи в todo.csv");
            string value = fields[2];
            if (bool.TryParse(value, out bool completed))
                value = completed ? "Completed" : "NotStarted";
            if (!Enum.IsDefined(typeof(TodoStatus), value))
                throw new InvalidDataException("Неверный статус в todo.csv");
            TodoStatus status = Enum.Parse<TodoStatus>(value);
            list.Add(new TodoItem(DecodeText(fields[1]), status, date));
        }
        return list;
    }
}
