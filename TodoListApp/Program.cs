using System;
using System.IO;

namespace TodoListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили Катмаков и Науменко.");

            string dataDir = "data";
            string profileFilePath = Path.Combine(dataDir, "profile.txt");
            string todoFilePath = Path.Combine(dataDir, "todo.csv");

            FileManager.EnsureDataDirectory(dataDir);

            Profile userProfile;
            if (File.Exists(profileFilePath))
            {
                userProfile = FileManager.LoadProfile(profileFilePath);
                Console.WriteLine($"Загружен пользователь {userProfile.GetInfo()}.");
            }
            else
            {
                Console.Write("Введите имя: ");
                string? firstNameInput = Console.ReadLine();
                if (firstNameInput == null) { Console.WriteLine("Завершение работы программы."); return; }
                string firstName = string.IsNullOrWhiteSpace(firstNameInput) ? "Неизвестно" : firstNameInput;

                Console.Write("Введите фамилию: ");
                string? lastNameInput = Console.ReadLine();
                if (lastNameInput == null) { Console.WriteLine("Завершение работы программы."); return; }
                string lastName = string.IsNullOrWhiteSpace(lastNameInput) ? "Неизвестно" : lastNameInput;

                Console.Write("Введите год рождения: ");
                int birthYear;
                while (true)
                {
                    string? yearInput = Console.ReadLine();
                    if (yearInput == null) { Console.WriteLine("Завершение работы программы."); return; }

                    if (int.TryParse(yearInput, out birthYear) && birthYear >= 1900 && birthYear <= DateTime.Now.Year)
                    {
                        break;
                    }

                    Console.Write("Ошибка! Введите корректный год (числом, не из будущего): ");
                }

                userProfile = new Profile(firstName, lastName, birthYear);
                FileManager.SaveProfile(userProfile, profileFilePath);
                Console.WriteLine($"Добавлен пользователь {userProfile.GetInfo()}.");
            }

            TodoList todoList;
            if (File.Exists(todoFilePath))
            {
                todoList = FileManager.LoadTodos(todoFilePath);
            }
            else
            {
                todoList = new TodoList();
                FileManager.SaveTodos(todoList, todoFilePath);
            }

            Console.WriteLine("Добро пожаловать в TodoList! Введите help для отображения списка команд.");

            while (true)
            {
                Console.Write("\n> ");
                string? input = Console.ReadLine();
                if (input == null)
                {
                    Console.WriteLine("Завершение работы программы.");
                    return;
                }

                ICommand command = CommandParser.Parse(input, todoList, userProfile, todoFilePath, profileFilePath);
                command.Execute();

                if (command is ExitCommand)
                {
                    return;
                }
            }
        }
    }
}
