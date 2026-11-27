using System;

namespace TodoListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("TodoListApp");
            Console.WriteLine("Работу выполнили Левицкий и Лагай");
            Console.WriteLine();

            Console.Write("Введите имя: ");
            string firstName = Console.ReadLine() ?? string.Empty;

            Console.Write("Введите фамилию: ");
            string lastName = Console.ReadLine() ?? string.Empty;

            Console.Write("Введите год рождения: ");
            string birthYearInput = Console.ReadLine() ?? string.Empty;

            int birthYear;
            while (!int.TryParse(birthYearInput, out birthYear))
            {
                Console.Write("Некорректный год рождения. Повторите ввод: ");
                birthYearInput = Console.ReadLine() ?? string.Empty;
            }

            int age = DateTime.Now.Year - birthYear;

            Console.WriteLine();
            Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");
        }
    }
}
