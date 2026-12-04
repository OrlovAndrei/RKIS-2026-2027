using System;
using System.Collections.Generic;
using System.IO;

namespace TodoListApp
{
    public static class FileManager
    {
        public static void EnsureDataDirectory(string dirPath)
        {
            if (string.IsNullOrWhiteSpace(dirPath))
                return;

            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }
        }

        public static void SaveProfiles(List<Profile> profiles, string filePath)
        {
            if (profiles == null || string.IsNullOrWhiteSpace(filePath))
                return;

            string dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(dir))
                EnsureDataDirectory(dir);

            string[] lines = new string[profiles.Count];
            for (int i = 0; i < profiles.Count; i++)
            {
                Profile p = profiles[i];
                lines[i] = $"{p.Id};{EscapeCsv(p.Login)};{EscapeCsv(p.Password)};{EscapeCsv(p.FirstName)};{EscapeCsv(p.LastName)};{p.BirthYear}";
            }

            File.WriteAllLines(filePath, lines);
        }

        public static List<Profile> LoadProfiles(string filePath)
        {
            var profiles = new List<Profile>();
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return profiles;

            string[] lines = File.ReadAllLines(filePath);
            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim();
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                List<string> fields = SplitCsvLine(line);
                if (fields.Count < 6)
                    continue;

                if (!Guid.TryParse(fields[0].Trim(), out Guid id))
                    continue;

                if (!int.TryParse(fields[5].Trim(), out int birthYear))
                    continue;

                string login = UnescapeCsv(fields[1]);
                string password = UnescapeCsv(fields[2]);
                string firstName = UnescapeCsv(fields[3]);
                string lastName = UnescapeCsv(fields[4]);

                profiles.Add(new Profile(id, login, password, firstName, lastName, birthYear));
            }

            return profiles;
        }

        public static void SaveTodoList(TodoItem item)
        {
            if (AppInfo.Todos != null && !string.IsNullOrWhiteSpace(AppInfo.TodoFilePath))
            {
                SaveTodos(AppInfo.Todos, AppInfo.TodoFilePath);
            }
        }

        public static void SaveTodos(TodoList todos, string filePath)
        {
            if (todos == null || string.IsNullOrWhiteSpace(filePath))
                return;

            string dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(dir))
                EnsureDataDirectory(dir);

            string[] lines = new string[todos.Count];
            int index = 0;
            foreach (TodoItem item in todos)
            {
                string statusStr = item.Status.ToString();
                string dateStr = item.LastUpdate.ToString("yyyy-MM-ddTHH:mm:ss");
                lines[index] = $"{index};{EscapeCsv(item.Text)};{statusStr};{dateStr}";
                index++;
            }

            File.WriteAllLines(filePath, lines);
        }

        public static TodoList LoadTodos(string filePath)
        {
            var todoList = new TodoList();
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return todoList;

            string[] lines = File.ReadAllLines(filePath);
            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim();
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                int firstSemicolon = line.IndexOf(';');
                int lastSemicolon = line.LastIndexOf(';');
                if (firstSemicolon < 0 || lastSemicolon <= firstSemicolon)
                    continue;

                int secondLastSemicolon = line.LastIndexOf(';', lastSemicolon - 1);
                if (secondLastSemicolon <= firstSemicolon)
                    continue;

                string textPart = line.Substring(firstSemicolon + 1, secondLastSemicolon - firstSemicolon - 1);
                string statusPart = line.Substring(secondLastSemicolon + 1, lastSemicolon - secondLastSemicolon - 1).Trim();
                string datePart = line.Substring(lastSemicolon + 1).Trim();

                string text = UnescapeCsv(textPart);
                TodoStatus status = Enum.Parse<TodoStatus>(statusPart, true);
                if (!DateTime.TryParse(datePart, out DateTime lastUpdate))
                    lastUpdate = DateTime.Now;

                todoList.Add(new TodoItem(text, status, lastUpdate));
            }

            return todoList;
        }

        private static List<string> SplitCsvLine(string line)
        {
            var result = new List<string>();
            bool inQuotes = false;
            int start = 0;

            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (line[i] == ';' && !inQuotes)
                {
                    result.Add(line.Substring(start, i - start));
                    start = i + 1;
                }
            }

            result.Add(line.Substring(start));
            return result;
        }

        private static string EscapeCsv(string text) =>
            "\"" + (text ?? string.Empty).Replace("\r\n", "\n").Replace("\"", "\"\"").Replace("\n", "\\n") + "\"";

        private static string UnescapeCsv(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            string trimmed = text.Trim();
            if (trimmed.Length >= 2 && trimmed.StartsWith("\"") && trimmed.EndsWith("\""))
                trimmed = trimmed.Substring(1, trimmed.Length - 2);

            return trimmed.Replace("\\n", "\n").Replace("\"\"", "\"");
        }
    }
}
