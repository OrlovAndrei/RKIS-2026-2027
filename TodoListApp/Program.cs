class Program
{
    private static void Main()
    {
        var todos = new TodoList();
        var profile = new Profile();
        while (true)
        {
            string? input = Console.ReadLine();
            if (input == null || input.Trim() == "exit") break;
            if (string.IsNullOrWhiteSpace(input)) continue;
            try
            {
                ICommand command = CommandParser.Parse(input, todos, profile);
                command.Execute();

            }
            catch (ArgumentException error) { Console.WriteLine(error.Message); }

        }
    }
}
