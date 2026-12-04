using System;

namespace TodoListApp
{
    class Program
    {
        private const string CommandPrefix = "> ";

        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили, Погиба и Гуляев!");

            string firstName = ReadUserInput("Введите свое имя: ");
            string lastName = ReadUserInput("Введите свою фамилию: ");
            int birthYear = ReadIntInput("Введите год рождения: ");

            var profile = new Profile(firstName, lastName, birthYear);
            var todoList = new TodoList();

            Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}.");

            while (true)
            {
                Console.Write(CommandPrefix);
                string input = Console.ReadLine();

                ICommand command = CommandParser.Parse(input, todoList, profile);
                command.Execute();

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
