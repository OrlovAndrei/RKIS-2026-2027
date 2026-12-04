using System;
using System.Text;

namespace TodoListApp
{
    class Program
    {
        private const string CommandPrefix = "> ";

        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили, Погиба и Гуляев!");

            string firstName = ReadUserInput("Введите свое имя: ");
            string lastName = ReadUserInput("Введите свою фамилию: ");
            int birthYear = ReadIntInput("Введите год рождения: ");

            var profile = new Profile(firstName, lastName, birthYear);
            var todoList = new TodoList();

            Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}.");

            while (true)
            {
                Console.Write(CommandPrefix);
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    continue;

                string[] parts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                string command = parts[0].ToLower();
                string argument = parts.Length > 1 ? parts[1] : string.Empty;

                switch (command)
                {
                    case "help":
                        ShowHelp();
                        break;
                    case "profile":
                        ShowProfile(profile);
                        break;
                    case "add":
                        AddTask(todoList, argument);
                        break;
                    case "view":
                        ViewTasks(todoList, argument);
                        break;
                    case "read":
                        ReadTask(todoList, argument);
                        break;
                    case "done":
                        MarkTaskDone(todoList, argument);
                        break;
                    case "delete":
                        DeleteTask(todoList, argument);
                        break;
                    case "update":
                        UpdateTask(todoList, argument);
                        break;
                    case "exit":
                        Console.WriteLine("Выход из программы.");
                        return;
                    default:
                        Console.WriteLine("Неизвестная команда. Введите help для просмотра команд.");
                        break;
                }
            }
        }

        static string ReadUserInput(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine() ?? string.Empty;
        }

        static int ReadIntInput(string prompt)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (input != null && int.TryParse(input, out int result))
                return result;

            Console.WriteLine("Некорректный ввод. Попробуйте снова.");
            return ReadIntInput(prompt);
        }

        static void ShowHelp()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("  help                         - показать список команд.");
            Console.WriteLine("  profile                      - показать данные пользователя.");
            Console.WriteLine("  add \"текст\"                  - добавить однострочную задачу.");
            Console.WriteLine("  add --multiline (-m)         - добавить многострочную задачу (завершение: !end).");
            Console.WriteLine("  view [флаги]                 - показать таблицу задач (по умолчанию только текст).");
            Console.WriteLine("       --index, -i             - показать индекс задачи.");
            Console.WriteLine("       --status, -s            - показать статус задачи.");
            Console.WriteLine("       --update-date, -d       - показать дату последнего изменения.");
            Console.WriteLine("       --all, -a               - показать все данные одновременно.");
            Console.WriteLine("  read <индекс>                - показать полный текст задачи, статус и дату.");
            Console.WriteLine("  done <индекс>                - отметить задачу выполненной.");
            Console.WriteLine("  delete <индекс>              - удалить задачу.");
            Console.WriteLine("  update <индекс> \"текст\"      - обновить текст задачи.");
            Console.WriteLine("  exit                         - выйти из программы.");
        }

        static void ShowProfile(Profile profile)
        {
            if (profile == null)
            {
                Console.WriteLine("Профиль не задан.");
                return;
            }

            Console.WriteLine(profile.GetInfo());
        }

        static void AddTask(TodoList todoList, string argument)
        {
            argument ??= string.Empty;
            string trimmedArg = argument.Trim();
            string taskText;

            if (trimmedArg.Equals("--multiline", StringComparison.OrdinalIgnoreCase) ||
                trimmedArg.Equals("--multi-line", StringComparison.OrdinalIgnoreCase) ||
                trimmedArg.Equals("-m", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Введите текст задачи построчно (для завершения введите !end):");
                var sb = new StringBuilder();

                while (true)
                {
                    Console.Write(CommandPrefix);
                    string line = Console.ReadLine();
                    if (line == null || line.Trim() == "!end")
                        break;

                    if (sb.Length > 0)
                        sb.Append('\n');
                    sb.Append(line);
                }

                taskText = sb.ToString();
                if (string.IsNullOrWhiteSpace(taskText))
                {
                    Console.WriteLine("Задача не добавлена: текст пустой.");
                    return;
                }
            }
            else
            {
                taskText = trimmedArg.Replace("\"", "").Trim();
                if (string.IsNullOrWhiteSpace(taskText))
                {
                    Console.WriteLine("Укажите текст задачи: add \"текст\" или add --multiline");
                    return;
                }
            }

            var item = new TodoItem(taskText);
            todoList.Add(item);
            Console.WriteLine($"Задача добавлена: {item.Text}");
        }

        static void ViewTasks(TodoList todoList, string argument)
        {
            argument ??= string.Empty;

            bool showIndex = false;
            bool showDone = false;
            bool showDate = false;

            string[] tokens = argument.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (string token in tokens)
            {
                if (token.StartsWith("--"))
                {
                    switch (token.ToLower())
                    {
                        case "--index":
                            showIndex = true;
                            break;
                        case "--status":
                            showDone = true;
                            break;
                        case "--update-date":
                            showDate = true;
                            break;
                        case "--all":
                            showIndex = true;
                            showDone = true;
                            showDate = true;
                            break;
                        default:
                            Console.WriteLine($"Неизвестный флаг: {token}");
                            return;
                    }
                }
                else if (token.StartsWith("-") && token.Length > 1)
                {
                    for (int c = 1; c < token.Length; c++)
                    {
                        switch (char.ToLower(token[c]))
                        {
                            case 'i':
                                showIndex = true;
                                break;
                            case 's':
                                showDone = true;
                                break;
                            case 'd':
                                showDate = true;
                                break;
                            case 'a':
                                showIndex = true;
                                showDone = true;
                                showDate = true;
                                break;
                            default:
                                Console.WriteLine($"Неизвестный флаг: -{token[c]}");
                                return;
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"Некорректный параметр команды view: {token}");
                    return;
                }
            }

            todoList.View(showIndex, showDone, showDate);
        }

        static void ReadTask(TodoList todoList, string argument)
        {
            argument ??= string.Empty;
            if (!int.TryParse(argument.Trim(), out int index))
            {
                Console.WriteLine("Укажите корректный индекс задачи: read <индекс>");
                return;
            }

            TodoItem item = todoList.GetItem(index);
            if (item == null)
            {
                Console.WriteLine("Укажите корректный индекс задачи: read <индекс>");
                return;
            }

            Console.WriteLine($"Задача #{index}:");
            Console.WriteLine(item.GetFullInfo());
        }

        static void MarkTaskDone(TodoList todoList, string argument)
        {
            argument ??= string.Empty;
            if (!int.TryParse(argument.Trim(), out int index))
            {
                Console.WriteLine("Укажите корректный индекс задачи.");
                return;
            }

            TodoItem item = todoList.GetItem(index);
            if (item == null)
            {
                Console.WriteLine("Укажите корректный индекс задачи.");
                return;
            }

            item.MarkDone();
            Console.WriteLine($"Задача {index} отмечена как выполненная.");
        }

        static void DeleteTask(TodoList todoList, string argument)
        {
            argument ??= string.Empty;
            if (!int.TryParse(argument.Trim(), out int index) || !todoList.Delete(index))
            {
                Console.WriteLine("Укажите корректный индекс задачи.");
                return;
            }

            Console.WriteLine($"Задача {index} удалена.");
        }

        static void UpdateTask(TodoList todoList, string argument)
        {
            argument ??= string.Empty;
            string[] updateArgs = argument.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);

            if (updateArgs.Length < 2 || !int.TryParse(updateArgs[0], out int index))
            {
                Console.WriteLine("Использование: update <индекс> \"новый текст\"");
                return;
            }

            TodoItem item = todoList.GetItem(index);
            if (item == null)
            {
                Console.WriteLine("Укажите корректный индекс задачи.");
                return;
            }

            string newText = updateArgs[1].Replace("\"", "").Trim();
            if (string.IsNullOrWhiteSpace(newText))
            {
                Console.WriteLine("Новый текст не может быть пустым.");
                return;
            }

            item.UpdateText(newText);
            Console.WriteLine($"Задача {index} обновлена.");
        }
    }
}
