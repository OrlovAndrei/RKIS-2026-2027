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
            string? input = Console.ReadLine();
            if (input is null)
            {
                break;
            }

            if (string.IsNullOrWhiteSpace(input))
            {
                continue;
            }

            ICommand command = CommandParser.Parse(input, todoList, profile);
            command.Execute();
            if (command is ExitCommand)
            {
                break;
            }
        }
    }
}
