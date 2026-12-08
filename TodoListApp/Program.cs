using System;
using System.IO;

namespace TodoListApp
{
    internal class Program
    {
        // Имена папки и файлов с данными
        const string DataDirectoryName = "data";
        const string ProfileFileName = "profile.txt";
        const string TodoFileName = "todo.csv";

        // Данные пользователя
        static Profile profile;

        // Список задач
        static TodoList todoList;

        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили Кудрявцев и Гапченко");

            // папка и файлы с данными
            string dataDirPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DataDirectoryName);
            string profileFilePath = Path.Combine(dataDirPath, ProfileFileName);
            string todoFilePath = Path.Combine(dataDirPath, TodoFileName);

            FileManager.EnsureDataDirectory(dataDirPath);

            if (!File.Exists(profileFilePath))
                File.WriteAllText(profileFilePath, "");

            if (!File.Exists(todoFilePath))
                File.WriteAllText(todoFilePath, "");

            // если данные пользователя уже сохранены — загружаем, иначе запрашиваем
            profile = FileManager.LoadProfile(profileFilePath);
            todoList = FileManager.LoadTodos(todoFilePath);

            if (profile == null)
            {
                Console.Write("Введите имя: ");
                string firstName = Console.ReadLine() ?? "";

                Console.Write("Введите фамилию: ");
                string lastName = Console.ReadLine() ?? "";

                Console.Write("Введите год рождения: ");
                string birthYearText = Console.ReadLine();

                if (!int.TryParse(birthYearText, out int birthYear))
                {
                    Console.WriteLine("Ошибка. Год рождения должен быть числом.");
                    return;
                }

                profile = new Profile(firstName, lastName, birthYear);
                FileManager.SaveProfile(profile, profileFilePath);

                int age = DateTime.Now.Year - birthYear;

                Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");
            }

            Console.WriteLine("Введите команду (help — список команд):");

            while (true)
            {
                Console.Write("> ");
                string input = Console.ReadLine();

                if (input == null)
                    break;

                input = input.Trim();
                if (input == "")
                    continue;

                ICommand command = CommandParser.Parse(input, todoList, profile, todoFilePath);
                command.Execute();
            }
        }
    }
}
