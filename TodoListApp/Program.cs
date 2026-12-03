using System;

namespace TodoListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили Катмаков и Науменко.");
            Console.Write("Введите имя: ");
            string? firstNameInput = Console.ReadLine();
            if (firstNameInput == null) { Console.WriteLine("Завершение работы программы."); return; }
            string firstName = string.IsNullOrWhiteSpace(firstNameInput) ? "Неизвестно" : firstNameInput;

            Console.Write("Введите фамилию: ");
            string? lastNameInput = Console.ReadLine();
            if (lastNameInput == null) { Console.WriteLine("Завершение работы программы."); return; }
            string lastName = string.IsNullOrWhiteSpace(lastNameInput) ? "Неизвестно" : lastNameInput;

            Console.Write("Введите год рождения: ");
            int birthYear;
            while (true)
            {
                string? yearInput = Console.ReadLine();
                if (yearInput == null) { Console.WriteLine("Завершение работы программы."); return; }

                if (int.TryParse(yearInput, out birthYear) && birthYear >= 1900 && birthYear <= DateTime.Now.Year)
                {
                    break;
                }

                Console.Write("Ошибка! Введите корректный год (числом, не из будущего): ");
            }

            Profile userProfile = new Profile(firstName, lastName, birthYear);
            Console.WriteLine($"Добавлен пользователь {userProfile.GetInfo()}.");

            TodoList todoList = new TodoList();
            Console.WriteLine("Добро пожаловать в TodoList! Введите help для отображения списка команд.");

            while (true)
            {
                Console.Write("\n> ");
                string? input = Console.ReadLine();
                if (input == null)
                {
                    Console.WriteLine("Завершение работы программы.");
                    return;
                }

                ICommand command = CommandParser.Parse(input, todoList, userProfile);
                command.Execute();

                if (command is ExitCommand)
                {
                    return;
                }
            }
        }
    }
}
