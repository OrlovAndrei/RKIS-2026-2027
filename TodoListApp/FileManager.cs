using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace TodoListApp
{
    public static class FileManager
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
            var sb = new StringBuilder();
            sb.AppendLine("Id;Login;Password;FirstName;LastName;BirthYear");
            foreach (var p in profiles)
            {
                sb.AppendLine($"{p.Id};{EscapeCsv(p.Login)};{EscapeCsv(p.Password)};{EscapeCsv(p.FirstName)};{EscapeCsv(p.LastName)};{p.BirthYear}");
            }
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public static List<Profile> LoadProfiles(string filePath)
        {
            var list = new List<Profile>();
            if (!File.Exists(filePath))
            {
                var dir = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(dir)) EnsureDataDirectory(dir);
                SaveProfiles(list, filePath);
                return list;
            }

            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = ParseCsvLine(line);
                if (parts.Length >= 6 && Guid.TryParse(parts[0], out Guid id))
                {
                    string login = parts[1];
                    string password = parts[2];
                    string firstName = parts[3];
                    string lastName = parts[4];
                    int.TryParse(parts[5], out int birthYear);

                    list.Add(new Profile(id, login, password, firstName, lastName, birthYear));
                }
            }
            return list;
        }

        public static void SaveTodos(TodoList todos, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Index;Text;Status;LastUpdate");
            int idx = 0;
            foreach (var item in todos)
            {
                string escapedText = EscapeCsv(item.Text);
                string dateStr = item.LastUpdate.ToString("s");
                sb.AppendLine($"{idx};{escapedText};{item.Status};{dateStr}");
                idx++;
            }
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public static void SaveTodoList(TodoItem item)
        {
            if (AppInfo.CurrentProfileId.HasValue && AppInfo.CurrentTodos != null)
            {
                string path = AppInfo.GetUserTodoPath(AppInfo.CurrentProfileId.Value);
                SaveTodos(AppInfo.CurrentTodos, path);
            }
        }

        public static TodoList LoadTodos(string filePath)
        {
            var todoList = new TodoList();
            if (!File.Exists(filePath))
            {
                var dir = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(dir)) EnsureDataDirectory(dir);
                SaveTodos(todoList, filePath);
                return todoList;
            }

            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line)) continue;

                int firstSemi = line.IndexOf(';');
                int lastSemi = line.LastIndexOf(';');
                if (firstSemi < 0 || lastSemi <= firstSemi) continue;

                int secondSemi = line.LastIndexOf(';', lastSemi - 1);
                if (secondSemi <= firstSemi) continue;

                string textPart = line.Substring(firstSemi + 1, secondSemi - firstSemi - 1);
                string statusPart = line.Substring(secondSemi + 1, lastSemi - secondSemi - 1);
                string datePart = line.Substring(lastSemi + 1);

                string text = UnescapeCsv(textPart);
                TodoStatus status = Enum.TryParse<TodoStatus>(statusPart, true, out var parsedStatus) && Enum.IsDefined(parsedStatus)
                    ? parsedStatus
                    : TodoStatus.NotStarted;
                DateTime lastUpdate = DateTime.TryParse(datePart, out DateTime dt) ? dt : DateTime.Now;

                var item = new TodoItem(text, status, lastUpdate);
                todoList.Add(item);
            }

            return todoList;
        }

        public static string EscapeCsv(string text) =>
            "\"" + text.Replace("\\", "\\\\").Replace("\"", "\"\"").Replace("\r", "\\r").Replace("\n", "\\n") + "\"";

        public static string UnescapeCsv(string text)
        {
            string inner = text.Length >= 2 && text.StartsWith('"') && text.EndsWith('"')
                ? text.Substring(1, text.Length - 2)
                : text.Trim('"');
            inner = inner.Replace("\"\"", "\"");
            var decoded = new StringBuilder();
            for (int i = 0; i < inner.Length; i++)
            {
                if (inner[i] == '\\' && i + 1 < inner.Length)
                {
                    char next = inner[i + 1];
                    if (next == 'n' || next == 'r' || next == '\\')
                    {
                        decoded.Append(next == 'n' ? '\n' : next == 'r' ? '\r' : '\\');
                        i++;
                        continue;
                    }
                }
                decoded.Append(inner[i]);
            }
            return decoded.ToString();
        }

        private static string[] ParseCsvLine(string line)
        {
            var fields = new List<string>();
            var field = new StringBuilder();
            bool quoted = false;
            for (int i = 0; i < line.Length; i++)
            {
                char ch = line[i];
                if (ch == '"')
                {
                    field.Append(ch);
                    if (quoted && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        field.Append(line[++i]);
                    }
                    else quoted = !quoted;
                }
                else if (ch == ';' && !quoted)
                {
                    fields.Add(UnescapeCsv(field.ToString()));
                    field.Clear();
                }
                else field.Append(ch);
            }
            fields.Add(UnescapeCsv(field.ToString()));
            return fields.ToArray();
        }
    }
}
