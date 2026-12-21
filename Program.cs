using System;

namespace TodoListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] todos = new string[2];

            Console.WriteLine("Практическую работу выполнили: Нефедьев и Калиновский");
Console.WriteLine();

Console.Write("Введите имя: ");
string firstName = Console.ReadLine();

Console.Write("Введите фамилию: ");
string lastName = Console.ReadLine();

Console.Write("Введите год рождения: ");
string birthYearInput = Console.ReadLine();

int birthYear = int.Parse(birthYearInput ?? "0");
int currentYear = DateTime.Now.Year;
int age = currentYear - birthYear;

Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст {age}");

while (true)
{
    Console.Write("Введите команду (exit для выхода): ");
    string command = Console.ReadLine();

    if (command == null)
    {
        break;
    }

    string[] commandParts = command.Trim().Split(new[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
    if (commandParts.Length == 0)
    {
        continue;
    }

    switch (commandParts[0].ToLowerInvariant())
    {
        case "help":
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("help — показать список команд");
            Console.WriteLine("profile — показать данные пользователя");
            Console.WriteLine("add \"текст задачи\" — добавить задачу");
            Console.WriteLine("view — показать все задачи");
            Console.WriteLine("exit — завершить программу");
            break;
        case "profile":
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
            break;
        case "add":
            if (commandParts.Length < 2)
            {
                Console.WriteLine("Формат команды: add \"текст задачи\"");
                break;
            }

            string taskArgument = commandParts[1].Trim();
            if (taskArgument.Length < 2 || taskArgument[0] != '"' || taskArgument[taskArgument.Length - 1] != '"')
            {
                Console.WriteLine("Формат команды: add \"текст задачи\"");
                break;
            }

            string task = taskArgument.Substring(1, taskArgument.Length - 2);
            if (string.IsNullOrWhiteSpace(task))
            {
                Console.WriteLine("Текст задачи не должен быть пустым.");
                break;
            }

            int emptyIndex = -1;
            for (int i = 0; i < todos.Length; i++)
            {
                if (string.IsNullOrEmpty(todos[i]))
                {
                    emptyIndex = i;
                    break;
                }
            }

            if (emptyIndex == -1)
            {
                string[] expandedTodos = new string[todos.Length * 2];
                for (int i = 0; i < todos.Length; i++)
                {
                    expandedTodos[i] = todos[i];
                }

                todos = expandedTodos;
                emptyIndex = todos.Length / 2;
            }

            todos[emptyIndex] = task;
            Console.WriteLine("Задача добавлена.");
            break;
        case "view":
            int taskNumber = 1;
            foreach (string todo in todos)
            {
                if (!string.IsNullOrEmpty(todo))
                {
                    Console.WriteLine($"{taskNumber++}. {todo}");
                }
            }

            if (taskNumber == 1)
            {
                Console.WriteLine("Задач пока нет.");
            }
            break;
        case "exit":
            return;
        default:
            Console.WriteLine("Неизвестная команда. Введите help для списка команд.");
            break;
    }
}
        }
    }
}
