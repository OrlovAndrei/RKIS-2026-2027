using System;
using System.Data;
using System.Text;
using TodoAppList.commands;
namespace TodoAppList;

public static class CommandParser
{
    public static ICommand Parse(string inputString, TodoList todoList, Profile profile)
    {
        int MAX_FLAGS = 10;

        
        if (inputString == "")
        {
            Console.WriteLine("Выберите команду. Введите help для просмотра доступных команд");
            return null;
        } 
        string[] parsed_command = inputString.Split();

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
                return new HelpCommand();
            
            case "view":
                bool showIndex = flags.Contains("i") || flags.Contains("a");
                bool showStatus = flags.Contains("s") || flags.Contains("a");
                bool showDate = flags.Contains("u") || flags.Contains("a");
                return new ViewCommand(showIndex,showStatus,showDate,todoList);
                
            case "profile":
                return new ProfileCommand(profile);
        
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
                        return null;
                    }
                    return new AddCommand(sb.ToString(),true,todoList);
    
                }
                if ((parsed_command.Length  - flags_amount) == 1)
                {
                    Console.WriteLine("Нет аргументов. Введите help для подробностей.");
                    return null;
                }
                string[] splited_text = string.Join(" ",parsed_command[(1+flags_amount)..]).Split('"');
                if (splited_text.Length != 3)
                {
                    Console.WriteLine("Неверный синтаксис, введите help");
                    return null;
                }
                if (splited_text[1] == "")
                {
                    Console.WriteLine("Текст задачи не может быть пустым!");
                    return null;
                }
                return new AddCommand(splited_text[1],false,todoList);
            
            case "delete":
                if ((parsed_command.Length  - flags_amount) == 1)
                {
                    Console.WriteLine("Нет аргументов. Введите help для подробностей.");
                    return null;
                }

                if (int.TryParse(parsed_command[(1+flags_amount)..][0],out task_number) == false)
                {
                    Console.WriteLine("Неверный синтаксис. Введите help для уточнения.");
                    return null;
                }

                return new DeleteCommand(task_number - 1,todoList);

            case "update":
                if ((parsed_command.Length  - flags_amount) == 1)
                {
                    Console.WriteLine("Нет аргументов. Введите help для подробностей.");
                    return null;
                }
                if (int.TryParse(parsed_command[(1+flags_amount)..][0],out task_number) == false)
                {
                    Console.WriteLine("Неверный синтаксис. Введите help для уточнения.");
                    return null;
                }
                string[] parsed_text = String.Join(" ",parsed_command[(1+flags_amount)..][1..]).Split('"');
                if (parsed_text.Length != 3)
                {
                    Console.WriteLine("Неверный синтаксис. Введите help для уточнения");
                    return null;
                }
                if (parsed_text[1] == "")
                {
                    Console.WriteLine("Текст задачи не может быть пустым!");
                    return null;
                }
                return new UpdateCommand(task_number -1,parsed_text[1],todoList);
                
            case "status":
                if ((parsed_command.Length  - flags_amount) < 3)
                {
                    Console.WriteLine("Недостаточно аргументов. Введите help для подробностей.");
                    return null;
                }
                if ((int.TryParse(parsed_command[(1+flags_amount)..][0],out task_number)) == false)
                {
                    Console.WriteLine("Неверный синтаксис. Введите help для уточнения.");
                    return null;
                }
                TodoItem.TodoStatus new_status;
                if (!Enum.TryParse<TodoItem.TodoStatus>(parsed_command[(2 + flags_amount)],true,out new_status))
                {
                    Console.WriteLine("Неизвестный статус. Введите Help для уточнения.");
                    return null;
                }
                return new StatusCommand(todoList,task_number-1,new_status);

            case "read":
                if ((parsed_command.Length  - flags_amount) == 1)
                {
                    Console.WriteLine("Нет аргументов. Введите help для подробностей.");
                    return null;
                }
                if (int.TryParse(parsed_command[(1+flags_amount)..][0],out task_number) == false)
                {
                    Console.WriteLine("Неверный синтаксис. Введите help для уточнения.");
                    return null;
                }
                return new ReadCommand(task_number-1,todoList);

            case "exit":
                return new ExitCommand();

            default:
                Console.WriteLine("Неизвестная команда. Введите help для просмотра доступных команд");
                return null;
        }
    }
}
