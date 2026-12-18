using System;
using System.Text;

namespace TodoListApp.Commands
{
    public class AddCommand : ICommand
    {
        public bool IsMultiline { get; set; }
        public string TaskText { get; set; }
        public TodoList TodoList { get; set; }

        public void Execute()
        {
            string text = TaskText;
            if (IsMultiline)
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

            TodoItem item = new TodoItem(text);
            TodoList.Add(item);
            Console.WriteLine("Задача добавлена");
        }
    }
}
