using System;
using System.Text;

namespace TodoListApp
{
    public class AddCommand : ICommand
    {
        private TodoItem _addedItem;

        public bool IsMultiline { get; set; }
        public string TaskText { get; set; }

        public void Execute()
        {
            if (AppInfo.Todos == null)
                return;

            if (_addedItem == null)
            {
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

                _addedItem = new TodoItem(text);
            }

            AppInfo.Todos.Add(_addedItem);
            if (!string.IsNullOrWhiteSpace(AppInfo.TodoFilePath))
                FileManager.SaveTodos(AppInfo.Todos, AppInfo.TodoFilePath);

            Console.WriteLine($"Задача добавлена: {_addedItem.Text}");
        }

        public void Unexecute()
        {
            if (AppInfo.Todos == null || _addedItem == null)
                return;

            if (AppInfo.Todos.Remove(_addedItem))
            {
                if (!string.IsNullOrWhiteSpace(AppInfo.TodoFilePath))
                    FileManager.SaveTodos(AppInfo.Todos, AppInfo.TodoFilePath);

                Console.WriteLine($"Отменено добавление задачи: {_addedItem.Text}");
            }
        }
    }
}
