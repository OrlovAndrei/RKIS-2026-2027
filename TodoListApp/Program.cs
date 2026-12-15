using System;
using System.IO;

namespace TodoListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("работу выполнил Горячев Владимир");

            // Пути к файлам
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            string profileFile = Path.Combine(dataDir, "profile.txt");
            string todoFile = Path.Combine(dataDir, "todo.csv");

            
            FileManager.EnsureDataDirectory(dataDir);

            
            Profile profile = FileManager.LoadProfile(profileFile);
            if (profile == null)
            {
                profile = new Profile("Иван", "Иванов", 2004);
                FileManager.SaveProfile(profile, profileFile);
            }

            
            TodoList todoList = FileManager.LoadTodos(todoFile);

            var help = new HelpCommand();
            help.Execute();

            while (true)
            {
                Console.Write("\nВведите команду: ");
                string? input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) continue;
                if (input.Trim().ToLower() == "exit") break;

                ICommand? command = CommandParser.Parse(input, todoList, profile);
                
                if (command != null)
                {
                    command.Execute();

                    
                    if (command is AddCommand || command is DoneCommand || command is DeleteCommand || command is UpdateCommand)
                    {
                        FileManager.SaveTodos(todoList, todoFile);
                    }
                    if (command is ProfileCommand)
                    {
                        FileManager.SaveProfile(profile, profileFile);
                    }
                }



            }



        }


    }


}