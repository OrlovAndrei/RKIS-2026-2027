Console.WriteLine("TodoListApp — консольный список задач");

Console.Write("Введите имя: ");
string? firstName = Console.ReadLine();

Console.Write("Введите фамилию: ");
string? lastName = Console.ReadLine();

Console.Write("Введите год рождения: ");
string? birthYearInput = Console.ReadLine();

if (string.IsNullOrWhiteSpace(firstName) ||
    string.IsNullOrWhiteSpace(lastName) ||
    !int.TryParse(birthYearInput, out int birthYear))
{
    Console.WriteLine("Некорректные данные пользователя.");
    return;
}

int age = DateTime.Now.Year - birthYear;
Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст — {age}.");
