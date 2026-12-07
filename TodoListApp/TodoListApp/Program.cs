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
        // Готовим папку и файлы данных (Лекция 8 «Работа с файлами»).
        // Папку создаём, если её нет; файлы создаём пустыми, если их нет.
        FileManager.EnsureDataDirectory(FileManager.DataDirPath);

        if (!File.Exists(FileManager.ProfileFilePath))
            File.WriteAllText(FileManager.ProfileFilePath, "");

        if (!File.Exists(FileManager.TodoFilePath))
            File.WriteAllText(FileManager.TodoFilePath, "");

        // Загружаем сохранённые задачи (Лекция 8).
        // Если файл пустой или его нет — останется пустой список
        list = FileManager.LoadTodos(FileManager.TodoFilePath);

        if (list.Count > 0)
            Console.WriteLine($"Загружено задач из файла: {list.Count}");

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

            // Пробуем превратить строку в объект команды и выполняем её
            ICommand? parsedCommand = CommandParser.Parse(command, list, profile);

            if (parsedCommand != null)
                parsedCommand.Execute();
            else
                Console.WriteLine("Неизвестная команда. Введите help для списка команд.");
        }

        Console.WriteLine("Программа завершена. До свидания!");
    }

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
