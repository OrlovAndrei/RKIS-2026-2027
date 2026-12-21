using TodoListApp;
using TodoListApp.Commands;

Console.WriteLine("Работу выполнил Бабиец Александр.");

FileManager.EnsureDataDirectory(FileManager.DataDirectoryPath);

if (!File.Exists(FileManager.ProfileFilePath))
    File.WriteAllText(FileManager.ProfileFilePath, string.Empty);

if (!File.Exists(FileManager.TodoFilePath))
    File.WriteAllText(FileManager.TodoFilePath, string.Empty);

Profile profile;
if (new FileInfo(FileManager.ProfileFilePath).Length > 0)
{
    profile = FileManager.LoadProfile(FileManager.ProfileFilePath);
}
else
{
    string? firstName = ReadRequiredValue("Введите имя: ");
    if (firstName is null)
        return;

    string? lastName = ReadRequiredValue("Введите фамилию: ");
    if (lastName is null)
        return;

    int? birthYear = ReadBirthYear();
    if (birthYear is null)
        return;

    profile = new Profile(firstName, lastName, birthYear.Value);
    FileManager.SaveProfile(profile, FileManager.ProfileFilePath);
    int age = DateTime.Now.Year - profile.BirthYear;
    Console.WriteLine($"Добавлен пользователь {profile.FirstName} {profile.LastName}, возраст - {age}");
}

TodoList todoList = FileManager.LoadTodos(FileManager.TodoFilePath);

while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();
    if (input is null)
        break;

    ICommand command = CommandParser.Parse(input, todoList, profile);
    command.Execute();

    if (command is ExitCommand)
        break;
}

static string? ReadRequiredValue(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? value = Console.ReadLine();
        if (value is null)
            return null;

        if (!string.IsNullOrWhiteSpace(value))
            return value;

        Console.WriteLine("Значение не может быть пустым.");
    }
}

static int? ReadBirthYear()
{
    while (true)
    {
        Console.Write("Введите год рождения: ");
        string? input = Console.ReadLine();
        if (input is null)
            return null;

        if (int.TryParse(input, out int birthYear))
            return birthYear;

        Console.WriteLine("Введите год числом.");
    }
}
