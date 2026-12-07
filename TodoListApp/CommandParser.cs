using System;

public static class CommandParser
{
    public static ICommand Parse(string inputString, TodoList todoList, Profile profile, string todoPath, string profilePath)
    {
        string[] parts = inputString.Split(' ', 3);
        string command = parts[0].ToLower();

        switch (command)
        {
            case "help":
                return new HelpCommand();

            case "exit":
                return new ExitCommand();

            case "profile": return new ProfileCommand { Profile = profile, FilePath = profilePath };

            case "add":
                var addCmd = new AddCommand { TodoList = todoList, FilePath = todoPath };
                if (parts.Length >= 2)
                {
                    string raw = inputString.Substring(4).Trim('"');
                    addCmd.IsMultiline = raw.Contains("--multiline") || raw.Contains("-m");
                    if (addCmd.IsMultiline)
                        addCmd.Text = raw.Replace("--multiline", "").Replace("-m", "").Trim();
                    else
                        addCmd.Text = raw;
                }
                return addCmd;

            case "view":
                var viewCmd = new ViewCommand { TodoList = todoList };
                viewCmd.ShowIndex = inputString.Contains("-i") || inputString.Contains("--index") || inputString.Contains("-a") || inputString.Contains("--all");
                viewCmd.ShowStatus = inputString.Contains("-s") || inputString.Contains("--status") || inputString.Contains("-a") || inputString.Contains("--all");
                viewCmd.ShowDate = inputString.Contains("-d") || inputString.Contains("--update-date") || inputString.Contains("-a") || inputString.Contains("--all");
                return viewCmd;
            case "status":
                
                if (parts.Length >= 3 && int.TryParse(parts[1], out int statIdx) && Enum.TryParse(parts[2], true, out TodoStatus statEnum))
                {
                    return new StatusCommand { TodoList = todoList, Index = statIdx, NewStatus = statEnum, FilePath = todoPath };
                }
                Console.WriteLine("Ошибка: формат status <idx> <NotStarted|InProgress|Completed|Postponed|Failed>");
                return null;
            case "read":
            case "delete":
                if (parts.Length >= 2 && int.TryParse(parts[1], out int index))
                {
                    if (command == "read") return new ReadCommand { TodoList = todoList, Index = index };
                    if (command == "delete") return new DeleteCommand { TodoList = todoList, Index = index, FilePath = todoPath };
                }
                Console.WriteLine("Ошибка: неверный индекс.");
                return null;

            case "update":
                if (parts.Length >= 3 && int.TryParse(parts[1], out int updIdx))
                {
                    string newText = parts[2].Trim('"');
                    return new UpdateCommand { TodoList = todoList, Index = updIdx, NewText = newText, FilePath = todoPath };
                }
                Console.WriteLine("Ошибка: неверный формат update <idx> \"text\"");
                return null;

            default:
                Console.WriteLine("Неизвестная команда. Введите help.");
                return null;
        }
    }
} 