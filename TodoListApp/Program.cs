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

int age = currentYear - birthYear;
Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");

while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();
    if (input is null)
    {
        break;
    }

    switch (input.Trim().ToLowerInvariant())
    {
        case "exit":
            return;
        case "help":
            Console.WriteLine("help — показать команды");
            Console.WriteLine("profile — показать профиль");
            Console.WriteLine("exit — выйти");
            break;
        case "profile":
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
            break;
        case "":
            break;
        default:
            Console.WriteLine("Неизвестная команда. Введите help.");
            break;
    }
}
