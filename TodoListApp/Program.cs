Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

FileManager.EnsureDataDirectory(FileManager.Data);
Profile profile;
if (File.Exists(FileManager.ProfilePath))
    profile = FileManager.LoadProfile(FileManager.ProfilePath);
else
{
    string Ask(string prompt)
    {
        Console.Write(prompt + " ");
        return Console.ReadLine()?.Trim() ?? "";
    }

    string firstName = Ask("Имя");
    string lastName = Ask("Фамилия");
    int year;
    while (!int.TryParse(Ask("Год рождения"), out year) || year < 1 || year > DateTime.Now.Year)
    {
        if (Console.IsInputRedirected && Console.In.Peek() == -1) return;
        Console.WriteLine("Проверьте год рождения.");
    }

    profile = new Profile { FirstName = firstName, LastName = lastName, BirthYear = year };
    FileManager.SaveProfile(profile, FileManager.ProfilePath);
}

TodoList todos = FileManager.LoadTodos(FileManager.TodoPath);
if (!File.Exists(FileManager.TodoPath)) FileManager.SaveTodos(todos, FileManager.TodoPath);

Console.WriteLine("Введите help для вывода команд.");
while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();
    if (input == null) break;
    try
    {
        ICommand command = CommandParser.Parse(input, todos, profile);
        command.Execute();
        if (command is AddCommand or DeleteCommand or UpdateCommand or StatusCommand)
            FileManager.SaveTodos(todos, FileManager.TodoPath);
        if (command is ExitCommand) break;
    }
    catch (FormatException error)
    {
        Console.WriteLine(error.Message);
    }
}
