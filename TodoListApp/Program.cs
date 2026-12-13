using System;

namespace TodoListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили Иванов и Хаконов");

            Console.Write("Введите имя: ");
            string firstName = Console.ReadLine();

            Console.Write("Введите фамилию: ");
            string lastName = Console.ReadLine();

            Console.Write("Введите год рождения: ");
            int birthYear = Convert.ToInt32(Console.ReadLine());

            int age = DateTime.Now.Year - birthYear;

            Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");
            string[] todos = new string[2];
            int todoCount = 0;
            while (true)
            {
                Console.Write("Введите команду: ");
                string? command = Console.ReadLine();

                if (command == null)
                {
                    break;
                }

                if (command == "help")
                {
                    Console.WriteLine("Список доступных команд:");
                    Console.WriteLine("help - список команд");
                    Console.WriteLine("profile - информация о пользователе");
                    Console.WriteLine("add - добавить задачу");
                    Console.WriteLine("view - показать все задачи");
                    Console.WriteLine("exit - выйти из программы");
                }
                else if (command == "profile")
                {
                    Console.WriteLine($"{firstName} {lastName}, {birthYear}");
                }
                else if (command.StartsWith("add "))
                {
                    string[] parts = command.Split('"');

                    if (parts.Length >= 3)
                    {
                        if (todoCount == todos.Length)
                        {
                            string[] newTodos = new string[todos.Length * 2];

                            for (int i = 0; i < todos.Length; i++)
                            {
                                newTodos[i] = todos[i];
                            }

                            todos = newTodos;
                        }

                        todos[todoCount] = parts[1];
                        todoCount++;

                        Console.WriteLine("Задача добавлена");
                    }
                    else
                    {
                        Console.WriteLine("Введите текст задачи в кавычках");
                    }
                }
                if (parts.Length >= 3)
                {
                    if (todoCount < todos.Length)
                    {
                        todos[todoCount] = parts[1];
                        todoCount++;

                        Console.WriteLine("Задача добавлена");
                    }
                    else
                    {
                        Console.WriteLine("Массив заполнен");
                    }
                }
                else
                {
                    Console.WriteLine("Введите текст задачи в кавычках");
                }
                else if (command == "view")
                {
                    Console.WriteLine("Список задач:");

                    foreach (string todo in todos)
                    {
                        if (!string.IsNullOrEmpty(todo))
                        {
                            Console.WriteLine(todo);
                        }
                    }
                    else if (command == "exit")
                    {
                        Console.WriteLine("До свидания!");
                        break;
                    }
                }
            }
        }
    }
}

