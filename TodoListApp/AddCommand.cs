using System;
using System.Collections.Generic;

namespace TodoListApp
{
    public class AddCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool Multiline { get; set; }

        public void Execute()
        {
            string text = Multiline ? ReadMultilineText() : Text;

            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Текст задачи не может быть пустым.");
                return;
            }

            TodoList.Add(new TodoItem(text.Trim()));
            FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
            Console.WriteLine($"Задача добавлена: {text.Trim()}");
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
