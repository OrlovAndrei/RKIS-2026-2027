using System;
using System.IO;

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
    }
}
