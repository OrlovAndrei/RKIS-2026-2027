using System.Text;

namespace TodoListApp;

internal class Program
{
    private static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("TodoListApp — Илья Зуев и Литовченко, группа 2122");

        Profile? profile = ReadProfile();
        if (profile == null)
        {
            return;
        }

        Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");
        Console.WriteLine("Введите help для списка команд.");
        RunCommands(new TodoList(), profile);
    }

    private static Profile? ReadProfile()
    {
        Console.Write("Имя: ");
        string? firstName = Console.ReadLine()?.Trim();
        Console.Write("Фамилия: ");
        string? lastName = Console.ReadLine()?.Trim();
        Console.Write("Год рождения: ");
        string? yearInput = Console.ReadLine();

        int currentYear = DateTime.Now.Year;
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
        {
            Console.WriteLine("Введите имя и фамилию.");
            return null;
        }

        if (!int.TryParse(yearInput, out int birthYear) || birthYear < 1 || birthYear > currentYear)
        {
            Console.WriteLine("Введите корректный год рождения.");
            return null;
        }

        return new Profile(firstName, lastName, birthYear);
    }

    private static void RunCommands(TodoList todos, Profile profile)
    {
        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();
            if (input == null)
            {
                return;
            }

            ICommand? command = CommandParser.Parse(input, todos, profile);
            if (command == null)
            {
                continue;
            }

            command.Execute();
            if (command is ExitCommand)
            {
                return;
            }
        }
    }
}
