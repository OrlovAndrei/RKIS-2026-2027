Console.WriteLine("TodoListApp — учебное приложение");
Console.Write("Имя: ");
string? firstName = Console.ReadLine()?.Trim();
Console.Write("Фамилия: ");
string? lastName = Console.ReadLine()?.Trim();
Console.Write("Год рождения: ");
int currentYear = DateTime.Now.Year;
if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
    !int.TryParse(Console.ReadLine(), out int birthYear) || birthYear < 1 || birthYear > currentYear)
{
    Console.WriteLine("Проверьте имя, фамилию и год рождения.");
    return;
}

Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {currentYear - birthYear}");

var app = new TodoConsole(new TodoList(), new Profile(firstName, lastName, birthYear));
app.Run();
