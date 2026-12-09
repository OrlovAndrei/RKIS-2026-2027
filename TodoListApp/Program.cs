using System;

namespace TodoListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задание выполнили Дегтерев Пелехов 3832");

            Console.WriteLine("Введите имя:");
            string firstName = Console.ReadLine();

            Console.WriteLine("Введите фамилию:");
            string secondName = Console.ReadLine();
            
            Console.WriteLine("Введите год рождения");
            int birthYear = Convert.ToInt32(Console.ReadLine());
            int currentYear = DateTime.Now.Year;
            int age = currentYear - birthYear;

            Console.WriteLine($"Добавлен новый пользователь {firstName} {secondName}, возраст - {age}");

            string[] todos = new string[2];

            // Бесконечный цикл
            while (true)
            {
                Console.WriteLine("Введите команду:");
                string command = Console.ReadLine();

                if (command == "exit")
                {
                    Console.WriteLine("Программа завершена.");
                    break;
                }
                else if (command == "help")
                {
                    Console.WriteLine("Доступные команды:");
                    Console.WriteLine("help - список команд");
                    Console.WriteLine("profile - данные пользователя");
                    Console.WriteLine("add \"текст задачи\" - добавить задачу");
                    Console.WriteLine("view - посмотреть задачи");
                    Console.WriteLine("exit - выйти из программы");
                }
                else if (command == "profile")
                {
                    Console.WriteLine($"{firstName} {secondName}, {birthYear}");
                }
                else if (command.StartsWith("add "))
                {
                    string[] parts = command.Split(' ', 2);

                    string task = parts[1].Trim().Trim('"');

                    if (string.IsNullOrWhiteSpace(task))
                    {
                        Console.WriteLine("Задача не может быть пустой.");
                        continue;
                    }

                    int emptyIndex = -1;

                    // Ищем свободное место в массиве
                    for (int i = 0; i < todos.Length; i++)
                    {
                        if (string.IsNullOrEmpty(todos[i]))
                        {
                            emptyIndex = i;
                            break;
                        }
                    }

                    // Если свободного места нет, увеличиваем массив
                    if (emptyIndex == -1)
                    {
                        string[] newTodos = new string[todos.Length * 2];

                        for (int i = 0; i < todos.Length; i++)
                        {
                            newTodos[i] = todos[i];
                        }

                        todos = newTodos;

                        emptyIndex = todos.Length / 2;
                    }

                    todos[emptyIndex] = task;

                    Console.WriteLine("Задача добавлена.");
                }
                else if (command == "view")
                {
                    Console.WriteLine("Список задач:");

                    bool hasTasks = false;

                    for (int i = 0; i < todos.Length; i++)
                    {
                        if (!string.IsNullOrEmpty(todos[i]))
                        {
                            Console.WriteLine($"{i + 1}. {todos[i]}");
                            hasTasks = true;
                        }
                    }

                    if (!hasTasks)
                    {
                        Console.WriteLine("Список задач пуст.");
                    }
                }
                else
                {
                    Console.WriteLine("Неизвестная команда. Введите help.");
                }
            }
        }
    }
}