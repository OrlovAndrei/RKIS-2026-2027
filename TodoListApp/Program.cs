
using System;
using System.Text;

namespace TodoListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили Иванов и Петров");

            Console.Write("Введите имя: ");
            string? firstName = Console.ReadLine();

            if (firstName == null)
                return;

            Console.Write("Введите фамилию: ");
            string? lastName = Console.ReadLine();

            if (lastName == null)
                return;

            int birthYear;

            while (true)
            {
                Console.Write("Введите год рождения: ");
                string? input = Console.ReadLine();

                if (input == null)
                    return;

                if (int.TryParse(input, out birthYear))
                    break;

                Console.WriteLine("Ошибка! Введите целое число.");
            }

            Profile profile = new Profile(firstName, lastName, birthYear);
            TodoList todoList = new TodoList();

            Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");

            while (true)
            {
                Console.Write("Введите команду: ");
                string? command = Console.ReadLine();

                if (command == null)
                    break;

                if (string.IsNullOrWhiteSpace(command))
                    continue;

                command = command.Trim();

                string[] parts = SplitCommand(command);
                string commandName = parts[0];

                if (commandName == "help")
                    ShowHelp();

                else if (commandName == "profile")
                    ShowProfile(profile);

                else if (commandName == "add")
                    AddTodo(command, todoList);

                else if (commandName == "view")
                    ViewTodos(command, todoList);

                else if (commandName == "done")
                    DoneTodo(command, todoList);

                else if (commandName == "delete")
                    DeleteTodo(command, todoList);

                else if (commandName == "update")
                    UpdateTodo(command, todoList);

                else if (commandName == "read")
                    ReadTodo(command, todoList);

                else if (commandName == "exit")
                {
                    Exit();
                    break;
                }
                else
                {
                    Console.WriteLine("Неизвестная команда. Введите help");
                }
            }
        }

        static string[] SplitCommand(string command)
        {
            return command.Split(
                new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);
        }

        static bool HasFlag(string command, string longFlag, char shortFlag)
        {
            string[] parts = SplitCommand(command);

            for (int i = 1; i < parts.Length; i++)
            {
                string part = parts[i];

                if (!part.StartsWith("-"))
                    break;

                if (part == longFlag)
                    return true;

                if (part.StartsWith("-") &&
                    !part.StartsWith("--"))
                {
                    if (part.Substring(1).Contains(shortFlag))
                        return true;
                }
            }

            return false;
        }

        static void ShowHelp()
        {
            Console.WriteLine("Список доступных команд:");
            Console.WriteLine("help - список команд");
            Console.WriteLine("profile - информация о пользователе");
            Console.WriteLine("add \"текст\" - добавить задачу");
            Console.WriteLine("add --multiline или -m - многострочная задача");
            Console.WriteLine("!end - завершить многострочный ввод");
            Console.WriteLine("view - показать текст задач");

            Console.WriteLine("\nФлаги команды view:");
            Console.WriteLine("--index, -i - показать индекс");
            Console.WriteLine("--status, -s - показать статус");
            Console.WriteLine("--update-date, -d - показать дату изменения");
            Console.WriteLine("--all, -a - показать все данные");
            Console.WriteLine("Пример комбинации флагов: view -isd");

            Console.WriteLine("\nДругие команды:");
            Console.WriteLine("read <idx> - прочитать полный текст задачи");
            Console.WriteLine("done <idx> - отметить задачу выполненной");
            Console.WriteLine("delete <idx> - удалить задачу");
            Console.WriteLine("update <idx> \"new_text\" - изменить задачу");
            Console.WriteLine("exit - выйти из программы");
        }

        static void ShowProfile(Profile profile)
        {
            Console.WriteLine(profile.GetInfo());
        }

        static void AddTodo(string command, TodoList todoList)
        {
            string text;

            if (HasFlag(command, "--multiline", 'm'))
            {
                StringBuilder builder = new StringBuilder();
                bool firstLine = true;

                Console.WriteLine("Введите текст задачи. Для завершения введите !end");

                while (true)
                {
                    Console.Write("> ");
                    string? line = Console.ReadLine();

                    if (line == null)
                        return;

                    if (line == "!end")
                        break;

                    if (!firstLine)
                        builder.Append('\n');

                    builder.Append(line);
                    firstLine = false;
                }

                text = builder.ToString();
            }
            else
            {
                string[] parts = command.Split('"');

                if (parts.Length < 3)
                {
                    Console.WriteLine("Введите текст задачи в кавычках");
                    return;
                }

                text = parts[1];
            }

            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Текст задачи не может быть пустым");
                return;
            }

            TodoItem item = new TodoItem(text);
            todoList.Add(item);
        }

        static void ViewTodos(string command, TodoList todoList)
        {
            bool showAll = HasFlag(command, "--all", 'a');

            bool showIndex = showAll ||
                HasFlag(command, "--index", 'i');

            bool showDone = showAll ||
                HasFlag(command, "--status", 's');

            bool showDate = showAll ||
                HasFlag(command, "--update-date", 'd');

            todoList.View(showIndex, showDone, showDate);
        }

        static void DoneTodo(string command, TodoList todoList)
        {
            string[] parts = SplitCommand(command);

            if (parts.Length != 2 ||
                !int.TryParse(parts[1], out int index) ||
                index < 1)
            {
                Console.WriteLine("Введите корректный номер задачи");
                return;
            }

            TodoItem? item = todoList.GetItem(index - 1);

            if (item == null)
            {
                Console.WriteLine("Задача не найдена");
                return;
            }

            item.MarkDone();

            Console.WriteLine("Задача выполнена");
        }

        static void DeleteTodo(string command, TodoList todoList)
        {
            string[] parts = SplitCommand(command);

            if (parts.Length != 2 ||
                !int.TryParse(parts[1], out int index) ||
                index < 1)
            {
                Console.WriteLine("Введите корректный номер задачи");
                return;
            }

            todoList.Delete(index - 1);
        }

        static void UpdateTodo(string command, TodoList todoList)
        {
            string[] parts = command.Split('"');

            if (parts.Length < 3)
            {
                Console.WriteLine("Введите новый текст задачи в кавычках");
                return;
            }

            string[] commandParts = SplitCommand(parts[0]);

            if (commandParts.Length != 2 ||
                !int.TryParse(commandParts[1], out int index) ||
                index < 1)
            {
                Console.WriteLine("Введите корректный номер задачи");
                return;
            }

            TodoItem? item = todoList.GetItem(index - 1);

            if (item == null)
            {
                Console.WriteLine("Задача не найдена");
                return;
            }

            if (string.IsNullOrWhiteSpace(parts[1]))
            {
                Console.WriteLine("Текст задачи не может быть пустым");
                return;
            }

            item.UpdateText(parts[1]);

            Console.WriteLine("Задача обновлена");
        }

        static void ReadTodo(string command, TodoList todoList)
        {
            string[] parts = SplitCommand(command);

            if (parts.Length != 2 ||
                !int.TryParse(parts[1], out int index) ||
                index < 1)
            {
                Console.WriteLine("Введите корректный номер задачи");
                return;
            }

            TodoItem? item = todoList.GetItem(index - 1);

            if (item == null)
            {
                Console.WriteLine("Задача не найдена");
                return;
            }

            Console.WriteLine(item.GetFullInfo());
        }

        static void Exit()
        {
            Console.WriteLine("До свидания!");
        }
    }
}
