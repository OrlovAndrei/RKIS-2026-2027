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
    }
}
