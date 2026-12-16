using System;

namespace TodoListApp
{
    public class StatusCommand : ICommand
    {
        public int Index { get; set; }
        public TodoStatus NewStatus { get; set; }
        public TodoList TodoList { get; set; }
        private TodoStatus _oldStatus;

        public void Execute()
        {
            TodoItem item = TodoList?.GetItem(Index);
            if (item != null)
            {
                _oldStatus = item.Status;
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