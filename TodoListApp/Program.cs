Console.WriteLine("TodoListApp — регистрация пользователя");
Console.WriteLine("Работу выполнили Маслов и Нестеров, группа 3833.9.");

Console.Write("Имя: ");
string? firstName = Console.ReadLine()?.Trim();
Console.Write("Фамилия: ");
string? lastName = Console.ReadLine()?.Trim();
Console.Write("Год рождения: ");
string? birthYearInput = Console.ReadLine();

int currentYear = DateTime.Now.Year;
if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
    !int.TryParse(birthYearInput, out int birthYear) || birthYear < 1 || birthYear > currentYear)
{
    Console.WriteLine("Введите имя, фамилию и корректный год рождения.");
    return;
}

int age = currentYear - birthYear;
Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");
