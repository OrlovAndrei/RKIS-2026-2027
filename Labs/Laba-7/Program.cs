internal static class Program
{
    public static readonly string DataDirectory = Path.Combine(AppContext.BaseDirectory, "data");
    public static readonly string TodoPath = Path.Combine(DataDirectory, "todo.csv");
    public static readonly string ProfilePath = Path.Combine(DataDirectory, "profile.txt");

    private static void Main()
    {
        var todos = new TodoList();
        var profile = new Profile();
        while (true)
        {
            string? line = Console.ReadLine();
            if (line is null || line.Trim() == "exit") return;
            if (string.IsNullOrWhiteSpace(line)) continue;
            try
            {
                ICommand action = CommandParser.Parse(line, todos, profile);
                action.Execute();
                
            }
            catch (ArgumentException error) { Console.WriteLine(error.Message); }
            catch (FormatException error) { Console.WriteLine(error.Message); }
        }
    }
}
