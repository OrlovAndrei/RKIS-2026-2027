using System;

namespace TodoListApp
{
    static class CommandParser
    {
        public static ICommand Parse(string inputString,
            TodoList todoList, Profile profile)
        {
            string[] parts = inputString.Trim().Split(' ', 2);

            string command = parts[0].ToLower();
            string arguments = parts.Length > 1
                ? parts[1].Trim() : "";

            switch (command)
            {
                case "add":
                    return new AddCommand(todoList)
                    {
                        Multiline = arguments == "--multiline" ||
                                    arguments == "-m",
                        Text = arguments.Trim('"')
                    };

                case "view":
                    bool showAll = HasFlag(arguments, "--all", 'a');

                    return new ViewCommand(todoList)
                    {
                        ShowIndex = showAll ||
                            HasFlag(arguments, "--index", 'i'),

                        ShowDone = showAll ||
                            HasFlag(arguments, "--status", 's'),

                        ShowDate = showAll ||
                            HasFlag(arguments, "--update-date", 'd')
                    };

                case "done":
                    if (int.TryParse(arguments, out int doneIndex))
                    {
                        return new DoneCommand(todoList)
                        {
                            Index = doneIndex
                        };
                    }
                    break;

                case "delete":
                    if (int.TryParse(arguments, out int deleteIndex))
                    {
                        return new DeleteCommand(todoList)
                        {
                            Index = deleteIndex
                        };
                    }
                    break;

                case "update":
                    string[] updateParts = arguments.Split(' ', 2);

                    if (updateParts.Length == 2 &&
                        int.TryParse(updateParts[0], out int updateIndex))
                    {
                        return new UpdateCommand(todoList)
                        {
                            Index = updateIndex,
                            Text = updateParts[1].Trim().Trim('"')
                        };
                    }
                    break;

                case "read":
                    if (int.TryParse(arguments, out int readIndex))
                    {
                        return new ReadCommand(todoList)
                        {
                            Index = readIndex
                        };
                    }
                    break;

                case "profile":
                    return new ProfileCommand(profile);

                case "help":
                    return new HelpCommand();

                case "exit":
                    return new ExitCommand();
            }

            return new ErrorCommand();
        }

        private static bool HasFlag(string input,
            string longFlag, char shortFlag)
        {
            string[] flags = input.Split(' ');

            foreach (string flag in flags)
            {
                if (flag == longFlag)
                    return true;

                if (flag.StartsWith("-") &&
                    !flag.StartsWith("--") &&
                    flag.Substring(1).Contains(shortFlag))
                {
                    return true;
                }
            }

            return false;
        }

        private class ErrorCommand : ICommand
        {
            public void Execute()
            {
                Console.WriteLine(
                    "Некорректная команда. Введите help.");
            }
        }
    }
}