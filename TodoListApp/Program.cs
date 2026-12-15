// Вогуль Григорий, группа 3831.9
Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Вогуль Григорий, группа 3831.9");
Console.Write("Имя: ");
string? firstName = Console.ReadLine();
Console.Write("Фамилия: ");
string? lastName = Console.ReadLine();
Console.Write("Год рождения: ");
if (!int.TryParse(Console.ReadLine(), out int birthYear) || birthYear < 1 || birthYear > DateTime.Today.Year)
{
    Console.WriteLine("Некорректный год рождения.");
    return;
}
int age = DateTime.Today.Year - birthYear;
Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");

while (true)
{
    Console.Write("Команда: ");
    string? line = Console.ReadLine();
    if (line == null || line == "exit") break;
    string[] parts = line.Split(' ', 2, StringSplitOptions.TrimEntries);
    switch (parts[0])
    {
        case "help":
            Console.WriteLine("help — справка, profile — профиль, exit — выход");
            break;
        case "profile":
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
            break;
        default:
            Console.WriteLine("Неизвестная команда. Введите help.");
            break;
    }
}
