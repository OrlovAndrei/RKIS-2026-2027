using System;
using System.IO;

internal class Program
{
    private const string AuthorsMessage = "Работу выполнили Козлов и Голубев";
    private const string DataDirectoryName = "data";
    private const string ProfileFileName = "profile.txt";
    private const string TodoFileName = "todo.csv";

    private static void Main()
    {
        Console.WriteLine(AuthorsMessage);

        string dataDirPath = Path.Combine(AppContext.BaseDirectory, DataDirectoryName);
        string profileFilePath = Path.Combine(dataDirPath, ProfileFileName);
        string todoFilePath = Path.Combine(dataDirPath, TodoFileName);

        FileManager.EnsureDataDirectory(dataDirPath);

        Profile profile;
        if (File.Exists(profileFilePath))
        {
            profile = FileManager.LoadProfile(profileFilePath);
            Console.WriteLine($"Загружен пользователь: {profile.GetInfo()}");
        }
        else
        {
            profile = RegisterUser();
            FileManager.SaveProfile(profile, profileFilePath);
        }

        TodoList todoList;
        if (File.Exists(todoFilePath))
        {
            todoList = FileManager.LoadTodos(todoFilePath);
            Console.WriteLine($"Загружено задач: {todoList.Count}");
        }
        else
        {
            todoList = new TodoList();
            FileManager.SaveTodos(todoList, todoFilePath);
        }

        Console.WriteLine("Введите help, чтобы увидеть список команд.");

        while (true)
        {
            Console.Write("Введите команду: ");
            string? input = Console.ReadLine();

            if (input == null)
            {
                break;
            }

            ICommand command = CommandParser.Parse(input, todoList, profile, todoFilePath, profileFilePath);
            command.Execute();
        }
    }

    private static Profile RegisterUser()
    {
        Console.Write("Введите имя: ");
        string firstName = (Console.ReadLine() ?? string.Empty).Trim();

        Console.Write("Введите фамилию: ");
        string lastName = (Console.ReadLine() ?? string.Empty).Trim();

        Console.Write("Введите год рождения: ");
        int birthYear;
        while (!int.TryParse(Console.ReadLine(), out birthYear))
        {
            Console.Write("Некорректный год. Введите целое число: ");
        }

        Profile profile = new Profile(firstName, lastName, birthYear);
        Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");
        return profile;
    }
}