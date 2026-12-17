using System;

namespace TodoListApp
{
    public class StatusCommand : ICommand
    {
        public int Index { get; set; }
        public TodoStatus NewStatus { get; set; }
        public TodoList TodoList { get; set; }
        private TodoStatus oldStatus;

        public void Execute()
        {
            TodoItem item = TodoList?.GetItem(Index);
            if (item != null)
            {
                oldStatus = item.Status;
                item.SetStatus(NewStatus);
                TodoList.NotifyStatusChanged(item);
                Console.WriteLine($"Статус задачи {Index} изменен на {NewStatus}.");
            }
            else
            {
                Console.WriteLine("Ошибка: неверный индекс.");
            }
        }

        public void Unexecute()
        {
            TodoItem item = TodoList?.GetItem(Index);
            if (item != null) item.SetStatus(_oldStatus);
        }
    }
}
UpdateCommand.cs
using System;

namespace TodoListApp
{
    public class UpdateCommand : ICommand
    {
        public int Index { get; set; }
        public string NewText { get; set; } = "";
        public TodoList TodoList { get; set; }
        private string oldText;

        public void Execute()
        {
            if (TodoList != null)
            {
                TodoItem item = TodoList.GetItem(Index);
                if (item != null)
                {
                    oldText = item.Text;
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
            if (oldText != null && TodoList != null)
            {
                TodoItem item = TodoList.GetItem(Index);
                if (item != null) item.UpdateText(oldText);
            }
        }
    }
}