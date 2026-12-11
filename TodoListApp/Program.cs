using System;

namespace TodoListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("работу выполнил Горячев Владимир");

            TodoList todoList = new TodoList();
            Profile profile = new Profile("Иван", "Иванов", 2004);

            var help = new HelpCommand();
            help.Execute();

            while (true)
            {
                Console.Write("\nВведите команду: ");
                string? input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) continue;
                if (input.Trim().ToLower() == "exit") break;

                ICommand? command = CommandParser.Parse(input, todoList, profile);
                
                if (command != null)
                {
                    command.Execute();
                }
            }


        }


    }



}