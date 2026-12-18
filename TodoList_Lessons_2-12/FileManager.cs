using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace TodoList;
internal static class FileManager
{
    public static readonly string DataDirectory = Path.Combine(Directory.GetCurrentDirectory(), "data");
    private static string ProfilePath => Path.Combine(DataDirectory, "profile.csv");
    private static string TodoPath(Guid id) => Path.Combine(DataDirectory, $"todos_{id}.csv");
    public static void EnsureDataDirectory(string path) => Directory.CreateDirectory(path);
    private static void EnsureFile(string path) { if (!File.Exists(path)) File.WriteAllText(path, "", Encoding.UTF8); }
    // Кодируем управляющие символы до CSV-экранирования; обратная косая черта тоже экранируется.
    private static string Escape(string s) => "\"" + s.Replace("\\", "\\\\").Replace("\r", "\\r").Replace("\n", "\\n").Replace("\"", "\"\"") + "\"";
    private static List<string> Parse(string line)
    {
        var fields = new List<string>(); var value = new StringBuilder(); bool quoted = false;
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '"') { if (quoted && i + 1 < line.Length && line[i + 1] == '"') { value.Append('"'); i++; } else quoted = !quoted; }
            else if (c == ';' && !quoted) { fields.Add(Unescape(value.ToString())); value.Clear(); }
            else value.Append(c);
        }
        if (quoted) throw new FormatException("Незакрытые кавычки в CSV");
        fields.Add(Unescape(value.ToString())); return fields;
    }
    private static string Unescape(string s)
    {
        var b = new StringBuilder();
        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == '\\' && i + 1 < s.Length)
            {
                char next = s[++i]; b.Append(next switch { 'n' => '\n', 'r' => '\r', '\\' => '\\', _ => throw new FormatException("Неверное экранирование в CSV") });
            }
            else b.Append(s[i]);
        }
        return b.ToString();
    }
    public static List<Profile> LoadProfiles()
    {
        EnsureDataDirectory(DataDirectory); EnsureFile(ProfilePath); var result = new List<Profile>();
        foreach (var line in File.ReadLines(ProfilePath, Encoding.UTF8))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var f = Parse(line); if (f.Count != 6) throw new FormatException("Некорректная строка в profile.csv");
            result.Add(new Profile { Id = Guid.Parse(f[0]), Login = f[1], Password = f[2], FirstName = f[3], LastName = f[4], BirthYear = int.Parse(f[5], CultureInfo.InvariantCulture) });
        }
        return result;
    }
    public static void SaveProfiles(IEnumerable<Profile> profiles)
    {
        EnsureDataDirectory(DataDirectory);
        File.WriteAllLines(ProfilePath, profiles.Select(p => string.Join(';', p.Id.ToString(), Escape(p.Login), Escape(p.Password), Escape(p.FirstName), Escape(p.LastName), p.BirthYear.ToString(CultureInfo.InvariantCulture))), Encoding.UTF8);
    }
    public static List<TodoItem> LoadTodos(Guid id)
    {
        EnsureDataDirectory(DataDirectory); string path = TodoPath(id); EnsureFile(path); var items = new List<TodoItem>();
        foreach (var line in File.ReadLines(path, Encoding.UTF8))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var f = Parse(line); if (f.Count != 4 || !int.TryParse(f[0], out int index) || index != items.Count || !Enum.TryParse<TodoStatus>(f[2], true, out var status) || !Enum.IsDefined(status)) throw new FormatException("Некорректная строка в файле задач");
            items.Add(new TodoItem(f[1], status, DateTime.Parse(f[3], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)));
        }
        return items;
    }
    public static void SaveTodos(Guid id, TodoList todos)
    {
        EnsureDataDirectory(DataDirectory);
        File.WriteAllLines(TodoPath(id), todos.Select((item, i) => $"{i};{Escape(item.Text)};{item.Status};{item.LastUpdate.ToString("O", CultureInfo.InvariantCulture)}"), Encoding.UTF8);
    }
    public static string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return $"pbkdf2-sha256$100000${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }
    public static bool VerifyPassword(string password, string encoded)
    {
        try { var p = encoded.Split('$'); if (p.Length != 4 || p[0] != "pbkdf2-sha256") return false; var expected = Convert.FromBase64String(p[3]); var actual = Rfc2898DeriveBytes.Pbkdf2(password, Convert.FromBase64String(p[2]), int.Parse(p[1], CultureInfo.InvariantCulture), HashAlgorithmName.SHA256, expected.Length); return CryptographicOperations.FixedTimeEquals(actual, expected); }
        catch (Exception e) when (e is FormatException or ArgumentException or OverflowException) { return false; }
    }
}
