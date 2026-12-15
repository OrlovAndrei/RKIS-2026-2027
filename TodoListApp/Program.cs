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
