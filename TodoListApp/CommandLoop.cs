internal static class CommandLoop
{
    public static void Run(TodoList todos, Profile profile, string todoPath)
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
                int count = todos.Count;
                command.Execute();
                if (command is StatusCommand or UpdateCommand or DeleteCommand ||
                    command is AddCommand && count != todos.Count)
                    FileManager.SaveTodos(todos, todoPath);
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
