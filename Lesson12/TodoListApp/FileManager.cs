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
            string dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir))
            {
                EnsureDataDirectory(dir);
            }

            List<string> lines = new List<string>();
            foreach (Profile p in profiles)
            {
                lines.Add($"{p.Id};{EscapeCsv(p.Login ?? "")};{EscapeCsv(p.Password ?? "")};{EscapeCsv(p.FirstName ?? "")};{EscapeCsv(p.LastName ?? "")};{p.BirthYear}");
            }
            File.WriteAllLines(filePath, lines, Encoding.UTF8);
        }

        public static List<Profile> LoadProfiles(string filePath)
        {
            List<Profile> profiles = new List<Profile>();
            if (!File.Exists(filePath))
            {
                return profiles;
            }

            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] cols = SplitCsvLine(line);
                if (cols.Length < 6) continue;

                if (!Guid.TryParse(cols[0], out Guid id)) continue;
                string login = UnescapeCsv(cols[1]);
                string password = UnescapeCsv(cols[2]);
                string firstName = UnescapeCsv(cols[3]);
                string lastName = UnescapeCsv(cols[4]);
                int.TryParse(cols[5], out int birthYear);

                profiles.Add(new Profile(id, login, password, firstName, lastName, birthYear));
            }
            return profiles;
        }

        public static string GetTodosFilePath(string dataDir, Guid userId)
        {
            return Path.Combine(dataDir, $"todos_{userId}.csv");
        }

        public static void SaveTodoList(TodoItem item)
        {
            if (!AppInfo.CurrentProfileId.HasValue || AppInfo.Todos == null)
            {
                return;
            }
            string path = GetTodosFilePath(AppInfo.DataDir, AppInfo.CurrentProfileId.Value);
            SaveTodos(AppInfo.Todos, path);
        }

        public static void SaveTodos(TodoList todos, string filePath)
        {
            string dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir))
            {
                EnsureDataDirectory(dir);
            }

            List<string> lines = new List<string>();
            int i = 0;
            foreach (TodoItem item in todos)
            {
                string escapedText = EscapeCsv(item.Text ?? "");
                string statusStr = item.Status.ToString();
                string dateStr = item.LastUpdate.ToString("yyyy-MM-ddTHH:mm:ss");
                lines.Add($"{i};{escapedText};{statusStr};{dateStr}");
                i++;
            }

            File.WriteAllLines(filePath, lines, Encoding.UTF8);
        }

        public static TodoList LoadTodos(string filePath)
        {
            TodoList list = new TodoList();
            if (!File.Exists(filePath))
            {
                return list;
            }

            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] cols = SplitCsvLine(line);
                if (cols.Length < 4) continue;

                string text = UnescapeCsv(cols[1]);
                TodoStatus status = Enum.Parse<TodoStatus>(cols[2], true);
                if (!DateTime.TryParse(cols[3], out DateTime date))
                {
                    date = DateTime.Now;
                }
                list.Add(new TodoItem(text, status, date));
            }
            return list;
        }

        private static string EscapeCsv(string text)
        {
            return "\"" + text.Replace("\r", "").Replace("\"", "\"\"").Replace("\n", "\\n") + "\"";
        }

        private static string UnescapeCsv(string text)
        {
            string s = text;
            if (s.Length >= 2 && s.StartsWith("\"") && s.EndsWith("\""))
            {
                s = s.Substring(1, s.Length - 2);
            }
            return s.Replace("\\n", "\n").Replace("\"\"", "\"");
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
                        current.Append("\"\"");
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
