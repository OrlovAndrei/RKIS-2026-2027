Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Работу выполнил Балтабаев, группа ИСИТ-2122");

try
{
    string data = Path.Combine(AppContext.BaseDirectory, "data");
    FileManager.EnsureDataDirectory(data);
    string profilePath = Path.Combine(data, "profile.txt");
    string todoPath = Path.Combine(data, "todo.csv");

    Profile? profile = FileManager.LoadProfile(profilePath);
    if (profile == null)
    {
        profile = new Profile(ReadName("Имя"), ReadName("Фамилия"), ReadYear());
        FileManager.SaveProfile(profile, profilePath);
        Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");
    }
    else
    {
        Console.WriteLine($"С возвращением, {profile.FirstName}!");
    }

    TodoList list = FileManager.LoadTodos(todoPath);
    Console.WriteLine($"Загружено задач: {list.Count}");
    list.FilePath = todoPath;
    if (!File.Exists(todoPath)) list.Save();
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
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException
    or InvalidDataException or Microsoft.VisualBasic.FileIO.MalformedLineException)
{
    Console.WriteLine("Ошибка при работе с данными: " + error.Message);
    Environment.ExitCode = 1;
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
        if (int.TryParse(value, out int year) && year >= 1900 && year <= DateTime.Now.Year)
            return year;
        Console.WriteLine($"Введите год от 1900 до {DateTime.Now.Year}");
    }
}
