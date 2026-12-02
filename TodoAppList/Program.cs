using System;
using System.Data;
using System.Text;

namespace TodoAppList
{
    class Program
    {
        static short MAX_FLAGS = 10;
        
        static void CmdHelp()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("add \"Текст задачи\" - добавить новую задачу (-m,--multiline) -- многострочный ввод");
            Console.WriteLine("delete Номер задачи - удалить задачу");
            Console.WriteLine("done Номер задачи - пометить задачу как выполненную");
            Console.WriteLine("update Номер задачи \"Новый текст\" - обновить текст задачи");
            Console.WriteLine("read Номер задачи - получить полный текст задачи");
            Console.WriteLine("view - посмотреть текущие задачи (-i,--index)--выводить номера задач,(-s,--status)--выводить статус задач");
            Console.WriteLine("(-u,--update-date)--выводить дату посл. изменения,(-a,--all)--выводить всю доп. информацию");
            Console.WriteLine("profile - получить данные пользователя");
            Console.WriteLine("help - помощь");
            Console.WriteLine("exit - выход");
        }
        
        static void Main(string[] args)
        
        {
            Console.WriteLine("Работу выполнили Шевченко и Заиченко");
            Console.Write("Введите имя: ");
            string firstName = Console.ReadLine();
            Console.Write("Введите фамилию: ");
            string lastName = Console.ReadLine();
            Console.Write("Введите год рождения: ");
            int birthYear = Convert.ToInt32(Console.ReadLine());

            int currentYear = DateTime.Now.Year;
            int age = currentYear - birthYear;

            Console.WriteLine($"Новый пользователь {firstName} {lastName}, его возраст {age} лет.");

            Profile profile = new Profile(firstName,lastName,birthYear);

            while (true)
            {
                Console.Write("Введите команду: ");
                string command = Console.ReadLine();
                if (command == "")
                {
                    Console.WriteLine("Выберите команду. Введите help для просмотра доступных команд");
                    continue;
                } 
                string[] parsed_command = command.Split();

                //Обработка флагов
                string[] flags = new string[MAX_FLAGS];
                short flags_amount = 0;
                foreach(string command_part in parsed_command)
                {
                    if(command_part.StartsWith("--"))
                    {
                        
                        string flag = command_part.Trim('-').ToLower();
                        if (flag != "" && flags_amount < MAX_FLAGS - 1){
                            switch (flag)
                            {
                                case "multiline":
                                    if (!flags.Contains("m")) flags[flags_amount] = "m";
                                    break;
                                case "index":
                                    if (!flags.Contains("i")) flags[flags_amount] = "i";
                                    break;
                                case "status":
                                    if (!flags.Contains("s")) flags[flags_amount] = "s";
                                    break;
                                case "update-date":
                                    if (!flags.Contains("u")) flags[flags_amount] = "u";
                                    break;
                                case "all":
                                    if (!flags.Contains("a")) flags[flags_amount] = "a";
                                    break;
                            }

                            flags_amount++;
                        }
                    }
                    else if (command_part.StartsWith("-"))
                    {
                        string flag = command_part.Trim('-').ToLower();
                        if (flag != "" && flags_amount < MAX_FLAGS - 1){
                            foreach(char short_flag in flag)
                            {
                                switch (short_flag)
                                {
                                    case 'm':
                                        if (!flags.Contains("m")) flags[flags_amount] = "m";
                                        break;
                                    case 'i':
                                        if (!flags.Contains("i")) flags[flags_amount] = "i";
                                        break;
                                    case 's':
                                        if (!flags.Contains("s")) flags[flags_amount] = "s";
                                        break;
                                    case 'u':
                                        if (!flags.Contains("u")) flags[flags_amount] = "u";
                                        break;
                                    case 'a':
                                        if (!flags.Contains("a")) flags[flags_amount] = "a";
                                        break;
                                }
                            }

                            flags_amount++;
                        }
                    }
                }

                int task_number = 0;
                switch (parsed_command[0].ToLower())
                {
                    case "help":
                        CmdHelp();
                        break;
                    case "view":
                        bool showIndex = flags.Contains("i") || flags.Contains("a");
                        bool showDone = flags.Contains("s") || flags.Contains("a");
                        bool showDate = flags.Contains("u") || flags.Contains("a");
                        TodoList.View(showIndex,showDone,showDate);
                        break;
                    case "profile":
                        Console.WriteLine(profile.GetInfo());
                        break;

                    case "add":
                        if (flags.Contains("m"))
                        {
                            Console.WriteLine("Вводите строки задачи, чтобы завершить введите !end");
                            string text_line;
                            var sb = new StringBuilder();
                            do
                            {
                                text_line = Console.ReadLine();
                                if (text_line.Trim() != "!end"){
                                    sb.Append(text_line);
                                    sb.Append("\\n");
                                }

                            }while (text_line.Trim() != "!end");

                            sb.Remove(sb.Length - 2,2); // Удаление последнего \n
                            if (sb.ToString().Trim() == "")
                            {
                                Console.WriteLine("Текст задачи не должен быть пустым.");
                                continue;
                            }
                            TodoList.Add(new TodoItem(sb.ToString()));
                            continue;
                        }

                        if ((parsed_command.Length  - flags_amount) == 1)
                        {
                            Console.WriteLine("Нет аргументов. Введите help для подробностей.");
                            continue;
                        }
                        string[] splited_text = string.Join(" ",parsed_command[(1+flags_amount)..]).Split('"');
                        if (splited_text.Length != 3)
                        {
                            Console.WriteLine("Неверный синтаксис, введите help");
                            continue;
                        }
                        if (splited_text[1] == "")
                        {
                            Console.WriteLine("Текст задачи не может быть пустым!");
                            continue;
                        }
                        TodoList.Add(new TodoItem(splited_text[1]));
                        break;
                    case "delete":
                        if ((parsed_command.Length  - flags_amount) == 1)
                        {
                            Console.WriteLine("Нет аргументов. Введите help для подробностей.");
                            continue;
                        }

                        if ((int.TryParse(parsed_command[(1+flags_amount)..][0],out task_number)) == false)
                        {
                            Console.WriteLine("Неверный синтаксис. Введите help для уточнения.");
                            continue;
                        }
                        TodoList.Delete(task_number - 1);
                        break;

                    case "update":
                        if ((parsed_command.Length  - flags_amount) == 1)
                        {
                            Console.WriteLine("Нет аргументов. Введите help для подробностей.");
                            continue;
                        }
                        if (int.TryParse(parsed_command[(1+flags_amount)..][0],out task_number) == false)
                        {
                            Console.WriteLine("Неверный синтаксис. Введите help для уточнения.");
                            continue;
                        }
                        string[] parsed_text = String.Join(" ",parsed_command[(1+flags_amount)..][1..]).Split('"');
                        if (parsed_text.Length != 3)
                        {
                            Console.WriteLine("Неверный синтаксис. Введите help для уточнения");
                            continue;
                        }
                        if (parsed_text[1] == "")
                        {
                            Console.WriteLine("Текст задачи не может быть пустым!");
                            continue;
                        }
                        TodoItem item_update = TodoList.GetItem(task_number-1);
                        if (item_update != null)
                        {
                            item_update.UpdateText(parsed_text[1]);
                            Console.WriteLine($"Задача под номером {task_number} обновлена!");
                        }
                        break;
                        
                    case "done":
                        if ((parsed_command.Length  - flags_amount) == 1)
                        {
                            Console.WriteLine("Нет аргументов. Введите help для подробностей.");
                            continue;
                        }
                        if ((int.TryParse(parsed_command[(1+flags_amount)..][0],out task_number)) == false)
                        {
                            Console.WriteLine("Неверный синтаксис. Введите help для уточнения.");
                            continue;
                        }
                        TodoItem item = TodoList.GetItem(task_number-1);
                        if (item != null)
                        {
                            item.MarkDone();
                            Console.WriteLine($"Задача под номером {task_number} выполнена!");
                        }
                        break;

                    case "read":
                        if ((parsed_command.Length  - flags_amount) == 1)
                        {
                            Console.WriteLine("Нет аргументов. Введите help для подробностей.");
                            continue;
                        }
                        if (int.TryParse(parsed_command[(1+flags_amount)..][0],out task_number) == false)
                        {
                            Console.WriteLine("Неверный синтаксис. Введите help для уточнения.");
                            continue;
                        }
                        TodoItem item_read = TodoList.GetItem(task_number-1);
                        if (item_read != null)
                        {
                            Console.WriteLine(item_read.GetFullInfo());
                        }
                        break;

                    case "exit":
                        return;

                    default:
                        Console.WriteLine("Неизвестная команда. Введите help для просмотра доступных команд");
                    break;
                }
            }
        }
    }
}


