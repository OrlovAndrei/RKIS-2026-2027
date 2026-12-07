using System;

namespace TodoListApp
{
    internal class Program
    {
        // Данные пользователя
        static Profile profile;

        // Список задач
        static TodoList todoList = new TodoList();

        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили Кудрявцев и Гапченко");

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

            int age = DateTime.Now.Year - birthYear;

            Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");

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

                ICommand command = CommandParser.Parse(input, todoList, profile);
                command.Execute();
            }
        }
    }
}
