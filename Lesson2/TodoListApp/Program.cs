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
            string yearStr = Console.ReadLine();
            int birthYear = int.Parse(yearStr);

            int age = DateTime.Now.Year - birthYear;

            Console.WriteLine($"Добавлен пользователь {name} {surname}, возраст - {age}");
        }
    }
}
