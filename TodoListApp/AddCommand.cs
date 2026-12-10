using System;
using System.Text;

namespace TodoListApp
{
    class AddCommand : ICommand
    {
        public string Text { get; set; } = "";
        public bool Multiline { get; set; }
        public TodoList TodoList { get; set; }

        public AddCommand(TodoList todoList)
        {
            TodoList = todoList;
        }

        public void Execute()
        {
            if (Multiline)
            {
                StringBuilder text = new StringBuilder();

                Console.WriteLine("Для завершения введите !end");

                while (true)
                {
                    Console.Write("> ");
                    string? line = Console.ReadLine();

                    if (line == null)
                        return;

                    if (line == "!end")
                        break;

                    text.AppendLine(line);
                }

                Text = text.ToString().TrimEnd('\r', '\n');
            }

            if (string.IsNullOrWhiteSpace(Text))
            {
                Console.WriteLine("Задача не может быть пустой.");
                return;
            }

            TodoList.Add(new TodoItem(Text));

            Console.WriteLine("Задача добавлена!");
        }
    }
}