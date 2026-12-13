using System;
using System.IO;

namespace TodoListApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FileManager.EnsureDataDirectory(FileManager.DataDirectory);

            Profile profile = null!;
            if (File.Exists(FileManager.ProfileFilePath))
            {
                profile = FileManager.LoadProfile(FileManager.ProfileFilePath);
            }

            if (profile == null)
            {
                Console.Write("Введите имя: ");
                string firstName = Console.ReadLine() ?? "";

                Console.Write("Введите фамилию: ");
                string lastName = Console.ReadLine() ?? "";

                Console.Write("Введите год рождения: ");
                int birthYear = int.TryParse(Console.ReadLine(), out int year) ? year : 2000;

                profile = new Profile(firstName, lastName, birthYear);
                FileManager.SaveProfile(profile, FileManager.ProfileFilePath);
            }

            TodoList todoList;
            if (File.Exists(FileManager.TodosFilePath))
            {
                todoList = FileManager.LoadTodos(FileManager.TodosFilePath);
            }
            else
            {
                todoList = new TodoList();
                FileManager.SaveTodos(todoList, FileManager.TodosFilePath);
            }

            Console.WriteLine("\nПрофиль: " + profile.GetInfo());
            Console.WriteLine("Введите 'help' для просмотра списка команд.");

            CommandParser parser = new CommandParser(todoList, profile);

            while (true)
            {
                Console.Write("\n> ");
                string input = Console.ReadLine() ?? "";

                ICommand command = parser.Parse(input);
                if (command == null)
                {
                    continue;
                }

                command.Execute();

                ExitCommand exitCommand = command as ExitCommand;
                if (exitCommand != null && exitCommand.ShouldExit)
                {
                    break;
                }
            }
        }
    }
}