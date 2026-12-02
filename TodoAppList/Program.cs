using System;
using System.Data;
using System.Text;

namespace TodoAppList
{
    class Program
    {

        static string firstName;
        static string lastName;
        static int birthYear;
        static int task_amount = 0;
        static string[] todos = new string[2];
        static bool[] statuses = new bool[2];
        static DateTime[] dates = new DateTime[2];

        static short MAX_FLAGS = 10;
        static void ExpandArrays()
        {
            string[] todos_backup = new string[todos.Length];
            for(int i = 0;i< todos.Length; i++)
            {
                todos_backup[i] = todos[i];
            }
            todos = new string[todos.Length * 2];
            for(int i = 0;i< todos_backup.Length; i++)
            {
                todos[i] = todos_backup[i];
            }

            bool[] statuses_backup = new bool[statuses.Length];
            for(int i = 0;i< statuses.Length; i++)
            {
                statuses_backup[i] = statuses[i];
            }
            statuses = new bool[statuses.Length * 2];
            for(int i = 0;i< statuses_backup.Length; i++)
            {
                statuses[i] = statuses_backup[i];
            }

            DateTime[] dates_backup = new DateTime[dates.Length];
            for(int i = 0;i< dates.Length; i++)
            {
                dates_backup[i] = dates[i];
            }
            dates = new DateTime[todos.Length * 2];
            for(int i = 0;i< dates_backup.Length; i++)
            {
                dates[i] = dates_backup[i];
            }
        }

        static void CmdAdd(string[] command_args,string[] flags)
        {
            string task_text;

            if (flags.Contains("m"))
            {
                task_text = command_args[0];
            }
            else
            {
                string[] splited_text = string.Join(" ",command_args).Split('"');
                if (splited_text.Length != 3)
                {
                    Console.WriteLine("Неверный синтаксис, введите help");
                    return;
                }
                if (splited_text[1] == "")
                {
                    Console.WriteLine("Текст задачи не может быть пустым!");
                    return;
                }
                task_text = splited_text[1];

            }

            if (todos.Length == task_amount)
            {
                ExpandArrays();
            }

            
            todos[task_amount] = task_text;
            statuses[task_amount] = false;
            dates[task_amount] = DateTime.Now;
            task_amount++;
            Console.WriteLine($"Задача под номером {task_amount} добавлена!");
        }
        
        static void CmdDelete(string[] command_args,string[] flags)
        {
            
            if (task_number > task_amount || task_number - 1 < 0)
            {
                Console.WriteLine("Задача не найдена. Для просмотра введите view");
                return;
            }
            for(int i = task_number - 1; i < task_amount - 1; i++)
            {
                todos[i] = todos[i+1];
                statuses[i] = statuses[i+1];
                dates[i] = dates[i+1];
            }
            todos[task_number-1] = null;
            todos[task_number-1] = null;
            todos[task_number-1] = null;

            task_amount--;
            Console.WriteLine($"Задача под номером {task_number} удалена!"); 
        }
        static void CmdUpdate(string[] command_args,string[] flags)
        {
            if ((int.TryParse(command_args[0],out int task_number)) == false)
            {
                Console.WriteLine("Неверный синтаксис. Введите help для уточнения.");
                return;
            }
            
            string[] parsed_text = String.Join(" ",command_args[1..]).Split('"');
            if (parsed_text.Length != 3)
            {
                Console.WriteLine("Неверный синтаксис. Введите help для уточнения");
                return;
            }
            if (parsed_text[1] == "")
            {
                Console.WriteLine("Текст задачи не может быть пустым!");
                return;
            }
            todos[task_number-1] = parsed_text[1];
            dates[task_number-1] = DateTime.Now;
            Console.WriteLine($"Задача {task_number} успешно обновлена!");
            
        }
        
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
        static void CmdView(string[] flags)
        {
        
            Console.Write("|");
            if (flags.Contains("i") || flags.Contains("a"))  Console.Write($"{"Номер",-5}|");
            Console.Write($"{"Текст задачи",-33}|");
            if (flags.Contains("s") || flags.Contains("a"))  Console.Write($"{"Статус",-12}|");
            if (flags.Contains("u") || flags.Contains("a"))  Console.Write($"{"Дата изменения",-19}|");
            Console.Write("\n");
            
            int count = 1;
            foreach(string task in todos)
            {
                if (task != "" && task != null){
                    Console.Write("|");
                    if (flags.Contains("i") || flags.Contains("a"))  Console.Write($"{count,-5}|");
                    if (todos[count-1].Length > 30) Console.Write($"{todos[count-1].Replace("\\n"," ")[..30],-30}...|");
                    else Console.Write($"{todos[count-1].Replace("\\n"," "),-33}|");
                    if (flags.Contains("s") || flags.Contains("a"))  Console.Write($"{(statuses[count-1] ? "Выполнена": "Не выполнена"),-12}|");
                    if (flags.Contains("u") || flags.Contains("a"))  Console.Write($"{dates[count-1],-19}|");
                    Console.Write("\n");
                    count++;
                }
            }
        }
        
        static void CmdProfile()
        {
            Console.WriteLine("Текущий пользователь:");
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
        }
        
        
        static void Main(string[] args)
        
        {
            Console.WriteLine("Работу выполнили Шевченко и Заиченко");
            Console.Write("Введите имя: ");
            firstName = Console.ReadLine();
            Console.Write("Введите фамилию: ");
            lastName = Console.ReadLine();
            Console.Write("Введите год рождения: ");
            birthYear = Convert.ToInt32(Console.ReadLine());

            int currentYear = DateTime.Now.Year;
            int age = currentYear - birthYear;

            Console.WriteLine($"Новый пользователь {firstName} {lastName}, его возраст {age} лет.");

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
                        CmdView(flags);
                        break;
                    case "profile":
                        CmdProfile();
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
                        TodoList.Delete(task_number-);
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
                        
                        CmdRead(parsed_command[(1+flags_amount)..]);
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


