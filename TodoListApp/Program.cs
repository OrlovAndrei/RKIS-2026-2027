using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Литовченко Глеб, группа 2122");

Console.Write("Имя: ");
string firstName = Console.ReadLine()?.Trim() ?? "";
Console.Write("Фамилия: ");
string lastName = Console.ReadLine()?.Trim() ?? "";
if (firstName.Length == 0 || lastName.Length == 0)
{
    Console.WriteLine("Нужно ввести имя и фамилию.");
    return;
}

int currentYear = DateTime.Now.Year;
Console.Write("Год рождения: ");
if (!int.TryParse(Console.ReadLine(), out int birthYear) || birthYear < 1 || birthYear > currentYear)
{
    Console.WriteLine("Введите корректный год рождения.");
    return;
}

var profile = new Profile(firstName, lastName, birthYear);
Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");

var todos = new TodoList();

while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();
    if (input is null)
    {
        break;
    }

    if (string.IsNullOrWhiteSpace(input))
    {
        continue;
    }

    ICommand command = CommandParser.Parse(input, todos, profile);
    command.Execute();
    if (command is ExitCommand)
    {
        break;
    }
}
