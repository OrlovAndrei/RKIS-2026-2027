using System;
using TodoListApp.Commands;

namespace TodoListApp
{
    public static class CommandParser
    {
        public static ICommand Parse(string inputString)
        {
            if (string.IsNullOrWhiteSpace(inputString))
            {
                return new HelpCommand();
            }

            string trimmed = inputString.Trim();
            string[] tokens = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string cmd = tokens[0].ToLower();

            if (cmd == "help")
            {
                return new HelpCommand();
            }
            else if (cmd == "exit")
            {
                return new ExitCommand();
            }
            else if (cmd == "profile")
            {
                bool logout = false;
                for (int i = 1; i < tokens.Length; i++)
                {
                    if (tokens[i] == "--out" || tokens[i] == "-o")
                    {
                        logout = true;
                    }
                }
                return new ProfileCommand { IsLogout = logout };
            }
            else if (cmd == "undo")
            {
                return new UndoCommand();
            }
            else if (cmd == "redo")
            {
                return new RedoCommand();
            }
            else if (cmd == "add")
            {
                bool multiline = false;
                for (int i = 1; i < tokens.Length; i++)
                {
                    if (tokens[i] == "--multiline" || tokens[i] == "--multi-line" || tokens[i] == "-m")
                    {
                        multiline = true;
                    }
                }
                return new AddCommand
                {
                    IsMultiline = multiline,
                    TaskText = ExtractQuotedText(trimmed)
                };
            }
            else if (cmd == "view")
            {
                bool showIndex = false;
                bool showStatus = false;
                bool showDate = false;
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
                return new ViewCommand
                {
                    ShowIndex = showIndex,
                    ShowStatus = showStatus,
                    ShowDate = showDate
                };
            }
            else if (cmd == "status")
            {
                int idx = -1;
                if (tokens.Length >= 2) int.TryParse(tokens[1], out idx);
                TodoStatus status = TodoStatus.NotStarted;
                bool valid = tokens.Length >= 3 && Enum.TryParse<TodoStatus>(tokens[2], true, out status);
                return new StatusCommand
                {
                    Index = idx,
                    NewStatus = status,
                    IsValid = valid
                };
            }
            else if (cmd == "delete")
            {
                int idx = -1;
                if (tokens.Length >= 2) int.TryParse(tokens[1], out idx);
                return new DeleteCommand { Index = idx };
            }
            else if (cmd == "update")
            {
                int idx = -1;
                if (tokens.Length >= 2) int.TryParse(tokens[1], out idx);
                return new UpdateCommand
                {
                    Index = idx,
                    NewText = ExtractQuotedText(trimmed)
                };
            }
            else if (cmd == "read")
            {
                int idx = -1;
                if (tokens.Length >= 2) int.TryParse(tokens[1], out idx);
                return new ReadCommand { Index = idx };
            }

            Console.WriteLine("Неизвестная команда");
            return new HelpCommand();
        }

        private static string ExtractQuotedText(string input)
        {
            string[] parts = input.Split('"');
            if (parts.Length >= 2)
            {
                return parts[1];
            }
            string[] sp = input.Split(' ', 2);
            return sp.Length > 1 ? sp[1] : "";
        }
    }
}
