using System;
using System.Text;

namespace TodoListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнил Матущенко Илья Станиславович, группа 3831.9");
            Profile profile = ReadUserProfile();
            TodoList todoList = new TodoList();

            while (true)
            {
                Console.Write("\nВведите команду: ");
                string input = Console.ReadLine();
                if (input == null) break;
                input = input.Trim();
                if (string.IsNullOrEmpty(input)) continue;

                if (input == "help")
                {
                    ShowHelp();
                }
                else if (input == "profile")
                {
                    Console.WriteLine(profile.GetInfo());
                }
                else if (input.StartsWith("add"))
                {
                    AddTask(input, todoList);
                }
                else if (input.StartsWith("view"))
                {
                    ViewTasks(input, todoList);
                }
                else if (input.StartsWith("done"))
                {
                    MarkDone(input, todoList);
                }
                else if (input.StartsWith("delete"))
                {
                    DeleteTask(input, todoList);
                }
                else if (input.StartsWith("update"))
                {
                    UpdateTask(input, todoList);
                }
                else if (input.StartsWith("read"))
                {
                    ReadTask(input, todoList);
                }
                else if (input == "exit")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Неизвестная команда");
                }
            }
        }

        static Profile ReadUserProfile()
        {
            Console.Write("Введите имя: ");
            string firstName = Console.ReadLine() ?? "";

            Console.Write("Введите фамилию: ");
            string lastName = Console.ReadLine() ?? "";

            int birthYear;
            while (true)
            {
                Console.Write("Введите год рождения: ");
                string yearInput = Console.ReadLine();
                if (int.TryParse(yearInput, out birthYear))
                {
                    break;
                }
                Console.WriteLine("Введите корректное число");
            }

            Profile profile = new Profile(firstName, lastName, birthYear);
            Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");
            return profile;
        }

        static void ShowHelp()
        {
            Console.WriteLine("help - список команд");
            Console.WriteLine("profile - данные пользователя");
            Console.WriteLine("add \"текст\" / add -m (--multiline) - добавить задачу");
            Console.WriteLine("view [-i|--index] [-s|--status] [-d|--update-date] [-a|--all] - показать задачи");
            Console.WriteLine("read <idx> - полный текст задачи");
            Console.WriteLine("done <idx> - отметить задачу выполненной");
            Console.WriteLine("delete <idx> - удалить задачу");
            Console.WriteLine("update <idx> \"новый текст\" - обновить задачу");
            Console.WriteLine("exit - выход");
        }

        static string ExtractQuotedText(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";
            string[] parts = input.Split('"');
            if (parts.Length >= 2)
            {
                return parts[1];
            }
            string[] sp = input.Split(' ', 2);
            return sp.Length > 1 ? sp[1] : "";
        }

        static void AddTask(string input, TodoList todoList)
        {
            string[] tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            bool multiline = false;
            for (int i = 1; i < tokens.Length; i++)
            {
                if (tokens[i] == "--multiline" || tokens[i] == "--multi-line" || tokens[i] == "-m")
                {
                    multiline = true;
                }
            }

            string text = "";
            if (multiline)
            {
                Console.WriteLine("Многострочный режим (введите !end для завершения):");
                StringBuilder sb = new StringBuilder();
                bool first = true;
                while (true)
                {
                    Console.Write("> ");
                    string line = Console.ReadLine();
                    if (line == null || line == "!end") break;
                    if (!first) sb.Append('\n');
                    sb.Append(line);
                    first = false;
                }
                text = sb.ToString();
            }
            else
            {
                text = ExtractQuotedText(input);
            }

            TodoItem item = new TodoItem(text);
            todoList.Add(item);
            Console.WriteLine("Задача добавлена");
        }

        static void ViewTasks(string input, TodoList todoList)
        {
            bool showIndex = false;
            bool showStatus = false;
            bool showDate = false;

            string[] tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 1; i < tokens.Length; i++)
            {
                string t = tokens[i];
                if (t == "--index") showIndex = true;
                else if (t == "--status") showStatus = true;
                else if (t == "--update-date") showDate = true;
                else if (t == "--all")
                {
                    showIndex = true;
                    showStatus = true;
                    showDate = true;
                }
                else if (t.StartsWith("-") && !t.StartsWith("--"))
                {
                    for (int j = 1; j < t.Length; j++)
                    {
                        if (t[j] == 'i') showIndex = true;
                        else if (t[j] == 's') showStatus = true;
                        else if (t[j] == 'd') showDate = true;
                        else if (t[j] == 'a')
                        {
                            showIndex = true;
                            showStatus = true;
                            showDate = true;
                        }
                    }
                }
            }

            todoList.View(showIndex, showStatus, showDate);
        }

        static void MarkDone(string input, TodoList todoList)
        {
            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2 || !int.TryParse(parts[1], out int idx))
            {
                Console.WriteLine("Неверный формат команды");
                return;
            }
            TodoItem item = todoList.GetItem(idx);
            if (item == null)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            item.MarkDone();
            Console.WriteLine("Задача отмечена выполненной");
        }

        static void DeleteTask(string input, TodoList todoList)
        {
            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2 || !int.TryParse(parts[1], out int idx))
            {
                Console.WriteLine("Неверный формат команды");
                return;
            }
            todoList.Delete(idx);
            Console.WriteLine("Задача удалена");
        }

        static void UpdateTask(string input, TodoList todoList)
        {
            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2 || !int.TryParse(parts[1], out int idx))
            {
                Console.WriteLine("Неверный формат команды");
                return;
            }
            TodoItem item = todoList.GetItem(idx);
            if (item == null)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            string newText = ExtractQuotedText(input);
            item.UpdateText(newText);
            Console.WriteLine("Задача обновлена");
        }

        static void ReadTask(string input, TodoList todoList)
        {
            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2 || !int.TryParse(parts[1], out int idx))
            {
                Console.WriteLine("Неверный формат команды");
                return;
            }
            TodoItem item = todoList.GetItem(idx);
            if (item == null)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            Console.WriteLine(item.GetFullInfo());
        }
    }
}
