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
            Console.WriteLine("add — добавить, view — список, profile — профиль, help — справка, exit — выход");
            break;
        case "profile":
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
            break;
        case "add":
            if (parts.Length < 2 || string.IsNullOrWhiteSpace(parts[1].Trim(' ', '"')))
            {
                Console.WriteLine("Введите текст задачи");
                break;
            }
            if (count == todos.Length)
            {
                string[] expanded = new string[todos.Length * 2];
                for (int i = 0; i < count; i++)
                    expanded[i] = todos[i];
                todos = expanded;
            }
            todos[count] = parts[1].Trim(' ', '"');
            count++;
            Console.WriteLine("Задача добавлена");
            break;
        case "view":
            for (int i = 0; i < count; i++)
                Console.WriteLine(todos[i]);
            break;
        default:
            Console.WriteLine("Неизвестная команда");
            break;
    }
}
