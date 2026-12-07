using System;

internal class Program
{
    private const string AuthorsMessage = "Работу выполнили Козлов и Голубев";

    private static void Main()
    {
        Console.WriteLine(AuthorsMessage);
        Profile profile = RegisterUser();
        TodoList todoList = new TodoList();

        Console.WriteLine("Введите help, чтобы увидеть список команд.");

        while (true)
        {
            Console.Write("Введите команду: ");
            string? input = Console.ReadLine();

            if (input == null)
            {
                break;
            }

            ICommand command = CommandParser.Parse(input, todoList, profile);
            command.Execute();
        }
    }

    private static Profile RegisterUser()
    {
        Console.Write("Введите имя: ");
        string firstName = (Console.ReadLine() ?? string.Empty).Trim();

        Console.Write("Введите фамилию: ");
        string lastName = (Console.ReadLine() ?? string.Empty).Trim();

        Console.Write("Введите год рождения: ");
        int birthYear;
        while (!int.TryParse(Console.ReadLine(), out birthYear))
        {
            Console.Write("Некорректный год. Введите целое число: ");
        }

        Profile profile = new Profile(firstName, lastName, birthYear);
        Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");
        return profile;
    }
}