using System;

namespace TodoListApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите имя: ");
            string firstName = Console.ReadLine() ?? "";

            Console.Write("Введите фамилию: ");
            string lastName = Console.ReadLine() ?? "";

            Console.Write("Введите год рождения: ");
            int birthYear = int.TryParse(Console.ReadLine(), out int year) ? year : 2000;

            Profile profile = new Profile(firstName, lastName, birthYear);
            Console.WriteLine("\nПрофиль: " + profile.GetInfo());

            TodoList todoList = new TodoList();

            while (true)
            {
                Console.WriteLine("\nВыберите действие:");
                Console.WriteLine("1 - Добавить задачу");
                Console.WriteLine("2 - Показать список (простой)");
                Console.WriteLine("3 - Показать список (таблица)");
                Console.WriteLine("4 - Отметить задачу выполненной");
                Console.WriteLine("5 - Удалить задачу");
                Console.WriteLine("0 - Выход");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine() ?? "";

                if (choice == "0")
                {
                    break;
                }
                else if (choice == "1")
                {
                    Console.Write("Введите текст задачи: ");
                    string text = Console.ReadLine() ?? "";
                    todoList.Add(new TodoItem(text));
                    Console.WriteLine("Задача добавлена.");
                }
                else if (choice == "2")
                {
                    todoList.View(false, false, false);
                }
                else if (choice == "3")
                {
                    todoList.View(true, true, true);
                }
                else if (choice == "4")
                {
                    Console.Write("Введите номер задачи (ID): ");
                    if (int.TryParse(Console.ReadLine(), out int id))
                    {
                        TodoItem? item = todoList.GetItem(id - 1);
                        if (item != null)
                        {
                            item.MarkDone();
                            Console.WriteLine("Задача отмечена как выполненная.");
                        }
                        else
                        {
                            Console.WriteLine("Задача с таким номером не найдена.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Некорректный номер.");
                    }
                }
                else if (choice == "5")
                {
                    Console.Write("Введите номер задачи (ID) для удаления: ");
                    if (int.TryParse(Console.ReadLine(), out int id))
                    {
                        if (todoList.Delete(id - 1))
                        {
                            Console.WriteLine("Задача удалена.");
                        }
                        else
                        {
                            Console.WriteLine("Задача с таким номером не найдена.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Некорректный номер.");
                    }
                }
                else
                {
                    Console.WriteLine("Неизвестная команда.");
                }
            }
        }
    }
}

