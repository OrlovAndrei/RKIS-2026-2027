using static ConsoleInput;

Console.WriteLine("TodoListApp — регистрация пользователя");
Console.WriteLine("Работу выполнили Маслов и Нестеров, группа 3833.9.");

string? firstName = ReadName("Имя: ");
if (firstName is null)
    return IncompleteInput();

string? lastName = ReadName("Фамилия: ");
if (lastName is null)
    return IncompleteInput();

int currentYear = DateTime.Now.Year;
int birthYear;

while (true)
{
    Console.Write("Год рождения: ");
    string? input = Console.ReadLine();
    if (input is null)
        return IncompleteInput();

    if (int.TryParse(input, out birthYear) && birthYear >= 1 && birthYear <= currentYear)
        break;

    Console.WriteLine("Введите корректный год рождения.");
}

int age = currentYear - birthYear;
Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");
return 0;
