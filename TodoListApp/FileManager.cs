using System.IO;

namespace TodoListApp
{
    internal static class FileManager
    {
        // Проверяет существование папки с данными, если её нет — создаёт
        public static void EnsureDataDirectory(string dirPath)
        {
            if (!Directory.Exists(dirPath))
                Directory.CreateDirectory(dirPath);
        }

        // Сохраняет данные пользователя в файл: имя, фамилия, год рождения — по строке
        public static void SaveProfile(Profile profile, string filePath)
        {
            // если файла нет — создаём его
            if (!File.Exists(filePath))
                File.WriteAllText(filePath, "");

            string[] lines = { profile.FirstName, profile.LastName, profile.BirthYear.ToString() };
            File.WriteAllLines(filePath, lines);
        }

        // Загружает данные пользователя, возвращает null, если файла нет или данные неполные
        public static Profile LoadProfile(string filePath)
        {
            if (!File.Exists(filePath))
                return null;

            string[] lines = File.ReadAllLines(filePath);
            if (lines.Length < 3 || !int.TryParse(lines[2], out int birthYear))
                return null;

            return new Profile(lines[0], lines[1], birthYear);
        }
    }
}
