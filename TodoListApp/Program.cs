Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Работу выполнил Балтабаев, группа ИСИТ-2122");

TodoList list = new TodoList();
Profile profile = new Profile(ReadName("Имя"), ReadName("Фамилия"), ReadYear());
Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");
Console.WriteLine("Для справки введите help.");

while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();
    if (input == null) break;
    ICommand command = CommandParser.Parse(input, list, profile);
    command.Execute();
    if (command is ExitCommand) break;
}

string ReadName(string label)
{
    while (true)
    {
        Console.Write(label + ": ");
        string? value = Console.ReadLine();
        if (value == null) Environment.Exit(0);
        if (!string.IsNullOrWhiteSpace(value)) return value.Trim();
    }
}

int ReadYear()
{
    while (true)
    {
        Console.Write("Год рождения: ");
        string? value = Console.ReadLine();
        if (value == null) Environment.Exit(0);
        if (int.TryParse(value, out int year) && year >= 1 && year <= DateTime.Now.Year)
            return year;
        Console.WriteLine("Проверьте год рождения");
    }
}
