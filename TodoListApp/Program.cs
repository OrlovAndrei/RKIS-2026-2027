using System;
using System.Text;

namespace TodoListApp
{
    class Program
    {
        private const int InitialArraySize = 10;
        private const int ArrayGrowthFactor = 2;
        private const string DateFormat = "dd.MM.yyyy HH:mm";
        private const int MaxTextWidth = 30;

        static void Main(string[] args)
        {
            Console.WriteLine("горячев В.Д.");

            string[] todos = new string[InitialArraySize];
            bool[] statuses = new bool[InitialArraySize];
            DateTime[] dates = new DateTime[InitialArraySize];
            int count = 0;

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
                else if (command == "add")
                {
                    bool isMultiline = false;
                    string taskText = "";
                    for (int i = 1; i < parts.Length; i++)
                    {
                        if (parts[i] == "--multiline" || parts[i] == "-m") isMultiline = true;
                        else if (!parts[i].StartsWith("-")) taskText += parts[i] + " ";
                    }

                    if (isMultiline) AddMultilineTask(ref todos, ref statuses, ref dates, ref count);
                    else AddSinglelineTask(taskText.Trim(), ref todos, ref statuses, ref dates, ref count);
                }
                else if (command == "view")
                {
                    bool showIndex = false, showStatus = false, showDate = false, showAll = false;
                    for (int i = 1; i < parts.Length; i++)
                    {
                        string flag = parts[i].ToLower();
                        if (flag == "--index" || flag == "-i") showIndex = true;
                        if (flag == "--status" || flag == "-s") showStatus = true;
                        if (flag == "--update-date" || flag == "-d") showDate = true;
                        if (flag == "--all" || flag == "-a") showAll = true;
                        
                        if (flag.StartsWith("-") && !flag.StartsWith("--") && flag.Length > 2)
                        {
                            if (flag.Contains('i')) showIndex = true;
                            if (flag.Contains('s')) showStatus = true;
                            if (flag.Contains('d')) showDate = true;
                            if (flag.Contains('a')) showAll = true;
                        }
                    }
                    ViewTasks(todos, statuses, dates, count, showIndex, showStatus, showDate, showAll);
                }
                else if (command == "read" && parts.Length > 1)
                {
                    if (int.TryParse(parts[1], out int idx)) ReadTask(idx, todos, statuses, dates, count);
                    else Console.WriteLine("Ошибка: индекс должен быть числом.");
                }
                else if (command == "done" && parts.Length > 1)
                {
                    if (int.TryParse(parts[1], out int idx)) DoneTask(idx, ref statuses, ref dates, count);
                    else Console.WriteLine("Ошибка: индекс должен быть числом.");
                }
                else if (command == "delete" && parts.Length > 1)
                {
                    if (int.TryParse(parts[1], out int idx)) DeleteTask(idx, ref todos, ref statuses, ref dates, ref count);
                    else Console.WriteLine("Ошибка: индекс должен быть числом.");
                }
                else if (command == "update" && parts.Length > 2)
                {
                    if (int.TryParse(parts[1], out int idx))
                    {
                        string newText = string.Join(" ", parts, 2, parts.Length - 2).Trim('"');
                        UpdateTask(idx, newText, ref todos, ref dates, count);
                    }
                    else Console.WriteLine("Ошибка: индекс должен быть числом.");
                }
                else Console.WriteLine("Неизвестная команда. Введите 'help'.");
            }
        }

        static void ShowHelp()
        {
            Console.WriteLine("\n--- ДОСТУПНЫЕ КОМАНДЫ ---");
            Console.WriteLine("add <текст>           - добавить однострочную задачу");
            Console.WriteLine("add -m / --multiline - добавить многострочную задачу (завершение !end)");
            Console.WriteLine("view [флаги]         - показать задачи (флаги: -i, -s, -d, -a)");
            Console.WriteLine("read <индекс>         - показать полный текст задачи, статус и дату");
            Console.WriteLine("done <индекс>        - отметить задачу выполненной");
            Console.WriteLine("delete <индекс>      - удалить задачу");
            Console.WriteLine("update <индекс> \"текст\" - обновить текст задачи");
            Console.WriteLine("exit                 - выход");
            Console.WriteLine("--------------------------\n");
        }

        static void ExpandArrays(ref string[] todos, ref bool[] statuses, ref DateTime[] dates)
        {
            int newSize = todos.Length * ArrayGrowthFactor;
            Array.Resize(ref todos, newSize);
            Array.Resize(ref statuses, newSize);
            Array.Resize(ref dates, newSize);
        }

        static void AddSinglelineTask(string text, ref string[] todos, ref bool[] statuses, ref DateTime[] dates, ref int count)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Ошибка: текст задачи не может быть пустым.");
                return;
            }
            if (count >= todos.Length) ExpandArrays(ref todos, ref statuses, ref dates);
            todos[count] = text;
            statuses[count] = false;
            dates[count] = DateTime.Now;
            count++;
            Console.WriteLine("Задача добавлена.");
        }
        static void AddMultilineTask(ref string[] todos, ref bool[] statuses, ref DateTime[] dates, ref int count)
        {
            Console.WriteLine("Введите текст задачи (для завершения введите !end):");
            StringBuilder sb = new StringBuilder();
            
            while (true)
            {
                string? line = Console.ReadLine();
                if (line == null || line.Trim() == "!end") break;
                if (line.StartsWith(">")) line = line.Substring(1).TrimStart();
                sb.AppendLine(line);
            }

            string finalText = sb.ToString().TrimEnd();
            if (string.IsNullOrWhiteSpace(finalText))
            {
                Console.WriteLine("Задача отменена (пустой текст).");
                return;
            }

            if (count >= todos.Length) ExpandArrays(ref todos, ref statuses, ref dates);
            todos[count] = finalText;
            statuses[count] = false;
            dates[count] = DateTime.Now;
            count++;
            Console.WriteLine("Многострочная задача добавлена.");
        }
        static void ViewTasks(string[] todos, bool[] statuses, DateTime[] dates, int count, bool showIndex, bool showStatus, bool showDate, bool showAll)
        {
            if (count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            if (showAll) { showIndex = true; showStatus = true; showDate = true; }
            
            // Если вообще нет флагов, показываем только текст (по заданию)
            bool showTextOnly = !showIndex && !showStatus && !showDate;

            if (showIndex) Console.Write($"{"IDX",-5} | ");
            Console.Write($"{"ЗАДАЧА",-32} | ");
            if (showStatus) Console.Write($"{"СТАТУС",-12} | ");
            if (showDate) Console.Write($"{"ДАТА",-16} | ");
            Console.WriteLine();

            for (int i = 0; i < count; i++)
            {
                string taskText = todos[i].Replace("\n", " "); 
                if (taskText.Length > MaxTextWidth) taskText = taskText.Substring(0, MaxTextWidth - 3) + "...";

                if (showIndex) Console.Write($"{i,-5} | ");
                Console.Write($"{taskText,-32} | ");
                if (showStatus) Console.Write($"{(statuses[i] ? "сделано" : "не сделано"),-12} | ");
                if (showDate) Console.Write($"{dates[i].ToString(DateFormat),-16} | ");
                Console.WriteLine();
            }
        }
        static void ReadTask(int index, string[] todos, bool[] statuses, DateTime[] dates, int count)
        {
            if (index >= 0 && index < count)
            {
                string statusText = statuses[index] ? "выполнена" : "не выполнена";
                Console.WriteLine("\n--- ПОЛНЫЙ ТЕКСТ ЗАДАЧИ ---");
                Console.WriteLine($"Текст:\n{todos[index]}");
                Console.WriteLine($"\nСтатус: {statusText}");
                Console.WriteLine($"Дата: {dates[index].ToString(DateFormat)}");
                Console.WriteLine("---------------------------\n");
            }
            else Console.WriteLine("Ошибка: неверный индекс задачи.");
        }
        static void DoneTask(int index, ref bool[] statuses, ref DateTime[] dates, int count)
        {
            if (index >= 0 && index < count)
            {
                statuses[index] = true;
                dates[index] = DateTime.Now;
                Console.WriteLine($"Задача {index} отмечена как выполненная.");
            }
            else Console.WriteLine("Ошибка: неверный индекс задачи.");
        }

        static void DeleteTask(int index, ref string[] todos, ref bool[] statuses, ref DateTime[] dates, ref int count)
        {
            if (index >= 0 && index < count)
            {
                for (int i = index; i < count - 1; i++)
                {
                    todos[i] = todos[i + 1];
                    statuses[i] = statuses[i + 1];
                    dates[i] = dates[i + 1];
                }
                todos[count - 1] = null;
                statuses[count - 1] = false;
                dates[count - 1] = default;
                count--;
                Console.WriteLine($"Задача {index} удалена.");
            }
            else Console.WriteLine("Ошибка: неверный индекс задачи.");
        }

        static void UpdateTask(int index, string newText, ref string[] todos, ref DateTime[] dates, int count)
        {
            if (index >= 0 && index < count)
            {
                todos[index] = newText;
                dates[index] = DateTime.Now;
                Console.WriteLine($"Задача {index} обновлена.");
            }
            else Console.WriteLine("Ошибка: неверный индекс задачи.");
        }
    
    }



}