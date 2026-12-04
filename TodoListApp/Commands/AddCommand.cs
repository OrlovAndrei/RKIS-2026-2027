using System;
using System.Text;

namespace TodoListApp
{
    public class AddCommand : ICommand
    {
        public bool IsMultiline { get; set; }
        public string TaskText { get; set; }
        public TodoList TodoList { get; set; }
        public string TodoFilePath { get; set; }

        public void Execute()
        {
            if (TodoList == null)
                return;

            string text;
            if (IsMultiline)
            {
                Console.WriteLine("Введите текст задачи построчно (для завершения введите !end):");
                var sb = new StringBuilder();

                while (true)
                {
                    Console.Write("> ");
                    string line = Console.ReadLine();
                    if (line == null || line.Trim() == "!end")
                        break;

                    if (sb.Length > 0)
                        sb.Append('\n');
                    sb.Append(line);
                }

                text = sb.ToString();
                if (string.IsNullOrWhiteSpace(text))
                {
                    Console.WriteLine("Задача не добавлена: текст пустой.");
                    return;
                }
            }
            else
            {
                text = (TaskText ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(text))
                {
                    Console.WriteLine("Укажите текст задачи: add \"текст\" или add --multiline");
                    return;
                }
            }

            var item = new TodoItem(text);
            TodoList.Add(item);
            if (!string.IsNullOrWhiteSpace(TodoFilePath))
                FileManager.SaveTodos(TodoList, TodoFilePath);

            Console.WriteLine($"Задача добавлена: {item.Text}");
        }
    }
}

