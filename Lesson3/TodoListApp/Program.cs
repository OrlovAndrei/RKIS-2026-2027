using System;

namespace TodoListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнил Матущенко Илья Станиславович, группа 3831.9");

            Console.Write("Введите имя: ");
            string name = Console.ReadLine();

            Console.Write("Введите фамилию: ");
            string surname = Console.ReadLine();

            Console.Write("Введите год рождения: ");
            int birthYear = int.Parse(Console.ReadLine());

            int age = DateTime.Now.Year - birthYear;

            Console.WriteLine($"Добавлен пользователь {name} {surname}, возраст - {age}");

            string[] todos = new string[2];
            int count = 0;

            while (true)
            {
                Console.Write("\nВведите команду: ");
                string input = Console.ReadLine();
                if (input == null) break;

                if (input == "help")
                {
                    Console.WriteLine("help - список команд");
                    Console.WriteLine("profile - данные пользователя");
                    Console.WriteLine("add \"текст задачи\" - добавить задачу");
                    Console.WriteLine("view - показать все задачи");
                    Console.WriteLine("exit - выход");
                }
                else if (input == "profile")
                {
                    Console.WriteLine($"{name} {surname}, {birthYear}");
                }
                else if (input.StartsWith("add "))
                {
                    string[] parts = input.Split('"');
                    string task = "";
                    if (parts.Length >= 2)
                    {
                        task = parts[1];
                    }
                    else
                    {
                        string[] sp = input.Split(' ', 2);
                        if (sp.Length > 1) task = sp[1];
                    }

                    if (count >= todos.Length)
                    {
                        string[] newTodos = new string[todos.Length * 2];
                        for (int i = 0; i < todos.Length; i++)
                        {
                            newTodos[i] = todos[i];
                        }
                        todos = newTodos;
                    }

                    todos[count] = task;
                    count++;
                    Console.WriteLine("Задача добавлена");
                }
                else if (input == "view")
                {
                    for (int i = 0; i < todos.Length; i++)
                    {
                        if (!string.IsNullOrEmpty(todos[i]))
                        {
                            Console.WriteLine(todos[i]);
                        }
                    }
                }
                else if (input == "exit")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Неизвестная команда");
                }
            }
        }
    }
}
