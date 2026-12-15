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
                Console.WriteLine("Команды: profile, add, done, delete, update, view, help, exit");
                string command = Console.ReadLine();

                if (command == "help")
                {
                    Console.WriteLine("profile - выводит данные пользователя");
                    Console.WriteLine("add - добавляет новую задачу");
                    Console.WriteLine("view - выводит все задачи из массива");
                    Console.WriteLine("done <номер> - отмечает задачу выполненной");
                    Console.WriteLine("delete <номер> - удаляет задачу");
                    Console.WriteLine("update <номер> \"новый текст\" - изменяет задачу");
                    Console.WriteLine("exit - завершает программу");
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
                else if (command.StartsWith("delete "))
                {
                    if (int.TryParse(command.Substring("delete ".Length), out int index)
                        && index >= 0 && index < count)
                    {
                        for (int i = index; i < count - 1; i++)
                        {
                            todos[i] = todos[i + 1];
                            statuses[i] = statuses[i + 1];
                            dates[i] = dates[i + 1];
                        }

                        count--;
                        Console.WriteLine("Задача удалена");
                    }
                    else
                    {
                        Console.WriteLine("Нет задачи с таким номером");
                    }
                }
                else if (command.StartsWith("update "))
                {
                    string[] parts = command.Split('"');

                    if (parts.Length == 3
                        && parts[2].Trim() == ""
                        && int.TryParse(parts[0].Substring("update ".Length).Trim(), out int index)
                        && index >= 0 && index < count
                        && !string.IsNullOrWhiteSpace(parts[1]))
                    {
                        todos[index] = parts[1];
                        dates[index] = DateTime.Now;
                        Console.WriteLine("Задача обновлена");
                    }
                    else
                    {
                        Console.WriteLine("Используй: update <номер> \"новый текст\"");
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