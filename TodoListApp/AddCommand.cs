using System;
using System.Text;

namespace TodoListApp
{
    internal class AddCommand : ICommand
    {
        private const string MultilinePrompt = "> ";
        private const string MultilineEndMarker = "!end";
        private const char NewLineChar = '\n';

        public TodoList TodoList { get; set; }
        public bool IsMultiline { get; set; }
        public string Text { get; set; }
        public string TodoFilePath { get; set; }

        public void Execute()
        {
            string taskText = IsMultiline ? ReadMultilineText() : Text;

            TodoList.Add(new TodoItem(taskText));
            FileManager.SaveTodos(TodoList, TodoFilePath);
            Console.WriteLine("Задача добавлена.");
        }

        // Читает строки до !end и объединяет их в один текст через \n
        private string ReadMultilineText()
        {
            StringBuilder text = new StringBuilder();
            bool isFirstLine = true;

            while (true)
            {
                Console.Write(MultilinePrompt);
                string line = Console.ReadLine();

                if (line == null || line == MultilineEndMarker)
                    break;

                if (!isFirstLine)
                    text.Append(NewLineChar);

                text.Append(line);
                isFirstLine = false;
            }

            return text.ToString();
        }
    }
}
