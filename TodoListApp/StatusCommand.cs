using System;

namespace TodoListApp
{
    public class StatusCommand : ICommand
    {
        public int Index { get; set; }
        public TodoStatus NewStatus { get; set; }
        public TodoList TodoList { get; set; }

        public void Execute()
        {
            TodoItem item = TodoList?.GetItem(Index);
            if (item != null)
            {
                item.SetStatus(NewStatus);
                Console.WriteLine($"Статус задачи {Index} изменен на {NewStatus}.");
            }
            else
            {
                Console.WriteLine("Ошибка: неверный индекс.");
            }
        }
    }
}