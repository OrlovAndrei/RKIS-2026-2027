using System;
using System.Collections.Generic;
using System.IO;

namespace TodoListApp
{
    public static class FileManager
    {
        public static void EnsureDataDirectory(string dirPath)
        {
            if (!Directory.Exists(dirPath))
                Directory.CreateDirectory(dirPath);
        }

        public static void SaveProfiles(List<Profile> profiles, string filePath)
        {
            string csv = "";
            foreach (Profile p in profiles)
            {
                string login = EscapeCsv(p.Login);
                string pass = EscapeCsv(p.Password);
                string first = EscapeCsv(p.FirstName);
                string last = EscapeCsv(p.LastName);
                string year = EscapeCsv(p.BirthYear);
                csv += $"{p.Id};{login};{pass};{first};{last};{year}\n";
            }
            File.WriteAllText(filePath, csv);
        }

        public static List<Profile> LoadProfiles(string filePath)
        {
            List<Profile> list = new List<Profile>();
            if (!File.Exists(filePath)) return list;

            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = SplitCsvLine(line);
                if (parts.Length < 6) continue;

                if (Guid.TryParse(parts[0], out Guid id))
                {
                    list.Add(new Profile(id, parts[1], parts[2], parts[3], parts[4], parts[5]));
                }
            }
            return list;
        }

        public static void SaveTodos(TodoList todos, string filePath)
        {
            string csv = "";
            for (int i = 0; i < todos.Count; i++)
            {
                TodoItem item = todos.GetItem(i);
                string escapedText = EscapeCsv(item.Text);
                string status = item.Status.ToString();
                csv += $"{i};{escapedText};{status};{item.LastUpdate:O}\n";
            }
            File.WriteAllText(filePath, csv);
        }

        public static TodoList LoadTodos(string filePath)
        {
            TodoList list = new TodoList();
            if (!File.Exists(filePath)) return list;

            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = SplitCsvLine(line);
                if (parts.Length < 4) continue;

                string text = parts[1];
                bool parsed = Enum.TryParse<TodoStatus>(parts[2], true, out TodoStatus st);
                TodoItem item = new TodoItem(text);
                item.SetStatus(parsed ? st : TodoStatus.NotStarted);
                list.Add(item);
            }
            return list;
        }

        private static string EscapeCsv(string text)
        {
            return "\"" + text.Replace("\"", "\"\"").Replace("\n", "\\n") + "\"";
        }

        private static string UnescapeCsv(string text)
        {
            return text.Trim('"').Replace("\\n", "\n").Replace("\"\"", "\"");
        }

        private static string[] SplitCsvLine(string line)
        {
            List<string> result = new List<string>();
            bool inQuotes = false;
            string current = "";

            foreach (char c in line)
            {
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                    current += c;
                }
                else if (c == ';' && !inQuotes)
                {
                    result.Add(UnescapeCsv(current));
                    current = "";
                }
                else
                {
                    current += c;
                }
            }
            result.Add(UnescapeCsv(current));
            return result.ToArray();
        }
    }
}