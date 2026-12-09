internal static class CommandLoop
{
    public static void Run(TodoList todos, Profile profile)
    {
        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line is null)
                return;
            if (string.IsNullOrWhiteSpace(line))
                continue;

            ICommand command = CommandParser.Parse(line, todos, profile);
            try
            {
                command.Execute();
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("Индекс задачи вне списка.");
            }
            if (command is ExitCommand { Requested: true })
                return;
        }
    }
}
