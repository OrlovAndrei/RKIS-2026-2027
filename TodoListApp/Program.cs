using System;
using System.Globalization;

namespace TodoListApp;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Работу выполнили Серюбин и Виноградов");
        Console.WriteLine();

        string firstName = ReadRequired("Введите ваше имя: ");
        string lastName = ReadRequired("Введите вашу фамилию: ");
        int birthYear = ReadBirthYear();

        int age = DateTime.Today.Year - birthYear;
        Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст — {age}");
    }

    private static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine()?.Trim();

            if (!string.IsNullOrWhiteSpace(value))
                return value;

            Console.WriteLine("Поле не должно быть пустым. Повторите ввод.");
        }
    }

    private static int ReadBirthYear()
    {
        int currentYear = DateTime.Today.Year;

        while (true)
        {
            Console.Write("Введите год рождения: ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int year)
                && year >= 1900 && year <= currentYear)
                return year;

            Console.WriteLine($"Введите корректный год от 1900 до {currentYear}.");
        }
    }
}
