using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace TodoListApp;

/// <summary>
/// Сохранение и загрузка данных приложения через классы File, Directory и Path.
/// </summary>
public static class FileManager
{
    private const char FieldSeparator = ';';

    public static void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath))
        {
            Directory.CreateDirectory(dirPath);
        }
    }

    public static void SaveProfile(Profile profile, string filePath)
    {
        ArgumentNullException.ThrowIfNull(profile);

        string line = string.Join(
            FieldSeparator,
            EscapeCsv(profile.FirstName),
            EscapeCsv(profile.LastName),
            profile.BirthYear.ToString(CultureInfo.InvariantCulture));

        File.WriteAllText(filePath, line, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }

    public static Profile LoadProfile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Файл профиля не найден.", filePath);
        }

        string content = File.ReadAllText(filePath).Trim();

        if (content.Length == 0)
        {
            throw new InvalidDataException("Файл профиля пуст.");
        }

        string[] fields = ParseCsvLine(content);

        if (fields.Length < 3 || !int.TryParse(fields[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int birthYear))
        {
            throw new InvalidDataException("Некорректный формат файла профиля.");
        }

        return new Profile(UnescapeNewlines(fields[0]), UnescapeNewlines(fields[1]), birthYear);
    }

    private static string EscapeCsv(string text)
    {
        string normalized = text.Replace("\r\n", "\n").Replace('\r', '\n');
        return "\"" + normalized.Replace("\"", "\"\"").Replace("\n", "\\n") + "\"";
    }

    private static string UnescapeNewlines(string text)
    {
        return text.Replace("\\n", "\n");
    }

    private static string[] ParseCsvLine(string line)
    {
        List<string> fields = new();
        StringBuilder current = new();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char symbol = line[i];

            if (inQuotes)
            {
                if (symbol == '"')
                {
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    current.Append(symbol);
                }
            }
            else if (symbol == '"')
            {
                inQuotes = true;
            }
            else if (symbol == FieldSeparator)
            {
                fields.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(symbol);
            }
        }

        fields.Add(current.ToString());

        return fields.ToArray();
    }
}