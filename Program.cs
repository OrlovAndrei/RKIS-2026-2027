using System;

namespace TodoListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] todos = new string[10];

            Console.WriteLine("Практическую работу выполнили: Нефедьев и Калиновский");
Console.WriteLine();

Console.Write("Введите имя: ");
string firstName = Console.ReadLine();

Console.Write("Введите фамилию: ");
string lastName = Console.ReadLine();

Console.Write("Введите год рождения: ");
string birthYearInput = Console.ReadLine();

int birthYear = int.Parse(birthYearInput ?? "0");
int currentYear = DateTime.Now.Year;
int age = currentYear - birthYear;

Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст {age}");

while (true)
{
    Console.Write("Введите команду (exit для выхода): ");
    string command = Console.ReadLine();

    if (command == null || string.Equals(command.Trim(), "exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    Console.WriteLine("Неизвестная команда.");
}
        }
    }
}
