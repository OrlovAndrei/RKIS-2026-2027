using System;
using System.IO;

// FileManager — статический класс для работы с файлами и папками (Лекция 8 «Работа с файлами»).
// Сохраняет данные программы между запусками: профиль пользователя и список задач.
// Все пути собираются через Path.Combine, чтобы не склеивать строки вручную.
static class FileManager
{
    // Папка data рядом с тем местом, откуда запущена программа
    public static string DataDirPath = Path.Combine(Directory.GetCurrentDirectory(), "data");

    // Файл профиля пользователя
    public static string ProfileFilePath = Path.Combine(DataDirPath, "profile.txt");

    // CSV-файл со списком задач
    public static string TodoFilePath = Path.Combine(DataDirPath, "todo.csv");

    // Проверяет существование папки с данными, если её нет — создаёт
    public static void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath))
        {
            Directory.CreateDirectory(dirPath);
            Console.WriteLine("Создана папка для данных: " + dirPath);
        }
    }
}