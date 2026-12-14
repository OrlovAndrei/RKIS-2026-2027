using System;

namespace TodoListApp
{
    public static class CommandParser
    {
        const string CommandHelp = "help";
        const string CommandProfile = "profile";
        const string CommandAdd = "add";
        const string CommandView = "view";
        const string CommandStatus = "status";
        const string CommandDelete = "delete";
        const string CommandUpdate = "update";
        const string CommandRead = "read";
        const string CommandExit = "exit";

        public static ICommand Parse(string inputString, TodoList todoList, Profile profile, string todoFilePath, string profileFilePath)
        {
            if (string.IsNullOrWhiteSpace(inputString))
            {
                return new UnknownCommand("Неизвестная команда. Введите help.");
            }
            string[] parts = inputString.Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
            {
                return new UnknownCommand("Неизвестная команда.");
            }
            string command = parts[0].ToLowerInvariant();
            string argument = parts.Length > 1 ? parts[1].Trim() : "";
            switch (command)
            {
                case CommandHelp:
                    if (!string.IsNullOrEmpty(argument))
                        return new UnknownCommand("Команда help не принимает аргументов.");
                    return new HelpCommand();
                case CommandProfile:
                    if (!string.IsNullOrEmpty(argument))
                        return new UnknownCommand("Команда profile не принимает аргументов.");
                    return new ProfileCommand(profile) { FilePath = profileFilePath };
                case CommandAdd:
                    AddCommand addCmd = new AddCommand(todoList) { FilePath = todoFilePath };
                    if (argument == "-m" || argument == "--multiline")
                    {
                        addCmd.IsMultiline = true;
                    }
                    else
                    {
                        addCmd.Text = argument;
                    }
                    return addCmd;
                case CommandView:
                    ViewCommand viewCmd = new ViewCommand(todoList);
                    string[] flags = argument.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                    bool showAll = false;
                    foreach (string flag in flags)
                    {
                        if (flag == "--index") viewCmd.ShowIndex = true;
                        else if (flag == "--status") viewCmd.ShowStatus = true;
                        else if (flag == "--update-date") viewCmd.ShowDate = true;
                        else if (flag == "--all") showAll = true;
                        else if (flag.StartsWith("-") && !flag.StartsWith("--") && flag.Length > 1)
                        {
                            for (int j = 1; j < flag.Length; j++)
                            {
                                if (flag[j] == 'i') viewCmd.ShowIndex = true;
                                else if (flag[j] == 's') viewCmd.ShowStatus = true;
                                else if (flag[j] == 'd') viewCmd.ShowDate = true;
                                else if (flag[j] == 'a') showAll = true;
                                else return new UnknownCommand($"Неизвестный флаг: -{flag[j]}");
                            }
                        }
                        else
                        {
                            return new UnknownCommand($"Неизвестный флаг: {flag}");
                        }
                    }
                    if (showAll)
                    {
                        viewCmd.ShowIndex = true;
                        viewCmd.ShowStatus = true;
                        viewCmd.ShowDate = true;
                    }
                    return viewCmd;
                case CommandStatus:
                    string[] statusParts = argument.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                    if (statusParts.Length != 2)
                    {
                        return new UnknownCommand("Использование: status <номер> <статус>");
                    }

                    if (!int.TryParse(statusParts[0].Trim('<', '>'), out int taskNum) || taskNum <= 0)
                    {
                        return new UnknownCommand("Некорректный номер задачи.");
                    }
                    if (int.TryParse(statusParts[1], out _) ||
                        !Enum.TryParse<TodoStatus>(statusParts[1], true, out TodoStatus status) ||
                        !Enum.IsDefined(typeof(TodoStatus), status))
                    {
                        return new UnknownCommand("Некорректный статус. Доступны: NotStarted, InProgress, Completed, Postponed, Failed");
                    }
                    return new StatusCommand(todoList) { TaskIndex = taskNum - 1, NewStatus = status, FilePath = todoFilePath };
                case CommandDelete:
                case CommandRead:
                    string[] numParts = argument.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                    if (numParts.Length != 1)
                    {
                        return new UnknownCommand("Неверное количество аргументов. Введите номер задачи.");
                    }
                    if (!int.TryParse(numParts[0].Trim('<', '>'), out int taskNumber) || taskNumber <= 0)
                    {
                        return new UnknownCommand("Некорректный номер задачи.");
                    }

                    if (command == CommandDelete)
                        return new DeleteCommand(todoList) { TaskIndex = taskNumber - 1, FilePath = todoFilePath };

                    return new ReadCommand(todoList) { TaskIndex = taskNumber - 1 };
                case CommandUpdate:
                    string[] updateParts = argument.Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries);
                    if (updateParts.Length < 2)
                    {
                        return new UnknownCommand("Введите новый текст задачи после её номера.");
                    }
                    string numberPart = updateParts[0].Trim('<', '>');
                    string textPart = updateParts[1].Trim();
                    if (!int.TryParse(numberPart, out int updateNum) || updateNum <= 0)
                    {
                        return new UnknownCommand("Некорректный номер задачи.");
                    }
                    return new UpdateCommand(todoList) { TaskIndex = updateNum - 1, NewText = textPart, FilePath = todoFilePath };
                case CommandExit:
                    if (!string.IsNullOrEmpty(argument))
                        return new UnknownCommand("Команда exit не принимает аргументов.");
                    return new ExitCommand();
                default:
                    return new UnknownCommand("Неизвестная команда. Введите help.");
            }
        }
    }
}
