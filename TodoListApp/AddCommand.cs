using System;
using System.Text;

namespace TodoListApp
{
    public class AddCommand : ICommand
    {
        public TodoList TodoList { get; set; }
        public bool IsMultiline { get; set; }

        public AddCommand(TodoList todoList, bool isMultiline)
        {
            TodoList = todoList;
            IsMultiline = isMultiline;
        }

        public void Execute()
        {
            string taskText = string.Empty;

            if (IsMultiline)
            {
                Console.WriteLine(
                    "Многострочный режим. Введите '!end' для завершения:"
                );

                StringBuilder sb = new StringBuilder();
                bool firstLine = true;

                while (true)
                {
                    Console.Write("> ");
                    string line = Console.ReadLine();

                    if (line == null || line.Trim() == "!end")
                        break;

                    if (!firstLine)
                        sb.Append("\n");

                    sb.Append(line);
                    firstLine = false;
                }

                taskText = sb.ToString();
            }
            else
            {
                Console.Write("Введите текст задачи: ");
                string line = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(line))
                {
                    Console.WriteLine("Ошибка: Текст задачи пуст.");
                    return;
                }

                taskText = line.Trim('"');
            }

            if (string.IsNullOrWhiteSpace(taskText))
            {
                Console.WriteLine("Ошибка: Пустая задача не добавлена.");
                return;
            }

            TodoItem newItem = new TodoItem(taskText);

            TodoList.Add(newItem);

            FileManager.SaveTodos(
                TodoList,
                FileManager.TodoFilePath
            );

            Console.WriteLine("Задача успешно добавлена!");
        }
    }
}