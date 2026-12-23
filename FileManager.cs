using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using TodoListApp;

namespace TodoListApp;

public static class FileManager
{
    private const string DateFormat = "yyyy-MM-ddTHH:mm:ss";

    public static void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath))
            Directory.CreateDirectory(dirPath);
    }

    // Сохранение профиля (используем твои поля FirstName, LastName, Age)
    public static void SaveProfile(Profile profile, string filePath)
    {
        string content = $"{profile.FirstName}\n{profile.LastName}\n{profile.Age}";
        File.WriteAllText(filePath, content);
    }

    // Загрузка профиля
    public static Profile LoadProfile(string filePath)
    {
        if (!File.Exists(filePath))
            return new Profile("Гость", "", 0); // значения по умолчанию

        var lines = File.ReadAllLines(filePath);
        string firstName = lines.Length > 0 ? lines[0] : "";
        string lastName = lines.Length > 1 ? lines[1] : "";
        int age = lines.Length > 2 && int.TryParse(lines[2], out int parsed) ? parsed : 0;
        
        return new Profile(firstName, lastName, age);
    }

    // Сохранение задач в CSV (используем IsDone вместо IsCompleted)
    public static void SaveTodos(TodoList todos, string filePath)
    {
        using var writer = new StreamWriter(filePath);
        for (int i = 0; i < todos.Count; i++)
        {
            TodoItem item = todos.GetItem(i);
            
            string safeText = EscapeCsvField(item.Text);
            string isDone = item.IsDone.ToString().ToLower(); // Используем IsDone
            string date = item.LastUpdate.ToString(DateFormat, CultureInfo.InvariantCulture);

            writer.WriteLine($"{i};{safeText};{isDone};{date}");
        }
    }

    // Загрузка задач из CSV
    public static TodoList LoadTodos(string filePath)
    {
        var list = new TodoList();
        if (!File.Exists(filePath)) return list;

        var lines = File.ReadAllLines(filePath);
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            var parts = SplitCsvLine(line);
            if (parts.Length != 4) continue;

            int index = int.Parse(parts[0]);
            string text = UnescapeCsvField(parts[1]);
            bool isDone = bool.Parse(parts[2]);
            DateTime lastUpdate = DateTime.ParseExact(parts[3], DateFormat, CultureInfo.InvariantCulture);

            var item = new TodoItem(text)
            {
                IsDone = isDone, // Используем IsDone
                LastUpdate = lastUpdate
            };
            list.Add(item);
        }
        return list;
    }

    // Вспомогательные методы для CSV (оставляем без изменений)
    private static string EscapeCsvField(string field)
    {
        if (field.Contains(';') || field.Contains('"') || field.Contains('\n'))
        {
            field = field.Replace("\"", "\"\"");
            return $"\"{field}\"";
        }
        return field;
    }

    private static string UnescapeCsvField(string field)
    {
        if (field.StartsWith("\"") && field.EndsWith("\""))
        {
            field = field.Substring(1, field.Length - 2).Replace("\"\"", "\"");
        }
        return field.Replace("\\n", "\n");
    }

    private static string[] SplitCsvLine(string line)
    {
        var result = new List<string>();
        bool inQuotes = false;
        var current = new System.Text.StringBuilder();

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '"')
            {
                inQuotes = !inQuotes;
            }
            else if (c == ';' && !inQuotes)
            {
                result.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }
        result.Add(current.ToString());
        return result.ToArray();
    }
}