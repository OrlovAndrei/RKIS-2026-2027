using System;

namespace TodoListApp
{
    class Program
    {
        const int CurrentYear = 2026;
        const int InitialCapacity = 2;
        const int GrowthFactor = 2;

        const string HelpCommand = "help";
        const string ProfileCommand = "profile";
        const string ViewCommand = "view";
        const string ExitCommand = "exit";
        const string AddPrefix = "add ";
        const string DonePrefix = "done ";
        const string DeletePrefix = "delete ";
        const string UpdatePrefix = "update ";
        const char TextQuote = '"';

        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили Сотник и Шпак");
            Console.WriteLine("Введите своё имя пожалуйста: ");
            string name = Console.ReadLine();
            Console.WriteLine("Введите свою фамилию пожалуйста: ");
            string surname = Console.ReadLine();
            Console.WriteLine("Введите свой год рождения пожалуйста: ");
            int birthYear = int.Parse(Console.ReadLine());
            Console.WriteLine($"Добавлен пользователь: {name} {surname} возраст: {CurrentYear - birthYear}");

            string[] todos = new string[InitialCapacity];
            bool[] statuses = new bool[InitialCapacity];
            DateTime[] dates = new DateTime[InitialCapacity];
            int count = 0;

            while (true)
            {
                Console.WriteLine("Команды: profile, add, view, done, delete, update, help, exit");
                string command = Console.ReadLine();

                if (command == HelpCommand)
                    ShowHelp();
                else if (command == ProfileCommand)
                    ShowProfile(name, surname, birthYear);
                else if (command.StartsWith(AddPrefix))
                    AddTask(command, ref todos, ref statuses, ref dates, ref count);
                else if (command == ViewCommand)
                    ViewTasks(todos, statuses, dates, count);
                else if (command.StartsWith(DonePrefix))
                    DoneTask(command, statuses, dates);
                else if (command.StartsWith(DeletePrefix))
                    DeleteTask(command, todos, statuses, dates, ref count);
                else if (command.StartsWith(UpdatePrefix))
                    UpdateTask(command, todos, dates);
                else if (command == ExitCommand)
                {
                    Exit();
                    break;
                }
            }
        }

        static bool HasFlag(string flags, string longFlag, char shortFlag)
        {
            string[] parts = flags.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (string part in parts)
            {
                if (part == longFlag)
                    return true;

                if (part.StartsWith("-") && !part.StartsWith("--")
                    && part.Substring(1).Contains(shortFlag))
                {
                    return true;
                }
            }

            return false;
        }

        static void ShowHelp()
        {
            Console.WriteLine("profile - выводит данные пользователя");
            Console.WriteLine("add \"текст\" - добавляет новую задачу");
            Console.WriteLine("view - выводит все задачи");
            Console.WriteLine("done <номер> - отмечает задачу выполненной");
            Console.WriteLine("delete <номер> - удаляет задачу");
            Console.WriteLine("update <номер> \"новый текст\" - изменяет задачу");
            Console.WriteLine("help - выводит список команд");
            Console.WriteLine("exit - завершает программу");
        }

        static void ShowProfile(string name, string surname, int birthYear)
        {
            Console.WriteLine($"Имя: {name}");
            Console.WriteLine($"Фамилия: {surname}");
            Console.WriteLine($"Год: {birthYear}");
        }

        static void AddTask(string command, ref string[] todos, ref bool[] statuses,
                    ref DateTime[] dates, ref int count)
        {
            const string MultilineFlag = "--multiline";
            const char ShortMultilineFlag = 'm';
            const string EndOfTask = "!end";

            string arguments = command.Substring(AddPrefix.Length).Trim();
            string task;

            if (arguments.StartsWith("-") && HasFlag(arguments, MultilineFlag, ShortMultilineFlag))
            {
                var text = new System.Text.StringBuilder();

                while (true)
                {
                    Console.Write("> ");
                    string? line = Console.ReadLine();

                    if (line == null)
                        return;

                    if (line == EndOfTask)
                        break;

                    if (text.Length > 0)
                        text.Append('\n');

                    text.Append(line);
                }

                task = text.ToString();
            }
            else
            {
                string[] parts = arguments.Split(TextQuote);
                task = parts[1];
            }

            if (count == todos.Length)
                ExpandArrays(ref todos, ref statuses, ref dates);

            todos[count] = task;
            statuses[count] = false;
            dates[count] = DateTime.Now;
            count++;
            Console.WriteLine("Задача добавлена");
        }

        static void ViewTasks(string[] todos, bool[] statuses, DateTime[] dates, int count)
        {
            for (int i = 0; i < count; i++)
            {
                string status = statuses[i] ? "сделано" : "не сделано";
                Console.WriteLine($"{i} {todos[i]} {status} {dates[i]:dd.MM.yyyy HH:mm}");
            }
        }

        static void DoneTask(string command, bool[] statuses, DateTime[] dates)
        {
            int index = int.Parse(command.Substring(DonePrefix.Length));
            statuses[index] = true;
            dates[index] = DateTime.Now;
            Console.WriteLine("Задача выполнена");
        }

        static void DeleteTask(string command, string[] todos, bool[] statuses,
                               DateTime[] dates, ref int count)
        {
            int index = int.Parse(command.Substring(DeletePrefix.Length));

            for (int i = index; i < count - 1; i++)
            {
                todos[i] = todos[i + 1];
                statuses[i] = statuses[i + 1];
                dates[i] = dates[i + 1];
            }

            count--;
            Console.WriteLine("Задача удалена");
        }

        static void UpdateTask(string command, string[] todos, DateTime[] dates)
        {
            string[] parts = command.Split(TextQuote);
            int index = int.Parse(parts[0].Substring(UpdatePrefix.Length));
            todos[index] = parts[1];
            dates[index] = DateTime.Now;
            Console.WriteLine("Задача обновлена");
        }

        static void Exit()
        {
            Console.WriteLine("Программа завершена");
        }

        static void ExpandArrays(ref string[] todos, ref bool[] statuses, ref DateTime[] dates)
        {
            int newCapacity = todos.Length * GrowthFactor;
            Array.Resize(ref todos, newCapacity);
            Array.Resize(ref statuses, newCapacity);
            Array.Resize(ref dates, newCapacity);
        }
    }
}