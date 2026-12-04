using System;

namespace TodoListApp
{
    public class StatusCommand : ICommand
    {
        private TodoStatus _oldStatus;
        private bool _executed;

        public int Index { get; set; }
        public TodoStatus Status { get; set; }

        public void Execute()
        {
            if (AppInfo.Todos == null)
                return;

            TodoItem item = AppInfo.Todos.GetItem(Index);
            if (item == null)
            {
                Console.WriteLine("Укажите корректный индекс задачи.");
                return;
            }

            if (!_executed)
            {
                _oldStatus = item.Status;
                _executed = true;
            }

            AppInfo.Todos.SetStatus(Index, Status);
            if (!string.IsNullOrWhiteSpace(AppInfo.TodoFilePath))
                FileManager.SaveTodos(AppInfo.Todos, AppInfo.TodoFilePath);

            Console.WriteLine($"Статус задачи {Index} изменён на: {item.GetStatusText()}.");
        }

        public void Unexecute()
        {
            if (AppInfo.Todos == null || !_executed)
                return;

            TodoItem item = AppInfo.Todos.GetItem(Index);
            if (item == null)
                return;

            AppInfo.Todos.SetStatus(Index, _oldStatus);
            if (!string.IsNullOrWhiteSpace(AppInfo.TodoFilePath))
                FileManager.SaveTodos(AppInfo.Todos, AppInfo.TodoFilePath);

            Console.WriteLine($"Восстановлен статус задачи {Index}: {item.GetStatusText()}.");
        }
    }
}
