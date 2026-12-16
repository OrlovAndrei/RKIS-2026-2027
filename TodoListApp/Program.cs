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

var profile = new Profile { FirstName = firstName, LastName = lastName, BirthYear = year };
var todos = new TodoList();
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
        if (command is ExitCommand) break;
    }
    catch (FormatException error)
    {
        Console.WriteLine(error.Message);
    }
}
