using System;
using System.Collections.Generic;
using System.IO;

namespace TodoListApp
{
    class Program
    {
        private const string CommandPrefix = "> ";

        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили, Погиба и Гуляев!");

            string dataDirPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
            string profilePath = Path.Combine(dataDirPath, "profile.txt");
            string todoPath = Path.Combine(dataDirPath, "todo.csv");

            FileManager.EnsureDataDirectory(dataDirPath);
            if (!File.Exists(profilePath))
                File.WriteAllText(profilePath, "");
            if (!File.Exists(todoPath))
                File.WriteAllText(todoPath, "");

            Profile profile = FileManager.LoadProfile(profilePath);
            if (profile == null)
            {
                string firstName = ReadUserInput("Введите свое имя: ");
                string lastName = ReadUserInput("Введите свою фамилию: ");
                int birthYear = ReadIntInput("Введите год рождения: ");

                profile = new Profile(firstName, lastName, birthYear);
                FileManager.SaveProfile(profile, profilePath);
                Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}.");
            }
            else
            {
                Console.WriteLine($"Загружен пользователь {profile.GetInfo()}.");
            }

            TodoList todoList = FileManager.LoadTodos(todoPath);
            if (todoList.Count > 0)
            {
                Console.WriteLine($"Загружено задач: {todoList.Count}.");
            }

            AppInfo.CurrentProfile = profile;
            AppInfo.Todos = todoList;
            AppInfo.TodoFilePath = todoPath;
            AppInfo.UndoStack = new Stack<ICommand>();
            AppInfo.RedoStack = new Stack<ICommand>();

            while (true)
            {
                Console.Write(CommandPrefix);
                string input = Console.ReadLine();

                ICommand command = CommandParser.Parse(input);
                command.Execute();

                if (command is AddCommand || command is DeleteCommand || command is UpdateCommand || command is StatusCommand)
                {
                    AppInfo.UndoStack.Push(command);
                    AppInfo.RedoStack.Clear();
                }

                if (command is ExitCommand)
                    break;
            }
        }

        static string ReadUserInput(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine() ?? string.Empty;
        }

        static int ReadIntInput(string prompt)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (input != null && int.TryParse(input, out int result))
                return result;

            Console.WriteLine("Некорректный ввод. Попробуйте снова.");
            return ReadIntInput(prompt);
        }
    }
}
