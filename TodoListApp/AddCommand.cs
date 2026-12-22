using System.Text;

namespace TodoListApp
{
    internal class AddCommand : ICommand
    {
        public TodoList TodoList { get; }
        public bool IsMultiline { get; set; }
        public string Text { get; set; } = "";

        public AddCommand(TodoList todoList)
        {
            TodoList = todoList;
        }

        public void Execute()
        {
            if (IsMultiline)
                Text = ReadMultiline();

            if (string.IsNullOrWhiteSpace(Text))
            {
                Console.WriteLine("Введите текст задачи.");
                return;
            }

            TodoList.Add(new TodoItem(Text));
            FileManager.SaveTodos(TodoList, FileManager.TodoPath);
            Console.WriteLine("Задача добавлена.");
        }

        private static string ReadMultiline()
        {
            Console.WriteLine("Для завершения введите !end на отдельной строке.");
            var text = new StringBuilder();
            while (true)
            {
                Console.Write("> ");
                string? line = Console.ReadLine();
                if (line == null)
                    return "";
                if (line == "!end")
                    break;

                text.Append(line);
                text.Append('\n');
            }

            if (text.Length > 0)
                text.Length--;

            return text.ToString();
        }
    }
}
