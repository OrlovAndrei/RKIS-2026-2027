using System;

namespace TodoListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнила Бархян Розалина");
            Console.WriteLine("введите ваше имя");
            string name = Console.ReadLine();
            Console.WriteLine("введите вашу фамилию");
            string lastname = Console.ReadLine();
            Console.WriteLine("введите вашу год рождения");
            int yearOfBirth= int.Parse(Console.ReadLine());
            int age = 2026-yearOfBirth; 
            Console.WriteLine($"добавлен пользователь {name} {lastname}, возраст - {age}");
        }
    }
}
