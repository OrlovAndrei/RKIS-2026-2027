using System;

namespace TodoListApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите имя: ");
            string firstName = Console.ReadLine() ?? "";

            Console.Write("Введите фамилию: ");
            string lastName = Console.ReadLine() ?? "";

            Console.Write("Введите год рождения: ");
            int birthYear = int.TryParse(Console.ReadLine(), out int year) ? year : 2000;

            Profile profile = new Profile(firstName, lastName, birthYear);
            Console.WriteLine("\nПрофиль: " + profile.GetInfo());
            Console.WriteLine("Введите 'help' для просмотра списка команд.");

            TodoList todoList = new TodoList();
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
