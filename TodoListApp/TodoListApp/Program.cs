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

            // Команды, ещё не переведённые на объекты, обрабатывает старый диспетчер
           
     
            else if (command == "done" || command.StartsWith("done "))
                HandleDone(command);
            else if (command == "update" || command.StartsWith("update "))
                HandleUpdate(command);
            else if (command == "delete" || command.StartsWith("delete "))
                HandleDelete(command);
            else if (command == "read" || command.StartsWith("read "))
                HandleRead(command);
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

 
    // Отмечает задачу выполненной: done <номер>
    static void HandleDone(string command)
    {
        string[] parts = command.Split(' ');

        if (parts.Length < 2)
        {
            Console.WriteLine("Использование: done <номер задачи>");
            return;
        }

        int index = GetTaskIndex(parts[1]);

        if (index == -1)
        {
            Console.WriteLine("Задача с таким номером не найдена.");
            return;
        }

        // Задачу получаем из списка через GetItem, меняем только через её метод
        TodoItem item = list.GetItem(index);
        item.MarkDone();

        Console.WriteLine($"Задача отмечена выполненной: {item.GetShortInfo()}");
    }

    // Обновляет текст задачи
    static void HandleUpdate(string command)
    {
        // parts[0] — update, parts[1] — номер, parts[2] — весь новый текст
        string[] parts = command.Split(' ', 3);

        if (parts.Length < 3)
        {
            Console.WriteLine("Использование: update <номер> \"новый текст\"");
            return;
        }

        int index = GetTaskIndex(parts[1]);

        if (index == -1)
        {
            Console.WriteLine("Задача с таким номером не найдена.");
            return;
        }

        string newText = parts[2].Trim().Trim('"');

        if (newText == "")
        {
            Console.WriteLine("Использование: update <номер> \"новый текст\"");
            return;
        }

        TodoItem item = list.GetItem(index);
        item.UpdateText(newText);

        Console.WriteLine($"Задача обновлена: {item.Text}");
    }

    // Удаляет задачу по номеру
    static void HandleDelete(string command)
    {
        string[] parts = command.Split(' ');

        if (parts.Length < 2)
        {
            Console.WriteLine("Использование: delete <номер задачи>");
            return;
        }

        int index = GetTaskIndex(parts[1]);

        if (index == -1)
        {
            Console.WriteLine("Задача с таким номером не найдена.");
            return;
        }

        TodoItem item = list.GetItem(index);

        Console.WriteLine($"Задача удалена: {item.Text}");

        // Сдвиг массива внутри TodoList.Delete
        list.Delete(index);
    }

    // read <номер>: показывает задачу целиком (без обрезки)
    static void HandleRead(string command)
    {
        string[] parts = command.Split(' ');

        if (parts.Length < 2)
        {
            Console.WriteLine("Использование: read <номер задачи>");
            return;
        }

        int index = GetTaskIndex(parts[1]);

        if (index == -1)
        {
            Console.WriteLine("Задача с таким номером не найдена.");
            return;
        }

        // Полное описание теперь собирает TodoItem
        Console.WriteLine(list.GetItem(index).GetFullInfo());
    }

    // Общая логика для команд с номером задачи

    static int GetTaskIndex(string text)
    {
        if (!int.TryParse(text, out int number)) 
            return -1;

        int index = number - 1; // на экране нумерация с 1, в массиве с 0

        if (index < 0 || index >= list.Count)
            return -1;

        return index;
    }
}
