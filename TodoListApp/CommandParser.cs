[03.12.2026 22:19] Виталити: обновление CommandParser.cs
using System;
using System.Linq;

namespace TodoListApp
{
    public static class CommandParser
    {
        public static ICommand Parse(
            string input,
            TodoList todoList,
            Profile profile)
        {
            if (string.IsNullOrWhiteSpace(input))
                return new HelpCommand();

            string[] parts = input.Trim().Split(
                ' ',
                3,
                StringSplitOptions.RemoveEmptyEntries
            );

            string command = parts[0].ToLower();

            switch (command)
            {
                case "add":
                {
                    bool isMultiline = parts.Length > 1 &&
                                       parts[1].ToLower() == "-m";

                    return new AddCommand(todoList, isMultiline);
                }

                case "view":
                {
                    bool showIndex = false;
                    bool showStatus = false;
                    bool showDate = false;

                    if (parts.Length == 1)
                    {
                        showIndex = true;
                        showStatus = true;
                        showDate = true;
                    }
                    else
                    {
                        string flags = string.Join(" ", parts.Skip(1));

                        showIndex = flags.Contains("-i")  flags.Contains("-a");
                        showStatus = flags.Contains("-s")  flags.Contains("-a");
                        showDate = flags.Contains("-d")  flags.Contains("-a");
                    }

                    return new ViewCommand(
                        todoList,
                        showIndex,
                        showStatus,
                        showDate
                    );
                }

                case "read":
                {
                    if (parts.Length < 2 
                        !int.TryParse(parts[1], out int readIndex))
                    {
                        Console.WriteLine("Использование: read <номер>");
                        return new HelpCommand();
                    }

                    return new ReadCommand(todoList, readIndex - 1);
                }

                case "status":
                {
                    if (parts.Length < 3)
                    {
                        Console.WriteLine(
                            "Использование: status <номер> <статус>"
                        );
                        return new HelpCommand();
                    }

                    if (!int.TryParse(parts[1], out int statusIndex))
                    {
                        Console.WriteLine("Неверный номер задачи.");
                        return new HelpCommand();
                    }

                    if (statusIndex < 1)
                    {
                        Console.WriteLine("Номер задачи должен быть больше нуля.");
                        return new HelpCommand();
                    }

                    if (!Enum.TryParse<TodoStatus>(
                        parts[2],
                        true,
                        out TodoStatus status))
                    {
                        Console.WriteLine("Неизвестный статус.");
                        Console.WriteLine(
                            "Доступные статусы: notstarted, inprogress, completed, postponed, failed"
                        );
                        return new HelpCommand();
                    }

                    return new StatusCommand(
                        todoList,
                        statusIndex - 1,
                        status
                    );
                }
[03.12.2026 22:19] Виталити: case "update":
                {
                    if (parts.Length < 3 
                        !int.TryParse(parts[1], out int updateIndex))
                    {
                        Console.WriteLine(
                            "Использование: update <номер> \"новый текст\""
                        );
                        return new HelpCommand();
                    }

                    string newText = parts[2].Trim();

                    if (newText.StartsWith("\"") && newText.EndsWith("\""))
                    {
                        newText = newText.Substring(1, newText.Length - 2);
                    }

                    return new UpdateCommand(
                        todoList,
                        updateIndex - 1,
                        newText
                    );
                }

                case "delete":
                {
                    if (parts.Length < 2 
                        !int.TryParse(parts[1], out int deleteIndex))
                    {
                        Console.WriteLine("Использование: delete <номер>");
                        return new HelpCommand();
                    }

                    return new DeleteCommand(
                        todoList,
                        deleteIndex - 1
                    );
                }

                case "profile":
                    return new ProfileCommand(profile);

                case "help":
                    return new HelpCommand();

                case "exit":
                    return new ExitCommand();

                default:
                    Console.WriteLine("Неизвестная команда.");
                    return new HelpCommand();
            }
        }
    }
}