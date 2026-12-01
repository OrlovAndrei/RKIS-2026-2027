using System;
using System.Collections.Generic;

namespace TodoListApp
{
    public class AddCommand : CommandBase
    {
        private List<TodoItem> before;

        public string Text { get; set; } = string.Empty;
        public bool Multiline { get; set; }

        public override bool CanUndo => true;

        public override void Execute()
        {
            HasEffect = false;
            before = AppInfo.Todos.CreateSnapshot();

            string text = Multiline ? ReadMultilineText() : Text;

            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Текст задачи не может быть пустым.");
                return;
            }

            Text = text.Trim();
            // При повторном выполнении (redo) не запрашиваем многострочный ввод заново.
            Multiline = false;

            AppInfo.Todos.Add(new TodoItem(Text));
            AppInfo.SaveTodos();
            HasEffect = true;
            Console.WriteLine($"Задача добавлена: {Text}");
        }

        public override void Unexecute()
        {
            if (before == null)
            {
                return;
            }

            AppInfo.Todos.RestoreSnapshot(before);
            AppInfo.SaveTodos();
            HasEffect = false;
        }

        private static string ReadMultilineText()
        {
            Console.WriteLine("Введите строки задачи. Для завершения введите !end.");

            List<string> lines = new List<string>();
            while (true)
            {
                Console.Write("> ");
                string line = Console.ReadLine() ?? string.Empty;

                if (line.Trim() == "!end")
                {
                    break;
                }

                lines.Add(line);
            }

            return string.Join("\n", lines).Trim();
        }
    }
}