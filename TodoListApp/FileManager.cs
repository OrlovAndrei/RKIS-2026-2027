using System;
using System.Collections.Generic;
using System.Globalization;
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

        public static void SaveProfile(Profile profile, string filePath)
        {
            if (!File.Exists(filePath))
            {
                using (File.Create(filePath)) { }
            }
            string[] lines = new string[]
            {
                profile.FirstName,
                profile.LastName,
                profile.BirthYear.ToString()
            };
            File.WriteAllLines(filePath, lines);
        }

        public static Profile LoadProfile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return new Profile("Неизвестно", "Неизвестно", DateTime.Now.Year);
            }
            string[] lines = File.ReadAllLines(filePath);
            if (lines.Length >= 3 && int.TryParse(lines[2], out int birthYear))
            {
                return new Profile(lines[0], lines[1], birthYear);
            }
            return new Profile("Неизвестно", "Неизвестно", DateTime.Now.Year);
        }

        public static void SaveTodos(TodoList todos, string filePath)
        {
            if (!File.Exists(filePath))
            {
                using (File.Create(filePath)) { }
            }
            List<string> lines = new List<string>
            {
                "Index;Text;Status;LastUpdate"
            };
            int index = 0;
            foreach (TodoItem item in todos)
            {
                string escapedText = EscapeCsv(item.Text);
                string statusStr = item.Status.ToString();
                string dateStr = item.LastUpdate.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
                lines.Add($"{index};{escapedText};{statusStr};{dateStr}");
                index++;
            }
            File.WriteAllLines(filePath, lines);
        }

        public static TodoList LoadTodos(string filePath)
        {
            TodoList list = new TodoList();
            if (!File.Exists(filePath))
            {
                return list;
            }
            string[] lines = File.ReadAllLines(filePath);
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;
                string[] parts = SplitCsvLine(lines[i]);
                if (parts.Length < 4) continue;
                string text = UnescapeCsv(parts[1]);

                if (string.IsNullOrWhiteSpace(text)) continue;
                TodoStatus status;
                try
                {
                    status = Enum.Parse<TodoStatus>(parts[2], true);
                    if (!Enum.IsDefined(typeof(TodoStatus), status))
                    {
                        status = TodoStatus.NotStarted;
                    }
                }
                catch (ArgumentException)
                {
                    status = TodoStatus.NotStarted;
                }
                catch (OverflowException)
                {
                    status = TodoStatus.NotStarted;
                }
                if (!DateTime.TryParse(parts[3], CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime lastUpdate))
                {
                    lastUpdate = DateTime.Now;
                }
                list.Add(new TodoItem(text, status, lastUpdate));
            }
            return list;
        }

        private static string EscapeCsv(string text)
        {
            string normalized = text.Replace("\\", "\\\\");
            normalized = normalized.Replace("\r", "\\r");
            normalized = normalized.Replace("\n", "\\n");
            normalized = normalized.Replace("\"", "\"\"");
            return $"\"{normalized}\"";
        }

        private static string UnescapeCsv(string field)
        {
            string result = field;
            if (result.Length >= 2 && result.StartsWith("\"") && result.EndsWith("\""))
            {
                result = result.Substring(1, result.Length - 2);
            }
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < result.Length; i++)
            {
                if (result[i] == '\\' && i + 1 < result.Length)
                {
                    if (result[i + 1] == 'n')
                    {
                        sb.Append('\n');
                        i++;
                    }
                    else if (result[i + 1] == 'r')
                    {
                        sb.Append('\r');
                        i++;
                    }
                    else if (result[i + 1] == '\\')
                    {
                        sb.Append('\\');
                        i++;
                    }
                    else
                    {
                        sb.Append(result[i]);
                    }
                }
                else
                {
                    sb.Append(result[i]);
                }
            }
            return sb.ToString();
        }

        private static string[] SplitCsvLine(string line)
        {
            List<string> result = new List<string>();
            StringBuilder current = new StringBuilder();
            bool inQuotes = false;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                        current.Append(c);
                    }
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
}
