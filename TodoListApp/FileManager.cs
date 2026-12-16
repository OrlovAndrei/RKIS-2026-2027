namespace TodoListApp
{
    internal static class FileManager
    {
        public static readonly string DataDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
        public static readonly string ProfilePath = Path.Combine(DataDirectory, "profile.txt");
        public static readonly string TodoPath = Path.Combine(DataDirectory, "todo.csv");

        public static void EnsureDataDirectory(string dirPath)
        {
            if (!Directory.Exists(dirPath))
                Directory.CreateDirectory(dirPath);
        }

        public static void SaveProfile(Profile profile, string filePath)
        {
            if (!File.Exists(filePath))
                File.WriteAllText(filePath, "");

            string[] lines = { profile.FirstName, profile.LastName, profile.BirthYear.ToString() };
            File.WriteAllLines(filePath, lines);
        }

        public static Profile? LoadProfile(string filePath)
        {
            if (!File.Exists(filePath))
                return null;

            string[] lines = File.ReadAllLines(filePath);
            if (lines.Length != 3 || string.IsNullOrWhiteSpace(lines[0]) || string.IsNullOrWhiteSpace(lines[1]))
                return null;

            if (!int.TryParse(lines[2], out int year) || year <= 0 || year > DateTime.Now.Year)
                return null;

            return new Profile(lines[0], lines[1], year);
        }
    }
}
