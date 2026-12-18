using System;
using System.Text;

namespace TodoListApp.Commands
{
    public class AddCommand : ICommand
    {
        public bool IsMultiline { get; set; }
        public string TaskText { get; set; }
        public bool WasExecuted { get; private set; }

        private TodoItem _addedItem;
        private int _addedIndex;

        public void Execute()
        {
            if (_addedItem == null)
            {
                string text = TaskText;
                if (IsMultiline)
                {
                    Console.WriteLine("Многострочный режим (введите !end для завершения):");
                    StringBuilder sb = new StringBuilder();
                    bool first = true;
                    while (true)
                    {
                        Console.Write("> ");
                        string line = Console.ReadLine();
                        if (line == null || line == "!end") break;
                        if (!first) sb.Append('\n');
                        sb.Append(line);
                        first = false;
                    }
                    text = sb.ToString();
                }
                _addedItem = new TodoItem(text);
                _addedIndex = AppInfo.Todos.Count;
                AppInfo.Todos.Add(_addedItem);
            }
            else
            {
                AppInfo.Todos.Insert(_addedIndex, _addedItem);
            }

            WasExecuted = true;
            Console.WriteLine("Задача добавлена");
        }

        public void Unexecute()
        {
            if (_addedItem != null && _addedIndex >= 0 && _addedIndex < AppInfo.Todos.Count)
            {
                AppInfo.Todos.Delete(_addedIndex);
                Console.WriteLine("Добавление задачи отменено");
            }
        }
    }
}
