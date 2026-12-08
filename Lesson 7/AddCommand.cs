using System;
using System.Text;

namespace TodoList
{
    internal class AddCommand : ICommand
    {
        private const string EndMultilineMarker = "!end";

        public TodoList? TodoList { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool IsMultiline { get; set; }

        public void Execute()
        {
            if (TodoList is null)
            {
                Console.WriteLine("Список задач не инициализирован.");
                return;
            }

            string? taskText = IsMultiline ? ReadMultiline() : Text;
            if (string.IsNullOrWhiteSpace(taskText))
            {
                Console.WriteLine("Ошибка: укажите текст задачи в кавычках или используйте add --multiline.");
                return;
            }

            TodoList.Add(new TodoItem(taskText));
            Console.WriteLine("Задача добавлена.");
        }

        private static string ReadMultiline()
        {
            var sb = new StringBuilder();
            Console.WriteLine($"Введите текст задачи построчно. Для завершения введите {EndMultilineMarker}:");

            while (true)
            {
                Console.Write("> ");
                string? line = Console.ReadLine();
                if (line is null || line.Trim() == EndMultilineMarker)
                {
                    break;
                }

                if (sb.Length > 0)
                {
                    sb.Append('\n');
                }

                sb.Append(line);
            }

            return sb.ToString();
        }
    }
}