
using System;

class Program
{
    private const int InitialCapacity = 2;
    private const int GrowthFactor = 2;

    private static string[] todos = new string[InitialCapacity];
    private static bool[] statuses = new bool[InitialCapacity];
    private static DateTime[] dates = new DateTime[InitialCapacity];
    private static int count = 0;

    static void Main()
    {
        Console.WriteLine("Работу выполнила Резниченко Даша.");

        Console.Write("Введите имя: ");
        string firstName = Console.ReadLine() ?? "";

        Console.Write("Введите фамилию: ");
        string lastName = Console.ReadLine() ?? "";

        Console.Write("Введите год рождения: ");
        string birthYear = Console.ReadLine() ?? "";

        while (true)
        {
            Console.Write("\nВведите команду: ");
            string command = Console.ReadLine() ?? "";

            string[] parts = command.Split(' ', 2);
            string action = parts[0].ToLower();

            switch (action)
            {
                case "help":
                    ShowHelp();
                    break;

                case "profile":
                    ShowProfile(firstName, lastName, birthYear);
                    break;

                case "add":
                    AddTodo(parts);
                    break;

                case "view":
                    ViewTodos();
                    break;

                case "done":
                    DoneTodo(parts);
                    break;

                case "delete":
                    DeleteTodo(parts);
                    break;

                case "update":
                    UpdateTodo(command);
                    break;

                case "exit":
                    Console.WriteLine("До свидания!");
                    return;

                default:
                    Console.WriteLine("Неизвестная команда. Введите help.");
                    break;
            }
        }
    }

    static void ShowHelp()
    {
        Console.WriteLine("Доступные команды:");
        Console.WriteLine("help - список команд");
        Console.WriteLine("profile - данные пользователя");
        Console.WriteLine("add \"текст задачи\" - добавить задачу");
        Console.WriteLine("view - показать задачи");
        Console.WriteLine("done <номер> - выполнить задачу");
        Console.WriteLine("delete <номер> - удалить задачу");
        Console.WriteLine("update <номер> \"новый текст\" - изменить задачу");
        Console.WriteLine("exit - выход");
    }

    static void ShowProfile(string firstName, string lastName, string birthYear)
    {
        Console.WriteLine($"{firstName} {lastName}, {birthYear}");
    }

    static void AddTodo(string[] parts)
    {
        if (parts.Length < 2)
        {
            Console.WriteLine("Введите текст задачи.");
            return;
        }

        string todo = parts[1].Trim().Trim('"');

        if (todo.Length == 0)
        {
            Console.WriteLine("Задача не может быть пустой.");
            return;
        }

        if (count == todos.Length)
            ExpandArrays();

        todos[count] = todo;
        statuses[count] = false;
        dates[count] = DateTime.Now;
        count++;

        Console.WriteLine("Задача добавлена.");
    }

    static void ViewTodos()
    {
        if (count == 0)
        {
            Console.WriteLine("Список пуст.");
            return;
        }

        Console.WriteLine("Список задач:");

        for (int i = 0; i < count; i++)
        {
            string status = statuses[i] ? "Сделано" : "Не сделано";
            Console.WriteLine($"{i + 1}. {todos[i]} | {status} | {dates[i]:dd.MM.yyyy HH:mm}");
        }
    }

    static void DoneTodo(string[] parts)
    {
        if (!TryGetIndex(parts, out int index))
            return;

        statuses[index] = true;
        dates[index] = DateTime.Now;

        Console.WriteLine("Задача выполнена.");
    }

    static void DeleteTodo(string[] parts)
    {
        if (!TryGetIndex(parts, out int index))
            return;

        for (int i = index; i < count - 1; i++)
        {
            todos[i] = todos[i + 1];
            statuses[i] = statuses[i + 1];
            dates[i] = dates[i + 1];
        }

        count--;

        todos[count] = "";
        statuses[count] = false;
        dates[count] = default;

        Console.WriteLine("Задача удалена.");
    }

    static void UpdateTodo(string command)
    {
        string[] parts = command.Split(' ', 3);

        if (parts.Length < 3 || !int.TryParse(parts[1], out int number))
        {
            Console.WriteLine("Использование: update <номер> \"новый текст\"");
            return;
        }

        int index = number - 1;
        string newText = parts[2].Trim().Trim('"');

        if (index < 0 || index >= count || newText.Length == 0)
        {
            Console.WriteLine("Неверный номер или пустой текст.");
            return;
        }

        todos[index] = newText;
        dates[index] = DateTime.Now;

        Console.WriteLine("Задача обновлена.");
    }

    static bool TryGetIndex(string[] parts, out int index)
    {
        index = -1;

        if (parts.Length < 2 || !int.TryParse(parts[1], out int number))
        {
            Console.WriteLine("Укажите номер задачи.");
            return false;
        }

        index = number - 1;

        if (index < 0 || index >= count)
        {
            Console.WriteLine("Задача с таким номером не найдена.");
            return false;
        }

        return true;
    }

    static void ExpandArrays()
    {
        int newSize = todos.Length * GrowthFactor;

        string[] newTodos = new string[newSize];
        bool[] newStatuses = new bool[newSize];
        DateTime[] newDates = new DateTime[newSize];

        for (int i = 0; i < count; i++)
        {
            newTodos[i] = todos[i];
            newStatuses[i] = statuses[i];
            newDates[i] = dates[i];
        }

        todos = newTodos;
        statuses = newStatuses;
        dates = newDates;
    }
}
