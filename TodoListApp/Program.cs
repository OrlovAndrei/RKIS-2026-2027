
using System;

namespace TodoListApp
{
    class Program
    {
        const int InitialTodoCapacity = 2;
        const int ArrayGrowthFactor = 2;

        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили Иванов и Петров");

            Console.Write("Введите имя: ");
            string firstName = Console.ReadLine() ?? "";

            Console.Write("Введите фамилию: ");
            string lastName = Console.ReadLine() ?? "";

            Console.Write("Введите год рождения: ");
            int birthYear = Convert.ToInt32(Console.ReadLine());

            int age = DateTime.Now.Year - birthYear;

            Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");

            string[] todos = new string[InitialTodoCapacity];
            bool[] statuses = new bool[InitialTodoCapacity];
            DateTime[] dates = new DateTime[InitialTodoCapacity];

            int todoCount = 0;

            while (true)
            {
                Console.Write("Введите команду: ");
                string? command = Console.ReadLine();

                if (command == null)
                    break;

                if (command == "help")
                    ShowHelp();

                else if (command == "profile")
                    ShowProfile(firstName, lastName, birthYear);

                else if (command.StartsWith("add "))
                    AddTodo(command, ref todos, ref statuses, ref dates, ref todoCount);

                else if (command == "view")
                    ViewTodos(todos, statuses, dates, todoCount);

                else if (command.StartsWith("done "))
                    DoneTodo(command, statuses, dates, todoCount);

                else if (command.StartsWith("delete "))
                    DeleteTodo(command, todos, statuses, dates, ref todoCount);

                else if (command.StartsWith("update "))
                    UpdateTodo(command, todos, dates, todoCount);

                else if (command == "exit")
                {
                    Exit();
                    break;
                }
            }
        }

        static void ShowHelp()
        {
            Console.WriteLine("Список доступных команд:");
            Console.WriteLine("help - список команд");
            Console.WriteLine("profile - информация о пользователе");
            Console.WriteLine("add - добавить задачу");
            Console.WriteLine("view - показать все задачи");
            Console.WriteLine("done <idx> - отметить задачу выполненной");
            Console.WriteLine("delete <idx> - удалить задачу");
            Console.WriteLine("update <idx> \"new_text\" - изменить задачу");
            Console.WriteLine("exit - выйти из программы");
        }

        static void ShowProfile(string firstName, string lastName, int birthYear)
        {
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
        }

        static void AddTodo(string command, ref string[] todos,
            ref bool[] statuses, ref DateTime[] dates, ref int todoCount)
        {
            string[] parts = command.Split('"');

            if (parts.Length < 3)
            {
                Console.WriteLine("Введите текст задачи в кавычках");
                return;
            }

            if (todoCount == todos.Length)
            {
                IncreaseArray(ref todos, ref statuses, ref dates);
            }

            todos[todoCount] = parts[1];
            statuses[todoCount] = false;
            dates[todoCount] = DateTime.Now;

            todoCount++;

            Console.WriteLine("Задача добавлена");
        }

        static void IncreaseArray(ref string[] todos,
            ref bool[] statuses, ref DateTime[] dates)
        {
            int newLength = todos.Length * ArrayGrowthFactor;

            string[] newTodos = new string[newLength];
            bool[] newStatuses = new bool[newLength];
            DateTime[] newDates = new DateTime[newLength];

            for (int i = 0; i < todos.Length; i++)
            {
                newTodos[i] = todos[i];
                newStatuses[i] = statuses[i];
                newDates[i] = dates[i];
            }

            todos = newTodos;
            statuses = newStatuses;
            dates = newDates;
        }

        static void ViewTodos(string[] todos, bool[] statuses,
            DateTime[] dates, int todoCount)
        {
            Console.WriteLine("Список задач:");

            for (int i = 0; i < todoCount; i++)
            {
                string status = statuses[i] ? "Сделано" : "Не сделано";

                Console.WriteLine($"{i + 1}. {todos[i]} | {status} | {dates[i]:dd.MM.yyyy HH:mm}");
            }
        }

        static void DoneTodo(string command, bool[] statuses,
            DateTime[] dates, int todoCount)
        {
            string[] parts = command.Split(' ');

            if (parts.Length != 2 ||
                !int.TryParse(parts[1], out int index))
            {
                Console.WriteLine("Введите номер задачи");
                return;
            }

            if (index < 1 || index > todoCount)
            {
                Console.WriteLine("Задача не найдена");
                return;
            }

            index--;

            statuses[index] = true;
            dates[index] = DateTime.Now;

            Console.WriteLine("Задача выполнена");
        }

        static void DeleteTodo(string command, string[] todos,
            bool[] statuses, DateTime[] dates, ref int todoCount)
        {
            string[] parts = command.Split(' ');

            if (parts.Length != 2 ||
                !int.TryParse(parts[1], out int index))
            {
                Console.WriteLine("Введите номер задачи");
                return;
            }

            if (index < 1 || index > todoCount)
            {
                Console.WriteLine("Задача не найдена");
                return;
            }

            index--;

            for (int i = index; i < todoCount - 1; i++)
            {
                todos[i] = todos[i + 1];
                statuses[i] = statuses[i + 1];
                dates[i] = dates[i + 1];
            }

            todoCount--;

            todos[todoCount] = "";
            statuses[todoCount] = false;
            dates[todoCount] = default;

            Console.WriteLine("Задача удалена");
        }

        static void UpdateTodo(string command, string[] todos,
            DateTime[] dates, int todoCount)
        {
            string[] parts = command.Split('"');

            if (parts.Length < 3)
            {
                Console.WriteLine("Введите новый текст задачи в кавычках");
                return;
            }

            string[] commandParts = parts[0].Trim().Split(' ');

            if (commandParts.Length != 2 ||
                !int.TryParse(commandParts[1], out int index))
            {
                Console.WriteLine("Введите номер задачи");
                return;
            }

            if (index < 1 || index > todoCount)
            {
                Console.WriteLine("Задача не найдена");
                return;
            }

            index--;

            todos[index] = parts[1];
            dates[index] = DateTime.Now;

            Console.WriteLine("Задача обновлена");
        }

        static void Exit()
        {
            Console.WriteLine("До свидания!");
        }
    }
}
