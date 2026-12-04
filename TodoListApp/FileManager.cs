using System;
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

        public static void SaveProfile(Profile profile, string filePath)
        {
            if (profile == null || string.IsNullOrWhiteSpace(filePath))
                return;

            string dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(dir))
                EnsureDataDirectory(dir);

            string content = $"{EscapeCsv(profile.FirstName)};{EscapeCsv(profile.LastName)};{profile.BirthYear}";
            File.WriteAllText(filePath, content);
        }

        public static Profile LoadProfile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return null;

            string content = File.ReadAllText(filePath).Trim();
            if (string.IsNullOrWhiteSpace(content))
                return null;

            int lastSemicolon = content.LastIndexOf(';');
            if (lastSemicolon <= 0)
                return null;

            string yearPart = content.Substring(lastSemicolon + 1).Trim();
            if (!int.TryParse(yearPart, out int birthYear))
                return null;

            string namesPart = content.Substring(0, lastSemicolon);
            int firstSemicolon = namesPart.IndexOf(';');
            if (firstSemicolon < 0)
                return null;

            string firstName = UnescapeCsv(namesPart.Substring(0, firstSemicolon));
            string lastName = UnescapeCsv(namesPart.Substring(firstSemicolon + 1));

            return new Profile(firstName, lastName, birthYear);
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

