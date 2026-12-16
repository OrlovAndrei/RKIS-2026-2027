string Ask(string prompt)
{
    Console.Write(prompt + " ");
    return Console.ReadLine()?.Trim() ?? "";
}

string firstName = Ask("Имя");
string lastName = Ask("Фамилия");
int year;
while (!int.TryParse(Ask("Год рождения"), out year) || year < 1 || year > DateTime.Now.Year)
{
    if (Console.IsInputRedirected && Console.In.Peek() == -1) return;
    Console.WriteLine("Проверьте год рождения.");
}

string[] todos = new string[2];
int count = 0;
while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();
    if (input == null || input == "exit") break;
    switch (input.Split(' ')[0])
    {
        case "help":
            Console.WriteLine("add — добавить, view — список, help — справка, profile — профиль, exit — выход");
            break;
        case "profile":
            Console.WriteLine($"{firstName} {lastName}, {year}");
            break;
        case "add":
            string[] parts = input.Split('"');
            if (parts.Length != 3 || string.IsNullOrWhiteSpace(parts[1]))
                Console.WriteLine("Нужно ввести задачу в кавычках.");
            else
            {
                if (count == todos.Length)
                {
                    string[] bigger = new string[count * 2];
                    for (int i = 0; i < count; i++) bigger[i] = todos[i];
                    todos = bigger;
                }
                todos[count++] = parts[1];
            }
            break;
        case "view":
            foreach (string task in todos)
                if (!string.IsNullOrEmpty(task)) Console.WriteLine(task);
            break;
        default:
            Console.WriteLine("Неизвестная команда.");
            break;
    }
}
