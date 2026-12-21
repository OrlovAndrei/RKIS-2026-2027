using TodoListApp;
using TodoListApp.Commands;

Console.WriteLine("TodoListApp — консольный список задач");

Profile? profile = ReadProfile();
if (profile is null)
    return;

Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}.");
TodoList todoList = new();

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

static Profile? ReadProfile()
{
    string? firstName = ReadRequiredValue("Введите имя: ");
    if (firstName is null)
        return null;

    string? lastName = ReadRequiredValue("Введите фамилию: ");
    if (lastName is null)
        return null;

    int? birthYear = ReadBirthYear();
    return birthYear is null ? null : new Profile(firstName, lastName, birthYear.Value);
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
        string? value = Console.ReadLine();
        if (value is null)
            return null;

        if (int.TryParse(value, out int year) && year > 0 && year <= DateTime.Now.Year)
            return year;

        Console.WriteLine("Введите корректный год рождения.");
    }
}
