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
                Console.WriteLine("Команды: add, view, help, exit");
                string command = Console.ReadLine();

                if (command == "help")
                {
                    Console.WriteLine("profile - выводит данные пользователя");
                    Console.WriteLine("add - добавляет новую задачу");
                    Console.WriteLine("view - выводит все задачи из массива");
                    Console.WriteLine("exit - завершает цикл и останавливает выполнение программы");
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
                        Console.WriteLine(todos[i]);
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