using System;
using System.IO;
using TodoListApp.Commands;

namespace TodoListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнил Матущенко Илья Станиславович, группа 3831.9");

            string dataDir = Path.Combine(AppContext.BaseDirectory, "data");
            string profilePath = Path.Combine(dataDir, "profile.txt");
            string todoPath = Path.Combine(dataDir, "todo.csv");

            FileManager.EnsureDataDirectory(dataDir);

            Profile profile = null;
            if (File.Exists(profilePath))
            {
                profile = FileManager.LoadProfile(profilePath);
            }

            if (profile == null)
            {
                profile = ReadUserProfile();
                FileManager.SaveProfile(profile, profilePath);
            }
            else
            {
                Console.WriteLine($"Загружен пользователь {profile.GetInfo()}");
            }

            TodoList todoList;
            if (File.Exists(todoPath))
            {
                todoList = FileManager.LoadTodos(todoPath);
            }
            else
            {
                todoList = new TodoList();
                File.WriteAllText(todoPath, "");
            }
            todoList.FilePath = todoPath;

            while (true)
            {
                Console.Write("\nВведите команду: ");
                string input = Console.ReadLine();
                if (input == null) break;

                ICommand command = CommandParser.Parse(input, todoList, profile);
                command.Execute();
            }
        }

        static Profile ReadUserProfile()
        {
            Console.Write("Введите имя: ");
            string firstName = Console.ReadLine() ?? "";

            Console.Write("Введите фамилию: ");
            string lastName = Console.ReadLine() ?? "";

            int birthYear;
            while (true)
            {
                Console.Write("Введите год рождения: ");
                string yearInput = Console.ReadLine();
                if (int.TryParse(yearInput, out birthYear))
                {
                    break;
                }
                Console.WriteLine("Введите корректное число");
            }

            Profile profile = new Profile(firstName, lastName, birthYear);
            Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");
            return profile;
        }
    }
}
