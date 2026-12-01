using System;
using System.IO;
using TodoListApp.Commands;

namespace TodoListApp;

internal static class Program
{
    private const int MinBirthYear = 1900;

    private static void Main()
    {
        Console.WriteLine("TodoListApp");
        Console.WriteLine("Работу выполнила Лагай Аделина.");
        Console.WriteLine();

        FileManager.EnsureDataDirectory(DataPaths.DataDirectory);

        AppInfo.CurrentProfile = LoadOrCreateProfile();
        AppInfo.Todos = LoadOrCreateTodoList();

        Console.WriteLine();
        Console.WriteLine("Введите help, чтобы увидеть список команд.");

        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();

            if (input is null)
            {
                break;
            }

            if (string.IsNullOrWhiteSpace(input))
            {
                continue;
            }

            ICommand command = CommandParser.Parse(input);

            if (command is ExitCommand)
            {
                return;
            }

            command.Execute();

            if (command is IUndoableCommand)
            {
                AppInfo.UndoStack.Push(command);
                AppInfo.RedoStack.Clear();
            }
        }
    }

    private static Profile LoadOrCreateProfile()
    {
        if (File.Exists(DataPaths.ProfileFilePath))
        {
            try
            {
                return FileManager.LoadProfile(DataPaths.ProfileFilePath);
            }
            catch (Exception exception) when (exception is InvalidDataException or ArgumentException)
            {
                Console.WriteLine($"Не удалось загрузить профиль: {exception.Message}");
            }
        }

        Console.WriteLine("Введите данные пользователя.");
        Profile profile = ReadProfileFromConsole();
        FileManager.SaveProfile(profile, DataPaths.ProfileFilePath);
        return profile;
    }

    private static Profile ReadProfileFromConsole()
    {
        string firstName = ReadNonEmptyString("Введите имя: ");
        string lastName = ReadNonEmptyString("Введите фамилию: ");
        int birthYear = ReadBirthYear("Введите год рождения: ");

        return new Profile(firstName, lastName, birthYear);
    }

    private static TodoList LoadOrCreateTodoList()
    {
        if (File.Exists(DataPaths.TodoFilePath))
        {
            return FileManager.LoadTodos(DataPaths.TodoFilePath);
        }

        File.WriteAllText(DataPaths.TodoFilePath, string.Empty);
        return new TodoList();
    }

    private static string ReadNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            Console.WriteLine("Ошибка: значение не может быть пустым.");
        }
    }

    private static int ReadBirthYear(string prompt)
    {
        int currentYear = DateTime.Now.Year;

        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine();

            if (int.TryParse(value, out int birthYear) && birthYear >= MinBirthYear && birthYear <= currentYear)
            {
                return birthYear;
            }

            Console.WriteLine($"Ошибка: введите целое число от {MinBirthYear} до {currentYear}.");
        }
    }
}