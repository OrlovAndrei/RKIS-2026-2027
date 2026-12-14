using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic.FileIO;

static class FileManager
{
    public static void EnsureDataDirectory(string dirPath) => Directory.CreateDirectory(dirPath);

    private static void WriteLines(string path, IEnumerable<string> lines)
    {
        string temp = path + ".tmp";
        try
        {
            File.WriteAllLines(temp, lines);
            File.Move(temp, path, overwrite: File.Exists(path));
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }

    public static void SaveProfile(Profile profile, string filePath) =>
        WriteLines(filePath, [profile.FirstName, profile.LastName, profile.BirthYear.ToString()]);

    public static Profile LoadProfile(string filePath)
    {
        string[] lines = File.ReadAllLines(filePath);
        if (lines.Length != 3 || !int.TryParse(lines[2], out int year))
            throw new InvalidDataException("Ошибка в файле профиля.");
        return new Profile(lines[0], lines[1], year);
    }
}
