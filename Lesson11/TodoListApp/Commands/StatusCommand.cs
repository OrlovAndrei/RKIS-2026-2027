using System;

namespace TodoListApp.Commands
{
    public class StatusCommand : ICommand
    {
        public int Index { get; set; }
        public TodoStatus NewStatus { get; set; }
        public bool IsValid { get; set; } = true;
        public bool WasExecuted { get; private set; }

        private TodoStatus _oldStatus;
        private bool _savedOld;

        public void Execute()
        {
            if (!IsValid)
            {
                Console.WriteLine("Неверный статус");
                return;
            }
            TodoItem item = AppInfo.Todos[Index];
            if (item == null)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            if (!_savedOld)
            {
                _oldStatus = item.Status;
                _savedOld = true;
            }
            AppInfo.Todos.SetStatus(Index, NewStatus);
            WasExecuted = true;
            Console.WriteLine($"Статус изменен на {NewStatus}");
        }

        public void Unexecute()
        {
            if (_savedOld && AppInfo.Todos[Index] != null)
            {
                AppInfo.Todos.SetStatus(Index, _oldStatus);
                Console.WriteLine($"Статус возвращен на {_oldStatus}");
            }
        }
    }
}
