using System;

namespace TodoListApp
{
    class Program
    {
        const int CurrentYear = 2026;
        const int InitialCapacity = 2;
        const int GrowthFactor = 2;
        const string AddPrefix = "add ";

        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили Сотник и Шпак");
            Console.WriteLine("Введите своё имя пожалуйста: ");
            string name = Console.ReadLine();
            Console.WriteLine("Введите свою фамилию пожалуйста: ");
            string surname = Console.ReadLine();
            Console.WriteLine("Введите свой год рождения пожалуйста: ");
            int birthYear = int.Parse(Console.ReadLine());
            Console.WriteLine($"Добавлен пользователь: {name} {surname} возраст: {CurrentYear - birthYear}");

            string[] todos = new string[InitialCapacity];
            bool[] statuses = new bool[InitialCapacity];
            DateTime[] dates = new DateTime[InitialCapacity];

            int count = 0;
            while (true)
            {
                Console.WriteLine("Команды: add, done, view, help, exit");
                string command = Console.ReadLine();

                if (command == "help")
                {
                    Console.WriteLine("profile - выводит данные пользователя");
                    Console.WriteLine("add - добавляет новую задачу");
                    Console.WriteLine("view - выводит все задачи из массива");
                    Console.WriteLine("exit - завершает цикл и останавливает выполнение программы");
                    Console.WriteLine("done <номер> - отмечает задачу выполненной");
                }
                else if (command.StartsWith(AddPrefix))
                {
                    string[] parts = command.Split('"');
                    string task = parts[1];

                    if (count == todos.Length)
                    {
                        ExpandArrays(ref todos, ref statuses, ref dates);
                    }

                    todos[count] = task;
                    statuses[count] = false;
                    dates[count] = DateTime.Now;
                    count++;
                    Console.WriteLine("Задача добавлена");
                }
                else if (command == "profile")
                {
                    Console.WriteLine($"Имя: {name}");
                    Console.WriteLine($"Фамилия: {surname}");
                    Console.WriteLine($"Год: {birthYear}");
                }
                else if (command == "view")
                {
                    for (int i = 0; i < count; i++)
                    {
                        string status = statuses[i] ? "Выполнена" : "Не выполнена";
                        Console.WriteLine($"{i}. {todos[i]} | {status} | {dates[i]:dd.MM.yyyy HH:mm}");
                    }
                }
                else if (command.StartsWith("done "))
                {
                    if (int.TryParse(command.Substring("done ".Length), out int index)
                        && index >= 0 && index < count)
                    {
                        statuses[index] = true;
                        dates[index] = DateTime.Now;
                        Console.WriteLine("Задача выполнена");
                    }
                    else
                    {
                        Console.WriteLine("Нет задачи с таким номером");
                    }
                }
                else if (command == "exit")
                {
                    break;
                }
            }
        }

        static void ExpandArrays(ref string[] todos, ref bool[] statuses, ref DateTime[] dates)
        {
            int newCapacity = todos.Length * GrowthFactor;

            Array.Resize(ref todos, newCapacity);
            Array.Resize(ref statuses, newCapacity);
            Array.Resize(ref dates, newCapacity);
        }
    }
}