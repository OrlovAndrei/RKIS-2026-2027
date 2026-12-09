using System;

namespace TodoListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнил Омельчук Зайцев и Сальников");

            Console.WriteLine("Введите Имя:");
            string firstName = Console.ReadLine() ?? "";

            Console.WriteLine("Введите Фамилию:");
            string lastName = Console.ReadLine() ?? "";

            Console.WriteLine("Введите Год Рождения:");

            int birthYear;

            while (true)
            {
                string? yearInput = Console.ReadLine();

                if (yearInput == null)
                    return;

                if (int.TryParse(yearInput, out birthYear))
                    break;

                Console.WriteLine("Введите корректный год рождения:");
            }

            Profile profile = new Profile(firstName, lastName, birthYear);

            Console.WriteLine($"Добавлен новый пользователь {profile.GetInfo()}");

            TodoList todoList = new TodoList();

            while (true)
            {
                Console.Write("> ");
                string? input = Console.ReadLine();

                if (input == null)
                    break;

                if (string.IsNullOrWhiteSpace(input))
                    continue;

                ICommand command = CommandParser.Parse(input, todoList, profile);

                command.Execute();
            }
        }
    }
}