
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace TodoListApp
{
    public static class FileManager
    {
        public static string DataDirectory =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");

        public static string ProfileFilePath =>
            Path.Combine(DataDirectory, "profile.txt");

        public static string TodosFilePath =>
            Path.Combine(DataDirectory, "todo.csv");

        public static void EnsureDataDirectory(string dirPath)
        {
            if (string.IsNullOrWhiteSpace(dirPath))
                return;

            if (!Directory.Exists(dirPath))
                Directory.CreateDirectory(dirPath);
        }

        public static void SaveProfile(Profile profile, string filePath)
        {
            if (profile == null || string.IsNullOrWhiteSpace(filePath))
                return;

            string dir = Path.GetDirectoryName(filePath);

            if (!string.IsNullOrEmpty(dir))
                EnsureDataDirectory(dir);

            string[] lines =
            {
                profile.FirstName ?? "",
                profile.LastName ?? "",
                profile.BirthYear.ToString(CultureInfo.InvariantCulture)
            };

            File.WriteAllLines(filePath, lines);
        }

        public static Profile LoadProfile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return null!;

            string[] lines = File.ReadAllLines(filePath);

            if (lines.Length < 3)
                return null!;

            string firstName = lines[0].Trim();
            string lastName = lines[1].Trim();

            int birthYear = int.TryParse(
                lines[2].Trim(),
                out int year
            ) ? year : 2000;

            return new Profile(firstName, lastName, birthYear);
        }

        public static void SaveTodos(TodoList todos, string filePath)
        {
            if (todos == null || string.IsNullOrWhiteSpace(filePath))
                return;

            string dir = Path.GetDirectoryName(filePath);

            if (!string.IsNullOrEmpty(dir))
                EnsureDataDirectory(dir);

            List<string> lines = new List<string>();

            int index = 0;

            foreach (TodoItem item in todos)
            {
                string text = EscapeCsv(item.Text ?? "");

                string status = item.Status.ToString();

                string lastUpdate = item.LastUpdate.ToString(
                    "yyyy-MM-ddTHH:mm:ss",
                    CultureInfo.InvariantCulture
                );

                lines.Add(
                    $"{index}; {text}; {status}; {lastUpdate}"
                );

                index++;
            }

            File.WriteAllLines(filePath, lines.ToArray());
        }

        public static TodoList LoadTodos(string filePath)
        {
            TodoList list = new TodoList();

            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return list;

            string[] lines = File.ReadAllLines(filePath);

            foreach (string rawLine in lines)
            {
                if (string.IsNullOrWhiteSpace(rawLine))
                    continue;

                string[] parts = SplitCsvLine(rawLine);

                if (parts.Length < 3)
                    continue;

                string text = UnescapeCsv(parts[1].Trim());

                TodoItem item = new TodoItem(text);

                string statusText = parts[2].Trim();

                // Поддержка новых статусов
                if (Enum.TryParse<TodoStatus>(
                    statusText,
                    true,
                    out TodoStatus status
                ) && Enum.IsDefined(typeof(TodoStatus), status))
                {
                    item.Status = status;
                }
                // Поддержка старого формата true/false
                else if (bool.TryParse(statusText, out bool isDone))
                {
                    item.Status = isDone
                        ? TodoStatus.Completed
                        : TodoStatus.NotStarted;
                }
                else
                {
                    item.Status = TodoStatus.NotStarted;
                }

                // Восстанавливаем дату последнего изменения
                if (parts.Length >= 4 &&
                    DateTime.TryParse(
                        parts[3].Trim(),
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime lastUpdate))
                {
                    item.LastUpdate = lastUpdate;
                }

                list.Add(item);
            }

            return list;
        }

        private static string EscapeCsv(string text)
        {
            return "\"" +
                text.Replace("\"", "\"\"")
                    .Replace("\n", "\\n")
                    .Replace("\r", "") +
                "\"";
        }

        private static string UnescapeCsv(string text)
        {
            string trimmed = text.Trim();

            if (trimmed.Length >= 2 &&
                trimmed.StartsWith("\"") &&
                trimmed.EndsWith("\""))
            {
                trimmed = trimmed.Substring(1, trimmed.Length - 2);
            }

            return trimmed
                .Replace("\\n", "\n")
                .Replace("\"\"", "\"");
        }

        private static string[] SplitCsvLine(string line)
        {
            List<string> fields = new List<string>();

            bool inQuotes = false;
            int start = 0;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (inQuotes &&
                        i + 1 < line.Length &&
                        line[i + 1] == '"')
                    {
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ';' && !inQuotes)
                {
                    fields.Add(line.Substring(start, i - start));
                    start = i + 1;
                }
            }

            fields.Add(line.Substring(start));

            return fields.ToArray();
        }
    }
}
