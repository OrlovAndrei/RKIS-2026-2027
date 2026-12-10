using System;

namespace TodoListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            TodoList todoList = new TodoList();
            
            
            Profile profile = new Profile("Владимир", "Горячев", 2006); 

            ShowHelp();

            while (true)
            {
                Console.Write("\nВведите команду: ");
                string? input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) continue;

                string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string command = parts[0].ToLower();

                if (command == "exit") break;
                else if (command == "help") ShowHelp();
                else if (command == "profile") Console.WriteLine(profile.GetInfo());
                else if (command == "add")
                {
                    if (parts.Length > 1 && (parts[1] == "-m" || parts[1] == "--multiline"))
                    {
                        string text = ReadMultilineText();
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            todoList.Add(new TodoItem(text));
                            Console.WriteLine("Многострочная задача добавлена.");
                        }
                    }
                    else
                    {
                        string text = string.Join(" ", parts, 1, parts.Length - 1).Trim();
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            todoList.Add(new TodoItem(text));
                            Console.WriteLine("Задача добавлена.");
                        }
                    }
                }
                else if (command == "view")
                {
                    bool showIndex = false, showDone = false, showDate = false;
                    for (int i = 1; i < parts.Length; i++)
                    {
                        string flag = parts[i].ToLower();
                        if (flag == "--index" || flag == "-i") showIndex = true;
                        if (flag == "--status" || flag == "-s") showDone = true;
                        if (flag == "--update-date" || flag == "-d") showDate = true;
                        if (flag == "--all" || flag == "-a") { showIndex = true; showDone = true; showDate = true; }
                        
                        if (flag.StartsWith("-") && !flag.StartsWith("--") && flag.Length > 2)
                        {
                            if (flag.Contains('i')) showIndex = true;
                            if (flag.Contains('s')) showDone = true;
                            if (flag.Contains('d')) showDate = true;
                            if (flag.Contains('a')) { showIndex = true; showDone = true; showDate = true; }
                        }
                    }
                    todoList.View(showIndex, showDone, showDate);
                }
                else if (command == "read" && parts.Length > 1)
                {
                    if (int.TryParse(parts[1], out int idx))
                    {
                        TodoItem item = todoList.GetItem(idx);
                        if (item != null) Console.WriteLine(item.GetFullInfo());
                        else Console.WriteLine("Ошибка: задача не найдена.");
                    }
                }
                else if (command == "done" && parts.Length > 1)
                {
                    if (int.TryParse(parts[1], out int idx))
                    {
                        TodoItem item = todoList.GetItem(idx);
                        if (item != null)
                        {
                            item.MarkDone();
                            Console.WriteLine($"Задача {idx} выполнена.");
                        }
                        else Console.WriteLine("Ошибка: задача не найдена.");
                    }
                }
                else if (command == "delete" && parts.Length > 1)
                {
                    if (int.TryParse(parts[1], out int idx))
                    {
                        todoList.Delete(idx);
                        Console.WriteLine($"Задача {idx} удалена.");
                    }
                }
                else if (command == "update" && parts.Length > 2)
                {
                    if (int.TryParse(parts[1], out int idx))
                    {
                        TodoItem item = todoList.GetItem(idx);
                        if (item != null)
                        {
                            string newText = string.Join(" ", parts, 2, parts.Length - 2).Trim('"');
                            item.UpdateText(newText);
                            Console.WriteLine($"Задача {idx} обновлена.");
                        }
                        else Console.WriteLine("Ошибка: задача не найдена.");
                    }
                }
            }
        }

        static string ReadMultilineText()
        {
            Console.WriteLine("Введите текст задачи (для завершения введите !end):");
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            while (true)
            {
                string? line = Console.ReadLine();
                if (line == null || line.Trim() == "!end") break;
                if (line.StartsWith(">")) line = line.Substring(1).TrimStart();
                sb.AppendLine(line);
            }
            return sb.ToString().TrimEnd();
        }

        static void ShowHelp()
        {
            Console.WriteLine("\n--- ДОСТУПНЫЕ КОМАНДЫ ---");
            Console.WriteLine("profile              - показать данные пользователя");
            Console.WriteLine("add <текст>          - добавить задачу");
            Console.WriteLine("add -m / --multiline - добавить многострочную задачу");
            Console.WriteLine("view [флаги]         - показать задачи (флаги: -i, -s, -d, -a)");
            Console.WriteLine("read <индекс>        - показать полную информацию о задаче");
            Console.WriteLine("done <индекс>        - отметить выполненной");
            Console.WriteLine("delete <индекс>      - удалить задачу");
            Console.WriteLine("update <индекс> \"текст\" - обновить текст");
            Console.WriteLine("exit                 - выход");
            Console.WriteLine("--------------------------\n");
        }

    }

    
}