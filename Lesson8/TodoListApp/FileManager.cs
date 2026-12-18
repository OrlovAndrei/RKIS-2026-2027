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

        public static void SaveProfile(Profile profile, string filePath)
        {
            string dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir))
            {
                EnsureDataDirectory(dir);
            }
            string[] lines = new string[]
            {
                profile.FirstName ?? "",
                profile.LastName ?? "",
                profile.BirthYear.ToString()
            };
            File.WriteAllLines(filePath, lines, Encoding.UTF8);
        }

        public static Profile LoadProfile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return null;
            }
            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            if (lines.Length < 3)
            {
                return null;
            }
            if (!int.TryParse(lines[2], out int year))
            {
                return null;
            }
            return new Profile(lines[0], lines[1], year);
        }

        public static void SaveTodos(TodoList todos, string filePath)
        {
            string dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir))
            {
                EnsureDataDirectory(dir);
            }

            List<string> lines = new List<string>();
            for (int i = 0; i < todos.Count; i++)
            {
                TodoItem item = todos.GetItem(i);
                string escapedText = EscapeCsv(item.Text ?? "");
                string isDoneStr = item.IsDone ? "true" : "false";
                string dateStr = item.LastUpdate.ToString("yyyy-MM-ddTHH:mm:ss");
                lines.Add($"{i};{escapedText};{isDoneStr};{dateStr}");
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
                bool.TryParse(cols[2], out bool isDone);
                if (!DateTime.TryParse(cols[3], out DateTime date))
                {
                    date = DateTime.Now;
                }
                list.Add(new TodoItem(text, isDone, date));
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
