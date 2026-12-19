using System.Text;
using TodoListApp.Models;
namespace TodoListApp;
public static class FileManager
{
 public static void EnsureDataDirectory(string dirPath) { if (!Directory.Exists(dirPath)) Directory.CreateDirectory(dirPath); }
 public static void SaveProfile(Profile profile, string filePath) => File.WriteAllLines(filePath, new[] { profile.FirstName, profile.LastName, profile.BirthYear.ToString() }, Encoding.UTF8);
 public static Profile LoadProfile(string filePath)
 {
  if (!File.Exists(filePath)) throw new FileNotFoundException("Файл профиля не найден.", filePath);
  var lines = File.ReadAllLines(filePath, Encoding.UTF8);
  if (lines.Length < 3 || !int.TryParse(lines[2], out var year)) throw new InvalidDataException("Неверный формат профиля.");
  return new Profile(lines[0], lines[1], year);
 }
 public static void SaveTodos(TodoList todos, string filePath)
 {
  var lines = new List<string> { "Index;Text;Status;LastUpdate" }; var index = 0;
  foreach (var item in todos)
  {
   var escaped = "\"" + item.Text.Replace("\"", "\"\"").Replace("\r", "").Replace("\n", "\\n") + "\"";
   lines.Add($"{index};{escaped};{item.Status};{item.LastUpdate:O}"); index++;
  }
  File.WriteAllLines(filePath, lines, new UTF8Encoding(false));
 }
 public static TodoList LoadTodos(string filePath)
 {
  var todos = new TodoList(); if (!File.Exists(filePath)) return todos;
  foreach (var line in File.ReadLines(filePath, Encoding.UTF8).Skip(1))
  {
   if (string.IsNullOrWhiteSpace(line)) continue;
   var parts = ParseCsvLine(line); if (parts.Count != 4) continue;
   if (!Enum.TryParse<TodoStatus>(parts[2], true, out var status)) status = TodoStatus.NotStarted;
   if (!DateTime.TryParse(parts[3], null, System.Globalization.DateTimeStyles.RoundtripKind, out var date)) date = DateTime.Now;
   todos.Add(new TodoItem(parts[1].Replace("\\n", Environment.NewLine), status, date));
  }
  return todos;
 }
 private static List<string> ParseCsvLine(string line)
 {
  var fields = new List<string>(); var current = new StringBuilder(); var quoted = false;
  for (var i = 0; i < line.Length; i++)
  {
   var ch = line[i];
   if (ch == '"') { if (quoted && i + 1 < line.Length && line[i + 1] == '"') { current.Append('"'); i++; } else quoted = !quoted; }
   else if (ch == ';' && !quoted) { fields.Add(current.ToString()); current.Clear(); }
   else current.Append(ch);
  }
  fields.Add(current.ToString()); return fields;
 }
}