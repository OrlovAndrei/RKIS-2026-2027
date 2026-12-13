using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

static class FileManager
{
    public static void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath))
        {
            Directory.CreateDirectory(dirPath);
        }
    }

    public static void SaveProfiles(List<Profile> profiles, string filePath)
    {
        string? dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(dir))
        {
            EnsureDataDirectory(dir);
        }

        string[] lines = new string[profiles.Count + 1];
        lines[0] = "Id;Login;Password;FirstName;LastName;BirthYear";

        for (int i = 0; i < profiles.Count; i++)
        {
            Profile profile = profiles[i];
            string login = EscapeCsv(profile.Login);
            string password = EscapeCsv(profile.Password);
            string firstName = EscapeCsv(profile.FirstName);
            string lastName = EscapeCsv(profile.LastName);
            lines[i + 1] = $"{profile.Id};{login};{password};{firstName};{lastName};{profile.BirthYear}";
        }

        File.WriteAllLines(filePath, lines);
    }

    public static List<Profile> LoadProfiles(string filePath)
    {
        List<Profile> profiles = new List<Profile>();

        if (!File.Exists(filePath))
        {
            return profiles;
        }

        string[] lines = File.ReadAllLines(filePath);
        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("Id;"))
            {
                continue;
            }

            string[] parts = ParseCsvLine(line, 6);
            if (!Guid.TryParse(parts[0], out Guid id))
            {
                continue;
            }

            if (!int.TryParse(parts[5], out int birthYear))
            {
                continue;
            }

            string login = UnescapeCsv(parts[1]);
            string password = UnescapeCsv(parts[2]);
            string firstName = UnescapeCsv(parts[3]);
            string lastName = UnescapeCsv(parts[4]);

            profiles.Add(new Profile(id, login, password, firstName, lastName, birthYear));
        }

        return profiles;
    }

    public static void SaveTodos(TodoList todos, string filePath)
    {
        string? dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(dir))
        {
            EnsureDataDirectory(dir);
        }

        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, "");
        }

        string[] lines = new string[todos.Count + 1];
        lines[0] = "Index;Text;Status;LastUpdate";

        int index = 0;
        foreach (TodoItem item in todos)
        {
            string escapedText = EscapeCsv(item.Text);
            string status = item.Status.ToString();
            string date = item.LastUpdate.ToString("yyyy-MM-ddTHH:mm:ss");
            lines[index + 1] = $"{index};{escapedText};{status};{date}";
            index++;
        }

        File.WriteAllLines(filePath, lines);
    }

    public static void SaveTodoList(TodoItem item)
    {
        if (!string.IsNullOrEmpty(AppInfo.TodoFilePath))
        {
            SaveTodos(AppInfo.Todos, AppInfo.TodoFilePath);
        }
    }

    public static List<TodoItem> LoadTodoItems(string filePath)
    {
        List<TodoItem> items = new List<TodoItem>();

        if (!File.Exists(filePath))
        {
            return items;
        }

        string[] lines = File.ReadAllLines(filePath);
        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("Index;"))
            {
                continue;
            }

            string[] parts = ParseCsvLine(line, 4);
            if (parts.Length < 4 || string.IsNullOrEmpty(parts[3]))
            {
                continue;
            }

            string text = UnescapeCsv(parts[1]);
            TodoStatus status = TodoStatus.NotStarted;
            try
            {
                status = Enum.Parse<TodoStatus>(parts[2], true);
            }
            catch
            {
                status = TodoStatus.NotStarted;
            }
            DateTime lastUpdate = DateTime.TryParse(parts[3], out DateTime parsedDate)
                ? parsedDate
                : DateTime.Now;

            items.Add(new TodoItem(text, status, lastUpdate));
        }

        return items;
    }

    public static TodoList LoadTodos(string filePath)
    {
        return new TodoList(LoadTodoItems(filePath));
    }

    private static string EscapeCsv(string text)
    {
        string normalized = text.Replace("\r\n", "\n");
        return "\"" + normalized.Replace("\"", "\"\"").Replace("\n", "\\n") + "\"";
    }

    private static string UnescapeCsv(string text)
    {
        string value = text;
        if (value.StartsWith("\"") && value.EndsWith("\"") && value.Length >= 2)
        {
            value = value.Substring(1, value.Length - 2);
        }
        return value.Replace("\\n", "\n").Replace("\"\"", "\"");
    }

    private static string[] ParseCsvLine(string line, int columnCount)
    {
        string[] parts = new string[columnCount];
        for (int i = 0; i < columnCount; i++)
        {
            parts[i] = "";
        }

        bool inQuotes = false;
        int partIndex = 0;
        StringBuilder current = new StringBuilder();

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (c == '"')
            {
                inQuotes = !inQuotes;
                current.Append(c);
            }
            else if (c == ';' && !inQuotes && partIndex < columnCount - 1)
            {
                parts[partIndex] = current.ToString();
                partIndex++;
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        parts[partIndex] = current.ToString();
        return parts;
    }
}
