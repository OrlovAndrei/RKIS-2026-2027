using System;
using System.IO;

namespace TodoListApp
{
    class Program
    {
        private const string HelpHintMessage = "Введите help для списка команд.";

        private static TodoList todoList;
        private static Profile profile;

        static void Main(string[] args)
        {
            PrintGreeting();
            InitializeStorage();
            profile = LoadOrCreateProfile();
            todoList = LoadOrCreateTodos();
            Console.WriteLine(HelpHintMessage);
            RunCommandLoop();
        }

        private static void PrintGreeting()
        {
            Console.WriteLine("TodoListApp");
            Console.WriteLine("Работу выполнили Левицкий и Лагай");
            Console.WriteLine();
        }

        /// <summary>Готовит папку data и пустые файлы данных при первом запуске.</summary>
        private static void InitializeStorage()
        {
            FileManager.EnsureDataDirectory(FileManager.DataDirectory);

            if (!File.Exists(FileManager.ProfileFilePath))
            {
                File.WriteAllText(FileManager.ProfileFilePath, string.Empty);
            }

            if (!File.Exists(FileManager.TodoFilePath))
            {
                File.WriteAllText(FileManager.TodoFilePath, string.Empty);
            }
        }

        private static Profile LoadOrCreateProfile()
        {
            Profile loadedProfile = FileManager.LoadProfile(FileManager.ProfileFilePath);
            if (loadedProfile != null)
            {
                Console.WriteLine($"Профиль загружен: {loadedProfile.GetInfo()}");
                Console.WriteLine();
                return loadedProfile;
            }

            Profile createdProfile = ReadProfile();
            FileManager.SaveProfile(createdProfile, FileManager.ProfileFilePath);
            return createdProfile;
        }

        private static TodoList LoadOrCreateTodos()
        {
            TodoList loadedTodos = FileManager.LoadTodos(FileManager.TodoFilePath);
            FileManager.SaveTodos(loadedTodos, FileManager.TodoFilePath);
            return loadedTodos;
        }

        private static Profile ReadProfile()
        {
            Console.Write("Введите имя: ");
            string firstName = Console.ReadLine() ?? string.Empty;

            Console.Write("Введите фамилию: ");
            string lastName = Console.ReadLine() ?? string.Empty;

            Console.Write("Введите год рождения: ");
            string birthYearInput = Console.ReadLine() ?? string.Empty;

            int birthYear;
            while (!int.TryParse(birthYearInput, out birthYear))
            {
                Console.Write("Некорректный год рождения. Повторите ввод: ");
                birthYearInput = Console.ReadLine() ?? string.Empty;
            }

            Profile newProfile = new Profile(firstName, lastName, birthYear);
            Console.WriteLine();
            Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {DateTime.Now.Year - birthYear}");
            return newProfile;
        }

        private static void RunCommandLoop()
        {
            while (true)
            {
                Console.Write("> ");
                string input = (Console.ReadLine() ?? string.Empty).Trim();

                if (input.Length == 0)
                {
                    continue;
                }

                ICommand command = CommandParser.Parse(input, todoList, profile);

                if (command is ExitCommand)
                {
                    break;
                }

                command.Execute();
            }
        }
    }
}