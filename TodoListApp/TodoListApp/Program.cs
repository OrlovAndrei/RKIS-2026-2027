// TodoListApp — практические задания к Лекциям 2–8
// Лекция 8 - "Работа с файлами"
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
        // Готовим папку и файлы данных (Лекция 8)
        // Папку создаём, если её нет; файлы создаём пустыми, если их нет.
        FileManager.EnsureDataDirectory(FileManager.DataDirPath);

        if (!File.Exists(FileManager.ProfileFilePath))
            File.WriteAllText(FileManager.ProfileFilePath, "");

        if (!File.Exists(FileManager.TodoFilePath))
            File.WriteAllText(FileManager.TodoFilePath, "");

        // Загружаем сохранённые задачи
        // Если файл пустой или его нет — останется пустой список
        list = FileManager.LoadTodos(FileManager.TodoFilePath);

        if (list.Count > 0)
            Console.WriteLine($"Загружено задач из файла: {list.Count}");

        // Загружаем сохранённый профиль
        // Если файла нет или он пустой — останется прежний (пустой) профиль
        Profile? loadedProfile = FileManager.LoadProfile(FileManager.ProfileFilePath);

        if (loadedProfile != null)
        {
            profile = loadedProfile;
            Console.WriteLine($"Загружен профиль: {profile.GetInfo()}");
        }

        Console.WriteLine("Работу выполнили Талаева и Хрустель");
        Console.WriteLine();

        // Если сохранённого профиля нет — спрашиваем данные пользователя
        // По умолчанию профиль пустой ("") — значит файла не было или он пустой.
        // Если профиль загрузился из файла — сразу переходим к работе
        if (profile.FirstName == "")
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

        // После указания данных пользователя сохраняем профиль в файл
        FileManager.SaveProfile(profile, FileManager.ProfileFilePath);

        Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");
    }
}
