using System;
using System.Text;

namespace TodoListApp
{
    public class AddCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public string Text { get; set; } = "";
        public bool IsMultiline { get; set; }
        public string FilePath { get; set; } = "";

        public AddCommand(TodoList todoList)
        {
            TodoList = todoList;
        }

        public void Execute()
        {
            string task = "";
            if (IsMultiline)
            {
                Console.WriteLine("Введите строки задачи (для завершения введите !end):");
                StringBuilder sb = new StringBuilder();
                bool isFirstLine = true;
                while (true)
                {
                    Console.Write("> ");
                    string? line = Console.ReadLine();
                    if (line == null)
                    {
                        Console.WriteLine("Критическая ошибка ввода.");
                        return;
                    }
                    if (line == "!end")
                        break;
                    if (!isFirstLine)
                        sb.Append("\n");
                    sb.Append(line);
                    isFirstLine = false;
                }
                task = sb.ToString();
            }
            else
            {
                task = Text.Trim('"');
            }

            if (string.IsNullOrWhiteSpace(task))
            {
                Console.WriteLine("Нужно ввести текст задачи");
                return;
            }

            TodoItem newItem = new TodoItem(task);
            TodoList.Add(newItem);
            if (!string.IsNullOrEmpty(FilePath))
            {
                FileManager.SaveTodos(TodoList, FilePath);
            }
            Console.WriteLine("Задача добавлена.");
        }
    }
}
