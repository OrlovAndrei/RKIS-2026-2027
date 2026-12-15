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

string[] todos = new string[2];
int count = 0;
while (true)
{
    Console.Write("Команда: ");
    string? line = Console.ReadLine();
    if (line == null || line == "exit") break;
    string[] parts = line.Split(' ', 2, StringSplitOptions.TrimEntries);
    switch (parts[0])
    {
        case "help":
            Console.WriteLine("help — справка, profile — профиль, add — добавить, view — список, exit — выход");
            break;
        case "profile":
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
            break;
        case "add":
            if (parts.Length != 2 || parts[1].Trim('"', ' ').Length == 0)
            {
                Console.WriteLine("Укажите текст задачи.");
                break;
            }
            if (count == todos.Length)
            {
                string[] larger = new string[todos.Length * 2];
                for (int i = 0; i < count; i++) larger[i] = todos[i];
                todos = larger;
            }
            todos[count++] = parts[1].Trim('"');
            break;
        case "view":
            for (int i = 0; i < count; i++) Console.WriteLine(todos[i]);
            break;
        default:
            Console.WriteLine("Неизвестная команда. Введите help.");
            break;
    }
}
