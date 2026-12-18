using static TaskCommands;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("TodoListApp — список задач");
        if (!ConsoleInput.TryReadProfile(out string firstName, out string lastName, out int birthYear))
        {
            return;
        }

        Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {DateTime.Now.Year - birthYear}");
        Console.WriteLine("Введите help, чтобы увидеть список команд.");

        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line is null)
            {
                break;
            }

            var (command, arguments) = CommandArguments.SplitCommand(line);
            if (command.Length == 0)
            {
                continue;
            }

            if (command == "exit")
            {
                Exit();
                break;
            }

            switch (command)
            {
                case "help": ShowHelp(); break;
                case "profile": ShowProfile(firstName, lastName, birthYear); break;
                case "add": AddTask(arguments); break;
                case "view": ViewTasks(arguments); break;
                case "read": ReadTask(arguments); break;
                case "done": CompleteTask(arguments); break;
                case "delete": DeleteTask(arguments); break;
                case "update": UpdateTask(arguments); break;
                default: Console.WriteLine("Неизвестная команда. Введите help."); break;
            }
        }
    }
}
