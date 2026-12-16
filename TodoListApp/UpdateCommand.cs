using System;

namespace TodoListApp
{
    public class UpdateCommand : ICommand
    {
        public int Index { get; set; }
        public string NewText { get; set; } = "";
        public TodoList TodoList { get; set; }
        private string _oldText;

        public void Execute()
        {
            if (TodoList != null)
            {
                TodoItem item = TodoList.GetItem(Index);
                if (item != null)
                {
                    _oldText = item.Text;
                    item.UpdateText(NewText);
                    TodoList.NotifyUpdated(item);
                    Console.WriteLine($"Задача {Index} обновлена.");
                }
                else
                {
                    Console.WriteLine("Ошибка: неверный индекс.");
                }
            }
        }

        public void Unexecute()
        {
            if (_oldText != null && TodoList != null)
            {
                TodoItem item = TodoList.GetItem(Index);
                if (item != null) item.UpdateText(_oldText);
            }
        }
    }
}