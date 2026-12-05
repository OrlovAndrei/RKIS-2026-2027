// TodoListApp — практические задания к Лекциям 2–7
// Лекция 7 «Наследование, интерфейсы» — команды переписаны на паттерн «Команда» (интерфейс ICommand)
// Работу выполнили: Талаева и Хрустель, группа 2121у

class Program
{
    // Поля класса 

    // Данные пользователя — объект класса Profile
    static Profile profile = new Profile("", "", 0);

    // Список задач — объект класса TodoList
    static TodoList list = new TodoList();

    // Точка входа

    static void Main()
    {
        Console.WriteLine("Работу выполнили Талаева и Хрустель");
        Console.WriteLine();

        ReadUserInfo();

        Console.WriteLine();
        Console.WriteLine("Добро пожаловать в TodoList! Введите help для списка команд.");

        // Бесконечный цикл обработки команд
        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();

            if (input == null || input.Trim() == "exit")
                break;

            string command = input.Trim();

            // Диспетчер
            // пробуем превратить строку в объект команды
            ICommand? parsedCommand = CommandParser.Parse(command, list, profile);

            if (parsedCommand != null)
                parsedCommand.Execute();

            else
                Console.WriteLine("Неизвестная команда. Введите help для списка команд.");
        }

        Console.WriteLine("Программа завершена. До свидания!");
    }

    // Пользователь

    // Читает данные пользователя при старте и создаёт объект Profile
    static void ReadUserInfo()
    {
        Console.Write("Введите имя: ");
        string name = Console.ReadLine()!;

        Console.Write("Введите фамилию: ");
        string surname = Console.ReadLine()!;

        Console.Write("Введите год рождения: ");
        int year = int.Parse(Console.ReadLine()!);

        // Вызывается конструктор Profile
        profile = new Profile(name, surname, year);

        Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");
    }

   
}
