using System;

namespace TodoListApp
{
    public static class CommandParser
    {
        public static ICommand Parse(string inputString, TodoList todoList, Profile profile)
        {
            string[] parts = inputString.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return null;

            string commandName = parts[0].ToLower();

            switch (commandName)
            {
                case "help":
                    return new HelpCommand();

                case "profile":
                    return new ProfileCommand { Profile = profile };

                case "add":
                    var addCmd = new AddCommand { TodoList = todoList };
                    for (int i = 1; i < parts.Length; i++)
                    {
                        if (parts[i] == "-m" || parts[i] == "--multiline") addCmd.IsMultiline = true;
                        else addCmd.Text += parts[i] + " ";
                    }
                    addCmd.Text = addCmd.Text?.Trim();
                    return addCmd;

                case "view":
                    var viewCmd = new ViewCommand { TodoList = todoList };
                    for (int i = 1; i < parts.Length; i++)
                    {
                        string flag = parts[i].ToLower();
                        if (flag == "--index" || flag == "-i") viewCmd.ShowIndex = true;
                        if (flag == "--status" || flag == "-s") viewCmd.ShowStatus = true;
                        if (flag == "--update-date" || flag == "-d") viewCmd.ShowDate = true;
                        if (flag == "--all" || flag == "-a") viewCmd.ShowAll = true;

                        if (flag.StartsWith("-") && !flag.StartsWith("--") && flag.Length > 2)
                        {
                            if (flag.Contains('i')) viewCmd.ShowIndex = true;
                            if (flag.Contains('s')) viewCmd.ShowStatus = true;
                            if (flag.Contains('d')) viewCmd.ShowDate = true;
                            if (flag.Contains('a')) viewCmd.ShowAll = true;
                        }
                    }
                    return viewCmd;

                case "status":
                    if (parts.Length > 2 && int.TryParse(parts[1], out int statusIdx) &&
                        Enum.TryParse<TodoStatus>(parts[2], true, out TodoStatus status))
                    {
                        return new StatusCommand { TodoList = todoList, Index = statusIdx, Status = status };
                    }
                    Console.WriteLine("Ошибка: неверный формат. Используйте: status <idx> <NotStarted|InProgress|Completed|Postponed|Failed>");
                    return null;

                case "read":
                    if (parts.Length > 1 && int.TryParse(parts[1], out int readIdx))
                    {
                        return new ReadCommand { TodoList = todoList, Index = readIdx };
                    }
                    Console.WriteLine("Ошибка: неверный индекс.");
                    return null;

                case "delete":
                    if (parts.Length > 1 && int.TryParse(parts[1], out int delIdx))
                    {
                        return new DeleteCommand { TodoList = todoList, Index = delIdx };
                    }
                    Console.WriteLine("Ошибка: неверный индекс.");
                    return null;

                case "update":
                    if (parts.Length > 2 && int.TryParse(parts[1], out int updateIdx))
                    {
                        string newText = string.Join(" ", parts, 2, parts.Length - 2).Trim('"');
                        return new UpdateCommand { TodoList = todoList, Index = updateIdx, NewText = newText };
                    }
                    Console.WriteLine("Ошибка: неверный формат update.");
                    return null;

                default:
                    Console.WriteLine("Неизвестная команда. Введите 'help'.");
                    return null;
            }
        }
    }
}