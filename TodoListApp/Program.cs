using System;
using System.Text;
using TodoListApp;
using System.IO;

namespace TodoListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили Сипач и Пасалиди");

            FileManager.EnsureDataDirectory(FileManager.DataDirectory);
            Profile user = null;
            if (File.Exists(FileManager.ProfilePath))
            {
                user = FileManager.LoadProfile(FileManager.ProfilePath);
            }

            if (user == null)
            {
                user = AskForProfile();
                FileManager.SaveProfile(user, FileManager.ProfilePath);
            }
            else
            {
                Console.WriteLine("Загружен пользователь: " + user.GetInfo());
                Console.WriteLine();
            }

            Profile user = new Profile(name1, name2, year);
            Console.WriteLine("Добавлен пользователь " + user.GetInfo());
            Console.WriteLine();

                        
            TodoList myList;
            if (File.Exists(FileManager.TodosPath))
            {
                myList = FileManager.LoadTodos(FileManager.TodosPath);
            }
            else
            {
                myList = new TodoList();
                FileManager.SaveTodos(myList, FileManager.TodosPath);
            }

            while (true)
            {
                Console.Write("> ");
                string inputLine = Console.ReadLine();

                if (string.IsNullOrEmpty(inputLine)) continue;

                ICommand command = CommandParser.Parse(inputLine, myList, user);
                if (command != null)
                {
                    command.Execute();
                }
            }
        }
        
        static Profile AskForProfile()
        {
            Console.Write("Введите имя: ");
            string name1 = Console.ReadLine() ?? "";

            Console.Write("Введите фамилию: ");
            string name2 = Console.ReadLine() ?? "";

            Console.Write("Введите год рождения: ");
            string yearInput = Console.ReadLine() ?? "";

            int year;
            if (!int.TryParse(yearInput, out year))
            {
                Console.WriteLine("Некорректный год. Использован 2000.");
                year = 2000;
            }

            Profile user = new Profile(name1, name2, year);
            Console.WriteLine("Добавлен пользователь " + user.GetInfo());
            Console.WriteLine();
            return user;
        }
    }
}
