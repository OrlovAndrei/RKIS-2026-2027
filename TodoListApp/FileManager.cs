using System.Globalization;
using System.Text;

namespace TodoListApp;

public static class FileManager
{
    public static void EnsureDataDirectory(string path) => Directory.CreateDirectory(path);
    public static void SaveProfile(Profile profile, string path) => File.WriteAllText(path, string.Join(";", profile.Id, Escape(profile.Login), Escape(profile.Password), Escape(profile.FirstName), Escape(profile.LastName), profile.BirthYear));
    public static Profile LoadProfile(string path)
    {
        if (!File.Exists(path)) return new Profile();
        var fields = File.ReadAllText(path).Split(';');
        return fields.Length >= 6 ? new Profile(fields[0], fields[1], fields[2], fields[3], fields[4], int.TryParse(fields[5], out var year) ? year : 0) : new Profile();
    }

    public static void SaveProfiles(IEnumerable<Profile> profiles, string path) => File.WriteAllLines(path, profiles.Select(profile => string.Join(";", profile.Id, Escape(profile.Login), Escape(profile.Password), Escape(profile.FirstName), Escape(profile.LastName), profile.BirthYear)), Encoding.UTF8);

    public static List<Profile> LoadProfiles(string path)
    {
        if (!File.Exists(path)) return new List<Profile>();
        return File.ReadLines(path).Select(line => line.Split(';')).Where(fields => fields.Length >= 6).Select(fields => new Profile(fields[0], fields[1], fields[2], fields[3], fields[4], int.TryParse(fields[5], out var year) ? year : 0)).ToList();
    }
    public static void SaveTodos(TodoList todos, string path) => File.WriteAllLines(path, todos.Enumerate().Select((item, index) => $"{index};{Escape(item.Text)};{item.Status};{item.LastUpdate.ToString("O", CultureInfo.InvariantCulture)}"), Encoding.UTF8);
    public static TodoList LoadTodos(string path)
    {
        if (!File.Exists(path)) return new TodoList();
        var items = new List<TodoItem>();
        foreach (var line in File.ReadLines(path))
        {
            var fields = line.Split(';');
            if (fields.Length < 4 || !Enum.TryParse(fields[2], true, out TodoStatus status) || !DateTime.TryParse(fields[3], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var date)) continue;
            items.Add(new TodoItem(Unescape(fields[1]), status, date));
        }
        return new TodoList(items);
    }
    private static string Escape(string value) => value.Replace(";", "\\;").Replace("\r", "").Replace("\n", "\\n");
    private static string Unescape(string value) => value.Replace("\\n", "\n").Replace("\\;", ";");
}
