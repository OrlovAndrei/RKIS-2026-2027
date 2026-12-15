using System;

namespace TodoListApp
{
    public class AddCommand : ICommand
    {
        public string TaskText { get; set; } = "";
        public bool IsMultiline { get; set; } = false;
        public TodoList TodoList { get; set; }
        private TodoItem _addedItem;

        public void Execute()
        {
            string text = TaskText;
            if (IsMultiline) text = ReadMultiline();

            if (!string.IsNullOrEmpty(text) && TodoList != null)
            {
                _addedItem = new TodoItem(text);
                TodoList.Add(_addedItem);
                Console.WriteLine("Задача добавлена.");
            }
        }

        public void Unexecute()
        {
            if (_addedItem != null && TodoList != null)
            {
                int idx = -1;
                for (int i = 0; i < TodoList.Count; i++)
                {
                    if (TodoList.GetItem(i) == _addedItem) { idx = i; break; }
                }
                if (idx >= 0) TodoList.Delete(idx);
            }
        }

        private string ReadMultiline()
        {
            Console.WriteLine("Введите строки задачи (для завершения введите !end):");
            string result = "";
            while (true)
            {
                Console.Write("> ");
                string line = Console.ReadLine();
                if (line == null || line.Trim() == "!end") break;
                if (result != "") result += "\n";
                result += line;
            }
            return result;
        }
    }
}