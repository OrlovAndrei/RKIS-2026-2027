// Вогуль Григорий, группа 3831.9
Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Вогуль Григорий, группа 3831.9");
try
{
    var profile = new Profile(ConsoleInput.Required("Имя: "), ConsoleInput.Required("Фамилия: "), ConsoleInput.BirthYear());
    Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");
    var todos = new TodoList();
    while (true)
    {
        Console.Write("Команда: ");
        string? input = Console.ReadLine();
        if (input == null) break;
        try
        {
            ICommand command = CommandParser.Parse(input, todos, profile);
            command.Execute();
            if (command is ExitCommand) break;
        }
        catch (ArgumentException error) { Console.WriteLine(error.Message); }
    }
}
catch (EndOfStreamException) { }
