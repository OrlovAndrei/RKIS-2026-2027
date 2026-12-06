using System;

namespace TodoListApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили: Кудрявцев и Гапченко");

            Console.Write("Введите имя: ");
            string firstName = Console.ReadLine();

            Console.Write("Введите фамилию: ");
            string lastName = Console.ReadLine();

            Console.Write("Введите год рождения: ");
            string birthYearText = Console.ReadLine();

            int birthYear = int.Parse(birthYearText);
            int age = DateTime.Now.Year - birthYear;

            Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");

            // массив задач с небольшой начальной длиной
            string[] todos = new string[2];
            int todosCount = 0;

            Console.WriteLine("Введите команду (help — список команд):");

            while (true)
            {
                Console.Write("> ");
                string input = Console.ReadLine();

                if (input == null)
                    break;

                input = input.Trim();
                if (input == "")
                    continue;

                string command = input.Split(' ')[0];

                if (command == "help")
                {
                    Console.WriteLine("Доступные команды:");
                    Console.WriteLine("help — вывести список команд");
                    Console.WriteLine("profile — вывести данные пользователя");
                    Console.WriteLine("add \"текст задачи\" — добавить задачу");
                    Console.WriteLine("view — вывести все задачи");
                    Console.WriteLine("exit — завершить программу");
                }
                else if (command == "profile")
                {
                    Console.WriteLine($"{firstName} {lastName}, {birthYear}");
                }
                else if (command == "add")
                {
                    // из add "текст" извлекаем текст между кавычками
                    string[] parts = input.Split('"');
                    if (parts.Length < 2 || parts[1] == "")
                    {
                        Console.WriteLine("Ошибка. Формат: add \"текст задачи\"");
                        continue;
                    }

                    string taskText = parts[1];

                    // если места не хватает — создаём массив в 2 раза длиннее
                    if (todosCount == todos.Length)
                    {
                        string[] newTodos = new string[todos.Length * 2];
                        for (int i = 0; i < todos.Length; i++)
                        {
                            newTodos[i] = todos[i];
                        }
                        todos = newTodos;
                    }

                    todos[todosCount] = taskText;
                    todosCount++;
                    Console.WriteLine("Задача добавлена.");
                }
                else if (command == "view")
                {
                    for (int i = 0; i < todos.Length; i++)
                    {
                        if (todos[i] != null && todos[i] != "")
                        {
                            Console.WriteLine($"{i} {todos[i]}");
                        }
                    }
                }
                else if (command == "exit")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Неизвестная команда. Введите help.");
                }
            }
        }
    }
}