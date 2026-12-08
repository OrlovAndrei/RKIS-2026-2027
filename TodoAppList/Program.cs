using System;
using System.Data;
using System.Text;
using TodoAppList.commands;

namespace TodoAppList
{
    class Program
    {
        static short MAX_FLAGS = 10;
        
        
        static void Main(string[] args)
        
        {
            Console.WriteLine("Работу выполнили Шевченко и Заиченко");
            
            
            string data_dir = Path.Combine(Directory.GetCurrentDirectory(),"data");
            FileManager.EnsureDataDirectory(data_dir);
            string todos_file_path = Path.Combine(data_dir,FileManager.todos_file_name);
            string profile_file_path = Path.Combine(data_dir,FileManager.profile_file_name);

            TodoList taskList;
            if (!File.Exists(todos_file_path))
            {
                File.WriteAllText(todos_file_path,"");
                taskList = new TodoList();
            }
            else
            {
                taskList = FileManager.LoadTodos(todos_file_path);
            }
            Profile profile;
            if (!File.Exists(profile_file_path)) 
            {
                
                Console.Write("Введите имя: ");
                string firstName = Console.ReadLine();
                Console.Write("Введите фамилию: ");
                string lastName = Console.ReadLine();
                Console.Write("Введите год рождения: ");
                int birthYear = Convert.ToInt32(Console.ReadLine());

                int currentYear = DateTime.Now.Year;
                int age = currentYear - birthYear;

                Console.WriteLine($"Новый пользователь {firstName} {lastName}, его возраст {age} лет.");
                profile = new Profile(firstName,lastName,birthYear);
                FileManager.SaveProfile(profile,profile_file_path);
            }
            else
            {
                profile = FileManager.LoadProfile(profile_file_path);
            }

    
            while (true)
            {
                Console.Write("Введите команду: ");
                string input_string = Console.ReadLine();
                ICommand command = CommandParser.Parse(input_string,taskList,profile);
                if (command != null)
                {
                    command.Execute();
                    if (command.GetType() == typeof(ExitCommand))
                    {
                        break;
                    }
                }
                
            }
        }
    }
}


