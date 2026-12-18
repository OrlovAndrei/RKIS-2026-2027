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

        var profile = new Profile(firstName, lastName, birthYear);
        var todoList = new TodoList();
        Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");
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
                case "profile": ShowProfile(profile); break;
                case "add": AddTask(arguments, todoList); break;
                case "view": ViewTasks(arguments, todoList); break;
                case "read": ReadTask(arguments, todoList); break;
                case "done": CompleteTask(arguments, todoList); break;
                case "delete": DeleteTask(arguments, todoList); break;
                case "update": UpdateTask(arguments, todoList); break;
                default: Console.WriteLine("Неизвестная команда. Введите help."); break;
            }
        }
    }
}
