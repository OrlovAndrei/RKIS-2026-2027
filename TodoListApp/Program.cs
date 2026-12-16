Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Работу выполнил Балтабаев, группа ИСИТ-2122");

Console.Write("Введите имя: ");
string firstName = Console.ReadLine() ?? "";
Console.Write("Введите фамилию: ");
string lastName = Console.ReadLine() ?? "";
Console.Write("Введите год рождения: ");
int birthYear = Convert.ToInt32(Console.ReadLine());
int age = DateTime.Now.Year - birthYear;
Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");

string[] todos = new string[2];
int count = 0;
while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();
    if (input == null || input == "exit") break;
    string[] parts = input.Trim().Split(' ', 2);
    switch (parts[0])
    {
        case "help":
            Console.WriteLine("profile — профиль, help — справка, exit — выход");
            break;
        case "profile":
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
            break;
        default:
            Console.WriteLine("Неизвестная команда");
            break;
    }
}
