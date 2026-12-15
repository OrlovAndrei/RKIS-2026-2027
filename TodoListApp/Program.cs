using System;
using System.Text;
using TodoListApp;

namespace TodoListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили Сипач и Пасалиди");

            Console.Write("Введите имя: ");
            string name1 = Console.ReadLine();

            Console.Write("Введите фамилию: ");
            string name2 = Console.ReadLine();

            Console.Write("Введите год рождения: ");
            string yearInput = Console.ReadLine();

            if (!int.TryParse(yearInput, out int year))
            {
                Console.WriteLine("Некорректный год. Использован 2000.");
                year = 2000;
            }

            Profile user = new Profile(name1, name2, year);
            Console.WriteLine("Добавлен пользователь " + user.GetInfo());
            Console.WriteLine();

            TodoList myList = new TodoList();

            while (true)
            {
                Console.Write("> ");
                string inputLine = Console.ReadLine();

                if (string.IsNullOrEmpty(inputLine)) continue;

                ICommand command = CommandParser.Parse(inputLine, myList, user);
                if (command != null)
                {
                    command.Execute();
                }
            }
        }
    }
}
