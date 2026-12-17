using System;

namespace TodoListApp
{
    public class AddCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public string Text { get; set; }
        public bool IsMultiline { get; set; }

        public void Execute()
        {
            if (IsMultiline)
            {
                Console.WriteLine("Введите текст задачи (для завершения введите !end):");
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                while (true)
                {
                    string? line = Console.ReadLine();
                    if (line == null || line.Trim() == "!end") break;
                    if (line.StartsWith(">")) line = line.Substring(1).TrimStart();
                    sb.AppendLine(line);
                }
                string finalText = sb.ToString().TrimEnd();
                if (!string.IsNullOrWhiteSpace(finalText))
                {
                    TodoList.Add(new TodoItem(finalText));
                    Console.WriteLine("Многострочная задача добавлена.");
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(Text))
                {
                    TodoList.Add(new TodoItem(Text));
                    Console.WriteLine("Задача добавлена.");
                }
                else Console.WriteLine("Ошибка: текст задачи пуст.");
            }
        }




        
    }

        public class StatusCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public int Index { get; set; }
        public TodoStatus Status { get; set; }

        public void Execute()
        {
            TodoItem item = TodoList.GetItem(Index);
            if (item != null)
            {
                TodoList.SetStatus(Index, Status);
                Console.WriteLine($"Статус задачи {Index} изменен на '{item.GetStatusText()}'.");
            }
            else Console.WriteLine("Ошибка: задача не найдена.");
        }
    }

    

    public class DeleteCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public int Index { get; set; }

        public void Execute()
        {
            TodoList.Delete(Index);
            Console.WriteLine($"Задача {Index} удалена (если существовала).");
        }




    }

    public class UpdateCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public int Index { get; set; }
        public string NewText { get; set; }

        public void Execute()
        {
            TodoItem item = TodoList.GetItem(Index);
            if (item != null)
            {
                item.UpdateText(NewText);
                Console.WriteLine($"Задача {Index} обновлена.");
            }
            else Console.WriteLine("Ошибка: задача не найдена.");
        }


    }

    public class ReadCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public int Index { get; set; }

        public void Execute()
        {
            TodoItem item = TodoList.GetItem(Index);
            if (item != null) Console.WriteLine(item.GetFullInfo());
            else Console.WriteLine("Ошибка: задача не найдена.");
        
        }


    }



}