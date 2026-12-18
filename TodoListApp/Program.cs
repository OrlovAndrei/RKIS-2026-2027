using static TaskCommands;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("TodoListApp — список задач");
        Console.Write("Имя: ");
        string? firstName = Console.ReadLine()?.Trim();
        Console.Write("Фамилия: ");
        string? lastName = Console.ReadLine()?.Trim();
        Console.Write("Год рождения: ");
        int currentYear = DateTime.Now.Year;
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
            !int.TryParse(Console.ReadLine(), out int birthYear) || birthYear < 1 || birthYear > currentYear)
        {
            Console.WriteLine("Введите имя, фамилию и корректный год рождения.");
            return;
        }

        Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {currentYear - birthYear}");
        Console.WriteLine("Введите help, чтобы увидеть список команд.");

        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line is null)
            {
                break;
            }

            string[] parts = SplitCommand(line);
            if (parts.Length == 0)
            {
                continue;
            }

            string arguments = parts.Length == CommandPartsCount ? parts[1] : string.Empty;
            if (parts[0] == "exit")
            {
                Exit();
                break;
            }

            switch (parts[0])
            {
                case "help": ShowHelp(); break;
                case "profile": ShowProfile(firstName, lastName, birthYear); break;
                case "add": AddTask(arguments); break;
                case "view": ViewTasks(); break;
                case "done": CompleteTask(arguments); break;
                case "delete": DeleteTask(arguments); break;
                case "update": UpdateTask(arguments); break;
                default: Console.WriteLine("Неизвестная команда. Введите help."); break;
            }
        }
    }
}
