using System;

namespace TodoList
{
    internal class Program
    {
        private const string DefaultFirstName = "Имя";
        private const string DefaultLastName = "Фамилия";
        private const int DefaultBirthYear = 2000;

        static void Main(string[] args)
        {
            var profile = new Profile(DefaultFirstName, DefaultLastName, DefaultBirthYear);
            var todoList = new TodoList();

            while (true)
            {
                Console.Write("> ");
                string? input = Console.ReadLine();
                if (input is null)
                {
                    break;
                }

                if (string.IsNullOrWhiteSpace(input))
                {
                    continue;
                }

                ICommand command = CommandParser.Parse(input, todoList, profile);
                command.Execute();

                if (command is ExitCommand { ShouldExit: true })
                {
                    break;
                }
            }
        }
    }
}