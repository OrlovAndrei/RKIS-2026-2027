using System.Globalization;
using System.Text;
using Microsoft.VisualBasic.FileIO;

public static class FileManager
{
    public static void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath))
            Directory.CreateDirectory(dirPath);
    }

    public static void SaveProfile(Profile profile, string filePath)
    {
        string[] lines = { profile.FirstName, profile.LastName, profile.BirthYear.ToString() };
        File.WriteAllLines(filePath, lines);
    }

    public static Profile? LoadProfile(string filePath)
    {
        if (!File.Exists(filePath)) return null;
        string[] lines = File.ReadAllLines(filePath);
        if (lines.Length == 0) return null;
        if (lines.Length != 3 || string.IsNullOrWhiteSpace(lines[0]) ||
            string.IsNullOrWhiteSpace(lines[1]) || !int.TryParse(lines[2], out int year) ||
            year < 1 || year > DateTime.Now.Year)
            throw new InvalidDataException("Проверьте содержимое profile.txt");
        return new Profile(lines[0], lines[1], year);
    }
}
