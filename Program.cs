using System;
using System.IO;
using System.Text;
using TodoListApp;
using TodoListApp.Commands; // Добавь эту директиву

internal static class Program
{
    private static void Main()
    {
        var utf8 = new UTF8Encoding(false);
#if NETFRAMEWORK
        Console.InputEncoding = Console.IsInputRedirected ? utf8 : Encoding.Unicode;
        Console.OutputEncoding = Console.IsInputRedirected ? utf8 : Encoding.Unicode;
#else
        Console.InputEncoding = utf8;
        Console.OutputEncoding = utf8;
#endif

        // Измененный текст приветствия (пункт 7 задания)
        Console.WriteLine("Работу выполнили Иванов и Петров"); // <-- Замени фамилии на свои!

        string? firstName = ReadName("Имя");
        if (firstName == null) return;
        string? lastName = ReadName("Фамилия");
        if (lastName == null) return;

        while (true)
        {
            Console.Write("Год рождения: ");
            string? input = Console.ReadLine();
            if (input == null) return;
            if (int.TryParse(input, out int year) && year >= 1 && year <= DateTime.Now.Year)
            {
                var profile = new Profile(firstName, lastName, year);
                Console.WriteLine($"Добавлен пользователь {profile.FirstName} {profile.LastName}, возраст - {profile.Age}");

                // --- Начало интеграции с FileManager ---
                string dataDir = "data";
                string todoFilePath = Path.Combine(dataDir, "todo.csv");
                string profileFilePath = Path.Combine(dataDir, "profile.txt");

                FileManager.EnsureDataDirectory(dataDir);
                
                // Загружаем существующие данные или создаём новые списки
                Profile loadedProfile = FileManager.LoadProfile(profileFilePath);
                TodoList todoList = FileManager.LoadTodos(todoFilePath);

                // Сохраняем актуальный профиль из регистрации
                FileManager.SaveProfile(profile, profileFilePath);

                // Запуск главного цикла команд
                RunCommandLoop(todoList, profile, todoFilePath, profileFilePath);
                return;
            }
            Console.WriteLine($"Введите целый год от 1 до {DateTime.Now.Year}.");
        }
    }

    private static string? ReadName(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            string? value = Console.ReadLine()?.Trim();
            if (value == null || value.Length > 0)
                return value;
            Console.WriteLine("Заполните поле.");
        }
    }

    private static void RunCommandLoop(TodoList todoList, Profile profile, 
                                   string todoFilePath, string profileFilePath)
    {
        while (true)
        {
            Console.Write("> ");
            string input = Console.ReadLine() ?? "";
            if (input.ToLower() == "exit") break;

            try
            {
                // Парсим строку ввода и получаем объект команды
                TodoListApp.Commands.ICommand command = CommandParser.Parse(input);

                // Просто выполняем команду. Метод CanExecute здесь не нужен,
                // так как в твоём интерфейсе ICommand есть только Execute().
                command.Execute();

                // Сохраняем состояние после выполнения любой команды
                FileManager.SaveTodos(todoList, todoFilePath);
                FileManager.SaveProfile(profile, profileFilePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
} 

    
