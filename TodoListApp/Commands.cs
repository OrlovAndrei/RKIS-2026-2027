using System;
using System.Text;

namespace TodoListApp
{
    internal class HelpCommand : ICommand
    {
        public void Execute()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("help - список команд");
            Console.WriteLine("profile - данные пользователя");
            Console.WriteLine("add \"текст\" - добавить задачу");
            Console.WriteLine("add -m / --multiline - добавить задачу в несколько строк (завершение !end)");
            Console.WriteLine("done <номер> - пометить задачу выполненной");
            Console.WriteLine("update <номер> \"текст\" - обновляет текст задачи");
            Console.WriteLine("delete <номер> - удалить задачу");
            Console.WriteLine("view [флаги] - показывать задачи");
            Console.WriteLine("  -i, --index       - показать индекс");
            Console.WriteLine("  -s, --status      - показать статус");
            Console.WriteLine("  -d, --update-date - показать дату изменения");
            Console.WriteLine("  -a, --all         - показать все данные");
            Console.WriteLine("read <idx> - прочитать полный текст задачи");
            Console.WriteLine("status <номер> <статус> - изменить статус задачи");
            Console.WriteLine("exit - выход");
        }
    }

    internal class ExitCommand : ICommand
    {
        public void Execute()
        {
            Console.WriteLine("Завершение программы");
            Environment.Exit(0);
        }
    }

    internal class ProfileCommand : ICommand
    {
        public Profile Profile { get; set; }

        public void Execute()
        {
            Console.WriteLine(Profile.GetInfo());
            FileManager.SaveProfile(Profile, FileManager.ProfilePath);
        }
    }

    internal class ReadCommand : ICommand
    {
        public TodoList List { get; set; }
        public int Index { get; set; }

        public void Execute()
        {
            TodoItem item = List.GetItem(Index);
            if (item != null)
            {
                Console.WriteLine(item.GetFullInfo());
            }
        }
    }

    internal class StatusCommand : ICommand
    {
        public TodoList List { get; set; }
        public int Index { get; set; }
        public TodoStatus NewStatus { get; set; }
        public void Execute()
        {
            TodoItem item = List.GetItem(Index);
            if (item != null)
            {
                item.SetStatus(NewStatus);
                Console.WriteLine($"Статус задачи {Index + 1} изменён на {NewStatus}");
                FileManager.SaveTodos(List, FileManager.TodosPath);
            }
        }
    }

    internal class DoneCommand : ICommand
    {
        public TodoList List { get; set; }
        public int Index { get; set; }

        public void Execute()
        {
            TodoItem item = List.GetItem(Index);
            if (item != null)
            {
                item.MarkDone();
                Console.WriteLine("Задача помечена как выполненная");
                FileManager.SaveTodos(List, FileManager.TodosPath);
            }
        }
    }

    internal class DeleteCommand : ICommand
    {
        public TodoList List { get; set; }
        public int Index { get; set; }

        public void Execute()
        {
            TodoItem item = List.GetItem(Index);
            if (item != null)
            {
                List.Delete(Index);
                Console.WriteLine($"Задача {Index + 1} удалена");
                FileManager.SaveTodos(List, FileManager.TodosPath);
            }
        }
    }

    internal class UpdateCommand : ICommand
    {
        public TodoList List { get; set; }
        public int Index { get; set; }
        public string NewText { get; set; }

        public void Execute()
        {
            TodoItem item = List.GetItem(Index);
            if (item != null)
            {
                item.UpdateText(NewText);
                Console.WriteLine($"Задача {Index + 1} обновлена");
                FileManager.SaveTodos(List, FileManager.TodosPath);
            }
        }
    }

    internal class ViewCommand : ICommand
    {
        public TodoList List { get; set; }
        public bool ShowIndex { get; set; }
        public bool ShowStatus { get; set; }
        public bool ShowDate { get; set; }

        public void Execute()
        {
            List.View(ShowIndex, ShowStatus, ShowDate);
        }
    }

        internal class AddCommand : ICommand
    {
        public TodoList List { get; set; }
        public string Text { get; set; }
        public bool IsMultiline { get; set; }

    public void Execute()
        {
            string task = "";

            if (IsMultiline)
            {
                Console.WriteLine("Введите текст задачи (для завершения введите !end):");
                StringBuilder sb = new StringBuilder();

                if (!string.IsNullOrWhiteSpace(Text))
                {
                    sb.Append(Text.Trim('"'));
                }

                while (true)
                {
                    Console.Write("> ");
                    string line = Console.ReadLine();

                    if (line == null || line.Trim() == "!end") break;

                    if (sb.Length > 0) sb.Append("\n");
                    sb.Append(line);
                }
                task = sb.ToString();
            }
            else
            {
                task = Text.Trim('"');
            }

            if (string.IsNullOrWhiteSpace(task))
            {
                Console.WriteLine("Текст задачи пуст");
                return;
            }

            TodoItem newItem = new TodoItem(task);
            List.Add(newItem);
            Console.WriteLine("Задача добавлена");
            FileManager.SaveTodos(List, FileManager.TodosPath);
        }
    }
}