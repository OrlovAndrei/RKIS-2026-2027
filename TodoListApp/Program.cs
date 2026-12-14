
using System;

Console.WriteLine("Работу выполнил Самсонов Саша.");

Console.Write("Введите имя: ");
string firstName = Console.ReadLine() ?? "";

Console.Write("Введите фамилию: ");
string lastName = Console.ReadLine() ?? "";

Console.Write("Введите год рождения: ");
int birthYear = int.Parse(Console.ReadLine() ?? "0");

string[] todos = new string[2];

while (true)
{
    Console.Write("\nВведите команду: ");
    string command = Console.ReadLine() ?? "";

    string[] parts = command.Split(' ', 2);
    string action = parts[0];

    switch (action)
    {
        case "help":
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("help - список команд");
            Console.WriteLine("profile - данные пользователя");
            Console.WriteLine("add \"текст задачи\" - добавить задачу");
            Console.WriteLine("view - показать задачи");
            Console.WriteLine("exit - выход");
            break;

        case "profile":
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
            break;

        case "add":
            if (parts.Length < 2)
            {
                Console.WriteLine("Введите текст задачи.");
                break;
            }

            string todo = parts[1].Trim().Trim('"');

            if (todo.Length == 0)
            {
                Console.WriteLine("Задача не может быть пустой.");
                break;
            }

            int emptyIndex = Array.FindIndex(todos, item => item == null);

            if (emptyIndex == -1)
            {
                string[] newTodos = new string[todos.Length * 2];

                for (int i = 0; i < todos.Length; i++)
                {
                    newTodos[i] = todos[i];
                }

                todos = newTodos;
                emptyIndex = Array.FindIndex(todos, item => item == null);
            }

            todos[emptyIndex] = todo;
            Console.WriteLine("Задача добавлена.");
            break;

        case "view":
            Console.WriteLine("Список задач:");

            bool hasTodos = false;

            for (int i = 0; i < todos.Length; i++)
            {
                if (!string.IsNullOrEmpty(todos[i]))
                {
                    Console.WriteLine($"{i + 1}. {todos[i]}");
                    hasTodos = true;
                }
            }

            if (!hasTodos)
            {
                Console.WriteLine("Список пуст.");
            }
            break;

        case "exit":
            Console.WriteLine("До свидания!");
            return;

        default:
            Console.WriteLine("Неизвестная команда. Введите help.");
            break;
    }
}
