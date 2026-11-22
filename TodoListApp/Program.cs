using System;

class Program
{
    static string name = "";
    static string lastName = "";
    static int yearOfBirth;
    static int year = DateTime.Now.Year;

    static List<string> todos = new List<string>();    // тексты задач
    static List<bool> statuses = new List<bool>();     // статусы выполнения
    static List<string> dates = new List<string>();    // даты создания/обновления

    // ===== Точка входа =====
    static void Main()
    {
        Console.WriteLine("Работу выполнили Береснев Роман и Кузнецов Александр");

        RegisterUser();
        RunCommandLoop();
    }

    static void RegisterUser()
    {
        Console.Write("Введите свое имя: ");
        name = Console.ReadLine() ?? "";

        Console.Write("Введите свою фамилию: ");
        lastName = Console.ReadLine() ?? "";

        yearOfBirth = ReadYearOfBirth();

        int age = year - yearOfBirth;
        Console.WriteLine($"Добавлен пользователь с именем: {name} {lastName}\nВ возрасте: {age}");
    }

    static int ReadYearOfBirth()
    {
        int result;
        while (true)
        {
            Console.Write("Введите свой год рождения: ");
            string input = Console.ReadLine() ?? "";
            if (int.TryParse(input, out result) && result > 1900 && result <= year)
                return result;
            Console.WriteLine($"Ошибка: введите корректный год рождения (от 1900 до {year}).");
        }
    }

    static void RunCommandLoop()
    {
        bool running = true;

        while (running)
        {
            Console.Write("Введите команду: ");
            string userInput = Console.ReadLine() ?? "";

            switch (userInput)
            {
                case "exit":
                    Console.WriteLine("Завершение работы программы");
                    running = false;
                    break;

                case "help":
                    PrintHelp();
                    break;

                case "profile":
                    PrintProfile();
                    break;

                case "view":
                    ViewTasks();
                    break;

                case string s when s.StartsWith("add "):
                    AddTask(s.Substring(4).Trim());
                    break;

                case string s when s.StartsWith("done "): // точно такая же конструкция как и у "add"
                    DoneTask(s.Substring(5).Trim());
                    break;

                case string s when s.StartsWith("delete "):
                    DeleteTask(s.Substring(7).Trim());
                    break;

                case string s when s.StartsWith("update "):
                    UpdateTask(s.Substring(7).Trim());
                    break;

                default:
                    Console.WriteLine("Неизвестная команда, введите help для вывода списка команд");
                    break;
            }
        }
    }

    static void PrintHelp()
    {
        Console.WriteLine("help — выводит это сообщение.");
        Console.WriteLine("profile — выводит данные пользователя в формате: <Имя> <Фамилия>, <Год рождения>.");
        Console.WriteLine("add  — добавляет новую задачу. Формат ввода: add  \"текст задачи\".");
        Console.WriteLine("view — выводит все задачи из массива.");
        Console.WriteLine("complete <index> — отмечает задачу под введеннным номером как выполненую.");
        Console.WriteLine("done <index> — отмечает выполнение задания.");
        Console.WriteLine("update <index <текст обновления> — позволяет изменить созданную задачу. ");
        Console.WriteLine("delete <index> — удаление задачи. ");
        Console.WriteLine("exit — завершает цикл и останавливает выполнение программы.");
    }

    static void PrintProfile()
    {
        Console.WriteLine($"{name} {lastName}, {yearOfBirth}");
    }

    static void AddTask(string raw)
    {
        // Текст задачи обязан быть в кавычках
        if (raw.Length >= 2 && raw.StartsWith("\"") && raw.EndsWith("\""))
        {
            string task = raw.Substring(1, raw.Length - 2);
            todos.Add(task);
            statuses.Add(false);
            dates.Add(GetTimestamp()); // дата и время
            Console.WriteLine($"Добавлено: {task}");
        }
        else
        {
            Console.WriteLine("Ошибка: текст задачи должен быть в кавычках. Пример: add \"купить хлеб\"");
        }
    }
    static void ViewTasks()
    {
        if (todos.Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        for (int i = 0; i < todos.Count; i++)
        {
            // обращаемся к номеру по i в списке statuses и если по этому номеру есть отметка,
            // что это выполнено, то отмечаем это, и потом в else пишем "Не выполнено"
            Console.WriteLine($"[{i + 1}] {todos[i]} | {(statuses[i] ? "Выполнено" : "Не выполнено")} | {dates[i]}");
        }
    }

    static void DoneTask(string arg)
    {
        if (!TryGetIndex(arg, out int index))
            return;

        statuses[index] = true;
    }

    static void DeleteTask(string arg)
    {
        if (!TryGetIndex(arg, out int index))
            return;

        // .RemoveAt — метод, который удаляет эл-т и сдвигает все оставшиеся эл-ы влево
        todos.RemoveAt(index);
        statuses.RemoveAt(index);
        dates.RemoveAt(index);
    }

    static void UpdateTask(string arg)
    {
        // Разделяем строку на номер и новый текст по первому пробелу.
        // только для однозначных номеров; теперь парсим номер как число)
        string[] parts = arg.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 2)
        {
            Console.WriteLine("Ошибка: формат команды — update <номер> <новый текст>");
            return;
        }

        if (!TryGetIndex(parts[0], out int index))
            return;

        todos[index] = parts[1].Trim();
        dates[index] = GetTimestamp();
    }

    static bool TryGetIndex(string input, out int index)
    {
        if (int.TryParse(input, out int number) && number >= 1 && number <= todos.Count)
        {
            index = number - 1;
            return true;
        }

        index = -1;
        Console.WriteLine($"Ошибка: введите номер задачи от 1 до {todos.Count}.");
        return false;
    }

    static string GetTimestamp()
    {
        return DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
    }
}