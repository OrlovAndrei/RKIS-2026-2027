using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

public static class FileManager
{
    private const string IsoDateFormat = "yyyy-MM-ddTHH:mm:ss";
    private const string CsvHeader = "Index;Text;Status;LastUpdate";

    public static void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath))
        {
            Directory.CreateDirectory(dirPath);
        }
    }

    public static void SaveProfile(Profile profile, string filePath)
    {
        string? dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(dir))
        {
            EnsureDataDirectory(dir);
        }

        if (!File.Exists(filePath))
        {
            using (File.Create(filePath)) { }
        }

        string[] lines =
        {
            profile.FirstName,
            profile.LastName,
            profile.BirthYear.ToString()
        };

        File.WriteAllLines(filePath, lines, Encoding.UTF8);
    }

    public static Profile LoadProfile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return new Profile(string.Empty, string.Empty, DateTime.Now.Year);
        }

        string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
        string firstName = lines.Length > 0 ? lines[0].Trim() : string.Empty;
        string lastName = lines.Length > 1 ? lines[1].Trim() : string.Empty;
        int birthYear = DateTime.Now.Year;

        if (lines.Length > 2)
        {
            int.TryParse(lines[2].Trim(), out birthYear);
        }

        return new Profile(firstName, lastName, birthYear);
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
            using (File.Create(filePath)) { }
        }

        List<string> lines = new List<string> { CsvHeader };

        int index = 0;
        foreach (TodoItem item in todos)
        {
            string escapedText = (item.Text ?? string.Empty)
                .Replace("\r\n", "\n")
                .Replace("\n", "\\n")
                .Replace("\"", "\"\"");

            string statusStr = item.Status.ToString();
            string dateStr = item.LastUpdate.ToString(IsoDateFormat, CultureInfo.InvariantCulture);

            lines.Add($"{index};\"{escapedText}\";{statusStr};{dateStr}");
            index++;
        }

        File.WriteAllLines(filePath, lines, Encoding.UTF8);
    }

    public static TodoList LoadTodos(string filePath)
    {
        TodoList todoList = new TodoList();

        if (!File.Exists(filePath))
        {
            return todoList;
        }

        string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("Index;"))
            {
                continue;
            }

            if (TryParseCsvLine(line, out TodoItem? item) && item != null)
            {
                todoList.Add(item);
            }
        }

        return todoList;
    }

    private static bool TryParseCsvLine(string line, out TodoItem? item)
    {
        item = null;

        int firstSemi = line.IndexOf(';');
        int lastSemi = line.LastIndexOf(';');
        if (firstSemi < 0 || lastSemi <= firstSemi)
        {
            return false;
        }

        int secondLastSemi = line.LastIndexOf(';', lastSemi - 1);
        if (secondLastSemi <= firstSemi)
        {
            return false;
        }

        string rawText = line.Substring(firstSemi + 1, secondLastSemi - firstSemi - 1).Trim();
        string rawStatus = line.Substring(secondLastSemi + 1, lastSemi - secondLastSemi - 1).Trim();
        string rawDate = line.Substring(lastSemi + 1).Trim();

        if (rawText.Length >= 2 && rawText.StartsWith("\"") && rawText.EndsWith("\""))
        {
            rawText = rawText.Substring(1, rawText.Length - 2);
        }

        string unescapedText = rawText
            .Replace("\"\"", "\"")
            .Replace("\\n", "\n");

        TodoStatus status = Enum.Parse<TodoStatus>(rawStatus, ignoreCase: true);

        if (!DateTime.TryParseExact(
            rawDate,
            IsoDateFormat,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime lastUpdate))
        {
            DateTime.TryParse(rawDate, out lastUpdate);
        }

        item = new TodoItem(unescapedText, status, lastUpdate);
        return true;
    }
}