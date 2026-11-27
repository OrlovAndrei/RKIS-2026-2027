using System;

namespace TodoListApp
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("работу выполнили Иванов и Петров");

            Console.Write("Введите имя: ");
            string a = Console.ReadLine();

            Console.Write("Введите фамилию: ");
            string b = Console.ReadLine();

            Console.Write("Введите год рождения: ");
            string c = Console.ReadLine();
            
            int birthYear = int.Parse(c);
            int currentYear = DateTime.Now.Year;
            int d = currentYear - birthYear;

            Console.WriteLine($"Добавлен новый пользователь: {b} {a}, возраст - {d}");
            
            Console.ReadLine(); 
      
      
        }


    }




}
