using System.Globalization;
using System.Text.RegularExpressions;

public static class FileManager
{
    private static readonly Regex Row = new(@"^\d+;""((?:[^""]|"""")*)"";([^;]+);([^;]+)$");

    public static void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath)) Directory.CreateDirectory(dirPath);
    }

    public static void SaveProfile(Profile profile, string filePath)
    {
        if (!File.Exists(filePath)) File.WriteAllText(filePath, "");
        File.WriteAllLines(filePath, new[] { profile.FirstName, profile.LastName, profile.BirthYear.ToString() });
    }

    public static Profile LoadProfile(string filePath)
    {
        if (!File.Exists(filePath)) return new Profile();
        string[] lines = File.ReadAllLines(filePath);
        if (lines.Length < 3 || !int.TryParse(lines[2], out int year)) return new Profile();
        return new Profile { FirstName = lines[0], LastName = lines[1], BirthYear = year };
    }

    public static void SaveTodos(TodoList todos, string filePath)
    {
        if (!File.Exists(filePath)) File.WriteAllText(filePath, "");
        var rows = new List<string> { "Index;Text;Status;LastUpdate" };
        for (int index = 0; index < todos.Count; index++)
        {
            TodoItem item = todos.GetItem(index);
            string text = item.Text.Replace("\n", "\\n").Replace("\"", "\"\"");
            rows.Add($"{index};\"{text}\";{item.Status};{item.LastUpdate:O}");
        }
        File.WriteAllLines(filePath, rows);
    }

    public static TodoList LoadTodos(string filePath)
    {
        var result = new TodoList();
        if (!File.Exists(filePath)) return result;
        foreach (string line in File.ReadLines(filePath).Skip(1))
        {
            Match match = Row.Match(line);
            if (!match.Success) continue;
            string text = match.Groups[1].Value.Replace("\"\"", "\"").Replace("\\n", "\n");
            if (!Enum.TryParse<TodoStatus>(match.Groups[2].Value, true, out var status) && Enum.IsDefined(status)) continue;
            if (!DateTime.TryParse(match.Groups[3].Value, CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind, out DateTime changed)) continue;
            result.Add(new TodoItem(text, status, changed));
        }
        return result;
    }
}
